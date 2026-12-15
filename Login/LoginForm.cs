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
    public partial class LoginForm : UIForm
    {
        public static bool isLogin = false;
        public static LoginForm thisForm;
        public LoginForm()
        {
            InitializeComponent();
            LoginResult.Text = "";
            PassWord.Text = "";
        }
        public static LoginForm GetInstance(bool active = false)
        {
            if (thisForm == null || thisForm.IsDisposed)
            {
                thisForm = new LoginForm();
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
            thisForm.PassWord.Text = "";
            thisForm.LoginResult.Text = "";

            return thisForm;
        }

        private void CanelBtn_Click(object sender, EventArgs e)
        {
            if (!isLogin)
            {
                //ShowErrorTip("注销失败，尚未登录");
                return;
            }
            this.Invoke(new Action(() =>
            {
                thisForm.PassWord.Text = "";
                thisForm.LoginResult.Text = "";
                isLogin = false;
                // ShowSuccessTip("注销成功");
                MainForm.GetInstance().BeginInvoke(MainForm.GetInstance().deleteUpdateLogin, false);
                LogTool.AddMahcineLog("注销成功");
                this.Close();
            }));

        }



        private bool Login(string passWord)
        {
            try
            {
                if (UserInfo.SelectedItem.ToString() == "工程师" && passWord == "123456")
                {
                    return true;
                }
                return false;


            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if (!Login(PassWord.Text.Trim()))
            {
                LoginResult.Invoke(new Action(() =>
                {
                    LoginResult.Text = "密码/用户错误！";
                    LoginResult.ForeColor = Color.OrangeRed;
                }));
                MainForm.GetInstance().BeginInvoke(MainForm.GetInstance().deleteUpdateLogin, false);
                //ShowErrorTip("登录失败");
                LogTool.AddMahcineLog("登录失败");
                isLogin = false;
            }
            else
            {
                MainForm.GetInstance().BeginInvoke(MainForm.GetInstance().deleteUpdateLogin, true);
                //ShowSuccessTip("登录成功");
                LogTool.AddMahcineLog("登录成功");
                isLogin = true;
                this.Close();
            }
        }
    }
}
