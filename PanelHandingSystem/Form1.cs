using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PanelHandingSystem
{
    public partial class Form1 : System.Windows.Forms.Form
    {
        public static Form1 frm1;
        private static object _object = new object();
        public static Com2PLC com2PLC = new Com2PLC(); // 连接PLC

        public static BarcodeScan bacodeScan1 = new BarcodeScan();
        public static BarcodeScan bacodeScan2 = new BarcodeScan();
        public Form1()
        {
            InitializeComponent();
            frm1 = this;
        }

        // 窗口加载事件
        private void Form1_Load(object sender, EventArgs e)
        {
            // 先生成配置文件 ！ 
            ParaSet.InitParaSet();

            // 2. 打印参数到日志框
            LogRecord.AddLog($"扫码枪1 IP: {ParaSet.recipe.BarCodeIPAddr1}");
            LogRecord.AddLog($"扫码枪2 IP: {ParaSet.recipe.BarCodeIPAddr2}");
            LogRecord.AddLog($"上料区域总宽: {ParaSet.recipe.TotalWidth}");

            new Thread(WorkFlowInitFunc).Start();
        }

        private void WorkFlowInitFunc()
        {
            // 原项目中故意停顿 2 秒，让界面完全加载完毕，视觉窗口渲染出来
            Thread.Sleep(2000);

            // 调用大脑的初始化
            WorkFlowControl.Init();
        }

        public void AddLog(string SystemStatus)
        {
            try
            {
                // 加锁，防止条件竞争。
                // 例如：当多个子线程调用此方法，都需要对控件进行更新，会出现数据不同步的情况
                lock (_object)
                {
                    richTextBox_LogRecord.Invoke(new Action(() => 
                    {
                        UpdateLabel(SystemStatus);
                    })
                    );
                }
                
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void UpdateLabel(string systemStatus)
        {
            string SystemStatusDis = systemStatus + "\r\n";
            richTextBox_LogRecord.AppendText(SystemStatusDis);
            // 自动滚动到底部 
            // 如果不写，当信息多了的情况下，窗口会停留在最上面 ！
            richTextBox_LogRecord.SelectionStart = richTextBox_LogRecord.Text.Length;
            richTextBox_LogRecord.ScrollToCaret(); // 强制滚动条跟随光标（即跟随最新行）
        }

        // 连接一号扫码枪 
        private void btnConnectScan1_Click(object sender, EventArgs e)
        {
            new Thread(() =>
            {
                string ip = ParaSet.recipe.BarCodeIPAddr1;
                int port = ParaSet.recipe.BarCodeIPPort1;
                bacodeScan1.Connect(ip,port,1); // 连接 ！ 
            }).Start();
        }

        // 向扫码枪发送数据
        private void btnStartScan1_Click(object sender, EventArgs e)
        {
            
            new Thread(() =>
            {
                string result = bacodeScan1.StarBarcode();
                LogRecord.AddLog($"最终拿到扫码结果: {result}");
            }).Start();
        }

        // 连接PLC
        private void btnConnectPLC_Click(object sender, EventArgs e)
        {
            new Thread(() =>
            {
                int result = com2PLC.ConnectPLC();
                if (result == 1)
                {
                    LogRecord.AddLog("PLC连接并初始化成功");
                }
            }).Start();
        }

        // 写PLC开关 
        private void btnWriteCoil_Click(object sender, EventArgs e)
        {
            // 💡 模拟场景：上位机检查完视觉，告诉 PLC“下料检查完成”
            // 形参说明：0 是逻辑地址（对应字典里的键），true 是要写入的状态
            // 调用位置：通常在视觉处理完后的逻辑代码里
            if (com2PLC.Connected_Flag)
            {
                com2PLC.writeCoil(2, true);
                LogRecord.AddLog("UI提示：已发送‘下料检查完成’信号给 PLC");
            }
            else
            {
                MessageBox.Show("请先连接 PLC！");
            }
        }

        // 写尺寸开关
        private void btnWriteData_Click(object sender, EventArgs e)
        {
            // 💡 模拟场景：上位机把计算出的“板子宽度”发给 PLC
            // 形参说明：7000 是逻辑地址，550.5 是要发的尺寸（单位 mm）
            // 底层逻辑：它会被自动乘 1000 变成 550500 发出去
            if (com2PLC.Connected_Flag)
            {
                double myPanelWidth = 550.5;
                com2PLC.writeDataD(7000, myPanelWidth);
                LogRecord.AddLog($"UI提示：已向地址 7000 写入板宽 {myPanelWidth}");
            }
            else
            {
                MessageBox.Show("请先连接 PLC！");
            }
        }
    }
}
