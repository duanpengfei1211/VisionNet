using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Tool
{
    /// <summary>
    /// 轴参数结构体
    /// </summary>
    public class AxisModel
    {

        /// <summary>
        /// 对应的轴卡号 X-Y-R-Z
        /// </summary>
        public string AxisName { get; set; } = "";
        /// <summary>
        /// 脉冲当量
        /// </summary>
        public string Axis_units { get; set; }
        /// <summary>
        /// 起始速度
        /// </summary>
        public string Axis_lspeed { get; set; }
        /// <summary>
        /// 运行速度
        /// </summary>
        public string Axis_speed { get; set; }
        /// <summary>
        /// 加速度
        /// </summary>
        public string Axis_accel { get; set; }
        /// <summary>
        /// 减速度
        /// </summary>
        public string Axis_decel { get; set; }
        /// <summary>
        /// S曲线
        /// </summary>
        public string Axis_sramp { get; set; }
        /// <summary>
        /// 运动方向
        /// </summary>
        public string Axis_drection { get; set; }

        /// <summary>
        /// 寸动距离
        /// </summary>
        public string Axis_step { get; set; }
    }
}
