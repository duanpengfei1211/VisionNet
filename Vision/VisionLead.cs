using Cognex.VisionPro;
using Vision.Tool;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Vision.Tool;
using Vision.Vision;

namespace Vision.Vision
{
    /// <summary>
    /// 处理引导逻辑类
    /// </summary>
    class VisionLead
    {
        private readonly static VisionLead leadMylr = new VisionLead();
        public static VisionLead Instance { get { return leadMylr; } }
        public List<double> offsetLead = new List<double>();//存储发送给机械手的偏移补偿
        /// <summary>
        /// 计算纠偏流程,XY纠偏
        /// </summary>
        public bool ScaleOffsetLead()
        {
            try
            {
                //double offsetX = 0, offsetY = 0, offsetR = 0;
                offsetLead.Clear();
                //获取当前产品Mark数据--已经转换成了物理坐标
                double X = Convert.ToDouble(VisionConfig.VisionTool.Outputs["X"].Value);
                double Y = Convert.ToDouble(VisionConfig.VisionTool.Outputs["Y"].Value);
               // double R = Convert.ToDouble(VisionConfig.VisionTool.Outputs["R"].Value);
                string Result = Convert.ToString(VisionConfig.VisionTool.Outputs["Result"].Value);
                if (Result != "OK")
                {
                    throw new Exception(Result);
                }
                //获取基准值，补偿值
                double BaseX = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachX_Point"));
                double BaseY = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachY_Point"));

                //通过标定矩阵把像素XY转换成物理物理坐标
                VisionConfig.cogTransform2D.InvertBase().MapPoint(X, Y, out double _newX, out double _newY);
                //最终偏移坐标 = 基准坐标 - 当前坐标 + 补偿值
                double NowX = (BaseX - _newX);
                double NowY = (BaseY - _newY);
                //double BaseX = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachX_Point"));
                //获取旋转中心
                //double rotateCenterX = GlobalVariables.systemSettings.RotateCenterX;
                //double rotateCenterY = GlobalVariables.systemSettings.RotateCenterY;

                //弧度转换为角度
                //double baseAngle = AngleTodeg(baseR);
                //double curAngle = AngleTodeg(R);

                //if (Math.Abs((double)(curAngle - baseAngle)) > 90)
                //{
                //    if (baseAngle > 0 && curAngle < 0)
                //    {
                //        curAngle = curAngle + 180;
                //    }
                //    else if (baseAngle < 0 && curAngle > 0)
                //    {
                //        curAngle = curAngle - 180;
                //    }
                //}
                //double NowR = (baseAngle - curAngle) + offsetR;//角度
                ////先求旋转偏差
                //affinetranspoint2dByRad(rotateCenterX, rotateCenterY, X, Y, NowR, out _newX, out _newY);


                offsetLead.Add(Convert.ToDouble(NowX.ToString("F3")));
                offsetLead.Add(Convert.ToDouble(NowY.ToString("F3")));
                return true;
            }
            catch (Exception ex)
            {
                //ControlDisplay.AddTextBoxText(FormMain.GetInstance().returnLogBox(), $"计算纠偏逻辑异常：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 计算纠偏流程,XYR纠偏
        /// </summary>
        public bool ScaleOffsetLeadByXYR()
        {
            try
            {
                //double offsetX = 0, offsetY = 0, offsetR = 0;
                offsetLead.Clear();
                //获取当前产品Mark数据--已经转换成了物理坐标
                double X = Convert.ToDouble(VisionConfig.VisionTool.Outputs["X"].Value);
                double Y = Convert.ToDouble(VisionConfig.VisionTool.Outputs["Y"].Value);
                double StartX = Convert.ToDouble(VisionConfig.VisionTool.Outputs["StartPointX"].Value);
                double StartY = Convert.ToDouble(VisionConfig.VisionTool.Outputs["StartPointY"].Value);
                double EndX = Convert.ToDouble(VisionConfig.VisionTool.Outputs["EndPointX"].Value);
                double EndY = Convert.ToDouble(VisionConfig.VisionTool.Outputs["EndPointY"].Value);
                string Result = Convert.ToString(VisionConfig.VisionTool.Outputs["Result"].Value);
                if (Result != "OK")
                {
                    throw new Exception(Result);
                }
                //获取基准值，补偿值
                double BaseX = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachX_Point"));
                double BaseY = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachY_Point"));
                double BaseR = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachR_Point"));
                //通过标定矩阵把像素XY转换成物理物理坐标
                VisionConfig.cogTransform2D.InvertBase().MapPoint(X, Y, out double _newX, out double _newY);
                VisionConfig.cogTransform2D.InvertBase().MapPoint(StartX, StartY, out double _StartLineX, out double _StartLineY);
                VisionConfig.cogTransform2D.InvertBase().MapPoint(EndX, EndY, out double _EndLineX, out double _EndLineY);
                double curAngle = GetLineAngleDeg(_StartLineX, _StartLineY, _EndLineX, _EndLineY);

                //获取旋转中心
                double rotateCenterX = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "RotateX_Point"));
                double rotateCenterY = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "RotateY_Point"));

                double NowR = BaseR - curAngle;
                if (NowR > 180.0)
                {
                    NowR = NowR - 360.0;
                }
                else if (NowR < -180.0)
                {
                    NowR = NowR + 360.0;
                }
                //先求旋转偏差
                affinetranspoint2dByRad(rotateCenterX, rotateCenterY, _newX, _newY, NowR, out double newX, out double newY);

                //最终偏移坐标 = 基准坐标 - 旋转后的坐标 + 补偿值
                double NowX = (BaseX - newX) ;
                double NowY = (BaseY - newY) ;
                offsetLead.Add(Convert.ToDouble(NowX.ToString("F3")));
                offsetLead.Add(Convert.ToDouble(NowY.ToString("F3")));
                offsetLead.Add(Convert.ToDouble(NowR.ToString("F3")));
                return true;
            }
            catch (Exception ex)
            {
                //ControlDisplay.AddTextBoxText(FormMain.GetInstance().returnLogBox(), $"计算纠偏逻辑异常：{ex.Message}");
                return false;
            }
        }


        /// <summary>
        /// 计算对位贴合流程,XYR纠偏，适用于上下相机映射场景，先下相机取图 再上相机取图
        /// </summary>
        public bool AlignedFitByXYR()
        {
            try
            {
                
                //double offsetX = 0, offsetY = 0, offsetR = 0;
                offsetLead.Clear();
                //获取当前产品和膜的Mark数据
                double ProductX = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["X"].Value);
                double ProductY = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["Y"].Value);
                double ProductStartX = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["StartPointX"].Value);
                double ProductStartY = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["StartPointY"].Value);
                double ProductEndX = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["EndPointX"].Value);
                double ProductEndY = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["EndPointY"].Value);
                string ProductResult = Convert.ToString(VisionConfig.上相机引导文件.Outputs["Result"].Value);

                double MylarX = Convert.ToDouble(VisionConfig.VisionTool.Outputs["X"].Value);
                double MylarY = Convert.ToDouble(VisionConfig.VisionTool.Outputs["Y"].Value);
                double MylarStartX = Convert.ToDouble(VisionConfig.VisionTool.Outputs["StartPointX"].Value);
                double MylarStartY = Convert.ToDouble(VisionConfig.VisionTool.Outputs["StartPointY"].Value);
                double MylartEndX = Convert.ToDouble(VisionConfig.VisionTool.Outputs["EndPointX"].Value);
                double MylartEndY = Convert.ToDouble(VisionConfig.VisionTool.Outputs["EndPointY"].Value);
                string MylartResult = Convert.ToString(VisionConfig.VisionTool.Outputs["Result"].Value);
                if (MylartResult != "OK")
                {
                    throw new Exception(MylartResult);
                }
                //把上相机像素mark点转换到下相机，再转换为物理坐标
                VisionConfig.映射标定矩阵.InvertBase().MapPoint(ProductX, ProductY, out double _newProductX, out double _newProductY);
                VisionConfig.映射标定矩阵.InvertBase().MapPoint(ProductStartX, ProductStartY, out double _ProductStartLineX, out double _ProductStartLineY);
                VisionConfig.映射标定矩阵.InvertBase().MapPoint(ProductEndX, ProductEndY, out double _ProductEndLineX, out double _ProductEndLineY);

                //通过标定矩阵把像素XY转换成物理物理坐标
                VisionConfig.cogTransform2D.InvertBase().MapPoint(_newProductX, _newProductY, out double WordProductX, out double WordProductY);
                VisionConfig.cogTransform2D.InvertBase().MapPoint(_ProductStartLineX, _ProductStartLineY, out double WordProductStartLineX, out double WordProductStartLineY);
                VisionConfig.cogTransform2D.InvertBase().MapPoint(_ProductEndLineX, _ProductEndLineY, out double WordProductEndLineX, out double WordProductEndLineY);

                //计算上相机角度
                double ProductAngle = VisionLead.GetLineAngleDeg(WordProductStartLineX, WordProductStartLineY, WordProductEndLineX, WordProductEndLineY);

                //下相机
                VisionConfig.cogTransform2D.InvertBase().MapPoint(MylarX, MylarY, out double _MylarnewX, out double _MylarnewY);
                VisionConfig.cogTransform2D.InvertBase().MapPoint(MylarStartX, MylarStartY, out double _MylarStartLineX, out double _MylarStartLineY);
                VisionConfig.cogTransform2D.InvertBase().MapPoint(MylartEndX, MylartEndY, out double _MylarEndLineX, out double _MylarEndLineY);
                double MylarAngle = GetLineAngleDeg(_MylarStartLineX, _MylarStartLineY, _MylarEndLineX, _MylarEndLineY);

                //获取旋转中心
                double rotateCenterX = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "RotateX_Point"));
                double rotateCenterY = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "RotateY_Point"));
                double TeachXDown_Point = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachXDown_Point"));
                double TeachYDown_Point = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachYDown_Point"));
                double TeachRDown_Point = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachRDown_Point"));
                double TeachX_Point = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachX_Point"));
                double TeachY_Point = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachY_Point"));
                double TeachR_Point = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "TeachR_Point"));
                double offsetX_Point = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "offsetX_Point"));
                double offsetY_Point = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "offsetY_Point"));
                double offsetR_Point = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "offsetR_Point"));

                double MylarNowR = TeachR_Point - MylarAngle;
                if (MylarNowR > 180.0)
                {
                    MylarNowR = MylarNowR - 360.0;
                }
                else if (MylarNowR < -180.0)
                {
                    MylarNowR = MylarNowR + 360.0;
                }
                //先求旋转偏差
                affinetranspoint2dByRad(rotateCenterX, rotateCenterY, _MylarnewX, _MylarnewY, MylarNowR, out double newXMylar, out double newYMylar);

                double ProductNowR = ProductAngle - TeachRDown_Point ;
                if (ProductNowR > 180.0)
                {
                    ProductNowR = ProductNowR - 360.0;
                }
                else if (ProductNowR < -180.0)
                {
                    ProductNowR = ProductNowR + 360.0;
                }
                //先求旋转偏差
                affinetranspoint2dByRad(rotateCenterX, rotateCenterY, TeachXDown_Point, TeachYDown_Point, ProductNowR, out double newXProduct, out double newYProduct);

                //最终偏移坐标 = 
                double NowX = (TeachX_Point-newXMylar ) +(WordProductX - newXProduct);
                double NowY = (TeachY_Point-newYMylar ) +(WordProductY - newYProduct);
               
                double NowR = ProductNowR + MylarNowR;
                offsetLead.Add(Convert.ToDouble(NowX.ToString("F3")));
                offsetLead.Add(Convert.ToDouble(NowY.ToString("F3")));
                offsetLead.Add(Convert.ToDouble(NowR.ToString("F3")));
                return true;
            }
            catch (Exception ex)
            {
                //ControlDisplay.AddTextBoxText(FormMain.GetInstance().returnLogBox(), $"计算纠偏逻辑异常：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 旋转中心计算旋转后的坐标
        /// </summary>
        /// <param name="rotateCenterX"></param>
        /// <param name="rotateCenterY"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="r"></param>
        /// <param name="newX">旋转后的坐标X</param>
        /// <param name="newY">旋转后的坐标Y</param>
        public static void affinetranspoint2dByRad(double rotateCenterX, double rotateCenterY, double x, double y, double r, out double newX, out double newY)
        {
            newX = 0;
            newY = 0;
            double newR = AngleToRad(r);
            newX = (x - rotateCenterX) * Math.Cos(newR) - (y - rotateCenterY) * Math.Sin(newR) + rotateCenterX;
            newY = (y - rotateCenterY) * Math.Cos(newR) + (x - rotateCenterX) * Math.Sin(newR) + rotateCenterY;
        }
        /// <summary>
        /// 角度转换为弧度
        /// </summary>
        public static double AngleToRad(double angle)
        {
            return angle * Math.PI / 180;
        }

        /// <summary>
        /// 弧度转换为角度
        /// </summary>
        public static double AngleTodeg(double angle)
        {
            return angle * 180.0 / Math.PI; ;
        }


        /// <summary>
        /// 由起点、终点计算线段角度（弧度），范围 [-π, π]。
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double GetLineAngleRad(double startX, double startY, double endX, double endY)
        {
            return Math.Atan2(endY - startY, endX - startX);
        }

        /// <summary>
        /// 由起点、终点计算线段角度（度），范围 [-180, 180]。
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double GetLineAngleDeg(double startX, double startY, double endX, double endY)
        {
            return Math.Atan2(endY - startY, endX - startX) * (180.0 / Math.PI);
        }


    }
}
