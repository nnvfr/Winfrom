using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PanelHandingSystem
{
    public class BarcodeScan
    {
        //🚀 阶段二：硬件通讯层 —— 让软件拥有感知物理世界的能力
        //🎯 学习目标：
        //原项目里，扫码枪和 2D/3D 相机用的是 Socket(TCP 客户端)，而 PLC 和机器人用的是 Modbus TCP。
        //这一阶段，我们要把原项目里的 BarcodeScan.cs（扫码枪通讯类）一字不落地搬进来，让你彻底掌握 C# 原生的 Socket 编程，理解它是怎么“发指令”并“等回传”的。


        // 建立TCP连接 
        public TcpClient tcpClient;

        public bool isConnected = false; // 当前扫码枪连接状态

        public int BarScanNo = -1; // 扫码枪编号 
        public string IPAddr ="";
        public int Port = -1;

        private NetworkStream stream;
        public int SaoMaTimeOut = 6000;

        public string TriggerCommad = "start"; // 扫码枪触发命令

        // 1. 建立TCP连接，连接扫码枪
        // _BarScanNo 扫码枪编号！
        public void Connect(string _IPAddr,int _port,int _BarScanNo)
        {
            try
            {
                IPAddr = _IPAddr;
                Port = _port;
                BarScanNo = _BarScanNo;

                LogRecord.AddLog($"{BarScanNo}号准备连接扫码枪:{IPAddr}:{Port}");
                tcpClient = new TcpClient();
                tcpClient.Connect(IPAddr, Port); // 发起同步连接

                if (tcpClient.Connected)
                {
                    isConnected = true;
                    stream = tcpClient.GetStream(); // 获取网络数据流 
                    stream.ReadTimeout = SaoMaTimeOut; // 读取超时时间
                    LogRecord.AddLog($"{BarScanNo}号扫码枪连接成功," + IPAddr + ":" + Port.ToString());
                }
            }
            catch (Exception ex)
            {
                LogRecord.AddLog($"{BarScanNo}号连接扫码枪出错:" + ex.Message);
            }

        }

        // 2. 发送指令给扫码枪 
        public void Send(string message)
        {
            try
            {
                if (isConnected)
                {
                    byte[] msg = Encoding.ASCII.GetBytes(message);
                    stream.Write(msg, 0, msg.Length);
                    LogRecord.AddLog($"{BarScanNo}号,向扫码枪发送信息:" + message);
                }
                else
                {
                    LogRecord.AddLog($"{BarScanNo}号扫码枪尚未建立连接");
                }

            }
            catch (Exception ex)
            {
                LogRecord.AddLog($"{BarScanNo}号扫码枪通讯失败: " + ex.Message);
            }
        }

        // 3.【核心！启动扫码枪，死循环等待结果返回！】
        public string StarBarcode()
        {
            string Res = "";
            LogRecord.AddLog($"{BarScanNo}号开始扫码");
            DateTime startTime = DateTime.Now;

            Send(TriggerCommad); // 向扫码枪发送信号 
            bool GetBarCode = false;
            byte[] buffer = new byte[1024];
            while (!GetBarCode)
            {
                try
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                    {
                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        LogRecord.AddLog($"{BarScanNo}号收到扫码枪信号: " + message);

                        if (message.Contains("NoRead"))
                        {
                            // 无结果
                            LogRecord.AddLog($"{BarScanNo}号没有扫到条码");
                            Res = "NoRead";
                        }
                        else
                        {
                            // 有结果
                            Res = message;
                        }
                        GetBarCode = true; // 无论扫到没扫到，只要收到信号停止循环
                        break;
                    }
                }
                catch (IOException)
                {
                    LogRecord.AddLog($"{BarScanNo}号扫码枪未接收到数据且超时");
                    Thread.Sleep(1000);
                }
                catch (Exception)
                {
                    LogRecord.AddLog($"{BarScanNo}扫码枪连接断开！");
                    break;
                }
            }
            return Res;
        }
    }
}
