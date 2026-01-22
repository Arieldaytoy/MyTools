namespace MyApps
{
    partial class CollectionOfSmallTools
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CollectionOfSmallTools));
            tableLayoutPanel1 = new TableLayoutPanel();
            Tools_ReName = new Button();
            Tools_GetPath = new Button();
            Tools_OCR = new Button();
            Tools_CaseAbbreviation = new Button();
            Tools_Tran = new Button();
            Tools_To_do = new Button();
            toolStrip1 = new ToolStrip();
            Setting = new ToolStripButton();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            OutTip = new ToolStripStatusLabel();
            toolTip1 = new ToolTip(components);
            toolTip2 = new ToolTip(components);
            tableLayoutPanel1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Controls.Add(Tools_ReName, 0, 1);
            tableLayoutPanel1.Controls.Add(Tools_GetPath, 0, 0);
            tableLayoutPanel1.Controls.Add(Tools_OCR, 2, 0);
            tableLayoutPanel1.Controls.Add(Tools_CaseAbbreviation, 1, 0);
            tableLayoutPanel1.Controls.Add(Tools_Tran, 2, 1);
            tableLayoutPanel1.Controls.Add(Tools_To_do, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 25);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(414, 65);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // Tools_ReName
            // 
            Tools_ReName.AutoSize = true;
            Tools_ReName.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Tools_ReName.Dock = DockStyle.Fill;
            Tools_ReName.Location = new Point(3, 35);
            Tools_ReName.Name = "Tools_ReName";
            Tools_ReName.Size = new Size(132, 27);
            Tools_ReName.TabIndex = 16;
            Tools_ReName.Text = "重命名";
            Tools_ReName.UseVisualStyleBackColor = true;
            // 
            // Tools_GetPath
            // 
            Tools_GetPath.AutoSize = true;
            Tools_GetPath.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Tools_GetPath.Dock = DockStyle.Fill;
            Tools_GetPath.Location = new Point(3, 3);
            Tools_GetPath.Name = "Tools_GetPath";
            Tools_GetPath.Size = new Size(132, 26);
            Tools_GetPath.TabIndex = 8;
            Tools_GetPath.Text = "获得路径";
            Tools_GetPath.UseVisualStyleBackColor = true;
            Tools_GetPath.Click += Tools_GetPath_Click;
            // 
            // Tools_OCR
            // 
            Tools_OCR.AutoSize = true;
            Tools_OCR.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Tools_OCR.Dock = DockStyle.Fill;
            Tools_OCR.Location = new Point(279, 3);
            Tools_OCR.Name = "Tools_OCR";
            Tools_OCR.Size = new Size(132, 26);
            Tools_OCR.TabIndex = 4;
            Tools_OCR.Text = "OCR";
            Tools_OCR.UseVisualStyleBackColor = true;
            Tools_OCR.Click += Tools_OCR_Click;
            // 
            // Tools_CaseAbbreviation
            // 
            Tools_CaseAbbreviation.AutoSize = true;
            Tools_CaseAbbreviation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Tools_CaseAbbreviation.Dock = DockStyle.Fill;
            Tools_CaseAbbreviation.Location = new Point(141, 3);
            Tools_CaseAbbreviation.Name = "Tools_CaseAbbreviation";
            Tools_CaseAbbreviation.Size = new Size(132, 26);
            Tools_CaseAbbreviation.TabIndex = 3;
            Tools_CaseAbbreviation.Text = "大小写";
            Tools_CaseAbbreviation.UseVisualStyleBackColor = true;
            Tools_CaseAbbreviation.Click += Tools_CaseAbbreviation_Click;
            // 
            // Tools_Tran
            // 
            Tools_Tran.AutoSize = true;
            Tools_Tran.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Tools_Tran.Dock = DockStyle.Fill;
            Tools_Tran.Location = new Point(279, 35);
            Tools_Tran.Name = "Tools_Tran";
            Tools_Tran.Size = new Size(132, 27);
            Tools_Tran.TabIndex = 15;
            Tools_Tran.Text = "翻译";
            Tools_Tran.UseVisualStyleBackColor = true;
            Tools_Tran.Click += Tools_Tran_Click;
            // 
            // Tools_To_do
            // 
            Tools_To_do.AutoSize = true;
            Tools_To_do.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Tools_To_do.Dock = DockStyle.Fill;
            Tools_To_do.Location = new Point(141, 35);
            Tools_To_do.Name = "Tools_To_do";
            Tools_To_do.Size = new Size(132, 27);
            Tools_To_do.TabIndex = 14;
            Tools_To_do.Text = "待办事件";
            Tools_To_do.UseVisualStyleBackColor = true;
            Tools_To_do.Click += Tools_To_do_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { Setting });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(414, 25);
            toolStrip1.TabIndex = 3;
            toolStrip1.Text = "toolStrip1";
            // 
            // Setting
            // 
            Setting.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Setting.Image = (Image)resources.GetObject("Setting.Image");
            Setting.ImageTransparentColor = Color.Magenta;
            Setting.Name = "Setting";
            Setting.Size = new Size(23, 22);
            Setting.Text = "设置";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, OutTip });
            statusStrip1.Location = new Point(0, 90);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(414, 22);
            statusStrip1.TabIndex = 4;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(44, 17);
            toolStripStatusLabel1.Text = "说明：";
            // 
            // OutTip
            // 
            OutTip.Name = "OutTip";
            OutTip.Size = new Size(12, 17);
            OutTip.Text = " ";
            // 
            // toolTip2
            // 
            toolTip2.ToolTipTitle = "首字母转换的正则，用来匹配连接符。";
            // 
            // CollectionOfSmallTools
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 112);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(430, 130);
            Name = "CollectionOfSmallTools";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "小工具合集";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TableLayoutPanel tableLayoutPanel1;
        private ToolStrip toolStrip1;
        private ToolStripButton Setting;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolTip toolTip1;
        public ToolStripStatusLabel OutTip;
        private StatusStrip statusStrip1;
        private Button Tools_CaseAbbreviation;
        private Button Tools_OCR;
        private Button Tools_GetPath;
        private ToolTip toolTip2;
        private Button Tools_Tran;
        private Button Tools_To_do;
        private Button Tools_ReName;
    }
}