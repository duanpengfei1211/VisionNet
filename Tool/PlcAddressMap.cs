using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Tool
{
    /// <summary>
    /// 下发参数地址映射Map类
    /// </summary>
    public class PlcAddressMap
    {
        ////单例对象
        //public static PlcAddressMap thisConfig;
        //private int addressValue = 100;
        ///// <summary>
        ///// 单例模式
        ///// </summary>
        //public static PlcAddressMap GetInstance(bool isCreate = false)
        //{
        //    if (thisConfig == null || isCreate)
        //    {
        //        thisConfig = new PlcAddressMap();
        //    }
        //    return thisConfig;
        //}
        //private PlcAddressMap()
        //{
        //    try
        //    {
        //        List<MachineDataModel> res = FileTool.ReadFromFile<List<MachineDataModel>>();
        //        foreach (var item in res)
        //        {
        //            errorConfigMap.Add(item.interval_type,
        //          new PlcParamMap(item.recipe_items.value, item.recipe_items.max_value, item.recipe_items.min_value, $"D{addressValue.ToString()}", $"D{(++addressValue).ToString()}", $"D{(++addressValue).ToString()}"));
        //            addressValue++;
        //        }
        //        addressValue = 100;
        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //}
        ////配置Map
        //public Dictionary<string, PlcParamMap> errorConfigMap = new Dictionary<string, PlcParamMap>();
    }
    public class PlcParamMap
    {
        /// <summary>
        /// 标准值
        /// </summary>
        public string value { get; set; }
        /// <summary>
        /// 上限
        /// </summary>
        public string max_value { get; set; }
        /// <summary>
        /// 下限
        /// </summary>
        public string min_value { get; set; }
        /// <summary>
        /// 修改地址1
        /// </summary>
        public string Address { set; get; }
        /// <summary>
        /// 修改地址2
        /// </summary>
        public string Address2 { set; get; }
        /// <summary>
        /// 修改地址3
        /// </summary>
        public string Address3 { set; get; }

        public PlcParamMap() { }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Value"></param>
        /// <param name="Max_Value"></param>
        /// <param name="Min_Value"></param>
        /// <param name="Name"></param>
        /// <param name="address"></param>
        /// <param name="address2"></param>
        /// <param name="address3"></param>
        public PlcParamMap(string Value, string Max_Value, string Min_Value, string address, string address2, string address3)
        {
            this.value = Value;
            this.max_value = Max_Value;
            this.min_value = Min_Value;
            this.Address = address;
            this.Address2 = address2;
            this.Address3 = address3;
        }
    }

    public class NeedUpdateParam
    {
        /// <summary>
        /// 上下限类型
        /// </summary>
        public string interval_type { get; set; }
        /// <summary>
        /// 旧值
        /// </summary>
        public string old_value { get; set; }
        /// <summary>
        /// 新值
        /// </summary>
        public string new_value { get; set; }
        /// <summary>
        /// 修改对象
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 下发地址
        /// </summary>
        public string Address { set; get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Interval_type">上下限类型</param>
        /// <param name="Old_value">旧值</param>
        /// <param name="New_value">新值</param>
        /// <param name="address">发送地址</param>
        public NeedUpdateParam(string Interval_type, string Old_value, string New_value, string Name, string address)
        {
            this.interval_type = Interval_type;
            this.old_value = Old_value;
            this.new_value = New_value;
            this.name = Name;
            this.Address = address;
        }


    }
}
