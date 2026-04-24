using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PanelHandingSystem
{
    #region WorkFlowControl 介绍
    // 在原项目中，WorkFlowControl.cs 是代码量最大、核心逻辑最密集的文件。
    //这一关，我们要学两个极其重要的工业概念：
    //1. 状态机与队列（Queue）：工厂里的料是一批一批来的，我们怎么用“排队”的数据结构来管理它们？
    //2. 多线程并发初始化：系统启动时，怎么让所有的硬件同时去连接，而不是排队等？

    // 我们要在这个类里，把所有的硬件实例“注册”进来，并且建好用来装物料信息的“队列”。
    #endregion
    // 全局共享 Static 
    public static class WorkFlowControl
    {
        // 声明一个线程变量，存放主监听神经 
        public static Thread Thread_Read_Singal;

        // ======================== 1. 硬件实例注册区 ========================
        // 实例化两个扫码枪
        public static BarcodeScan bacodeScan1 = new BarcodeScan();
        public static BarcodeScan bacodeScan2 = new BarcodeScan();

        // 实例化一个PCL
        public static Com2PLC com2PLC = new Com2PLC();

        // ======================== 2. 状态与全局变量区 ========================

        // 作用：在没有真实 PLC 和扫码枪时，设为 true，系统会自动造假数据跑流程。
        public static bool isOfflineDebug = true;

        public static int CountShangliao = 0; // 上料计数
        public static int CountXialiao = 0;   // 下料计数

        // ======================== 3. 数据队列区 (排队系统) ========================
        // Queue队列对比List列表：
        // 1. List列表可以通过索引（下标）访问任意位置。
        // 2. 先进先出 


        // 传送带1号2号 为什么要用Queue队列
        // 因为工厂流水线是“先进先出”的！先扫码的板子，肯定先被机器人抓走。
        // Queue 提供了 Enqueue(排队) 和 Dequeue(出队) 方法，简直是为流水线量身定制的。

        public static Queue<FeiBaPanelInfo> PanelInfoList1 = new Queue<FeiBaPanelInfo>();
        public static Queue<FeiBaPanelInfo> PanelInfoList2 = new Queue<FeiBaPanelInfo>();

        // ======================== 4. 核心方法 点火 ========================
        /// <summary>
        /// 【系统初始化方法】
        /// 作用：双击打开软件时，把所有的硬件全部连接上。
        /// 哪里调用：在 Form1_Load 的最后面调用。
        /// </summary>
        /// 
        public static int Init()
        {
            int Res = -1;
            try
            {
                // 启动PLC
                Task.Run(() => 
                {
                    ConnectPLC();
                });

                // 连接扫码枪一
                Task.Run(() => 
                {
                    ConnectBarCodeScaner(1);
                });

                // 连接扫码枪二
                Task.Run(() =>
                {
                    ConnectBarCodeScaner(2);
                });

                Task.Run(() => 
                {
                    while (!com2PLC.Connected_Flag)
                    {
                        Thread.Sleep(100);
                    }
                    Thread_Read_Singal = new Thread(Dowork_read_singal_Func);
                    Thread_Read_Singal.Start();
                });

                Res = 1;

            }
            catch (Exception ex)
            {
                LogRecord.AddLog("连接外设出错: " + ex.Message);
            }
            return Res;
        }

        private static void ConnectPLC()
        {
            int Res = com2PLC.ConnectPLC();
            if (Res<0)
            {
                LogRecord.AddLog("连接失败，请检查网络设置");
            }
            else
            {
                // 连接成功之后，告诉PLC；上位机软件已经启动 假设90是软启动信号
                com2PLC.writeCoil(90, true);
            }
        }
        // 连接两个扫码枪
        private static void ConnectBarCodeScaner(int BarCodeNo)
        {
            if (BarCodeNo == 1)
            {
                string IPAddr = ParaSet.recipe.BarCodeIPAddr1;
                int port = ParaSet.recipe.BarCodeIPPort1;
                bacodeScan1.Connect(IPAddr, port, BarCodeNo);
            }
            else if (BarCodeNo == 2)
            {
                string IPAddr = ParaSet.recipe.BarCodeIPAddr2;
                int port = ParaSet.recipe.BarCodeIPPort2;
                bacodeScan2.Connect(IPAddr, port, BarCodeNo);
            }
        }


        private static void Dowork_read_singal_Func()
        {
            LogRecord.AddLog("======== 大脑神经：PLC主流程监听线程启动 ========");

            // 只要PLC 还连接中，雷达永远开着 
            while (com2PLC.Connected_Flag)
            {
                try
                {
                    // 【场景一：传送带1号板子到位了（PLC触发40）】
                    bool[] coil40 = com2PLC.readCoils(40, 1);
                    if (coil40 != null && coil40[0])
                    {
                        LogRecord.AddLog("大脑收到指令: 传送带 1 号物料到位(地址 40 = true)");

                        // 必须复位！防止重复触发 
                        if (!com2PLC.ReCheckSignalandReset(40))
                            continue;

                        // 经过二次确认之后，确实传送带有板子了，准备上料！
                        new Thread(RunShangLiaoSaoMa1).Start();
                    }

                    // 【场景二，传送带2号板子到位了（PLC触发41）】
                    bool[] coil41 = com2PLC.readCoils(41, 1);
                    if (coil40 != null && coil41[0])
                    {
                        LogRecord.AddLog("大脑收到指令: 传送带 2 号物料到位(地址 41 = true)");
                        if (!com2PLC.ReCheckSignalandReset(41))
                            continue;

                        new Thread(RunShangLiaoSaoMa2).Start();
                    }

                    // 【场景三，下料飞巴到位，准备下料（PLC触发0）】

                    bool[] coil0 = com2PLC.readCoils(0, 1);
                    if (coil0 != null && coil0[0])
                    {
                        LogRecord.AddLog("大脑收到指令: 飞巴满载，准备下料 (地址 0 = true)");

                        if (!com2PLC.ReCheckSignalandReset(0))
                            continue;

                        new Thread(RunXiaLiao).Start();
                    }
                }
                catch (Exception ex)
                {
                    LogRecord.AddLog("大脑监听神经出现异常: " + ex.Message);
                }

                Thread.Sleep(1000);
            }
        }

        // 扫码枪1上料
        private static void RunShangLiaoSaoMa1()
        {
            LogRecord.AddLog("----> 工位1线程启动：开始指挥扫码枪1扫码...");
            // 真实逻辑：调用扫码枪等待条码，核对工单，算坐标发给PLC
            // (我们先写骨架，稍后填血肉)
            Thread.Sleep(2000); // 模拟扫码耗时
            LogRecord.AddLog("----> 工位1线程结束：扫码完成！");
        }
        // 扫码枪2上料
        private static void RunShangLiaoSaoMa2()
        {
            LogRecord.AddLog("----> 工位2线程启动：开始指挥扫码枪2扫码...");
            Thread.Sleep(2000);
            LogRecord.AddLog("----> 工位2线程结束：扫码完成！");
        }
        // 飞巴满载，下料
        private static void RunXiaLiao()
        {
            LogRecord.AddLog("----> 工位2线程启动：开始指挥扫码枪2扫码...");
            Thread.Sleep(2000);
            LogRecord.AddLog("----> 工位2线程结束：扫码完成！");
        }
    }

    // ======================== 物料信息实体 ========================
    public class FeiBaPanelInfo
    {
        public string PanelNo = "null";      // 条码

        public double PanelWidth = -1;       // 宽
        public double PanelHeight = -1;      // 高
        public double PanelThickness = -1;   // 厚
        public double PanelWeight = -1;      // 重

        // 下面这两个数据，是给排版算法留的坑，后续阶段会填
        public int ColNo = 0;                // 在飞巴上的列号
        public double posX = -1;             // 抓取坐标 X
        public double posY = -1;             // 抓取坐标 Y
    }
}
