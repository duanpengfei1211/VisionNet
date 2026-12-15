using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision.Tool
{
    class LogTool
    {
        public static readonly Object obj = new Object();
        public static event EventHandler<string> LogEvent;
        public static StreamWriter writerTool;
        public static string currentPath;


        public static void LogEventMethod(string Log)
        {
            LogEvent?.Invoke(null, Log);
        }

        /// <summary>
        /// 保存机台运行日志
        /// </summary>
        /// <param name="log"></param>
        public static void AddMahcineLog(string log, bool useEvent = true)
        {
            try
            {
                if (string.IsNullOrEmpty(log))
                {
                    return;
                }
                lock (obj)
                {

                    DateTime nowTime = DateTime.Now;
                    string logs = nowTime.ToString("yyyy-MM-dd HH:mm:ss") + ":" + log;
                    if (useEvent)
                    {
                        //显示窗口日志内容
                        LogEventMethod(logs);
                    }
                    string dirMachinePath = Path.Combine(SettingConfig.BaseInfo.GetItemValue("baseType", "LogPath"), nowTime.ToString("yyyy-MM-dd"));
                    if (!Directory.Exists(dirMachinePath))
                    {
                        Directory.CreateDirectory(dirMachinePath);
                    }
                    string filePath = Path.Combine(dirMachinePath, nowTime.ToString("HH") + "Hour.txt");

                    if (writerTool == null || currentPath != filePath)
                    {
                        writerTool?.Dispose();
                        writerTool = new StreamWriter(filePath, true, Encoding.UTF8)
                        {
                            AutoFlush = false
                        };

                        currentPath = filePath;
                    }
                    writerTool.WriteLine(logs);
                    writerTool.Flush();


                }
            }
            catch (Exception)
            {


            }
        }

        /// <summary>
        /// 日志资源，程序退出时调用
        /// </summary>
        public static void CloseLog()
        {
            lock (obj)
            {
                //if (writerTool == null)
                //{
                //    return;
                //}
                writerTool?.Dispose();
                writerTool = null;
            }
        }
    }
}
