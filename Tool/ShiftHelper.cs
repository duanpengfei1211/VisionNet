using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Tool
{
    internal class ShiftHelper
    {
        public enum ShiftType
        {
            DayShift, // 白班
            NightShift // 夜班
        }
        /// <summary>
        /// 获取当前时间的班次类型
        /// </summary>
        /// <returns></returns>
        public static ShiftType GetCurrentShift()
        {
            DateTime now = DateTime.Now;
            TimeSpan dayShiftStart = new TimeSpan(8, 0, 0); // 白班开始时间 08:00
            TimeSpan dayShiftEnd = new TimeSpan(20, 0, 0); // 白班结束时间 20:00
            if (now.TimeOfDay >= dayShiftStart && now.TimeOfDay < dayShiftEnd)
            {
                return ShiftType.DayShift; // 白班
            }
            else
            {
                return ShiftType.NightShift; // 夜班
            }
        }

    }
}
