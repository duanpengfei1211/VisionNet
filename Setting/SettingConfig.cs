using CLongConfig;
using CLongConfig.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Tool
{
    /// <summary>
    /// 数据配置文件类
    /// </summary>
    class SettingConfig
    {
        public static CLongConfigFile PlcFile;
        public static CLongConfigFile MesFile;
        public static CLongConfigFile UserInfo;
        public static CLongConfigFile BaseInfo;
        public static CLongConfigFile CardInfo;

        public static CLongConfigFile PointInfo;

        /// <summary>
        /// 初始化配置项
        /// </summary>
        public static bool InitSettingConfig()
        {
            try
            {
                //PLC数据配置项
                PlcFile = new CLongConfigFile("PlcConfig", "PLC配置", "xml");
                PlcFile.AddSection("baseType", "基础配置");
                PlcFile.AddItem("baseType", "IPAddress", "192.168.0.100", "PLC IP通讯地址", "");
                PlcFile.AddItem("baseType", "PortAddress", "9600", "PLC Port端口号通讯地址", "");


                //MES数据配置项
                MesFile = new CLongConfigFile("MesConfig", "Mes配置", "xml");
                MesFile.AddSection("baseType", "基础配置");
                MesFile.AddItem("baseType", "UseMes", "false", "是否启动MES", "true 是, false 不是");
                MesFile.AddItem("baseType", "MesGoDataPath", "http://imes-man-api.luxshare-tech.com/MainWebForm.aspx", "MES地址", "");
                MesFile.AddItem("baseType", "device_id", "MYJ-2010", "设备编号（唯一性）", "");
                MesFile.AddItem("baseType", "ipn", "item001", "料号", "");
                MesFile.AddItem("baseType", "machine_no", "T001", "设备号", "");
                MesFile.AddItem("baseType", "line", "XTYP47", "线别", "");
                MesFile.AddItem("baseType", "station_name", "OP01XXX工站 ", "工站", "");
                MesFile.AddItem("baseType", "op", "T10354419", "操机人工号", "");
                MesFile.AddItem("baseType", "tooling_no", "", "治具编号", "");

                //用户配置项
                UserInfo = new CLongConfigFile("UserInfoConfig", "用户配置", "xml");
                UserInfo.AddSection("baseType", "基础配置");
                UserInfo.AddItem("baseType", "PassWord", "123456", "工程师登录密码", "");


                //基础配置项
                BaseInfo = new CLongConfigFile("BaseInfoConfig", "基本配置", "xml");
                BaseInfo.AddSection("baseType", "基础配置");
                BaseInfo.AddItem("baseType", "SaveLogDay", "15", "日志保存天数", "日志保存天数");
                BaseInfo.AddItem("baseType", "LogPath", "D:\\Log", "日志保存路径", "日志保存路径");
                BaseInfo.AddItem("baseType", "isDeleteDayShiftMacheinData", "false", "是否清除白班生产数据", "是否清除当班生产数据");
                BaseInfo.AddItem("baseType", "isDeleteNightShiftMacheinData", "false", "是否清除夜班生产数据", "是否清除当班生产数据");


                CardInfo = new CLongConfigFile("BaseAxisInfoConfig", "基本配置", "xml");
                CardInfo.AddSection("baseXAxisType", "轴X参数配置");
                CardInfo.AddItem("baseXAxisType", "Axis_units", "0", "脉冲当量", "脉冲当量");
                CardInfo.AddItem("baseXAxisType", "Axis_lspeed", "0", "起始速度", "起始速度");
                CardInfo.AddItem("baseXAxisType", "Axis_speed", "0", "运行速度", "运行速度");
                CardInfo.AddItem("baseXAxisType", "Axis_accel", "0", "加速度", "加速度");
                CardInfo.AddItem("baseXAxisType", "Axis_decel", "0", "减速度", "减速度");
                CardInfo.AddItem("baseXAxisType", "Axis_sramp", "0", "S曲线", "S曲线");
                CardInfo.AddItem("baseXAxisType", "Axis_drection", "1", "运动方向", "运动方向，1--正向，0--负向");
                CardInfo.AddItem("baseXAxisType", "Axis_step", "0", "寸动距离", "寸动距离");

                CardInfo.AddSection("baseYAxisType", "轴Y参数配置");
                CardInfo.AddItem("baseYAxisType", "Axis_units", "0", "脉冲当量", "脉冲当量");
                CardInfo.AddItem("baseYAxisType", "Axis_lspeed", "0", "起始速度", "起始速度");
                CardInfo.AddItem("baseYAxisType", "Axis_speed", "0", "运行速度", "运行速度");
                CardInfo.AddItem("baseYAxisType", "Axis_accel", "0", "加速度", "加速度");
                CardInfo.AddItem("baseYAxisType", "Axis_decel", "0", "减速度", "减速度");
                CardInfo.AddItem("baseYAxisType", "Axis_sramp", "0", "S曲线", "S曲线");
                CardInfo.AddItem("baseYAxisType", "Axis_drection", "1", "运动方向", "运动方向，1--正向，0--负向");
                CardInfo.AddItem("baseYAxisType", "Axis_step", "0", "寸动距离", "寸动距离");

                CardInfo.AddSection("baseRAxisType", "轴R参数配置");
                CardInfo.AddItem("baseRAxisType", "Axis_units", "0", "脉冲当量", "脉冲当量");
                CardInfo.AddItem("baseRAxisType", "Axis_lspeed", "0", "起始速度", "起始速度");
                CardInfo.AddItem("baseRAxisType", "Axis_speed", "0", "运行速度", "运行速度");
                CardInfo.AddItem("baseRAxisType", "Axis_accel", "0", "加速度", "加速度");
                CardInfo.AddItem("baseRAxisType", "Axis_decel", "0", "减速度", "减速度");
                CardInfo.AddItem("baseRAxisType", "Axis_sramp", "0", "S曲线", "S曲线");
                CardInfo.AddItem("baseRAxisType", "Axis_drection", "1", "运动方向", "运动方向，1--正向，0--负向");
                CardInfo.AddItem("baseRAxisType", "Axis_step", "0", "寸动距离", "寸动距离");

                CardInfo.AddSection("baseZAxisType", "轴Z参数配置");
                CardInfo.AddItem("baseZAxisType", "Axis_units", "0", "脉冲当量", "脉冲当量");
                CardInfo.AddItem("baseZAxisType", "Axis_lspeed", "0", "起始速度", "起始速度");
                CardInfo.AddItem("baseZAxisType", "Axis_speed", "0", "运行速度", "运行速度");
                CardInfo.AddItem("baseZAxisType", "Axis_accel", "0", "加速度", "加速度");
                CardInfo.AddItem("baseZAxisType", "Axis_decel", "0", "减速度", "减速度");
                CardInfo.AddItem("baseZAxisType", "Axis_sramp", "0", "S曲线", "S曲线");
                CardInfo.AddItem("baseZAxisType", "Axis_drection", "1", "运动方向", "运动方向，1--正向，0--负向");
                CardInfo.AddItem("baseZAxisType", "Axis_step", "0", "寸动距离", "寸动距离");


                PointInfo = new CLongConfigFile("BasePointInfoConfig", "基本配置", "xml");
                PointInfo.AddSection("BasePointType", "轴点位参数配置");
                PointInfo.AddItem("BasePointType", "PhotoX_Point", "0", "拍照点位X", "拍照点位X");
                PointInfo.AddItem("BasePointType", "PhotoY_Point", "0", "拍照点位Y", "拍照点位Y");
                PointInfo.AddItem("BasePointType", "PhotoR_Point", "0", "拍照点位R", "拍照点位R");
                PointInfo.AddItem("BasePointType", "PhotoZ_Point", "0", "拍照点位Z", "拍照点位Z");
                PointInfo.AddItem("BasePointType", "OriginX_Point", "0", "原点点位X", "原点点位X");
                PointInfo.AddItem("BasePointType", "OriginY_Point", "0", "原点点位Y", "原点点位Y");
                PointInfo.AddItem("BasePointType", "OriginZ_Point", "0", "原点点位Z", "原点点位Z");
                PointInfo.AddItem("BasePointType", "OriginR_Point", "0", "原点点位R", "原点点位R");
                PointInfo.AddItem("BasePointType", "MoveX_Point", "0", "标定移动X点位", "标定移动X点位");
                PointInfo.AddItem("BasePointType", "MoveY_Point", "0", "标定移动Y点位", "标定移动T点位");
                PointInfo.AddItem("BasePointType", "Angle", "0", "标定旋转角度", "标定旋转角度");
                PointInfo.AddItem("BasePointType", "RotateX_Point", "0", "旋转中心X", "旋转中心X");
                PointInfo.AddItem("BasePointType", "RotateY_Point", "0", "旋转中心Y", "旋转中心Y");
                PointInfo.AddItem("BasePointType", "TeachX_Point", "0", "视觉示教点X", "视觉示教点X");
                PointInfo.AddItem("BasePointType", "TeachY_Point", "0", "视觉示教点Y", "视觉示教点Y");
                PointInfo.AddItem("BasePointType", "TeachR_Point", "0", "视觉示教点R", "视觉示教点R");

                PointInfo.AddItem("BasePointType", "TeachXDown_Point", "0", "视觉上相机示教点X", "视觉上相机示教点X");
                PointInfo.AddItem("BasePointType", "TeachYDown_Point", "0", "视觉上相机示教点Y", "视觉上相机示教点Y");
                PointInfo.AddItem("BasePointType", "TeachRDown_Point", "0", "视觉上相机示教点R", "视觉上相机示教点R");

                PointInfo.AddItem("BasePointType", "GetProduct_PointX", "0", "取料位X", "取料位X");
                PointInfo.AddItem("BasePointType", "GetProduct_PointY", "0", "取料位Y", "取料位Y");
                PointInfo.AddItem("BasePointType", "GetProduct_PointR", "0", "取料位R", "取料位R");
                PointInfo.AddItem("BasePointType", "GetProduct_PointZ", "0", "取料位Z", "取料位Z");
                PointInfo.AddItem("BasePointType", "PutProduct_PointX", "0", "放料位X", "放料位X");
                PointInfo.AddItem("BasePointType", "PutProduct_PointY", "0", "放料位Y", "放料位Y");
                PointInfo.AddItem("BasePointType", "PutProduct_PointR", "0", "放料位R", "放料位R");
                PointInfo.AddItem("BasePointType", "PutProduct_PointZ", "0", "放料位Z", "放料位Z");

                PointInfo.AddItem("BasePointType", "Bond_PutProduct_PointX", "0", "贴合放料位X", "贴合放料位X");
                PointInfo.AddItem("BasePointType", "Bond_PutProduct_PointY", "0", "贴合放料位Y", "贴合放料位Y");
                PointInfo.AddItem("BasePointType", "Bond_PutProduct_PointR", "0", "贴合放料位R", "贴合放料位R");
                PointInfo.AddItem("BasePointType", "Bond_PutProduct_PointZ", "0", "贴合放料位Z", "贴合放料位Z");

                PointInfo.AddItem("BasePointType", "offsetX_Point", "0", "视觉补偿X", "视觉补偿X");
                PointInfo.AddItem("BasePointType", "offsetY_Point", "0", "视觉补偿Y", "视觉补偿Y");
                PointInfo.AddItem("BasePointType", "offsetR_Point", "0", "视觉补偿R", "视觉补偿R");


                //初始化配置文件
                CLongConfigManager.InitConfigFile(PlcFile, MesFile, UserInfo, BaseInfo, CardInfo, PointInfo);
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }


        }
    }
}
