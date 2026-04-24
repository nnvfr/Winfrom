using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace PanelHandingSystem
{
    /// <summary>
    /// 参数设置类 ！
    /// </summary>
    public class ParaSet
    {
        public class Recipe
        {
            // ================= PLC 相关参数 =================
            public string PLCIPAddr = "192.168.0.0"; //PLC Ip地址 
            public int PLCIPPort = 502; // PCL 端口 
            public int PLCRegisterStartAddr = 7100; // PLC 寄存器起始地址
            public int PLCCoilStartAddr = 0; //线圈起始基础地址
            public int PLCAddrOffSet = 8192; // 全局物理偏移！（通常是十六进制 0x2000，十进制 8192）

            // ================= 条码枪 1 =================

            /// <summary>条码枪1 IP</summary>
            public string BarCodeIPAddr1 = "192.168.3.40";

            /// <summary>条码枪1端口</summary>
            public int BarCodeIPPort1 = 2001;

            /// <summary>条码枪1 IP</summary>
            public string BarCodeIPAddr2 = "192.168.3.41";

            /// <summary>条码枪1端口</summary>
            public int BarCodeIPPort2 = 2001;

            // ================= 尺寸参数 =================

            /// <summary>总宽度</summary>
            public float TotalWidth = 3550;

            /// <summary>总高度</summary>
            public float TotalHeight = 1000;

            /// <summary>配对宽度（工艺参数）</summary>
            public float PeiDuWidth = 100;
        }
        // 当前所运行使用的参数对象 
        // 所有模块访问都用这个 ！
        public static Recipe recipe = new Recipe();

        // 参数文件保存路径 
        private static string ParamPath = @".\Param\";

        /// <summary>
        /// 初始化参数：
        /// 1. 创建目录
        /// 2. 检查 JSON 文件
        /// 3. 没有就生成默认文件
        /// 4. 读取 JSON → 反序列化成对象
        /// </summary>
        public static void InitParaSet()
        {
            try
            {
                if (!Directory.Exists(ParamPath))
                {// 不存在就创建 
                    Directory.CreateDirectory(ParamPath);
                }
                string filePath = ParamPath + "ParaSet.json";

                if (!File.Exists(filePath))
                { // 如果没有配置文件，先生成默认配置 
                    SaveJson(recipe);
                }
                // 记录日志 
                LogRecord.AddLog("载入Json参数");
                // 读取JSON文件内容 
                string JsonContent = File.ReadAllText(filePath);
                // Json --> 对象 （反序列化）
                recipe = Json2Obj<Recipe>(JsonContent);
            }
            catch (Exception ex)
            {
                // 【这个地方要记清楚!，rty catch 全项目用的非常多，在捕获异常的时候，必须表名是哪个try出异常了 】
                //LogRecord.AddLog("载入参数出错1" + ex.Message);
            }
        }


        /// 对象 --> json 
        /// 将默认配置导入到文件当中去
        private static void SaveJson(Recipe _recipe)
        {
            string filepath = ParamPath + "ParaSet.json";
            // 对象 --> Json字符串
            string jsonstring = Obj2json<Recipe>(_recipe);
            File.WriteAllText(filepath, jsonstring);
            // 写日志 
            LogRecord.AddLog(filepath + "参数已保存");
        }

        /// 对象 -- > json
        private static string Obj2json<T>(T _recipe)
        {
            try
            {
                var serializer = new DataContractJsonSerializer(_recipe.GetType());
                using (MemoryStream ms = new MemoryStream())
                {
                    serializer.WriteObject(ms, _recipe);

                    // byte[] → string
                    return Encoding.UTF8.GetString(ms.ToArray());
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// Json --> 对象 
        private static T Json2Obj<T>(string json)
        {
            T obj = Activator.CreateInstance<T>();
            using (MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                var serializer = new DataContractJsonSerializer(obj.GetType());
                return (T)serializer.ReadObject(ms);
            }
        }
    }
}
