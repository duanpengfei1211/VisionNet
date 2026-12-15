
namespace Vision
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.PassWord = new Sunny.UI.UITextBox();
            this.LoOutBtn = new Sunny.UI.UISymbolButton();
            this.LoginBtn = new Sunny.UI.UISymbolButton();
            this.LoginResult = new Sunny.UI.UILabel();
            this.UserInfo = new Sunny.UI.UIComboBox();
            this.SuspendLayout();
            // 
            // uiLabel1
            // 
            this.uiLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.White;
            this.uiLabel1.Location = new System.Drawing.Point(70, 84);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(66, 30);
            this.uiLabel1.Style = Sunny.UI.UIStyle.Custom;
            this.uiLabel1.StyleCustomMode = true;
            this.uiLabel1.TabIndex = 1;
            this.uiLabel1.Text = "用户:";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel2
            // 
            this.uiLabel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.uiLabel2.Font = new System.Drawing.Font("微软雅黑", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.White;
            this.uiLabel2.Location = new System.Drawing.Point(74, 135);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(66, 30);
            this.uiLabel2.Style = Sunny.UI.UIStyle.Custom;
            this.uiLabel2.StyleCustomMode = true;
            this.uiLabel2.TabIndex = 3;
            this.uiLabel2.Text = "密码:";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PassWord
            // 
            this.PassWord.ButtonSymbol = 61761;
            this.PassWord.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.PassWord.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.PassWord.Location = new System.Drawing.Point(164, 136);
            this.PassWord.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.PassWord.Maximum = 2147483647D;
            this.PassWord.Minimum = -2147483648D;
            this.PassWord.MinimumSize = new System.Drawing.Size(1, 16);
            this.PassWord.Name = "PassWord";
            this.PassWord.Size = new System.Drawing.Size(233, 29);
            this.PassWord.Style = Sunny.UI.UIStyle.Custom;
            this.PassWord.TabIndex = 4;
            this.PassWord.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LoOutBtn
            // 
            this.LoOutBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LoOutBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LoOutBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(103)))));
            this.LoOutBtn.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LoOutBtn.Location = new System.Drawing.Point(304, 235);
            this.LoOutBtn.MinimumSize = new System.Drawing.Size(1, 1);
            this.LoOutBtn.Name = "LoOutBtn";
            this.LoOutBtn.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(103)))));
            this.LoOutBtn.Size = new System.Drawing.Size(93, 35);
            this.LoOutBtn.Style = Sunny.UI.UIStyle.Custom;
            this.LoOutBtn.Symbol = 61453;
            this.LoOutBtn.TabIndex = 8;
            this.LoOutBtn.Text = "注销";
            this.LoOutBtn.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LoOutBtn.Click += new System.EventHandler(this.CanelBtn_Click);
            // 
            // LoginBtn
            // 
            this.LoginBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LoginBtn.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LoginBtn.Location = new System.Drawing.Point(75, 235);
            this.LoginBtn.MinimumSize = new System.Drawing.Size(1, 1);
            this.LoginBtn.Name = "LoginBtn";
            this.LoginBtn.Size = new System.Drawing.Size(93, 35);
            this.LoginBtn.Style = Sunny.UI.UIStyle.Custom;
            this.LoginBtn.TabIndex = 7;
            this.LoginBtn.Text = "登录";
            this.LoginBtn.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LoginBtn.Click += new System.EventHandler(this.LoginBtn_Click);
            // 
            // LoginResult
            // 
            this.LoginResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.LoginResult.Font = new System.Drawing.Font("微软雅黑", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LoginResult.ForeColor = System.Drawing.Color.White;
            this.LoginResult.Location = new System.Drawing.Point(159, 191);
            this.LoginResult.Name = "LoginResult";
            this.LoginResult.Size = new System.Drawing.Size(238, 30);
            this.LoginResult.Style = Sunny.UI.UIStyle.Custom;
            this.LoginResult.StyleCustomMode = true;
            this.LoginResult.TabIndex = 9;
            this.LoginResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // UserInfo
            // 
            this.UserInfo.DataSource = null;
            this.UserInfo.FillColor = System.Drawing.Color.White;
            this.UserInfo.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.UserInfo.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.UserInfo.Items.AddRange(new object[] {
            "工程师"});
            this.UserInfo.Location = new System.Drawing.Point(164, 84);
            this.UserInfo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.UserInfo.MinimumSize = new System.Drawing.Size(63, 0);
            this.UserInfo.Name = "UserInfo";
            this.UserInfo.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.UserInfo.Size = new System.Drawing.Size(233, 29);
            this.UserInfo.Style = Sunny.UI.UIStyle.Custom;
            this.UserInfo.TabIndex = 10;
            this.UserInfo.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.ClientSize = new System.Drawing.Size(463, 300);
            this.Controls.Add(this.UserInfo);
            this.Controls.Add(this.LoginResult);
            this.Controls.Add(this.LoOutBtn);
            this.Controls.Add(this.LoginBtn);
            this.Controls.Add(this.PassWord);
            this.Controls.Add(this.uiLabel2);
            this.Controls.Add(this.uiLabel1);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ForeColor = System.Drawing.Color.White;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.Style = Sunny.UI.UIStyle.Custom;
            this.StyleCustomMode = true;
            this.Text = "系统登录";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.ResumeLayout(false);

        }

        #endregion
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UITextBox PassWord;
        private Sunny.UI.UISymbolButton LoOutBtn;
        private Sunny.UI.UISymbolButton LoginBtn;
        private Sunny.UI.UILabel LoginResult;
        private Sunny.UI.UIComboBox UserInfo;
    }
}