
namespace Vision
{
    partial class SettingPage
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("PLC 配置");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("MES TestSetting");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("MES配置", new System.Windows.Forms.TreeNode[] {
            treeNode2});
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("基础配置");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("视觉配置");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("X轴");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Y轴");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("R轴");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Z轴");
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("轴点位配置", new System.Windows.Forms.TreeNode[] {
            treeNode6,
            treeNode7,
            treeNode8,
            treeNode9});
            this.uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            this.uiTableLayoutPanel2 = new Sunny.UI.UITableLayoutPanel();
            this.LoadConfigBtn = new Sunny.UI.UIButton();
            this.uiTreeView1 = new Sunny.UI.UITreeView();
            this.Panel1 = new Sunny.UI.UIPanel();
            this.uiTableLayoutPanel1.SuspendLayout();
            this.uiTableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiTableLayoutPanel1
            // 
            this.uiTableLayoutPanel1.ColumnCount = 2;
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.17496F));
            this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 82.82504F));
            this.uiTableLayoutPanel1.Controls.Add(this.uiTableLayoutPanel2, 0, 0);
            this.uiTableLayoutPanel1.Controls.Add(this.Panel1, 1, 0);
            this.uiTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            this.uiTableLayoutPanel1.RowCount = 1;
            this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel1.Size = new System.Drawing.Size(1521, 954);
            this.uiTableLayoutPanel1.Style = Sunny.UI.UIStyle.Custom;
            this.uiTableLayoutPanel1.TabIndex = 1;
            this.uiTableLayoutPanel1.TagString = null;
            // 
            // uiTableLayoutPanel2
            // 
            this.uiTableLayoutPanel2.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.uiTableLayoutPanel2.ColumnCount = 1;
            this.uiTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel2.Controls.Add(this.LoadConfigBtn, 0, 1);
            this.uiTableLayoutPanel2.Controls.Add(this.uiTreeView1, 0, 0);
            this.uiTableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.uiTableLayoutPanel2.Name = "uiTableLayoutPanel2";
            this.uiTableLayoutPanel2.RowCount = 2;
            this.uiTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 92.65906F));
            this.uiTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.340946F));
            this.uiTableLayoutPanel2.Size = new System.Drawing.Size(255, 948);
            this.uiTableLayoutPanel2.Style = Sunny.UI.UIStyle.Custom;
            this.uiTableLayoutPanel2.TabIndex = 2;
            this.uiTableLayoutPanel2.TagString = null;
            // 
            // LoadConfigBtn
            // 
            this.LoadConfigBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LoadConfigBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoadConfigBtn.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LoadConfigBtn.Location = new System.Drawing.Point(4, 880);
            this.LoadConfigBtn.MinimumSize = new System.Drawing.Size(1, 1);
            this.LoadConfigBtn.Name = "LoadConfigBtn";
            this.LoadConfigBtn.Radius = 20;
            this.LoadConfigBtn.RectColor = System.Drawing.Color.White;
            this.LoadConfigBtn.Size = new System.Drawing.Size(247, 64);
            this.LoadConfigBtn.Style = Sunny.UI.UIStyle.Custom;
            this.LoadConfigBtn.StyleCustomMode = true;
            this.LoadConfigBtn.TabIndex = 11;
            this.LoadConfigBtn.Text = "导入配置";
            this.LoadConfigBtn.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LoadConfigBtn.Click += new System.EventHandler(this.LoadConfigBtn_Click);
            // 
            // uiTreeView1
            // 
            this.uiTreeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTreeView1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(48)))));
            this.uiTreeView1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.uiTreeView1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiTreeView1.ForeColor = System.Drawing.Color.White;
            this.uiTreeView1.LabelEdit = true;
            this.uiTreeView1.Location = new System.Drawing.Point(5, 6);
            this.uiTreeView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiTreeView1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiTreeView1.Name = "uiTreeView1";
            treeNode1.Name = "PLC Config";
            treeNode1.Text = "PLC 配置";
            treeNode2.Name = "MES TestSetting";
            treeNode2.Text = "MES TestSetting";
            treeNode3.Name = "MES Config";
            treeNode3.Text = "MES配置";
            treeNode4.Name = "Base Config";
            treeNode4.Text = "基础配置";
            treeNode5.Name = "Vision Config";
            treeNode5.Text = "视觉配置";
            treeNode6.Name = "AxisX Config";
            treeNode6.Text = "X轴";
            treeNode7.Name = "AxisY Config";
            treeNode7.Text = "Y轴";
            treeNode8.Name = "AxisR Config";
            treeNode8.Text = "R轴";
            treeNode9.Name = "AxisZ Config";
            treeNode9.Text = "Z轴";
            treeNode10.Name = "Axis Config";
            treeNode10.Text = "轴点位配置";
            this.uiTreeView1.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode3,
            treeNode4,
            treeNode5,
            treeNode10});
            this.uiTreeView1.ScrollBarStyleInherited = false;
            this.uiTreeView1.ShowText = false;
            this.uiTreeView1.Size = new System.Drawing.Size(245, 865);
            this.uiTreeView1.Style = Sunny.UI.UIStyle.Custom;
            this.uiTreeView1.StyleCustomMode = true;
            this.uiTreeView1.TabIndex = 10;
            this.uiTreeView1.Text = "uiTreeView1";
            this.uiTreeView1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Panel1
            // 
            this.Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Panel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(48)))));
            this.Panel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.Panel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Panel1.ForeColor = System.Drawing.Color.White;
            this.Panel1.Location = new System.Drawing.Point(265, 5);
            this.Panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Panel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(1252, 944);
            this.Panel1.Style = Sunny.UI.UIStyle.Custom;
            this.Panel1.StyleCustomMode = true;
            this.Panel1.TabIndex = 1;
            this.Panel1.Text = null;
            this.Panel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.Panel1.Click += new System.EventHandler(this.LoadConfigBtn_Click);
            // 
            // SettingPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(1521, 954);
            this.Controls.Add(this.uiTableLayoutPanel1);
            this.Name = "SettingPage";
            this.Style = Sunny.UI.UIStyle.Custom;
            this.Text = "SettingPage";
            this.uiTableLayoutPanel1.ResumeLayout(false);
            this.uiTableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private Sunny.UI.UIPanel Panel1;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel2;
        private Sunny.UI.UITreeView uiTreeView1;
        private Sunny.UI.UIButton LoadConfigBtn;
    }
}