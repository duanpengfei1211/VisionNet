using Vision.Tool;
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

namespace Vision.Setting
{
    public partial class MesTestPage : UIPage
    {
        public static MesTestPage thisPage;
        public MesTestPage()
        {
            InitializeComponent();
        }
        public static MesTestPage GetInstance(bool active = false)
        {
            if (thisPage == null || thisPage.IsDisposed)
            {
                thisPage = new MesTestPage();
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

        private void uiButton1_Click(object sender, EventArgs e)
        {
            try
            {
                ////测试
                //if (string.IsNullOrWhiteSpace(ParentNode.SelectedItem.ToString()) || string.IsNullOrWhiteSpace(ChirdrenNode.SelectedItem.ToString()) || string.IsNullOrWhiteSpace(ValueText.Text))
                //{
                //    return;
                //}
                //FileTool.UpdateMaxValue(ParentNode.SelectedItem.ToString(), ChirdrenNode.SelectedItem.ToString(), ValueText.Text);
                //PlcAddressMap.GetInstance(true);
                //LogTool.AddMahcineLog($"手动修改成功:[上下限类型:{ParentNode.SelectedItem.ToString()},被修改对象:{ChirdrenNode.SelectedItem.ToString()}新值:{ValueText.Text}]");
            }
            catch (Exception)
            {

            }
        }

        private void GetMachineDataBtn_Click(object sender, EventArgs e)
        {
            try
            {
                //MesTool.GetMachineDataByMesAsync(true);
            }
            catch (Exception)
            {


            }

        }

        private async void CompareDataBtn_Click(object sender, EventArgs e)
        {
            try
            {
                //Dictionary<string, PlcParamMap> data = PlcAddressMap.GetInstance().errorConfigMap;
                //bool result = await MesTool.GetMachineDataByMesAsync();
                //if (result)
                //{
                //    MesTool.CompareDataMethod(data, MesTool.MachineDateMap);
                //}


            }
            catch (Exception ex)
            {


            }
        }
    }
}
