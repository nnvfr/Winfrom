using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EasyModbus;

namespace PanelHandingSystem
{
    public class Com2PLC
    {
        // EasyModbus 的核心对象 
        public ModbusClient PLCClient = new ModbusClient();


        public int RegisterStartAddr = 0; // 寄存器起始地址
        public int CoilStartAddr = 0; // 线圈起始地址
        public int AddrOffSet = 0; // 全局物理偏移量

        // 现成控制标志
        public bool Connected_Flag = false;
        public Thread Thread_HeartBeat;
        private object locker = new object(); // 通讯锁（读写共享一个 TCP 连接）

        // 2. 信号谁收，谁复位，存放所有Bool形信号（线圈 Coil）
        public Dictionary<int, string> ColiRegister = new Dictionary<int, string>
        {
            [0] = "PLC->IPC:启动下料飞巴扫码,收到后即复位",
            [1] = "IPC->PLC:下料检查异常,需停机后人工干预复位",
            [2] = "IPC->PLC:下料检查完成",
            // ... (省略了几十条，先放 3 条做测试)
            [70] = "IPC->ROBOT: 心跳信号" // 上位机每 5 秒写 true，PLC 收到后复位为 false
        };

        // 3. 数据寄存器：存放数值型数据（Word/DWord）
        public Dictionary<int, string> DataRegister = new Dictionary<int, string>
        {
            [7000] = "当前板子宽度(飞巴)",
            [7005] = "当前板子高度(飞巴)",
            [7010] = "当前板子厚度(飞巴)",
            // ... 
            [7310] = "缓存机1实时数量"
        };

        // ======================== 2. 委托声明与实例 (解耦神器) ========================
        // 声明委托的目的是：让业务层(WorkFlowControl)只认识这些委托，而不直接调用底层方法。
        // 好处：如果哪天想做“离线模拟测试(不连真实PLC)”，只需要把这些委托指向几个“假方法”即可，业务层一行代码都不用改！
        public delegate bool[] ReadCoilsD(int StartingAddr, int quiantity);
        public delegate void WriteCoilsD(int location, bool flag);
        public delegate void WriteDataD(int startRegAddr, double value);
        public delegate void ReadDataD(int startRegAddr, int length, out double value);

        // 对外暴露的 4 把武器（委托实例）
        public ReadCoilsD readCoils;
        public WriteCoilsD writeCoil;
        public WriteDataD writeDataD;
        public ReadDataD readDataD;

        // 下面👇连接方法

        public int ConnectPLC()
        {
            int Res = -1;
            try
            {
                // 直接走真实连接逻辑 
                string IP = ParaSet.recipe.PLCIPAddr;
                int port = ParaSet.recipe.PLCIPPort;

                LogRecord.AddLog($"准备连接PLC：{IP}:{port}");

                PLCClient.ConnectionTimeout = 5000;
                PLCClient.IPAddress = IP;
                PLCClient.Port = port;
                PLCClient.Connect(); // 同步连接，连不上会报异常

                Connected_Flag = true;

                AddrOffSet = ParaSet.recipe.PLCAddrOffSet;
                CoilStartAddr = ParaSet.recipe.PLCCoilStartAddr;
                // 启动心跳线程
                Thread_HeartBeat = new Thread(Heart_Beat_Func);
                Thread_HeartBeat.Start();

                // 【核心】：把下方的真实读写私有方法，装填给对外的公共委托
                readCoils = new ReadCoilsD(ReadCoilsFunc);
                writeCoil = new WriteCoilsD(WriteCoilsFunc);
                writeDataD = new WriteDataD(WriteDataDDFunc);
                readDataD = new ReadDataD(ReadDataFunc);

                Res = 1;
                LogRecord.AddLog("PLC 连接成功！");
            }
            catch (Exception ex)
            {
                LogRecord.AddLog($"PLC连接出错:{ex.Message}");
            }
            //  返回 1 连接成功！
            return Res;
        }

        // 保持存活，每五秒发送一次心跳
        private void Heart_Beat_Func()
        {
            LogRecord.AddLog("PLC心跳线程启动");
            while (Connected_Flag)
            {
                try
                {
                    // 向地址 70 写 true （稍微马上会实现 writeCoil）
                    WriteCoilsFunc(70, true);
                }
                catch (Exception ex)
                {
                    LogRecord.AddLog("心跳写入出错: " + ex.Message);
                }
                Thread.Sleep(4900); // 睡 4.9 秒再发
            }
        }

        // 写线圈
        // 加锁 + 查字典 + 底层写入
        private void WriteCoilsFunc(int Addr, bool value)
        {
            try
            {
                lock (locker)
                {
                    if (!ColiRegister.ContainsKey(Addr))
                    {
                        LogRecord.AddLog($"警告: 写入了未在字典定义的 Coil 地址 {Addr}");
                    }
                    else
                    {
                        // 过滤心跳日志，防止满屏都是心跳刷屏
                        if (!ColiRegister[Addr].Contains("心跳")) //如果写入的是心跳包的话，不进行输出日志，防止满屏都是心跳包！
                        {
                            LogRecord.AddLog($"写入 Coil [{Addr}]={value} : {ColiRegister[Addr]}");
                        }
                    }

                    // 调用 EasyModbus 的底层去发网络包 
                    // 注意：真实物理地址 = 逻辑地址 + 基础地址 + 偏移量
                    PLCClient.WriteSingleCoil(Addr + CoilStartAddr + AddrOffSet, value);
                    // 【重点！】
                    // Addr 70 是自己定义的逻辑地址！
                    // RegisterStartAddr PLC中的地址 （如D7000）
                    // AddrOffSet：地址偏移量，用于将PLC地址转换为Modbus地址
                    // （偏移量由PLC的地址映射规则决定，反映该区域在Modbus地址空间中的起始位置）
                }
            }
            catch (Exception ex)
            {
                LogRecord.AddLog($"Modbus 写 Coil 出错，地址:{Addr}，原因:{ex.Message}");
            }
        }

        // 读多个线圈（bool数组）
        // 比如：判断流水线上有没有板子，急停有没有被按下 ！
        private bool[] ReadCoilsFunc(int StartingAddr, int quiantity)
        {
            bool[] Coils = null;
            try
            {
                lock (locker) // 加锁，因为和心跳线共用一个连接
                {
                    // 真实物理地址 = 起始地址 + 基址 + 偏移
                    Coils = PLCClient.ReadCoils(StartingAddr + CoilStartAddr + AddrOffSet,quiantity);
                }
            }
            catch (Exception ex)
            {
                LogRecord.AddLog($"Modbus 读寄存器出错:起始地址{StartingAddr},数量{quiantity}，原因:{ex.Message}");
            }
            return Coils;
        }

        // 写数据寄存器（把尺寸，位置发给PLC）
        private void WriteDataDDFunc(int StartingAddr, double value)
        {
            try
            {
                lock (locker) // 加锁，因为和心跳线共用一个连接
                {
                    if (!DataRegister.ContainsKey(StartingAddr))
                        LogRecord.AddLog($"写数据寄存器{StartingAddr},地址不在数据通讯表中,仍会执行写入");
                    else
                        LogRecord.AddLog($"写入数据寄存器{StartingAddr},{DataRegister[StartingAddr]}");

                    // 💡 【核心换算】：PLC 的寄存器通常是 16位整数（Word）。
                    // 为了传输带小数的尺寸（如 550.5mm），上位机先乘 1000 变成整数 550500。
                    // 到了 PLC 那边，PLC 的梯形图再除以 1000 还原成浮点数。
                    int v = (int)(value * 1000);

                    // 因为 550500 可能超过了 16 位整数的最大值(32767)，所以要把它拆成两个寄存器（双字 DWord）
                    int[] registers2Double = ModbusClient.ConvertIntToRegisters(v);
                    /// 将550500 32位int整数 转换拆解成两个16位寄存器int数组 
                    /// 550500 = 00000000 00001000 01100110 00110100（32位）
                    /// 切成两段
                    /// 高16位：00000000 00001000 (8)
                    /// 低16位：01100110 00110100 (26164)

                    // 写入多个寄存器
                    // 注意：这里没加 RegisterStartAddr(寄存器起始地址)，是因为外部传入的 StartingAddr 已经是 7000 这种绝对值了。
                    PLCClient.WriteMultipleRegisters(StartingAddr + AddrOffSet, registers2Double);
                }
            }
            catch (Exception ex)
            {
                LogRecord.AddLog($"Modbus 写入数据寄存器出错:起始地址{StartingAddr}，原因:{ex.Message}");
            }
        }

        // 读数据寄存器，并还原值
        private void ReadDataFunc(int startRegAddr, int length,out double value)
        {
            value = -1;
            length = 2; // 强制读取 2 个寄存器 (DWord)

            try
            {
                lock (locker)
                {
                    int[] result = PLCClient.ReadHoldingRegisters(startRegAddr + AddrOffSet,length);
                    int back = ModbusClient.ConvertRegistersToInt(result);
                    value = back; // 业务层调用，记得除以 1000 还原真实数值！
                }
            }
            catch (Exception ex)
            {
                LogRecord.AddLog($"Modbus 读数据寄存器出错: 起始地址 {startRegAddr}，原因: {ex.Message}");
            }
        }

        // 信号复位 与二次确认 
        public bool ReCheckSignalandReset(int StartAddr)
        {
            bool Res = false;
            Thread.Sleep(5000); // 稍微等 10 ms，防止电气抖动产生的毛刺信号 

            bool[] coilConfirm = readCoils(StartAddr, 1);
            if (coilConfirm != null && coilConfirm[0] == true)
            {
                if (writeCoil != null)
                    writeCoil(StartAddr, false);
                Res = true;
            }
            else
            {
                LogRecord.AddLog("警告：检测到电气毛刺或信号误触发，地址: " + StartAddr);
            }
            return Res;
        }
    }
}
