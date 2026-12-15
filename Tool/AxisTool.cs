using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Tool
{
    /// <summary>
    /// 关于轴相关的辅助方法
    /// </summary>
    public class AxisTool
    {
        /// <summary>
        /// 根据当前选择的轴类型选择对应的轴数据
        /// </summary>
        /// <param name="AxisCard"></param>
        /// <returns></returns>
        public static  string SelectAxisType(int AxisCard)
        {
            string NameType = string.Empty;
            switch (AxisCard)
            {
                case 0:
                    NameType = "baseXAxisType";
                    break;
                case 1:
                    NameType = "baseYAxisType";
                    break;
                case 2:
                    NameType = "baseZAxisType";
                    break;
                case 3:
                    NameType = "baseRAxisType";
                    break;
                default:
                    break;
            }

            return NameType;
        }



        /// <summary>
        /// 根据选择的轴点位返回对应的轴数据
        /// </summary>
        /// <param name="PointName"></param>
        /// <param name="X"></param>
        /// <param name="Y"></param>
        /// <param name="R"></param>
        /// <param name="Z"></param>
        /// <returns></returns>
        public static bool ReturnAxisPointByPointName(string PointName,out double X, out double Y, out double R, out double Z)
        {
            try
            {
                X = 0; Y = 0; Z = 0; R = 0;
                switch (PointName)
                {
                    case "拍照点位":
                        X = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PhotoX_Point"));
                        Y = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PhotoY_Point"));
                        Z = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PhotoZ_Point"));
                        R = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PhotoR_Point"));
                        break;
                    case "原点点位":
                        X = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "OriginX_Point"));
                        Y = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "OriginY_Point"));
                        Z = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "OriginZ_Point"));
                        R = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "OriginR_Point"));
                        break;
                    case "取料点位":
                        X = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "GetProduct_PointX"));
                        Y = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "GetProduct_PointY"));
                        Z = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "GetProduct_PointR"));
                        R = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "GetProduct_PointZ"));
                        break;
                    case "放料点位":
                        X = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PutProduct_PointX"));
                        Y = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PutProduct_PointY"));
                        Z = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PutProduct_PointZ"));
                        R = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PutProduct_PointR"));
                        break;
                    case "贴合放料点位":
                        X = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "Bond_PutProduct_PointX"));
                        Y = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "Bond_PutProduct_PointY"));
                        Z = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "Bond_PutProduct_PointR"));
                        R = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "Bond_PutProduct_PointZ"));
                        break;
                    default:
                        break;
                }


                return true;
            }
            catch (Exception)
            {
                X = 0; Y = 0; Z = 0; R = 0;
                return false;
            }
           

        }
    }
}
