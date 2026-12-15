
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sunny.UI;
using Sunny.UI.Win32;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision.Tool;
using Vision.Vision;
using static Vision.Tool.EnumHelpTool;

namespace Vision
{
    /// <summary>
    /// 设备:Q112G2X12D视觉检测机(OP50-2D检测: 弹高)
    /// 功能:SN卡控过站、机台报警数据上传
    /// @author:LuxShare-ICT
    /// @Time:2026-07-30
    /// @通讯方式:ModbusTcp
    /// @逻辑：PLC写入地址54，数据为1，表示允许读码，软件读取PLC地址54数据为1后，软件读取510-514地址来获取SN码，并上传MES,上传成功后，软件写回
    /// PLC地址54数据为0，表示OK信号 | 上传失败后，软件写回PLC地址54数据为2，表示NG信号
    /// </summary>
    public partial class MainForm : UIForm
    {


        private readonly Stopwatch _stopwatch; // 计时器
        public static MainForm thisForm;

        //主流程
        private CancellationTokenSource MainWorkToken;
        private Task MainTokenTask;

        /// <summary>
        /// 更新界面委托
        /// </summary>
        /// <param name="login"></param>
        public delegate void DeleteUpdateLogin(bool login);
        public DeleteUpdateLogin deleteUpdateLogin;

        ///// <summary>
        ///// 开机，运行中，暂停，异常，重启，复位，离线
        ///// </summary>
        //public enum MachineStatus
        //{
        //    start, running, stopped, error, restart, reset, offline
        //}
        public MainForm()
        {
            InitializeComponent();
            _stopwatch = Stopwatch.StartNew();

        }
        public static MainForm GetInstance(bool active = false)
        {
            if (thisForm == null || thisForm.IsDisposed)
            {
                thisForm = new MainForm();
            }
            else
            {
                if (active)
                {
                    //窗体设置焦点
                    thisForm.Activate();
                    thisForm.StartPosition = FormStartPosition.CenterScreen;

                }
            }
            return thisForm;
        }


        #region 窗体操作

        private void MainForm_Load(object sender, EventArgs e)
        {



            //初始化配置文件
            if (SettingConfig.InitSettingConfig())
            {
                LogTool.AddMahcineLog("初始化配置文件成功");
            }
            else
            {
                LogTool.AddMahcineLog("初始化配置文件失败");
            }
            uiTabControlMenu1.SelectedIndex = 1;
            Task.Delay(100).Wait();
            uiTabControlMenu1_SelectedIndexChanged(null, null);
            Task.Delay(100).Wait();
            //默认设置当前页面为软件主页
            uiTabControlMenu1.SelectedIndex = 0;
            uiTabControlMenu1_SelectedIndexChanged(null, null);

            //绑定委托/事件
            deleteUpdateLogin += UpdataFormStatus;

            //初始化视觉配置数据
            VisionConfig.InitVisionConcig();


            MainForm.GetInstance().BeginInvoke(MainForm.GetInstance().deleteUpdateLogin, false);
            LogTool.AddMahcineLog("程序启动成功");

            //测试
            MainForm.GetInstance().BeginInvoke(MainForm.GetInstance().deleteUpdateLogin, true);
            LogTool.AddMahcineLog("登录成功");

        }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("确定要退出吗？", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                e.Cancel = false;
                try
                {
                    //关闭程序正在使用的资源
                    if (HomePage.GetInstance().MachineStatusBool)
                    {
                        CloseThreadTask();
                    }
                    LogTool.AddMahcineLog("软件关闭", false);
                    ModbusTcpTool.Close(out string mes);
                    LogTool.CloseLog();
                }
                catch (Exception)
                {


                }
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {

        }
        private void LoginBtn_Click(object sender, EventArgs e)
        {
            LoginForm.GetInstance().ShowDialog();
        }


        #endregion
        /// <summary>
        /// 登录按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>



        #region 自定义方法
        /// <summary>
        ///  将TimeSpan格式化为“xx天xx小时xx分钟xx秒”
        /// </summary>
        /// <param name="ts"></param>
        /// <returns></returns>
        private string FormatTimeSpan(TimeSpan ts)
        {
            try
            {
                // 总天数（可能超过30天，不限制）
                int days = (int)ts.TotalDays;
                int hours = ts.Hours;
                int minutes = ts.Minutes;
                int seconds = ts.Seconds;

                // 由于TotalDays取整，可能丢失精度，但显示完整天数、小时、分钟、秒足够了。
                return $"{days}天{hours}小时{minutes}分钟{seconds}秒";
            }
            catch (Exception)
            {

                return "";
            }

        }


        /// <summary>
        /// 更新窗体权限状态
        /// </summary>
        /// <param name="login"></param>
        private void UpdataFormStatus(bool login)
        {
            if (InvokeRequired)
            {
                this.BeginInvoke(new Action<bool>(UpdataFormStatus), login);
                return;
            }

            if (login)
            {

                //uiTabControlMenu1.Enabled = true;
                ((Control)PLC).Enabled = true;
                ((Control)Setting).Enabled = true;
                userInfo.Text = "工程师";
            }
            else
            {
                //uiTabControlMenu1.Enabled = false;

                ((Control)PLC).Enabled = false;
                ((Control)Setting).Enabled = false;
                userInfo.Text = "未登录";
            }
        }

        /// <summary>
        /// 更新指示灯状态
        /// </summary>
        /// <param name="isConnect"></param>
        public void UpdateLightStatus(LightType type, bool isConnect)
        {
            if (InvokeRequired)
            {
                this.BeginInvoke(new Action<LightType, bool>(UpdateLightStatus), type, isConnect);
                return;
            }
            var light = new UILight();
            switch (type)
            {
                case LightType.PLC:
                    light = this.PLCiLight;
                    break;
                case LightType.Card:
                    light = this.CardLight;
                    break;
                default:
                    break;
            }

            light.State = isConnect == true ? UILightState.On : UILightState.Off;
        }
        /// <summary>
        /// 用户点击选项卡时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void uiTabControlMenu1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (uiTabControlMenu1.SelectedIndex == 0)
            {
                HomePage temp = HomePage.GetInstance();
                temp.Parent = Main;
                temp.Dock = DockStyle.Fill;
                temp.Show();
            }
            else if (uiTabControlMenu1.SelectedIndex == 1)
            {
                PlcPage temp = PlcPage.GetInstance();
                temp.Parent = PLC;
                temp.Dock = DockStyle.Fill;
                temp.Show();
            }
            else if (uiTabControlMenu1.SelectedIndex == 2)
            {
                SettingPage temp = SettingPage.GetInstance();
                temp.Parent = Setting;
                temp.Dock = DockStyle.Fill;
                temp.Show();

            }
        }

        /// <summary>
        /// 程序运行定时器
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void uiMillisecondTimer1_Tick(object sender, EventArgs e)
        {
            if (_stopwatch.IsRunning)
            {
                TimeSpan elapsed = _stopwatch.Elapsed;
                // 格式化：xx天xx小时xx分钟xx秒
                string formatted = FormatTimeSpan(elapsed);
                RunTime.Invoke(new Action(() =>
                {
                    RunTime.Text = $"{formatted}";

                }));
            }
        }

        /// <summary>
        /// 初始化后台Task
        /// </summary>
        public void InitalizeTask()
        {
            try
            {

                LogTool.AddMahcineLog("软件开启监听线程");
            }
            catch (Exception ex)
            {
                LogTool.AddMahcineLog($"软件开启监听线程异常{ex.Message}");
            }


        }
        /// <summary>
        /// 关闭后台Task线程
        /// </summary>
        public void CloseThreadTask()
        {
            try
            {
                MainWorkToken?.Cancel();
                MainWorkToken?.Dispose();

                LogTool.AddMahcineLog("软件关闭监听线程");
            }
            catch (Exception ex)
            {

                LogTool.AddMahcineLog($"软件关闭监听线程失败:{ex.Message}");
            }
        }

        /// <summary>
        /// 初始化PLC对象
        /// </summary>
        public void InitalizePlc()
        {
            try
            {
                //初始化PLC
                if (ModbusTcpTool.Init(SettingConfig.PlcFile.GetItemValue("baseType", "IPAddress"), Convert.ToInt32(SettingConfig.PlcFile.GetItemValue("baseType", "PortAddress"))))
                {
                    bool PLCStatus = ModbusTcpTool.Connect(out string str);
                    //更新PLC连接状态指示灯
                    UpdateLightStatus(LightType.PLC, PLCStatus);
                    if (PLCStatus)
                    {
                        LogTool.AddMahcineLog("初始化PLC成功");
                    }
                    else
                    {
                        LogTool.AddMahcineLog("初始化PLC失败");
                    }

                }
            }
            catch (Exception ex)
            {

                LogTool.AddMahcineLog($"初始化PLC失败:{ex.Message}");
            }

        }

        #endregion


        #region 线程
        #endregion

    }



}
