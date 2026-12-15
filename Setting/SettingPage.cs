using Vision.Setting;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision
{
    public partial class SettingPage : UIPage
    {
        private static SettingPage thisPage;
        public SettingPage()
        {
            InitializeComponent();
        }
        public static SettingPage GetInstance(bool active = false)
        {
            if (thisPage == null || thisPage.IsDisposed)
            {
                thisPage = new SettingPage();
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
        /// <summary>
        /// 导入配置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LoadConfigBtn_Click(object sender, EventArgs e)
        {

            //清空子页面内容
            Panel1.Controls.Clear();
            if (uiTreeView1.SelectedNode == null)
            {
                return;
            }

            if (uiTreeView1.SelectedNode.Name == "PLC Config")
            {
                var temp = new BaseSettiingPage("PlcConfig", "baseType");
                temp.Parent = Panel1;
                temp.Dock = DockStyle.Fill;
                temp.Show();
            }
            else if (uiTreeView1.SelectedNode.Name == "MES Config")
            {
                var temp = new BaseSettiingPage("MesConfig", "baseType");
                temp.Parent = Panel1;
                temp.Dock = DockStyle.Fill;
                temp.Show();
            }
            else if (uiTreeView1.SelectedNode.Name == "Base Config")
            {
                var temp = new BaseSettiingPage("BaseInfoConfig", "baseType");
                temp.Parent = Panel1;
                temp.Dock = DockStyle.Fill;
                temp.Show();
            }
            else if (uiTreeView1.SelectedNode.Name == "Vision Config")
            {
                VisionSetting temp =VisionSetting.GetInstance();
                temp.Parent = Panel1;
                temp.Dock = DockStyle.Fill;
                temp.Show();
            }
            else if (uiTreeView1.SelectedNode.Name == "Axis Config")
            {
                var temp = new BaseSettiingPage("BasePointInfoConfig", "BasePointType");
                temp.Parent = Panel1;
                temp.Dock = DockStyle.Fill;
                temp.Show();
            }
            else if (uiTreeView1.SelectedNode.Name == "AxisX Config")
            {
                var temp = new BaseSettiingPage("BaseAxisInfoConfig", "baseXAxisType");
                temp.Parent = Panel1;
                temp.Dock = DockStyle.Fill;
                temp.Show();
            }
            else if (uiTreeView1.SelectedNode.Name == "AxisY Config")
            {
                var temp = new BaseSettiingPage("BaseAxisInfoConfig", "baseYAxisType");
                temp.Parent = Panel1;
                temp.Dock = DockStyle.Fill;
                temp.Show();
            }
            else if (uiTreeView1.SelectedNode.Name == "AxisR Config")
            {
                var temp = new BaseSettiingPage("BaseAxisInfoConfig", "baseRAxisType");
                temp.Parent = Panel1;
                temp.Dock = DockStyle.Fill;
                temp.Show();
            }
            else if (uiTreeView1.SelectedNode.Name == "AxisZ Config")
            {
                var temp = new BaseSettiingPage("BaseAxisInfoConfig", "baseZAxisType");
                temp.Parent = Panel1;
                temp.Dock = DockStyle.Fill;
                temp.Show();
            }
        }
    }
}
