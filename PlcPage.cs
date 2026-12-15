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

namespace Vision
{
    public partial class PlcPage : UIPage
    {
        private static PlcPage thisPage;
        public PlcPage()
        {
            InitializeComponent();
            ConnStatusLable.Text = ModbusTcpTool.IsConnected == true ? "已连接" : "未连接";

        }
        public static PlcPage GetInstance(bool active = false)
        {
            if (thisPage == null || thisPage.IsDisposed)
            {
                thisPage = new PlcPage();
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

        private void ConnectBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (ModbusTcpTool.IsConnected)
                {
                    MessageBox.Show("PLC已经连接---");
                }
                else
                {
                    Task.Run(() =>
                    {
                        ModbusTcpTool.Close(out string str);
                        //初始化PLC
                        if (ModbusTcpTool.Init(SettingConfig.PlcFile.GetItemValue("baseType", "IPAddress"), Convert.ToInt32(SettingConfig.PlcFile.GetItemValue("baseType", "PortAddress"))))
                        {
                            bool PLCStatus = ModbusTcpTool.Connect(out string err);
                            MainForm.GetInstance().UpdateLightStatus(EnumHelpTool.LightType.PLC, PLCStatus);
                            this.Invoke(new Action(() =>
                            {
                                ConnStatusLable.Text = ModbusTcpTool.IsConnected == true ? "已连接" : "未连接";
                            }));

                            if (PLCStatus)
                            {
                                LogTool.AddMahcineLog("初始化PLC成功");
                            }
                            else
                            {
                                LogTool.AddMahcineLog("初始化PLC失败");
                            }
                        }
                    });

                }
            }
            catch (Exception ex)
            {


            }

        }

        private void readBoolBtn_Click(object sender, EventArgs e)
        {
            try
            {
                bool[] result = new bool[] { };
                if (ReadLengthTBox.Text.Trim() != "")
                {
                    if (ModbusTcpTool.ReadBools(ReadAddressTBox.Text.Trim(), Convert.ToInt16(ReadLengthTBox.Text.Trim()), out result, out string Err))
                    {
                        string content = "";
                        foreach (bool value in result)
                        {
                            content += value.ToString() + ",";
                        }
                        ReadRTBox.Text = content.Remove(content.Length - 1, 1);
                    }
                }
            }
            catch { }
        }

        private void ReadIntBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int[] result = new int[] { };
                if (ReadLengthTBox.Text.Trim() != "")
                {
                    if (ModbusTcpTool.ReadInts(ReadAddressTBox.Text.Trim(), Convert.ToInt16(ReadLengthTBox.Text.Trim()), out result, out string Err))
                    {
                        string content = "";
                        foreach (int value in result)
                        {
                            content += value.ToString() + ",";
                        }
                        ReadRTBox.Text = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ": " + content.Remove(content.Length - 1, 1);
                    }
                    else
                    {
                        ReadRTBox.Text = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ": " + Err;
                    }
                }
            }
            catch { }
        }

        private void ReadDoubleBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double[] result = new double[] { };
                if (ReadLengthTBox.Text.Trim() != "")
                {
                    if (ModbusTcpTool.ReadDoubles(ReadAddressTBox.Text.Trim(), Convert.ToInt16(ReadLengthTBox.Text.Trim()), out result, out string Err))
                    {
                        string content = "";
                        foreach (double value in result)
                        {
                            content += value.ToString() + ",";
                        }
                        ReadRTBox.Text = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ": " + content.Remove(content.Length - 1, 1);
                    }
                    else
                    {
                        ReadRTBox.Text = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ": " + Err;
                    }
                }
            }
            catch { }
        }

        private void stringBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string result = "";
                if (ReadLengthTBox.Text.Trim() != "")
                {
                    if (ModbusTcpTool.ReadString(ReadAddressTBox.Text.Trim(), (ushort)(Convert.ToInt16(ReadLengthTBox.Text.Trim())), out result, out string msg))
                    {
                        ReadRTBox.Text = result;
                    }
                }
            }
            catch { }
        }

        private void WriteBoolBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string msg;
                if (WriteContentTBox.Text.Trim() != "" && WriteAddressTBox.Text.Trim() != "")
                {
                    string[] chars = WriteContentTBox.Text.Trim().Split(',');
                    bool[] values = new bool[chars.Length];
                    for (int i = 0; i <= chars.Length - 1; i++)
                        values[i] = Convert.ToBoolean(chars[i]);
                    ModbusTcpTool.WriteBools(WriteAddressTBox.Text.Trim(), values, out msg);
                    WriteRTBox.Text = msg;
                }
            }
            catch { }
        }

        private void WriteIntBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string msg;
                if (WriteContentTBox.Text.Trim() != "" && WriteAddressTBox.Text.Trim() != "")
                {
                    string[] chars = WriteContentTBox.Text.Trim().Split(',');
                    int[] values = new int[chars.Length];
                    for (int i = 0; i <= chars.Length - 1; i++)
                        values[i] = Convert.ToInt32(chars[i]);
                    ModbusTcpTool.WriteInts(WriteAddressTBox.Text.Trim(), values, out msg);
                    WriteRTBox.Text = msg;
                }
            }
            catch { }
        }

        private void WriteStringBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string msg;
                if (WriteContentTBox.Text.Trim() != "" && WriteAddressTBox.Text.Trim() != "")
                {
                    string values = WriteContentTBox.Text.Trim();

                    ModbusTcpTool.WriteString(WriteAddressTBox.Text.Trim(), values, out msg);
                    WriteRTBox.Text = msg;
                }
            }
            catch { }
        }
    }
}
