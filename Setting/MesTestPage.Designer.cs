namespace Vision.Setting
{
    partial class MesTestPage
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
            this.uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.CompareDataBtn = new Sunny.UI.UIButton();
            this.GetMachineDataBtn = new Sunny.UI.UIButton();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.ParentNode = new Sunny.UI.UIComboBox();
            this.ChirdrenNode = new Sunny.UI.UIComboBox();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.ValueText = new Sunny.UI.UITextBox();
            this.uiButton1 = new Sunny.UI.UIButton();
            this.uiTableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiTableLayoutPanel1
            // 
            this.uiTableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(48)))));
            this.uiTableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.uiTableLayoutPanel1.ColumnCount = 2;
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.uiTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            this.uiTableLayoutPanel1.RowCount = 2;
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55.99343F));
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44.00657F));
            this.uiTableLayoutPanel1.Size = new System.Drawing.Size(660, 610);
            this.uiTableLayoutPanel1.TabIndex = 5;
            this.uiTableLayoutPanel1.TagString = null;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.uiButton1);
            this.groupBox1.Controls.Add(this.ValueText);
            this.groupBox1.Controls.Add(this.uiLabel3);
            this.groupBox1.Controls.Add(this.ChirdrenNode);
            this.groupBox1.Controls.Add(this.ParentNode);
            this.groupBox1.Controls.Add(this.uiLabel2);
            this.groupBox1.Controls.Add(this.uiLabel1);
            this.groupBox1.Controls.Add(this.CompareDataBtn);
            this.groupBox1.Controls.Add(this.GetMachineDataBtn);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(322, 333);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "下发接口测试";
            // 
            // CompareDataBtn
            // 
            this.CompareDataBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CompareDataBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CompareDataBtn.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.CompareDataBtn.Location = new System.Drawing.Point(25, 295);
            this.CompareDataBtn.MinimumSize = new System.Drawing.Size(1, 1);
            this.CompareDataBtn.Name = "CompareDataBtn";
            this.CompareDataBtn.Radius = 20;
            this.CompareDataBtn.RectColor = System.Drawing.Color.White;
            this.CompareDataBtn.Size = new System.Drawing.Size(272, 25);
            this.CompareDataBtn.Style = Sunny.UI.UIStyle.Custom;
            this.CompareDataBtn.StyleCustomMode = true;
            this.CompareDataBtn.TabIndex = 16;
            this.CompareDataBtn.Text = "参数对比";
            this.CompareDataBtn.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.CompareDataBtn.Click += new System.EventHandler(this.CompareDataBtn_Click);
            // 
            // GetMachineDataBtn
            // 
            this.GetMachineDataBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GetMachineDataBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.GetMachineDataBtn.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.GetMachineDataBtn.Location = new System.Drawing.Point(25, 250);
            this.GetMachineDataBtn.MinimumSize = new System.Drawing.Size(1, 1);
            this.GetMachineDataBtn.Name = "GetMachineDataBtn";
            this.GetMachineDataBtn.Radius = 20;
            this.GetMachineDataBtn.RectColor = System.Drawing.Color.White;
            this.GetMachineDataBtn.Size = new System.Drawing.Size(272, 25);
            this.GetMachineDataBtn.Style = Sunny.UI.UIStyle.Custom;
            this.GetMachineDataBtn.StyleCustomMode = true;
            this.GetMachineDataBtn.TabIndex = 15;
            this.GetMachineDataBtn.Text = "手动获取设备参数";
            this.GetMachineDataBtn.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.GetMachineDataBtn.Click += new System.EventHandler(this.GetMachineDataBtn_Click);
            // 
            // uiLabel1
            // 
            this.uiLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.uiLabel1.AutoSize = true;
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.White;
            this.uiLabel1.Location = new System.Drawing.Point(20, 42);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(112, 26);
            this.uiLabel1.Style = Sunny.UI.UIStyle.Custom;
            this.uiLabel1.StyleCustomMode = true;
            this.uiLabel1.TabIndex = 17;
            this.uiLabel1.Text = "上下限类型:";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel2
            // 
            this.uiLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.uiLabel2.AutoSize = true;
            this.uiLabel2.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.White;
            this.uiLabel2.Location = new System.Drawing.Point(20, 98);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(93, 26);
            this.uiLabel2.Style = Sunny.UI.UIStyle.Custom;
            this.uiLabel2.StyleCustomMode = true;
            this.uiLabel2.TabIndex = 18;
            this.uiLabel2.Text = "修改对象:";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ParentNode
            // 
            this.ParentNode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ParentNode.DataSource = null;
            this.ParentNode.FillColor = System.Drawing.Color.White;
            this.ParentNode.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.ParentNode.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ParentNode.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.ParentNode.Items.AddRange(new object[] {
            "铆压深度基准值",
            "铆压基准值"});
            this.ParentNode.Location = new System.Drawing.Point(139, 42);
            this.ParentNode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ParentNode.MinimumSize = new System.Drawing.Size(63, 0);
            this.ParentNode.Name = "ParentNode";
            this.ParentNode.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.ParentNode.Size = new System.Drawing.Size(158, 26);
            this.ParentNode.Style = Sunny.UI.UIStyle.Custom;
            this.ParentNode.TabIndex = 19;
            this.ParentNode.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ChirdrenNode
            // 
            this.ChirdrenNode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ChirdrenNode.DataSource = null;
            this.ChirdrenNode.FillColor = System.Drawing.Color.White;
            this.ChirdrenNode.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.ChirdrenNode.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ChirdrenNode.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.ChirdrenNode.Items.AddRange(new object[] {
            "max_value",
            "min_value",
            "value"});
            this.ChirdrenNode.Location = new System.Drawing.Point(139, 98);
            this.ChirdrenNode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ChirdrenNode.MinimumSize = new System.Drawing.Size(63, 0);
            this.ChirdrenNode.Name = "ChirdrenNode";
            this.ChirdrenNode.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.ChirdrenNode.Size = new System.Drawing.Size(158, 26);
            this.ChirdrenNode.Style = Sunny.UI.UIStyle.Custom;
            this.ChirdrenNode.TabIndex = 20;
            this.ChirdrenNode.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel3
            // 
            this.uiLabel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.uiLabel3.AutoSize = true;
            this.uiLabel3.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.White;
            this.uiLabel3.Location = new System.Drawing.Point(20, 157);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(93, 26);
            this.uiLabel3.Style = Sunny.UI.UIStyle.Custom;
            this.uiLabel3.StyleCustomMode = true;
            this.uiLabel3.TabIndex = 21;
            this.uiLabel3.Text = "修改数据:";
            this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ValueText
            // 
            this.ValueText.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ValueText.ButtonSymbol = 61761;
            this.ValueText.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ValueText.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.ValueText.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ValueText.Location = new System.Drawing.Point(139, 157);
            this.ValueText.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ValueText.Maximum = 2147483647D;
            this.ValueText.Minimum = -2147483648D;
            this.ValueText.MinimumSize = new System.Drawing.Size(1, 16);
            this.ValueText.Name = "ValueText";
            this.ValueText.Size = new System.Drawing.Size(158, 26);
            this.ValueText.Style = Sunny.UI.UIStyle.Custom;
            this.ValueText.TabIndex = 22;
            this.ValueText.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiButton1
            // 
            this.uiButton1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uiButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiButton1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton1.Location = new System.Drawing.Point(25, 204);
            this.uiButton1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiButton1.Name = "uiButton1";
            this.uiButton1.Radius = 20;
            this.uiButton1.RectColor = System.Drawing.Color.White;
            this.uiButton1.Size = new System.Drawing.Size(272, 25);
            this.uiButton1.Style = Sunny.UI.UIStyle.Custom;
            this.uiButton1.StyleCustomMode = true;
            this.uiButton1.TabIndex = 23;
            this.uiButton1.Text = "修改";
            this.uiButton1.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton1.Click += new System.EventHandler(this.uiButton1_Click);
            // 
            // MesTestPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, 610);
            this.Controls.Add(this.uiTableLayoutPanel1);
            this.Name = "MesTestPage";
            this.Text = "MesTestPage";
            this.uiTableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private Sunny.UI.UIButton CompareDataBtn;
        private Sunny.UI.UIButton GetMachineDataBtn;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UIComboBox ParentNode;
        private Sunny.UI.UIComboBox ChirdrenNode;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UITextBox ValueText;
        private Sunny.UI.UIButton uiButton1;
    }
}