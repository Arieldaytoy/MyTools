namespace MyApps
{
    partial class GetPath
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GetPath));
            FileName = new Label();
            FilePath = new TextBox();
            AutoCopy = new CheckBox();
            toolTip1 = new ToolTip(components);
            SuspendLayout();
            // 
            // FileName
            // 
            FileName.AutoSize = true;
            FileName.Location = new Point(15, 22);
            FileName.Name = "FileName";
            FileName.Size = new Size(44, 17);
            FileName.TabIndex = 0;
            FileName.Text = "文件名";
            // 
            // FilePath
            // 
            FilePath.AllowDrop = true;
            FilePath.Location = new Point(65, 19);
            FilePath.Name = "FilePath";
            FilePath.PlaceholderText = "拖拽文件夹或文件到此处";
            FilePath.Size = new Size(343, 23);
            FilePath.TabIndex = 1;
            FilePath.DragDrop += FilePath_DragDrop;
            FilePath.DragEnter += FilePath_DragEnter;
            // 
            // AutoCopy
            // 
            AutoCopy.AutoSize = true;
            AutoCopy.Location = new Point(414, 24);
            AutoCopy.Name = "AutoCopy";
            AutoCopy.Size = new Size(15, 14);
            AutoCopy.TabIndex = 2;
            AutoCopy.UseVisualStyleBackColor = true;
            AutoCopy.CheckedChanged += AutoCopy_CheckedChanged;
            // 
            // toolTip1
            // 
            toolTip1.ToolTipTitle = "勾选，自动复制路径";
            // 
            // GetPath
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 61);
            Controls.Add(AutoCopy);
            Controls.Add(FilePath);
            Controls.Add(FileName);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(460, 100);
            MinimumSize = new Size(460, 100);
            Name = "GetPath";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "获得路径";
            Load += GetPath_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label FileName;
        private TextBox FilePath;
        private CheckBox AutoCopy;
        private ToolTip toolTip1;
    }
}
