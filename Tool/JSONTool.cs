using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Tool
{
    /// <summary>
    /// JSON数据操作工具类
    /// </summary>
    class JSONTool
    {
        /// <summary>
        /// obj(实体,list,map都行)转JSON格式数据
        /// </summary>
        /// <param name="obj">实体</param>
        /// <returns>JSON格式数据</returns>
        public static string ConvertToJSON(object obj)
        {
            try
            {
                if (obj == null) return "";
                return JsonConvert.SerializeObject(obj);
                //return JsonConvert.SerializeObject(obj, Formatting.Indented);
            }
            catch { }
            return "";
        }

        /// <summary>
        /// json数据转实体
        /// </summary>
        /// <typeparam name="T">实体</typeparam>
        /// <param name="jsonStr">json格式数据</param>
        /// <returns>实体对象</returns>
        public static T ConvertToObj<T>(string jsonStr) where T : class
        {
            try
            {
                //return JsonSerializer.ToObject<T>(jsonStr);
                return JsonConvert.DeserializeObject<T>(jsonStr);
            }
            catch (Exception ex) { }
            return null;
        }

    }
}
