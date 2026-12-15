using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Vision.Tool
{
    /// <summary>
    /// 文件操作工具类
    /// </summary>
    class FileTool
    {
        private readonly static Object lockFile = new Object();
        /// <summary>
        /// 写入数据到文件
        /// </summary>
        /// <param name="jsonData"></param>
        public static void WriteFileToText(string ConfigPath, string jsonData)
        {
            try
            {
                lock (lockFile)
                {
                    File.WriteAllText(ConfigPath, jsonData, Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {


            }

        }
        /// <summary>
        /// 读取参数文件数据
        /// </summary>
        /// <param name="jsonData"></param>
        public static string ReadFileToText(string ConfigPath)
        {
            try
            {
                lock (lockFile)
                {
                    return File.ReadAllText(ConfigPath);
                }
            }
            catch (Exception ex)
            {
                return "";

            }

        }
        /// <summary>
        /// 写入数据到XML
        /// </summary>
        /// <param name="obj"></param>
        public static void WriteXml<T>(string ConfigPath, T obj) where T : class
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(ConfigPath))
                {
                    XmlSerializer xml = new XmlSerializer(typeof(T));
                    xml.Serialize(sw, obj);
                }
            }
            catch (Exception ex)
            {


            }
        }

        /// <summary>
        /// 从 XML 文件反序列化为对象
        /// </summary>
        public static T ReadFromFile<T>(string ConfigPath)
        {
            try
            {
                if (!File.Exists(ConfigPath))
                    return default(T);

                var serializer = new XmlSerializer(typeof(T));
                using (var reader = new StreamReader(ConfigPath, Encoding.UTF8))
                {
                    return (T)serializer.Deserialize(reader);
                }
            }
            catch (Exception ex)
            {

                return default(T);
            }
            
        }

        /// <summary>
        /// 修改 XML 中指定 interval_type 下的 属性值
        /// </summary>
        /// <param name="filePath">XML 文件路径</param>
        /// <param name="intervalType">目标节点标识（如 "铆压深度基准值"）</param>
        /// <param name="childNodeName">目标子节点标识（如 "max_value"）</param>
        /// <param name="newValue">要写入的新上限值</param>
        public static void UpdateMaxValue(string ConfigPath,string intervalType, string childNodeName, string newValue)
        {
            if (!File.Exists(ConfigPath))
                throw new FileNotFoundException("XML 文件不存在", ConfigPath);

            // 2. 加载 XML
            var doc = XDocument.Load(ConfigPath);

            var targetNode = doc.Descendants("MachineDataModel")
                .Where(md => md.Element("interval_type") != null &&
                             md.Element("interval_type").Value == intervalType)
                .Select(md => md.Element("recipe_items")?.Element(childNodeName))
                .FirstOrDefault();


            // 4. 修改并保存
            if (targetNode != null)
            {
                targetNode.Value = newValue;
                doc.Save(ConfigPath);
            }
            else
            {
            }
        }
    }
}
