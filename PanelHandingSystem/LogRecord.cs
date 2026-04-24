using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Design;

namespace PanelHandingSystem
{
    public static class LogRecord
    {
		// 当前日志文件路径（固定目录）
		private static string SystemLogPath = @"D:\History\SystemLog\";

        // 当前日志文件完整路径 
        private static string SystemLogFilePath = "";
		private static FileStream SystemLogFileStream; // 管道
		private static StreamWriter SystemLogStreamWrier; // 写入器
		private static object History_locker = new object();
		// -----日志行数控制 -----
		public static int LogRows = 0;
		public static int MaxLogRows = 1000;

        // --------静态构造函数（处理日志路径）-----------
        static LogRecord()
        {
			try
			{
				// 检查磁盘，是否有系统日志文件目录！
				if (!Directory.Exists(SystemLogPath))
				{
					Directory.CreateDirectory(SystemLogPath);
				}
			}
			catch (Exception ex)
			{
				throw;
			}

			// 创建当天日志文件
			NewLogFile();
        }

        // -------- 创建新日志文件 -----------
		/// <summary>
		/// 创建（切换）日志文件 
		/// </summary>
        private static void NewLogFile()
        {
			// 创建当前时间字符串 
			string data = DateTime.Now.ToString("yyyy_MM_dd");
			// 拼接王增日志文件路径
			SystemLogFilePath = SystemLogPath + data + "SystemLog.txt";
			// 已追加方式打开文件，不覆盖旧内容
            SystemLogFileStream = new FileStream(SystemLogFilePath, FileMode.Append);
			// 创建文件写入器
            SystemLogStreamWrier = new StreamWriter(SystemLogFileStream);
        }

		// ----------- 写日志【核心】------------------
		public static void AddLog(string message)
		{
			// 拼接时间
			string time = DateTime.Now.ToString("MM/dd HH:mm:ss.ff");	
			// 最终写入内容 
			string fullmessage = time + ":" + message;

			lock (History_locker)
			{
				// 如果文件内行数超过最大行数，则新创建一个文件。
				if (LogRows>MaxLogRows)
				{
					NewLogFile(); // 新建一个文件
					LogRows = 0; //文件行数归零
                }
				// 写入字符串 ！
                SystemLogStreamWrier.Write(fullmessage);
                // 强制刷新到硬盘
                SystemLogStreamWrier.Flush();
				// 同步到页面 
				Form1.frm1.AddLog(fullmessage);
				LogRows++;

            }

		}
    }
}
