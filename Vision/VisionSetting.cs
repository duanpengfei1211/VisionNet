using CLongConfig;
using Cognex.VisionPro;
using Cognex.VisionPro.CalibFix;
using Cognex.VisionPro.Caliper;
using Cognex.VisionPro.Display;
using Cognex.VisionPro.ImageFile;
using Cognex.VisionPro.ToolBlock;
using cszmcaux;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using Vision.Setting;
using Vision.Tool;
using Vision.Vision;

namespace Vision
{
    public partial class VisionSetting : UIPage
    {
        public static VisionSetting thisPage;
        private CogToolBlockEditV2 VpTool;
        private CogRecordDisplay balidDownCamDisplay;
        private CogRecordDisplay balidUpCamDisplay;
        private Dictionary<int, (double, double)> calibData = new Dictionary<int, (double, double)>();
        private string pathImage = "";
        private CogImageFileTool cogImageFile = new CogImageFileTool();
        private ICogImage iCogImage;
        private CogFindCornerTool _findCornerTool;
        private TransformTestData transformTestData;




        public VisionSetting()
        {
            InitializeComponent();

        }
        public static VisionSetting GetInstance(bool active = false)
        {
            if (thisPage == null || thisPage.IsDisposed)
            {
                thisPage = new VisionSetting();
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

        private void InitPageControl()
        {
            VppNameBox.Items.AddRange(new string[] { "单点纠偏文件", "标定文件", "上下相机映射标定文件","上相机引导文件"});
            VpTool = new CogToolBlockEditV2();
            VpTool.Dock = DockStyle.Fill;
            this.uiTableLayoutPanel1.Controls.Add(VpTool);

            balidDownCamDisplay = new CogRecordDisplay();
            balidDownCamDisplay.Dock = DockStyle.Fill;
            this.uiPanel2.Controls.Add(balidDownCamDisplay);

            balidUpCamDisplay = new CogRecordDisplay();
            balidUpCamDisplay.Dock = DockStyle.Fill;
            this.uiPanel3.Controls.Add(balidUpCamDisplay);
        }

        private void VppNameBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (VppNameBox.SelectedIndex == 0)//导入纠偏文件
            {
                VpTool.Subject = VisionConfig.VisionTool;
            }
            else if (VppNameBox.SelectedIndex == 1)//导入标定文件
            {
                VpTool.Subject = VisionConfig.balidTool;
            }
            else if (VppNameBox.SelectedIndex == 2)//导入映射标定文件
            {
                VpTool.Subject = VisionConfig.映射标定文件;
            }
            else if (VppNameBox.SelectedIndex == 3)//导入相机引导文件
            {
                VpTool.Subject = VisionConfig.上相机引导文件;
            }
        }

        private async void SaveVppConfigBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (VppNameBox.SelectedIndex == 0)//保存纠偏文件
                {
                    CogSerializer.SaveObjectToFile(VpTool.Subject, VisionConfig.纠偏文件路径);
                    VisionConfig.VisionTool = (CogToolBlock)CogSerializer.LoadObjectFromFile(VisionConfig.纠偏文件路径);
                    this.ShowSuccessDialog("保存" + VppNameBox.Text + "成功");
                }
                else if (VppNameBox.SelectedIndex == 1)//保存标定文件
                {
                    CogSerializer.SaveObjectToFile(VpTool.Subject, VisionConfig.标定文件路径);
                    VisionConfig.balidTool = (CogToolBlock)CogSerializer.LoadObjectFromFile(VisionConfig.标定文件路径);
                    this.ShowSuccessDialog("保存" + VppNameBox.Text + "成功");
                }
                else if (VppNameBox.SelectedIndex == 2)//保存映射标定文件
                {
                    CogSerializer.SaveObjectToFile(VpTool.Subject, VisionConfig.映射标定文件路径);
                    VisionConfig.映射标定文件 = (CogToolBlock)CogSerializer.LoadObjectFromFile(VisionConfig.映射标定文件路径);
                    this.ShowSuccessDialog("保存" + VppNameBox.Text + "成功");
                }
                else if (VppNameBox.SelectedIndex == 3)//保存上相机引导文件
                {
                    CogSerializer.SaveObjectToFile(VpTool.Subject, VisionConfig.上相机引导文件路径);
                    VisionConfig.上相机引导文件 = (CogToolBlock)CogSerializer.LoadObjectFromFile(VisionConfig.上相机引导文件路径);
                    this.ShowSuccessDialog("保存" + VppNameBox.Text + "成功");
                }
                //初始化Vpp
                await Task.Run(() => VisionConfig.InitVisionConcig());
            }
            catch (Exception ex)
            {

                this.ShowErrorDialog($"保存{VppNameBox.Text}失败:{ex.Message}");
            }
        }

        private void LoadLocalImageBtn_Click(object sender, EventArgs e)
        {
            try
            {
                System.Windows.Forms.OpenFileDialog ofd = new System.Windows.Forms.OpenFileDialog();
                ofd.InitialDirectory = @"D:\保存图片"; //设置初始路径
                ofd.Filter = "bmp文件(*.bmp)|*.bmp|jpg文件(*.jpg)|*.jpg|所有文件(*.*)|*.*"; //设置“另存为文件类型”或“文件类型”框中出现的选择内容
                ofd.FilterIndex = 3; //设置默认显示文件类型
                ofd.Title = "打开图像文件"; //获取或设置文件对话框标题
                ofd.RestoreDirectory = true;

                if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    string pathImage = ofd.FileName;
                    cogImageFile.Operator.Open(pathImage, CogImageFileModeConstants.Read);
                    cogImageFile.Run();
                    iCogImage = cogImageFile.OutputImage;
                    VpTool.Subject.Inputs["InputImage"].Value = iCogImage;
                }
            }
            catch (Exception ex)
            {
                this.ShowErrorDialog($"读取图片失败:{ex.Message}");
            }
        }

        private void UpdataRobotDataBtn_Click(object sender, EventArgs e)
        {
            UpdataDataWord();
        }

        private void VisionSetting_Load(object sender, EventArgs e)
        {
            InitPageControl();
            initTableData();
        }
        #region 自定义方法

        /// <summary>
        /// 更新UI界面中的数据
        /// </summary>
        private void UpdataDataWord()
        {
            try
            {
                this.Invoke(new Action(() =>
                {
                    CameraXText.Text = SettingConfig.PointInfo.GetItemValue("BasePointType", "PhotoX_Point");
                    CameraYText.Text = SettingConfig.PointInfo.GetItemValue("BasePointType", "PhotoY_Point");
                    CameraRText.Text = SettingConfig.PointInfo.GetItemValue("BasePointType", "PhotoR_Point");
                    rotateAngle.Text = SettingConfig.PointInfo.GetItemValue("BasePointType", "Angle");
                    MoveXText.Text = SettingConfig.PointInfo.GetItemValue("BasePointType", "MoveX_Point");
                    MoveYText.Text = SettingConfig.PointInfo.GetItemValue("BasePointType", "MoveY_Point");
                }));


                double X = Convert.ToDouble(CameraXText.Text);
                double Y = Convert.ToDouble(CameraYText.Text);
                double R = Convert.ToDouble(CameraRText.Text);
                double MoveX = Convert.ToDouble(MoveXText.Text);
                double MoveY = Convert.ToDouble(MoveYText.Text);
                double Angle = Convert.ToDouble(rotateAngle.Text);//旋转间隔角度
                for (int i = 0; i < 14; i++)
                {
                    double move_X = 0, move_Y = 0, move_R = 0;
                    switch (i)
                    {
                        case 0:
                            move_X -= MoveX;
                            move_Y -= MoveY;
                            break;
                        case 1:
                            move_X -= MoveX;
                            move_Y = 0;
                            break;
                        case 2:
                            move_X -= MoveX;
                            move_Y += MoveY;
                            break;
                        case 3:
                            move_X = 0;
                            move_Y += MoveY;
                            break;
                        case 4:
                            move_X = 0;
                            move_Y = 0;
                            break;
                        case 5:
                            move_X = 0;
                            move_Y -= MoveY;
                            break;
                        case 6:
                            move_X += MoveX;
                            move_Y -= MoveY;
                            break;
                        case 7:
                            move_X += MoveX;
                            move_Y = 0;
                            break;
                        case 8:
                            move_X += MoveX;
                            move_Y += MoveY;
                            break;
                        case 9:
                            move_X = 0;
                            move_Y = 0;
                            move_R = -2 * Angle;
                            break;
                        case 10:
                            move_X = 0;
                            move_Y = 0;
                            move_R = -Angle;
                            break;
                        case 11:
                            move_X = 0;
                            move_Y = 0;
                            move_R = 0;
                            break;
                        case 12:
                            move_X = 0;
                            move_Y = 0;
                            move_R = Angle;
                            break;
                        case 13:
                            move_X = 0;
                            move_Y = 0;
                            move_R = 2 * Angle;
                            break;
                    }
                    this.Invoke(new Action(() =>
                    {
                        Date_Word.Rows[i].Cells[0].Value = X + move_X;
                        Date_Word.Rows[i].Cells[1].Value = Y + move_Y;
                        Date_Word.Rows[i].Cells[2].Value = R + move_R;

                    }));
                }
                //for (int i = 0; i < 14; i++)
                //{
                //    double move_X = 0, move_Y = 0, move_R = 0;
                //    switch (i)
                //    {
                //        case 0:
                //            move_X -= Move;
                //            move_Y -= Move;
                //            break;
                //        case 1:
                //            move_X -= Move;
                //            move_Y = 0;
                //            break;
                //        case 2:
                //            move_X -= Move;
                //            move_Y += Move;
                //            break;
                //        case 3:
                //            move_X = 0;
                //            move_Y += Move;
                //            break;
                //        case 4:
                //            move_X = 0;
                //            move_Y = 0;
                //            break;
                //        case 5:
                //            move_X = 0;
                //            move_Y -= Move;
                //            break;
                //        case 6:
                //            move_X += Move;
                //            move_Y -= Move;
                //            break;
                //        case 7:
                //            move_X += Move;
                //            move_Y = 0;
                //            break;
                //        case 8:
                //            move_X += Move;
                //            move_Y += Move;
                //            break;
                //        case 9:
                //            move_X = 0;
                //            move_Y = 0;
                //            move_R = -2 * Angle;
                //            break;
                //        case 10:
                //            move_X = 0;
                //            move_Y = 0;
                //            move_R = -Angle;
                //            break;
                //        case 11:
                //            move_X = 0;
                //            move_Y = 0;
                //            move_R = 0;
                //            break;
                //        case 12:
                //            move_X = 0;
                //            move_Y = 0;
                //            move_R = Angle;
                //            break;
                //        case 13:
                //            move_X = 0;
                //            move_Y = 0;
                //            move_R = 2 * Angle;
                //            break;
                //    }
                //    this.Invoke(new Action(() =>
                //    {
                //        Date_Word.Rows[i].Cells[0].Value = X + move_X;
                //        Date_Word.Rows[i].Cells[1].Value = Y + move_Y;
                //        Date_Word.Rows[i].Cells[2].Value = R + move_R;

                //    }));
                //}
            }
            catch (Exception ex)
            {


            }


        }

        public void showBalidLog(string log)
        {
            if (InvokeRequired)
            {
                this.BeginInvoke(new Action<string>(showBalidLog), log);
                return;
            }

            ListViewItem list = new ListViewItem(DateTime.Now.ToString("HH:mm:ss"), log);
            list.SubItems.Add(log);
            LogListView.Items.Add(list);
            // 防止太多日志
            if (LogListView.Items.Count > 100)
                LogListView.Items.RemoveAt(0);

        }
        /// <summary>
        /// 初始化表格样式数据
        /// </summary>
        private async void initTableData()
        {
            try
            {
                await Task.Run(() =>
                {
                    this.Invoke(new Action(() =>
                    {

                        #region  【像素X/Y坐标】
                        Date_Pixel.Enabled = true;
                        Date_Pixel.RowCount = 15;
                        Date_Pixel.ColumnCount = 3;
                        Date_Pixel.RowHeadersVisible = false;
                        Date_Pixel.ColumnHeadersVisible = true;

                        for (int j = 1; j <= 15; j++)
                        {
                            Date_Pixel.Rows[j - 1].Height = Date_Pixel.Height / 15;
                            if (j < 4)
                            {
                                Date_Pixel.Columns[3 - j].Width = Date_Pixel.Width / 3;
                            }

                        }
                        Date_Pixel.Columns[0].HeaderText = "X坐标";
                        Date_Pixel.Columns[1].HeaderText = "Y坐标";
                        Date_Pixel.Columns[2].HeaderText = "R坐标";
                        #endregion 【像素Y坐标】

                        #region  【机械手X/Y坐标】
                        Date_Word.Enabled = true;
                        Date_Word.RowCount = 15;
                        Date_Word.ColumnCount = 3;
                        Date_Word.RowHeadersVisible = false;
                        Date_Word.ColumnHeadersVisible = true;
                        for (int j = 1; j <= 15; j++)
                        {
                            Date_Word.Rows[j - 1].Height = Date_Word.Height / 15;
                            if (j < 4)
                            {
                                Date_Word.Columns[j - 1].Width = Date_Pixel.Width / 3;
                            }
                        }
                        Date_Word.Columns[0].HeaderText = "X坐标";
                        Date_Word.Columns[1].HeaderText = "Y坐标";
                        Date_Word.Columns[2].HeaderText = "R坐标";
                        #endregion

                    }));

                });
            }
            catch (Exception ex)
            {


            }

        }

        private async void Calid()
        {
            try
            {

                //给三轴发送移动标定坐标
                this.BalidBtn.Enabled = false;
                calibData.Clear();
                GlobalVariables.balidIndex = 0;
                double rotateCenterX = 0, rotateCenterY = 0;
                double X = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PhotoX_Point"));
                double Y = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PhotoY_Point"));
                double Z = Convert.ToDouble(SettingConfig.PointInfo.GetItemValue("BasePointType", "PhotoZ_Point"));
                await Task.Delay(60);
                //先移动到拍照位
                // zmcauxTool.Instance.Move4D(X, Y, Z);
                showBalidLog("开始标定流程");
                await Task.Delay(60);
                while (GlobalVariables.balidIndex < 9) //9点标定
                {
                    await Task.Delay(100);
                    //发送物理坐标给三轴 x y r
                    float x = Convert.ToSingle(Date_Word.Rows[GlobalVariables.balidIndex].Cells[0].Value.ToString());
                    float y = Convert.ToSingle(Date_Word.Rows[GlobalVariables.balidIndex].Cells[1].Value.ToString());
                    float r = Convert.ToSingle(Date_Word.Rows[GlobalVariables.balidIndex].Cells[2].Value.ToString());
                    await zmcauxTool.Instance.Move(x, y, Z);
                    await Task.Delay(600);
                    string offsetData = $"B,{x},{y},{r},{Z},0";
                    showBalidLog($"发送9点标定坐标第{GlobalVariables.balidIndex}次：" + offsetData);

                    //触发取图
                    ICogImage image = ImageTool.ConvertBitToIcogImage(HomePage.GetInstance()._viewer.CaptureAt(x, y, Z));
                    ImageTool.SaveOriImage(VisionConfig.标定图片保存路径, image, GlobalVariables.balidIndex.ToString());
                    await Task.Delay(20);
                    //执行Vpp程序
                    bool result = await Task.Run(() => StartAddCalibrationProgram(GlobalVariables.balidIndex, image));//添加标定数据
                    if (result && GlobalVariables.balidIndex == 8)//第9个点
                    {

                        bool resultCalibration = await Task.Run(() => Calibration());//开始计算标定结果
                        if (resultCalibration)
                        {
                            this.BeginInvoke(new Action(() =>
                            {
                                VisionConfig.cogCalibNPointToNPointTool.Run();
                                VisionConfig.balidTool.Run();
                            }));
                            await Task.Run(() => ShowBalidPoint(this.balidDownCamDisplay, 0, 9, calibData));
                            await Task.Run(() => SaveCalidData());
                            保存标定矩阵(VisionConfig.cogCalibNPointToNPointTool, VisionConfig.标定矩阵工具路径);
                            await Task.Delay(300);
                            // this.ShowSuccessDialog("9点标定成功");
                            showBalidLog("9点标定成功");
                            break;
                        }
                        else
                        {
                            showBalidLog("9点标定失败");
                            break;
                        }
                    }
                    GlobalVariables.balidIndex++;
                    await Task.Delay(300);

                }

                GlobalVariables.balidIndex++;
                showBalidLog("开始旋转标定流程");
                await Task.Delay(400);//等待400ms进行旋转中心标定
                while (9 <= GlobalVariables.balidIndex && GlobalVariables.balidIndex < 14)
                {
                    await Task.Delay(100);
                    //发送物理坐标给三轴 x y r
                    float x = Convert.ToSingle(Date_Word.Rows[GlobalVariables.balidIndex].Cells[0].Value.ToString());
                    float y = Convert.ToSingle(Date_Word.Rows[GlobalVariables.balidIndex].Cells[1].Value.ToString());
                    float r = Convert.ToSingle(Date_Word.Rows[GlobalVariables.balidIndex].Cells[2].Value.ToString());
                    await zmcauxTool.Instance.Move(x, y, Z, r);
                    await Task.Delay(600);
                    string offsetData = $"B,{x},{y},{r},{Z},0";
                    showBalidLog($"发送旋转标定坐标第{GlobalVariables.balidIndex}次：" + offsetData);
                    await Task.Delay(100);

                    //触发取图
                    ICogImage image = ImageTool.ConvertBitToIcogImage(HomePage.GetInstance()._viewer.CaptureAt(x, y, Z, r));
                    ImageTool.SaveOriImage(VisionConfig.标定图片保存路径, image, GlobalVariables.balidIndex.ToString());
                    await Task.Delay(200);
                    bool result = await Task.Run(() => StartAddRotateCalibrationProgam(GlobalVariables.balidIndex, image));//5点标定

                    if (result)
                    {
                        //开始计算旋转中心坐标
                        if (GlobalVariables.balidIndex == 13)
                        {

                            if (CreateRotateCenterPoint(ref rotateCenterX, ref rotateCenterY))
                            {
                                this.Invoke(new Action(() =>
                                {
                                    rotateCenterXText.Text = rotateCenterX.ToString();
                                    rotateCenterYText.Text = rotateCenterY.ToString();

                                }));

                                //保存配置文件
                                await Task.Run(() => SaveCalidData());
                                await Task.Run(() => SaveConfigToFile());
                                showBalidLog("旋转标定OK");
                                this.ShowSuccessDialog("旋转标定成功");
                                break;
                            }
                            else
                            {
                                showBalidLog("旋转标定NG");
                                this.ShowErrorDialog("旋转标定失败");
                                break;
                            }


                        }

                    }
                    else
                    {
                        showBalidLog("旋转标定NG");
                        break;
                    }
                    GlobalVariables.balidIndex++;
                    await Task.Delay(300);

                }
            }
            catch (Exception ex)
            {
                showBalidLog("旋转标定NG");
            }
            finally
            {
                this.BalidBtn.Enabled = true;
            }


        }

        /// <summary>
        /// 上下相机映射标定方法
        /// </summary>
        private async void BondCalid()
        {
            try
            {
                this.BondBalidBtn.Enabled = false;
                showBalidLog("开始映射标定流程");

                balidDownCamDisplay.StaticGraphics.Clear();
                balidDownCamDisplay.InteractiveGraphics.Clear();
                balidUpCamDisplay.StaticGraphics.Clear();
                balidUpCamDisplay.InteractiveGraphics.Clear();
                //回到原点
                if (!AxisTool.ReturnAxisPointByPointName("原点点位", out double X, out double Y, out double R, out double Z))
                {
                    throw new Exception("获取原点点位异常");
                }
                zmcauxTool.Instance.Move4D(X, Y, Z, R);
                await Task.Delay(60);




                //控制上相机取图
                //触发取图 GetUpperCameraImage
                ICogImage DownImage = ImageTool.ConvertBitToIcogImage(HomePage.GetInstance()._viewer.GetUpperCameraImage(HomePage.GetInstance()._viewer.UpperCaptureWidth, HomePage.GetInstance()._viewer.UpperCaptureHeight));
                balidDownCamDisplay.Image = DownImage;
                ImageTool.SaveOriImage(VisionConfig.映射标定图片保存路径, DownImage, "Dowm");

                //控制轴到放料平台取标定片
                if (!AxisTool.ReturnAxisPointByPointName("贴合放料点位", out X, out Y, out R, out Z))
                {
                    throw new Exception("获取贴合放料点位异常");
                }
                zmcauxTool.Instance.Move4D(X, Y, Z, R);
                await Task.Delay(15000);
                showBalidLog($"当前 {HomePage.GetInstance()._viewer.CurrentX:F2},{HomePage.GetInstance()._viewer.CurrentY:F2},{HomePage.GetInstance()._viewer.CurrentZ:F2}");
                //判断吸嘴是否触碰到标定片
                bool touchIS = await TaskUtils.WaitResultAsync(
                 condition: () =>
                 HomePage.GetInstance()._viewer.IsTouchingCal(),
                 timeoutMs: 5000
             );
                if (!touchIS)
                {
                    throw new Exception("吸嘴状态异常");
                }
                //打开吸嘴
                HomePage.GetInstance()._viewer.VacuumOnAction();
                await Task.Delay(30);

                //移动到拍照位
                if (!AxisTool.ReturnAxisPointByPointName("拍照点位", out X, out Y, out R, out Z))
                {
                    throw new Exception("获取拍照点位异常");
                }
                zmcauxTool.Instance.Move4D(X, Y, Z, R);
                //触发下相机取图
                ICogImage UpImage = ImageTool.ConvertBitToIcogImage(HomePage.GetInstance()._viewer.CaptureAt(X, Y, Z, R));
                balidUpCamDisplay.Image = UpImage;
                ImageTool.SaveOriImage(VisionConfig.映射标定图片保存路径, UpImage, "Up");

                await Task.Delay(60);


                //执行映射标定文件

                VisionConfig.映射标定文件.Inputs["DownImage"].Value = DownImage;
                VisionConfig.映射标定文件.Inputs["UpImage"].Value = UpImage;
                VisionConfig.映射标定文件.Run();
                ImageTool.showImageByNumber(balidDownCamDisplay, VisionConfig.映射标定文件, 1);
                ImageTool.showImageByNumber(balidUpCamDisplay, VisionConfig.映射标定文件, 3);
                double RMIS = Convert.ToDouble(VisionConfig.映射标定文件.Outputs["RMIS"].Value);
                showBalidLog($"VP_RMS误差:{RMIS}");

                //最后保存映射标定的矩阵
                CogCalibNPointToNPointTool balidTool = VisionConfig.映射标定文件.Tools["Balid"] as CogCalibNPointToNPointTool;
                保存标定矩阵(balidTool, VisionConfig.映射标定矩阵工具路径);

                //获取测试数据，先保存在TransformTestData
                transformTestData = new TransformTestData()
                {
                    UpCameraX = Convert.ToDouble(VisionConfig.映射标定文件.Outputs["testUpX"].Value),
                    UpCameraY = Convert.ToDouble(VisionConfig.映射标定文件.Outputs["testUpY"].Value),
                    DownCameraX = Convert.ToDouble(VisionConfig.映射标定文件.Outputs["testDownX"].Value),
                    DownCameraY = Convert.ToDouble(VisionConfig.映射标定文件.Outputs["testDownY"].Value),

                };


            }
            catch (Exception ex)
            {
                showBalidLog($"映射标定NG:{ex.Message}");
            }
            finally
            {
                this.BondBalidBtn.Enabled = true;
            }


        }
        /// <summary>
        /// 保存标定矩阵工具
        /// </summary>
        /// <param name="tool">标定工具</param>
        /// <param name="SavePath">标定矩阵工具保存路径</param>
        /// <returns></returns>
        private bool 保存标定矩阵(CogCalibNPointToNPointTool tool, string SavePath)
        {
            try
            {
                ICogTransform2D cogTransform2D = tool.Calibration.GetComputedUncalibratedFromRawCalibratedTransform();
                if (cogTransform2D == null)
                {
                    throw new Exception("无法获取 Raw→Calibrated 变换,请检查标定点数量与质量");
                }
                CogSerializer.SaveObjectToFile(cogTransform2D, SavePath);
                return true;
            }
            catch (Exception ex)
            {

                showBalidLog($"保存标定矩阵失败:{ex}");
                return false;
            }

        }
        /// <summary>
        /// 保存标定基础数据
        /// </summary>
        private void SaveConfigToFile()
        {
            try
            {

                SettingConfig.PointInfo.SetItemValue("BasePointType", "PhotoX_Point", CameraXText.Text);
                SettingConfig.PointInfo.SetItemValue("BasePointType", "PhotoY_Point", CameraYText.Text);
                SettingConfig.PointInfo.SetItemValue("BasePointType", "PhotoR_Point", CameraRText.Text);
                SettingConfig.PointInfo.SetItemValue("BasePointType", "RotateX_Point", rotateCenterXText.Text);
                SettingConfig.PointInfo.SetItemValue("BasePointType", "RotateY_Point", rotateCenterYText.Text);
                SettingConfig.PointInfo.SetItemValue("BasePointType", "MoveX_Point", MoveXText.Text);
                SettingConfig.PointInfo.SetItemValue("BasePointType", "MoveY_Point", MoveYText.Text);
                SettingConfig.PointInfo.SetItemValue("BasePointType", "Angle", rotateAngle.Text);
                CLongConfigManager.UpdateConfigFile("BasePointInfoConfig");




            }
            catch (Exception ex)
            {
            }
        }
        /// <summary>
        /// 返回拟合圆的圆心,并计算旋转中心
        /// </summary>
        /// <param name="rotateCenterX"></param>
        /// <param name="rotateCenterY"></param>
        private bool CreateRotateCenterPoint(ref double rotateCenterX, ref double rotateCenterY)
        {
            try
            {
                rotateCenterX = 0; rotateCenterY = 0;
                VisionConfig.CircleTool.Run();//执行拟合圆工具
                double X = VisionConfig.CircleTool.Result.GetCircle().CenterX;
                double Y = VisionConfig.CircleTool.Result.GetCircle().CenterY;
                VisionConfig.cogTransform2D.InvertBase().MapPoint(X, Y, out rotateCenterX, out rotateCenterY);
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }


        }
        /// <summary>
        ///添加旋转标定需要的数据 eg:3点-5点旋转标定
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        private bool StartAddRotateCalibrationProgam(int i, ICogImage img)
        {
            try
            {
                balidDownCamDisplay.StaticGraphics.Clear();
                balidDownCamDisplay.InteractiveGraphics.Clear();
                VisionConfig.balidTool.Inputs["InputImage"].Value = img;
                VisionConfig.balidTool.Run();

                double X = Convert.ToDouble(VisionConfig.balidTool.Outputs["X"].Value);  //物理X坐标值
                double Y = Convert.ToDouble(VisionConfig.balidTool.Outputs["Y"].Value);  //物理Y坐标值
                Date_Pixel.Rows[i].Cells[0].Value = X.ToString();  //
                Date_Pixel.Rows[i].Cells[1].Value = Y.ToString();  //

                balidDownCamDisplay.Record = VisionConfig.balidTool.CreateLastRunRecord().SubRecords[0];
                balidDownCamDisplay.Fit();
                VisionConfig.CircleTool.RunParams.SetPoint(i - 9, X, Y);//将坐标点输入到拟合圆工具中
                ImageTool.showImage(balidDownCamDisplay, VisionConfig.balidTool);
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// 添加9点标定需要的数据
        /// </summary>
        /// <returns></returns>
        private bool StartAddCalibrationProgram(int i, ICogImage img)
        {
            try
            {
                balidDownCamDisplay.StaticGraphics.Clear();
                balidDownCamDisplay.InteractiveGraphics.Clear();
                VisionConfig.balidTool.Inputs["InputImage"].Value = img;
                VisionConfig.balidTool.Run();


                Date_Pixel.Rows[i].Cells[0].Value = VisionConfig.balidTool.Outputs["X"].Value;  //像素X坐标值
                Date_Pixel.Rows[i].Cells[1].Value = VisionConfig.balidTool.Outputs["Y"].Value;  //像素Y坐标值
                balidDownCamDisplay.Record = VisionConfig.balidTool.CreateLastRunRecord().SubRecords[0];
                balidDownCamDisplay.Fit();

                //将得到的像素坐标赋值给标定工具对应点
                VisionConfig.cogCalibNPointToNPointTool.Calibration.SetUncalibratedPointX(i, Convert.ToDouble(Date_Pixel.Rows[i].Cells[0].Value));
                VisionConfig.cogCalibNPointToNPointTool.Calibration.SetUncalibratedPointY(i, Convert.ToDouble(Date_Pixel.Rows[i].Cells[1].Value));
                //输入机械手坐标到标定工具中
                VisionConfig.cogCalibNPointToNPointTool.Calibration.SetRawCalibratedPointX(i, Convert.ToDouble(Date_Word.Rows[i].Cells[0].Value));
                VisionConfig.cogCalibNPointToNPointTool.Calibration.SetRawCalibratedPointY(i, Convert.ToDouble(Date_Word.Rows[i].Cells[1].Value));
                calibData.Add(i, (Convert.ToDouble(Date_Pixel.Rows[i].Cells[0].Value), Convert.ToDouble(Date_Pixel.Rows[i].Cells[1].Value)));
                ImageTool.showImage(balidDownCamDisplay, VisionConfig.balidTool);
                return true;
            }
            catch (Exception ex)
            {
                showBalidLog($"添加标定数据异常{ex.Message}");
                return false;
            }

        }

        /// <summary>
        /// 执行9点标定
        /// </summary>
        private bool Calibration()
        {
            try
            {
                VisionConfig.cogCalibNPointToNPointTool.Calibration.DOFsToCompute = CogNPointToNPointDOFConstants.ScalingAspectRotationSkewAndTranslation;
                VisionConfig.cogCalibNPointToNPointTool.Calibration.Calibrate();
                CogSerializer.SaveObjectToFile(VisionConfig.balidTool, VisionConfig.标定文件路径);
                showBalidLog($"VP_RMS误差:{VisionConfig.cogCalibNPointToNPointTool.Calibration.ComputedRMSError}");
                return true;
            }
            catch (Exception)
            {

                return false;
            }


        }


        /// <summary>
        /// 保存标定数据至XML文件中
        /// </summary>
        private void SaveCalidData()
        {
            try
            {
                CalidData data = new CalidData();
                for (int i = 0; i < Date_Word.RowCount; i++)
                {
                    data.Robot_X.Add(Convert.ToDouble(Date_Word.Rows[i].Cells[0].Value));
                    data.Robot_Y.Add(Convert.ToDouble(Date_Word.Rows[i].Cells[1].Value));
                    data.Pixel_X.Add(Convert.ToDouble(Date_Pixel.Rows[i].Cells[0].Value));
                    data.Pixel_Y.Add(Convert.ToDouble(Date_Pixel.Rows[i].Cells[1].Value));
                }
                data.Camera_X = Convert.ToDouble(CameraXText.Text);
                data.Camera_Y = Convert.ToDouble(CameraYText.Text);
                data.Camera_R = Convert.ToDouble(CameraRText.Text);
                data.CenterRotate_X = Convert.ToDouble(rotateCenterXText.Text);
                data.CenterRotate_Y = Convert.ToDouble(rotateCenterYText.Text);
                data.moveX = Convert.ToInt32(MoveXText.Text);
                data.moveY = Convert.ToInt32(MoveYText.Text);
                data.moveAngle = Convert.ToDouble(rotateAngle.Text);
                FileTool.WriteXml(VisionConfig.标定数据XML路径, data);
            }
            catch (Exception ex)
            {


            }





        }

        private void ShowBalidPoint(CogRecordDisplay dis, int IndexStart, int IndexEnd, Dictionary<int, (double, double)> calibData)
        {
            for (int i = IndexStart; i < IndexEnd; i++)
            {
                CogPointMarker cross = new CogPointMarker();
                cross.Color = CogColorConstants.Red;
                cross.SetCenterRotationSize(calibData[i].Item1, calibData[i].Item2, 0.3, 20);
                dis.StaticGraphics.Add(cross, "cross");
            }
        }

        #endregion

        /// <summary>
        /// 单相机标定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BalidBtn_Click(object sender, EventArgs e)
        {
            Calid();
        }

        /// <summary>
        /// 上下相机映射标定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void BondBalidBtn_Click(object sender, EventArgs e)
        {
            BondCalid();
        }
        /// <summary>
        /// 映射标定矩阵验证
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BondTestBtn_Click(object sender, EventArgs e)
        {
            try
            {




                VisionConfig.映射标定矩阵.InvertBase().MapPoint(transformTestData.DownCameraX, transformTestData.DownCameraY, out double wordX, out double wordY);
                transformTestData.DownCameraX = wordX;
                transformTestData.DownCameraY = wordY;

                showBalidLog($"下相机坐标【X:{transformTestData.UpCameraX},Y:{transformTestData.UpCameraY}】||上相机坐标【X:{transformTestData.DownCameraX},Y:{transformTestData.DownCameraY}】");

                double x = Math.Abs(transformTestData.UpCameraX - transformTestData.DownCameraX);
                double y = Math.Abs(transformTestData.UpCameraY - transformTestData.DownCameraY);

                showBalidLog($"映射转换误差 X：{x}，Y:{y}");
                CogPointMarker cross = new CogPointMarker();
                cross.Color = CogColorConstants.Red;
                cross.SetCenterRotationSize(wordX, wordY, 0.3, 20);
                balidUpCamDisplay.StaticGraphics.Add(cross, "cross");

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }


        }

        private void uiSymbolButton1_Click(object sender, EventArgs e)
        {
           
        }
    }
}
/// <summary>
/// 标定数据结构体
/// </summary>
[XmlRoot("CalidData")]
public class CalidData
{
    public List<double> Pixel_X { get; set; } = new List<double>();
    public List<double> Pixel_Y { get; set; } = new List<double>();
    public List<double> Robot_X { get; set; } = new List<double>();
    public List<double> Robot_Y { get; set; } = new List<double>();

    public double CenterRotate_X { set; get; }
    public double CenterRotate_Y { set; get; }

    public double moveX { set; get; }
    public double moveY { set; get; }
    public double moveAngle { set; get; }
    public double Camera_X { set; get; }
    public double Camera_Y { set; get; }
    public double Camera_R { set; get; }

}

public class TransformTestData
{
    public double UpCameraX { set; get; }

    public double UpCameraY { set; get; }

    public double DownCameraX { set; get; }

    public double DownCameraY { set; get; }


}





