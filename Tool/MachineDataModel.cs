using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Tool
{
    /// <summary>
    /// 设备参数结构体
    /// </summary>
    public class MachineDataModel
    {
        /// <summary>
        /// 配方名称
        /// </summary>
        public string recipe_name { set; get; }

        /// <summary>
        /// 上下限类型
        /// </summary>
        public string interval_type { set; get; }

        /// <summary>
        /// 配方参数项
        /// </summary>
        public recipe_itemsList recipe_items { set; get; }
    }
    /// <summary>
    /// 配方参数项结构体
    /// </summary>
    public class recipe_itemsList
    {
        /// <summary>
        /// 上限
        /// </summary>
        public string max_value { set; get; }

        /// <summary>
        /// 下限
        /// </summary>
        public string min_value { set; get; }

        /// <summary>
        /// 测试项
        /// </summary>
        public string test_item { set; get; }

        /// <summary>
        /// 标准值
        /// </summary>
        public string value { set; get; }

        /// <summary>
        /// 单位
        /// </summary>
        public string units { set; get; }

        public recipe_itemsList() { }

        public recipe_itemsList(string Max_Value, string Min_Value, string Test_Item, string Value, string Units)
        {
            this.max_value = Max_Value;
            this.min_value = Min_Value;
            this.test_item = Test_Item;
            this.value = Value;
            this.units = Units;
        }
    }
}
