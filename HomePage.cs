using CLongConfig;
using CLongConfig.Entity;
using Cognex.VisionPro;
using Cognex.VisionPro.Display;
using Cognex.VisionPro.ToolBlock;
using cszmcaux;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2010.Drawing;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Wordprocessing;
using Sunny.UI;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision.Tool;
using Vision.Vision;

namespace Vision
{
    public partial class HomePage : UIPage
    {
        private static HomePage thisPage;
        public bool MachineStatusBool { set; get; } = false;

        /// <summary>
        /// 删除机台生产数据线程
        /// </summary>
        private CancellationTokenSource DeleteMacheinWorkToken;
        private Task DeleteMacheinWorkTask;

        private UIMillisecondTimer uITime;

        //public Axis3DView _viewer;
         public Gantry4AxisViewModel _viewer = new Gantry4AxisViewModel();
     // public VisionControls.Gantry4AxisViewModel  _viewer = new VisionControls.Gantry4AxisViewModel();


        public CogRecordDisplay myDownCameraDisplay = new CogRecordDisplay();
        public CogRecordDisplay myUpCameraDisplay = new CogRecordDisplay();

        #region 自定义委托
        public delegate void VisionShowRecordDelegate(CogRecordDisplay cogRecordDisplay,CogToolBlock vpp);//显示Record委托
        public VisionShowRecordDelegate ShowRecordDelegate;

        public delegate void VisionUpShowRecordDelegate(CogRecordDisplay cogRecordDisplay, CogToolBlock vpp);//显示Record委托
        public VisionUpShowRecordDelegate UpShowRecordDelegate;

        public delegate void BeforCheckDelegate(CogRecordDisplay cogRecordDisplay);//开始前处理委托
        public BeforCheckDelegate beforeCheckDelegate;
        #endregion

        public HomePage()
        {
            InitializeComponent();
        }
        public static HomePage GetInstance(bool active = false)
        {
            if (thisPage == null || thisPage.IsDisposed)
            {
                thisPage = new HomePage();
            }
            else
            {
                if (active)
                {
                    //窗体设置焦点
                    thisPage.Activate();
                    thisPage.StartPosition = FormStartPosition.CenterScreen;

                }
            }
            return thisPage;
        }

        #region 窗体操作
        /// <summary>
        /// 窗体加载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HomePage_Load(object sender, EventArgs e)
        {
            //订阅日志事件
            LogTool.LogEvent += ShowLog;
            uiRadioXButton.Checked = true;
            uITime = new UIMillisecondTimer();
            uITime.Interval = 100;
            uITime.Tick += Tick_LocalAxisPoint;
            uITime.Start();

            _viewer.Dock = DockStyle.Fill;
            this.panel1.Controls.Add(_viewer);
            myDownCameraDisplay.Dock = DockStyle.Fill;
            myDownCameraDisplay.DoubleBuffered();
            this.panel2.Controls.Add(myDownCameraDisplay);
            myUpCameraDisplay.Dock = DockStyle.Fill;
            myUpCameraDisplay.DoubleBuffered();
            this.panel3.Controls.Add(myUpCameraDisplay);
            _viewer.OnCameraFrameUpdated += (bmp) =>
            {
                if (myDownCameraDisplay.InvokeRequired)
                {
                    myDownCameraDisplay.BeginInvoke((Action)(() =>
                    {
                        //if (myCogDisplay.Image != null)
                        //{
                        //    myCogDisplay.StaticGraphics.Clear();
                        //    myCogDisplay.Image = null;
                        //}
                        myDownCameraDisplay.Image =ImageTool.ConvertBitToIcogImage(bmp);
                    }));
                }
                else
                {
                    //if (myCogDisplay.Image != null)
                    //{
                    //    myCogDisplay.StaticGraphics.Clear();
                    //    myCogDisplay.Image = null;
                    //}
                    myDownCameraDisplay.Image = ImageTool.ConvertBitToIcogImage(bmp);
                }
            };

            _viewer.OnUpperCameraFrameUpdated += (bmp) =>
            {
                if (myUpCameraDisplay.InvokeRequired)
                {
                    myUpCameraDisplay.BeginInvoke((Action)(() =>
                    {
                        //if (myCogDisplay.Image != null)
                        //{
                        //    myCogDisplay.StaticGraphics.Clear();
                        //    myCogDisplay.Image = null;
                        //}
                        myUpCameraDisplay.Image = ImageTool.ConvertBitToIcogImage(bmp);
                    }));
                }
                else
                {
                    //if (myCogDisplay.Image != null)
                    //{
                    //    myCogDisplay.StaticGraphics.Clear();
                    //    myCogDisplay.Image = null;
                    //}
                    myUpCameraDisplay.Image = ImageTool.ConvertBitToIcogImage(bmp);
                }
            };

            ShowRecordDelegate += VisionRecord_Display;
            UpShowRecordDelegate += VisionRecord_Display;
            SelectPointBox.Items.AddRange(new string[] { "拍照点位", "原点点位", "取料点位", "放料点位","贴合放料点位"});
        }
        /// <summary>
        /// 窗体关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HomePage_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                uITime.Stop();
                DeleteMacheinWorkToken?.Cancel();
                DeleteMacheinWorkToken?.Dispose();
            }
            catch (Exception)
            {


            }
        }
        #endregion

        #region 线程

        #endregion

        #region 自定义方法

        /// <summary>
        /// 显示Vpp抓边Record
        /// </summary>
        /// <param name="vpp"></param>
        private void VisionRecord_Display(CogRecordDisplay cogRecordDisplay,CogToolBlock vpp)
        {
            if (InvokeRequired)
            {
                this.BeginInvoke(new Action<CogRecordDisplay,CogToolBlock>(VisionRecord_Display), cogRecordDisplay,vpp);
                return;
            }
            try
            {
                ImageTool.showImage(cogRecordDisplay, vpp);

            }
            catch (Exception ex) { }
        }


        /// <summary>
        /// 显示日志
        /// </summary>
        private void ShowLog(object sender, string log)
        {
            if (InvokeRequired)
            {
                this.BeginInvoke(new Action<object, string>(ShowLog), sender, log);
                return;
            }
            if (LogText.Lines.Length > 50)
            {
                LogText.Clear();
            }
            LogText.AppendText(log + Environment.NewLine);
            //移动到光标末尾
            LogText.SelectionStart = LogText.Text.Length;
            //滚动到光标位置
            LogText.ScrollToCaret();
        }

        #endregion

        private async void ReConnectCardBtn_Click(object sender, EventArgs e)
        {
            int result = zmcauxTool.Instance.OnOpen();
            if (result == 0)
            {
                LogTool.AddMahcineLog("板卡连接成功");
                MainForm.GetInstance().UpdateLightStatus(EnumHelpTool.LightType.Card, true);
            }
            else
            {
                LogTool.AddMahcineLog("板卡连接失败");
                MainForm.GetInstance().UpdateLightStatus(EnumHelpTool.LightType.Card, false);
            }
        }

        private void CloseBardBtn_Click(object sender, EventArgs e)
        {
            zmcauxTool.Instance.OnClose();
            LogTool.AddMahcineLog("板卡手动断开连接");
        }



        /// <summary>
        /// 刷新轴数据
        /// </summary>
        private void UpdateAxisData()
        {
            try
            {
                if (InvokeRequired)
                {
                    this.BeginInvoke(new Action(UpdateAxisData));
                    return;
                }

                //根据当前选择的轴类型选择对应的轴数据
                string NameType = AxisTool.SelectAxisType(zmcauxTool.Instance.nAxis);
                TextBox_units.Text = SettingConfig.CardInfo.GetItemValue(NameType, "Axis_units");
                TextBox_lspeed.Text = SettingConfig.CardInfo.GetItemValue(NameType, "Axis_lspeed");
                TextBox_speed.Text = SettingConfig.CardInfo.GetItemValue(NameType, "Axis_speed");
                TextBox_accel.Text = SettingConfig.CardInfo.GetItemValue(NameType, "Axis_accel");
                TextBox_decel.Text = SettingConfig.CardInfo.GetItemValue(NameType, "Axis_decel");
                TextBox_sramp.Text = SettingConfig.CardInfo.GetItemValue(NameType, "Axis_sramp");
                TextBox_step.Text = SettingConfig.CardInfo.GetItemValue(NameType, "Axis_step");

                bool isPositive = SettingConfig.CardInfo.GetItemValue(NameType, "Axis_drection") != "0";
                PositiveButton.Checked = isPositive;
                NegativeButton.Checked = !isPositive;
            }
            catch (Exception ex)
            {
                LogTool.AddMahcineLog($"刷新轴数据异常:{ex.Message}");
                this.ShowWarningDialog($"刷新轴数据异常:{ex.Message}");
            }

        }


        private void CheckedValueChange(object sender, EventArgs e)
        {
            if (sender is UIRadioButton rb && rb.Checked)
            {
                int num = 0;
                switch (rb.Text)
                {
                    case "X":
                        num = 0;
                        break;
                    case "Y":
                        num = 1;
                        break;
                    case "Z":
                        num = 2;
                        break;
                    case "R":
                        num = 3;
                        break;
                    default:
                        break;
                }
                zmcauxTool.Instance.nAxis = num;
                //刷新轴数据
                UpdateAxisData();
                //设置轴数据
                zmcauxTool.Instance.SetAxisData(TextBox_units.Text, TextBox_lspeed.Text, TextBox_speed.Text, TextBox_accel.Text, TextBox_decel.Text, TextBox_sramp.Text);
            }
        }
        /// <summary>
        /// 保存轴数据配置到文件中
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void SaveLocalAxisDataBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string positiveResult = PositiveButton.Checked ? "1" : "-1";
                AxisModel model = new AxisModel()
                {
                    Axis_units = TextBox_units.Text,
                    Axis_lspeed = TextBox_lspeed.Text,
                    Axis_speed = TextBox_speed.Text,
                    Axis_accel = TextBox_accel.Text,
                    Axis_decel = TextBox_decel.Text,
                    Axis_sramp = TextBox_sramp.Text,
                    Axis_drection = positiveResult,
                    Axis_step = TextBox_step.Text,
                };

                await Task.Run(() =>
                {
                    //根据当前选择的轴类型选择对应的轴数据
                    string NameType = AxisTool.SelectAxisType(zmcauxTool.Instance.nAxis);
                    SettingConfig.CardInfo.SetItemValue(NameType, "Axis_units", model.Axis_units);
                    SettingConfig.CardInfo.SetItemValue(NameType, "Axis_lspeed", model.Axis_lspeed);
                    SettingConfig.CardInfo.SetItemValue(NameType, "Axis_speed", model.Axis_speed);
                    SettingConfig.CardInfo.SetItemValue(NameType, "Axis_accel", model.Axis_accel);
                    SettingConfig.CardInfo.SetItemValue(NameType, "Axis_decel", model.Axis_decel);
                    SettingConfig.CardInfo.SetItemValue(NameType, "Axis_sramp", model.Axis_sramp);
                    SettingConfig.CardInfo.SetItemValue(NameType, "Axis_step", model.Axis_step);
                    SettingConfig.CardInfo.SetItemValue(NameType, "Axis_drection", model.Axis_drection);
                    CLongConfigManager.UpdateConfigFile("BaseAxisInfoConfig");
                });
                LogTool.AddMahcineLog($"保存轴数据成功:轴卡{zmcauxTool.Instance.nAxis}");
                this.ShowSuccessDialog("保存轴数据成功");
                zmcauxTool.Instance.SetAxisData(model.Axis_units, model.Axis_lspeed, model.Axis_speed, model.Axis_accel, model.Axis_decel, model.Axis_sramp);

            }
            catch (Exception ex)
            {

                LogTool.AddMahcineLog($"保存轴数据异常:{ex.Message}");
                this.ShowWarningDialog($"保存轴数据异常:{ex.Message}");

            }

        }


        private void MoveBtn(object sender, EventArgs e)
        {
            if (sender is UISymbolButton rb)
            {
                string btn = string.Empty;
                int num = 0;
                int dir = -1;
                string step = "0";
                switch (rb.Name)
                {
                    case "DownBtn":
                    case "UpBtn":
                        num = 0;
                        break;
                    case "LeftBtn":
                    case "RightBtn":
                        num = 1;
                        break;
                    case "HeightIncreaseBtn":
                    case "HeightDecreaseBtn":
                        num = 2;
                        break;
                    case "ClockWiseBtn":
                    case "CounterClockWiseBtn":
                        num = 3;
                        break;
                    default:
                        break;
                }
                zmcauxTool.Instance.nAxis = num;
                string NameType =AxisTool.SelectAxisType(zmcauxTool.Instance.nAxis);
                dir = Convert.ToInt32(SettingConfig.CardInfo.GetItemValue(NameType, "Axis_drection"));
                step = SettingConfig.CardInfo.GetItemValue(NameType, "Axis_step");

                //判断当前是否是反方向
                if (rb.Name == "UpBtn" || rb.Name == "LeftBtn" || rb.Name == "HeightDecreaseBtn" || rb.Name == "CounterClockWiseBtn")
                {
                    dir = -dir;
                }
                if (zmcauxTool.Instance.Single_Move(dir, step) == 0)
                {

                }

            }
        }

        private void Tick_LocalAxisPoint(object sender, EventArgs e)
        {

            if (zmcauxTool.Instance.g_handle == (IntPtr)0)
            {
                LogTool.AddMahcineLog("轴卡未连接！！！");
                return;
            }
            int runstate = 0;
            float curposX = 0;
            float curposY = 0;
            float curposZ = 0;
            float curposR = 0;
            float curspeed = 0;
            zmcauxTool.Instance.GetIfIdle(ref runstate);
            zmcauxTool.Instance.GetDpos(0, ref curposX);
            zmcauxTool.Instance.GetDpos(1, ref curposY);
            zmcauxTool.Instance.GetDpos(2, ref curposZ);
            zmcauxTool.Instance.GetDpos(3, ref curposR);
            zmcauxTool.Instance.GetVpSpeed(ref curspeed);

            this.BeginInvoke(new Action(() =>
            {
                this.PosX.Text = Convert.ToString(curposX);
                this.PosY.Text = Convert.ToString(curposY);
                this.PosZ.Text = Convert.ToString(curposZ);
                this.PosR.Text = Convert.ToString(curposR);
                this.PosStatus.Text = runstate == 0 ? "运行中" : "停止中";
                this.PosSpeed.Text = Convert.ToString(curspeed);
                _viewer.SetTarget(curposX, curposY, curposZ, curposR);
            }));
           
        }






        /// <summary>
        /// 选择点位，控制轴走到
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GotoBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double X = 0, Y = 0, Z = 0,R=0;
                if (AxisTool.ReturnAxisPointByPointName(SelectPointBox.SelectedItem.ToString(), out X, out Y,out R,out Z))
                {
                    zmcauxTool.Instance.Move4D(X, Y, Z, R);
                }
               

            }
            catch (Exception ex)
            {


            }
        }






        private async void SetTeahPointBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_viewer.IsLiveCapture)//开启了实时采集
                {
                    this.ShowErrorDialog("相机开启实时，请关闭");
                    return;
                }
                //单次采集
                _viewer.TriggerCameraCapture();
                await Task.Delay(50);

                VisionConfig.VisionTool.Inputs["InputImage"].Value = myDownCameraDisplay.Image;
                VisionConfig.VisionTool.Run();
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
                //通过标定矩阵把像素XY转换成物理物理坐标
                VisionConfig.cogTransform2D.InvertBase().MapPoint(X, Y, out double _newX, out double _newY);
                VisionConfig.cogTransform2D.InvertBase().MapPoint(StartX, StartY, out double _StartLineX, out double _StartLineY);
                VisionConfig.cogTransform2D.InvertBase().MapPoint(EndX, EndY, out double _EndLineX, out double _EndLineY);
                double _newR = VisionLead.GetLineAngleDeg(_StartLineX, _StartLineY, _EndLineX, _EndLineY);
                ShowRecordDelegate?.Invoke(myDownCameraDisplay, VisionConfig.VisionTool);
                string[] showLabel = new string[] { $"X:{_newX}", $"Y:{_newY}", $"R:{_newR}" };
                ImageTool.DispDetailLabelByList(myDownCameraDisplay, 10,20, showLabel, true, 20);
                
                SettingConfig.PointInfo.SetItemValue("BasePointType", "TeachX_Point", _newX.ToString("F3"));
                SettingConfig.PointInfo.SetItemValue("BasePointType", "TeachY_Point", _newY.ToString("F3"));
                SettingConfig.PointInfo.SetItemValue("BasePointType", "TeachR_Point", _newR.ToString("F3"));
                CLongConfigManager.UpdateConfigFile("BasePointInfoConfig");
                this.ShowSuccessDialog($"示教成功");

            }
            catch (Exception ex)
            {
                this.ShowErrorDialog($"示教失败:{ex.Message}");

            }
            



        }


        /// <summary>
        /// 单点纠偏逻辑计算
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private async void LeadPointBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_viewer.IsLiveCapture)//开启了实时采集
                {
                    this.ShowErrorDialog("相机开启实时，请关闭");
                    return;
                }
                //单次采集
                _viewer.TriggerCameraCapture();
                await Task.Delay(50);

                VisionConfig.VisionTool.Inputs["InputImage"].Value = myDownCameraDisplay.Image;
                VisionConfig.VisionTool.Run();
                bool result = VisionLead.Instance.ScaleOffsetLeadByXYR();
 
                ShowRecordDelegate?.Invoke(myDownCameraDisplay, VisionConfig.VisionTool);
                string[] showLabel = new string[] { $"X:{VisionLead.Instance.offsetLead[0]}", $"Y:{VisionLead.Instance.offsetLead[1]}",$"R:{VisionLead.Instance.offsetLead[2]}" };
                ImageTool.DispDetailLabelByList(myDownCameraDisplay, 10, 20, showLabel, true, 10);
                LogTool.AddMahcineLog($"纠偏坐标:X:{VisionLead.Instance.offsetLead[0]},Y:{VisionLead.Instance.offsetLead[1]},R:{VisionLead.Instance.offsetLead[2]}");

              

            }
            catch (Exception ex)
            {
                this.ShowErrorDialog($"纠偏失败:{ex.Message}");

            }
        }


        /// <summary>
        /// 单点纠偏运行
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private  async void LeadMoveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int[] AxisList = { 0, 1, 2, 3 };
                double X = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PutProduct_PointX"));
                double Y = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PutProduct_PointY"));
                double Z = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PutProduct_PointZ"));
                double R = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PutProduct_PointR"));
                float[] DeltaList = { (float)(VisionLead.Instance.offsetLead[0] + X), (float)(VisionLead.Instance.offsetLead[1] + Y), (float)Z, (float)(VisionLead.Instance.offsetLead[2] + R)};
                await zmcauxTool.Instance.ZAux_Direct_MoveAbs(AxisList, DeltaList);
            }
            catch (Exception ex)
            {

               
            }
        }




        /// <summary>
        /// 设置示教点位
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SetPointBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double X = 0, Y = 0, Z = 0, R = 0;
                string[] NameType = new string[4];
                //获取当前点位数据
                 X = zmcauxTool.Instance.Axis_GetCmdPos(0);
                 Y = zmcauxTool.Instance.Axis_GetCmdPos(1);
                 Z = zmcauxTool.Instance.Axis_GetCmdPos(2);
                 R = zmcauxTool.Instance.Axis_GetCmdPos(3);
                switch (SelectPointBox.SelectedItem)
                {
                    case "拍照点位":
                        NameType[0] = "PhotoX_Point";
                        NameType[1] = "PhotoY_Point";
                        NameType[2] = "PhotoZ_Point";
                        NameType[3] = "PhotoR_Point";
                        break;
                    case "原点点位":
                        NameType[0] = "OriginX_Point";
                        NameType[1] = "OriginY_Point";
                        NameType[2] = "OriginZ_Point";
                        NameType[3] = "OriginR_Point";
                        break;
                    case "取料点位":
                        NameType[0] = "GetProduct_PointX";
                        NameType[1] = "GetProduct_PointY";
                        NameType[2] = "GetProduct_PointR";
                        NameType[3] = "GetProduct_PointZ";
                        break;
                    case "放料点位":
                        NameType[0] = "PutProduct_PointX";
                        NameType[1] = "PutProduct_PointY";
                        NameType[2] = "PutProduct_PointZ";
                        NameType[3] = "PutProduct_PointR";
                        break;
                    case "贴合放料点位":
                        NameType[0] = "Bond_PutProduct_PointX";
                        NameType[1] = "Bond_PutProduct_PointY";
                        NameType[2] = "Bond_PutProduct_PointR";
                        NameType[3] = "Bond_PutProduct_PointZ";
                        break;
                    default:
                        break;
                }

                SettingConfig.PointInfo.SetItemValue("BasePointType", NameType[0], X.ToString("F3"));
                SettingConfig.PointInfo.SetItemValue("BasePointType", NameType[1], Y.ToString("F3"));
                SettingConfig.PointInfo.SetItemValue("BasePointType", NameType[2], Z.ToString("F3"));
                SettingConfig.PointInfo.SetItemValue("BasePointType", NameType[3], R.ToString("F3"));
                CLongConfigManager.UpdateConfigFile("BasePointInfoConfig");
                this.ShowSuccessDialog($"示教{SelectPointBox.SelectedItem.ToString()}点位成功！！");
            }
            catch (Exception ex)
            {
                this.ShowErrorDialog($"示教{SelectPointBox.SelectedItem.ToString()}点位失败:{ex.Message}");

            }
        }

        /// <summary>
        /// 对位贴合流程
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void bondBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_viewer.IsLiveCapture)//开启了实时采集
                {
                    this.ShowErrorDialog("相机开启实时，请关闭");
                    return;
                }
                //控制轴到取料平台取料
                if (!AxisTool.ReturnAxisPointByPointName("取料点位", out double X, out double Y, out double R, out double Z))
                {
                    throw new Exception("获取取料点位异常");
                }
                zmcauxTool.Instance.Move4D(X, Y, Z, R);
                await Task.Delay(5000);
                //判断吸嘴是否触碰到
                bool touchIS = await TaskUtils.WaitResultAsync(
                 condition: () =>
                _viewer.IsTouchingPart(),
                 timeoutMs: 2000
             );
                if (!touchIS)
                {
                    throw new Exception("吸嘴状态异常");
                }
                //打开吸嘴
                _viewer.VacuumOnAction();
                await Task.Delay(30);
                //移动到拍照位
                if (!AxisTool.ReturnAxisPointByPointName("拍照点位", out X, out Y, out R, out Z))
                {
                    throw new Exception("获取拍照点位异常");
                }
                zmcauxTool.Instance.Move4D(X, Y, Z, R);
                //触发下相机取图
                ICogImage UpImage = ImageTool.ConvertBitToIcogImage(_viewer.CaptureAt(X, Y, Z, R));
                VisionConfig.VisionTool.Inputs["InputImage"].Value = UpImage;
                VisionConfig.VisionTool.Run();

                ShowRecordDelegate?.Invoke(myDownCameraDisplay, VisionConfig.VisionTool);
                //控制上相机拍照
                ICogImage DownImage = ImageTool.ConvertBitToIcogImage(_viewer.GetUpperCameraImage(_viewer.UpperCaptureWidth,_viewer.UpperCaptureHeight));
                VisionConfig.上相机引导文件.Inputs["InputImage"].Value = DownImage;
                VisionConfig.上相机引导文件.Run();
                UpShowRecordDelegate?.Invoke(myUpCameraDisplay, VisionConfig.上相机引导文件);
                bool result = VisionLead.Instance.AlignedFitByXYR();
                if (result)
                {
                    string[] showLabel = new string[] { $"X:{VisionLead.Instance.offsetLead[0]}", $"Y:{VisionLead.Instance.offsetLead[1]}", $"R:{VisionLead.Instance.offsetLead[2]}" };
                    ImageTool.DispDetailLabelByList(myDownCameraDisplay, 10, 20, showLabel, true, 10);
                    LogTool.AddMahcineLog($"纠偏坐标:X:{VisionLead.Instance.offsetLead[0]},Y:{VisionLead.Instance.offsetLead[1]},R:{VisionLead.Instance.offsetLead[2]}");


                    int[] AxisList = { 0, 1, 2, 3 };
                    double _X = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "Bond_PutProduct_PointX"));
                    double _Y = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "Bond_PutProduct_PointY"));
                    double _Z = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "Bond_PutProduct_PointZ"));
                    double _R = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "Bond_PutProduct_PointR"));
                    float[] DeltaList = { (float)(VisionLead.Instance.offsetLead[0] + _X), (float)(VisionLead.Instance.offsetLead[1] + _Y), (float)Z, (float)(VisionLead.Instance.offsetLead[2] + _R) };
                    await zmcauxTool.Instance.ZAux_Direct_MoveAbs(AxisList, DeltaList);
                    LogTool.AddMahcineLog($"执行坐标:X:{DeltaList[0]},Y:{DeltaList[1]},R:{DeltaList[3]}");
                }
            }
            catch (Exception)
            {

                
            }
           

            
        }

        private async void uiButton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (_viewer.IsLiveCapture)//开启了实时采集
                {
                    this.ShowErrorDialog("相机开启实时，请关闭");
                    return;
                }
                //单次采集
                ICogImage DownImage = ImageTool.ConvertBitToIcogImage(_viewer.GetUpperCameraImage(_viewer.UpperCaptureWidth, _viewer.UpperCaptureHeight));
                await Task.Delay(50);
                
                VisionConfig.上相机引导文件.Inputs["InputImage"].Value = DownImage;
                VisionConfig.上相机引导文件.Run();
                double ProductX = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["X"].Value);
                double ProductY = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["Y"].Value);
                double ProductStartX = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["StartPointX"].Value);
                double ProductStartY = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["StartPointY"].Value);
                double ProductEndX = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["EndPointX"].Value);
                double ProductEndY = Convert.ToDouble(VisionConfig.上相机引导文件.Outputs["EndPointY"].Value);
                string ProductResult = Convert.ToString(VisionConfig.上相机引导文件.Outputs["Result"].Value);

                string Result = Convert.ToString(VisionConfig.上相机引导文件.Outputs["Result"].Value);
                if (Result != "OK")
                {
                    throw new Exception(Result);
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
                double baseAngle = VisionLead.GetLineAngleDeg(WordProductStartLineX, WordProductStartLineY, WordProductEndLineX, WordProductEndLineY);



                UpShowRecordDelegate?.Invoke(myUpCameraDisplay, VisionConfig.上相机引导文件);
                string[] showLabel = new string[] { $"X:{WordProductX}", $"Y:{WordProductY}", $"R:{baseAngle}" };
                ImageTool.DispDetailLabelByList(myUpCameraDisplay, 10, 20, showLabel, true, 20);

                SettingConfig.PointInfo.SetItemValue("BasePointType", "TeachXDown_Point", WordProductX.ToString("F3"));
                SettingConfig.PointInfo.SetItemValue("BasePointType", "TeachYDown_Point", WordProductY.ToString("F3"));
                SettingConfig.PointInfo.SetItemValue("BasePointType", "TeachRDown_Point", baseAngle.ToString("F3"));
                CLongConfigManager.UpdateConfigFile("BasePointInfoConfig");
                this.ShowSuccessDialog($"示教成功");

            }
            catch (Exception ex)
            {
                this.ShowErrorDialog($"示教失败:{ex.Message}");

            }
        }

        private void UpTestBtn_Click(object sender, EventArgs e)
        {

        }
    }
}
