using Vision.Tool;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Tool
{
    /// <summary>
    /// 数据采集器
    /// </summary>
    public class DateCollector : MachineProductData
    {

        public static readonly DateCollector Instance = new DateCollector();
        public DateCollector GetIntance { get { return Instance; } }
        public event EventHandler<MachineProductData> ProductChanged;
        /// <summary>
        /// 添加过站数据
        /// </summary>
        public void AddInput(bool result)
        {
            if (result)
                MesGoOk++;
            else
                MesGoNg++;

            OnDataChanged();
        }

        /// <summary>
        /// 重置过站数据
        /// </summary>
        public void ResetData()
        {
            MesGoOk = 0;
            MesGoNg = 0;
            OnDataChanged();
        }
        // 触发事件的方法
        public virtual void OnDataChanged()
        {
            // 触发事件，通知所有订阅者
            // DateCollectorArgs args = 
            ProductChanged?.Invoke(this, this);
        }

    }
    /// <summary>
    /// 机台生产数据结构体
    /// </summary>
    public class MachineProductData
    {

        /// <summary>
        /// 过站OK数量
        /// </summary>
        public int MesGoOk { set; get; }
        /// <summary>
        /// 过站NG数量
        /// </summary>
        public int MesGoNg { set; get; }

        /// <summary>
        /// 总数
        /// </summary>
        public int MesGoTotal
        {
            get
            {
                return MesGoOk + MesGoNg;
            }
        }
        public MachineProductData() { }
        public MachineProductData(int okSUM, int ngSUM)
        {
            MesGoOk = okSUM;
            MesGoNg = ngSUM;
        }
    }

}
