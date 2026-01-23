namespace MyApps
{
    partial class Tran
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Tran));
            tableLayoutPanel1 = new TableLayoutPanel();
            CurLang = new ComboBox();
            CurText = new RichTextBox();
            LangChg = new Button();
            TagLang = new ComboBox();
            TranText = new RichTextBox();
            toolStrip1 = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            TranEngine = new ToolStripComboBox();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripLabel2 = new ToolStripLabel();
            API_AppID = new ToolStripTextBox();
            toolStripLabel3 = new ToolStripLabel();
            API_SecretID = new ToolStripTextBox();
            toolStripLabel4 = new ToolStripLabel();
            API_SecretKey = new ToolStripTextBox();
            SaveAPI = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            tableLayoutPanel1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(CurLang, 0, 0);
            tableLayoutPanel1.Controls.Add(CurText, 0, 1);
            tableLayoutPanel1.Controls.Add(LangChg, 1, 0);
            tableLayoutPanel1.Controls.Add(TagLang, 3, 0);
            tableLayoutPanel1.Controls.Add(TranText, 2, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 25);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(994, 358);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // CurLang
            // 
            CurLang.Dock = DockStyle.Fill;
            CurLang.FormattingEnabled = true;
            CurLang.Location = new Point(3, 3);
            CurLang.Name = "CurLang";
            CurLang.Size = new Size(476, 25);
            CurLang.TabIndex = 0;
            // 
            // CurText
            // 
            tableLayoutPanel1.SetColumnSpan(CurText, 2);
            CurText.Dock = DockStyle.Fill;
            CurText.Location = new Point(3, 33);
            CurText.Name = "CurText";
            CurText.Size = new Size(491, 322);
            CurText.TabIndex = 2;
            CurText.Text = "";
            CurText.TextChanged += CurText_TextChanged;
            // 
            // LangChg
            // 
            LangChg.BackgroundImage = (Image)resources.GetObject("LangChg.BackgroundImage");
            LangChg.BackgroundImageLayout = ImageLayout.Zoom;
            tableLayoutPanel1.SetColumnSpan(LangChg, 2);
            LangChg.Dock = DockStyle.Fill;
            LangChg.Location = new Point(485, 3);
            LangChg.Name = "LangChg";
            LangChg.Size = new Size(24, 24);
            LangChg.TabIndex = 4;
            LangChg.UseVisualStyleBackColor = true;
            LangChg.Click += LangChg_Click;
            // 
            // TagLang
            // 
            TagLang.Dock = DockStyle.Fill;
            TagLang.FormattingEnabled = true;
            TagLang.Location = new Point(515, 3);
            TagLang.Name = "TagLang";
            TagLang.Size = new Size(476, 25);
            TagLang.TabIndex = 1;
            // 
            // TranText
            // 
            tableLayoutPanel1.SetColumnSpan(TranText, 2);
            TranText.Dock = DockStyle.Fill;
            TranText.Location = new Point(500, 33);
            TranText.Name = "TranText";
            TranText.Size = new Size(491, 322);
            TranText.TabIndex = 3;
            TranText.Text = "";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripLabel1, TranEngine, toolStripSeparator2, toolStripLabel2, API_AppID, toolStripLabel3, API_SecretID, toolStripLabel4, API_SecretKey, SaveAPI, toolStripSeparator3 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(994, 25);
            toolStrip1.TabIndex = 3;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(56, 22);
            toolStripLabel1.Text = "翻译引擎";
            toolStripLabel1.Click += toolStripLabel1_Click;
            // 
            // TranEngine
            // 
            TranEngine.Items.AddRange(new object[] { "字典-中英", "百度", "腾讯", "阿里", "有道" });
            TranEngine.Name = "TranEngine";
            TranEngine.Size = new Size(75, 25);
            TranEngine.Text = "字典-中英";
            TranEngine.SelectedIndexChanged += TranEngine_SelectedIndexChanged;
            TranEngine.Click += TranEngine_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 25);
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(45, 22);
            toolStripLabel2.Text = "AppID";
            // 
            // API_AppID
            // 
            API_AppID.Name = "API_AppID";
            API_AppID.Size = new Size(100, 25);
            // 
            // toolStripLabel3
            // 
            toolStripLabel3.Name = "toolStripLabel3";
            toolStripLabel3.Size = new Size(57, 22);
            toolStripLabel3.Text = "SecretID";
            // 
            // API_SecretID
            // 
            API_SecretID.Name = "API_SecretID";
            API_SecretID.Size = new Size(100, 25);
            // 
            // toolStripLabel4
            // 
            toolStripLabel4.Name = "toolStripLabel4";
            toolStripLabel4.Size = new Size(65, 22);
            toolStripLabel4.Text = "SecretKey";
            // 
            // API_SecretKey
            // 
            API_SecretKey.Name = "API_SecretKey";
            API_SecretKey.Size = new Size(100, 25);
            // 
            // SaveAPI
            // 
            SaveAPI.DisplayStyle = ToolStripItemDisplayStyle.Image;
            SaveAPI.Image = (Image)resources.GetObject("SaveAPI.Image");
            SaveAPI.ImageTransparentColor = Color.Magenta;
            SaveAPI.Name = "SaveAPI";
            SaveAPI.Size = new Size(23, 22);
            SaveAPI.Text = "保存";
            SaveAPI.Click += SaveAPI_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 25);
            // 
            // Tran
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(994, 383);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(toolStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Tran";
            Text = "翻译";
            Load += Tools_Tran_Load;
            tableLayoutPanel1.ResumeLayout(false);
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox CurLang;
        private ComboBox TagLang;
        private RichTextBox CurText;
        private RichTextBox TranText;
        private Button LangChg;
        
        private ToolStrip toolStrip1;
        private ToolStripLabel toolStripLabel1;
        private ToolStripComboBox TranEngine;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripLabel toolStripLabel2;
        private ToolStripTextBox API_AppID;
        private ToolStripLabel toolStripLabel3;
        private ToolStripTextBox API_SecretID;
        private ToolStripButton SaveAPI;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripLabel toolStripLabel4;
        private ToolStripTextBox API_SecretKey;
    }
}