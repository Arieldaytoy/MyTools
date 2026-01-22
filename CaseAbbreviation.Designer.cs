namespace MyApps
{
    partial class CaseAbbreviation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CaseAbbreviation));
            BeforeConversion = new TextBox();
            AfterConversion = new TextBox();
            UpperCase = new RadioButton();
            LowerCase = new RadioButton();
            FirstUpperCase = new RadioButton();
            LinkText = new TextBox();
            toolTip1 = new ToolTip(components);
            SuspendLayout();
            // 
            // BeforeConversion
            // 
            BeforeConversion.Location = new Point(11, 14);
            BeforeConversion.Multiline = true;
            BeforeConversion.Name = "BeforeConversion";
            BeforeConversion.PlaceholderText = "在这里输入要转换的内容";
            BeforeConversion.Size = new Size(420, 100);
            BeforeConversion.TabIndex = 0;
            BeforeConversion.TextChanged += Conversion_Changed;
            BeforeConversion.KeyDown += BeforeConversion_KeyDown;
            // 
            // AfterConversion
            // 
            AfterConversion.Location = new Point(10, 147);
            AfterConversion.Multiline = true;
            AfterConversion.Name = "AfterConversion";
            AfterConversion.PlaceholderText = "转换后的内容";
            AfterConversion.Size = new Size(420, 100);
            AfterConversion.TabIndex = 1;
            AfterConversion.GotFocus += Conversion_Changed;
            // 
            // UpperCase
            // 
            UpperCase.AutoSize = true;
            UpperCase.Checked = true;
            UpperCase.Location = new Point(11, 120);
            UpperCase.Name = "UpperCase";
            UpperCase.Size = new Size(74, 21);
            UpperCase.TabIndex = 2;
            UpperCase.TabStop = true;
            UpperCase.Text = "转为大写";
            UpperCase.UseVisualStyleBackColor = true;
            UpperCase.CheckedChanged += Conversion_Changed;
            // 
            // LowerCase
            // 
            LowerCase.AutoSize = true;
            LowerCase.Location = new Point(91, 120);
            LowerCase.Name = "LowerCase";
            LowerCase.Size = new Size(74, 21);
            LowerCase.TabIndex = 3;
            LowerCase.Text = "转为小写";
            LowerCase.UseVisualStyleBackColor = true;
            LowerCase.CheckedChanged += Conversion_Changed;
            // 
            // FirstUpperCase
            // 
            FirstUpperCase.AutoSize = true;
            FirstUpperCase.Location = new Point(171, 120);
            FirstUpperCase.Name = "FirstUpperCase";
            FirstUpperCase.Size = new Size(86, 21);
            FirstUpperCase.TabIndex = 4;
            FirstUpperCase.Text = "首字母大写";
            FirstUpperCase.UseVisualStyleBackColor = true;
            FirstUpperCase.CheckedChanged += Conversion_Changed;
            // 
            // LinkText
            // 
            LinkText.Location = new Point(263, 119);
            LinkText.Name = "LinkText";
            LinkText.PlaceholderText = "首字母转换的正则";
            LinkText.Size = new Size(167, 23);
            LinkText.TabIndex = 5;
            LinkText.Text = "(?<=\\b|_)[\\w]";
            toolTip1.SetToolTip(LinkText, "空格和_连接的首字母大写的正则：(?<=\\b|_)[\\w]");
            // 
            // toolTip1
            // 
            toolTip1.ToolTipTitle = "首字母转换的正则，用来匹配连接符。";
            // 
            // CaseAbbreviation
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 261);
            Controls.Add(LinkText);
            Controls.Add(FirstUpperCase);
            Controls.Add(LowerCase);
            Controls.Add(UpperCase);
            Controls.Add(AfterConversion);
            Controls.Add(BeforeConversion);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimumSize = new Size(460, 300);
            Name = "CaseAbbreviation";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "转换为大/小写";
            Load += CaseAbbreviation_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox BeforeConversion;
        private TextBox AfterConversion;
        private RadioButton UpperCase;
        private RadioButton LowerCase;
        private RadioButton FirstUpperCase;
        private TextBox LinkText;
        private ToolTip toolTip1;
    }
}