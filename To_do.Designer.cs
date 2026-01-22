namespace MyApps
{
    partial class To_do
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            label5 = new Label();
            button1 = new Button();
            groupBox3 = new GroupBox();
            textBox1 = new TextBox();
            groupBox4 = new GroupBox();
            button2 = new Button();
            textBox2 = new TextBox();
            ListViewTasks = new ListView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label1.Location = new Point(13, 14);
            label1.Name = "label1";
            label1.Size = new Size(96, 28);
            label1.TabIndex = 0;
            label1.Text = "我的待办";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(13, 45);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(370, 54);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(236, 19);
            label4.Name = "label4";
            label4.Size = new Size(56, 17);
            label4.TabIndex = 2;
            label4.Text = "待完成：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(115, 19);
            label3.Name = "label3";
            label3.Size = new Size(56, 17);
            label3.TabIndex = 1;
            label3.Text = "已完成：";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 19);
            label2.Name = "label2";
            label2.Size = new Size(44, 17);
            label2.TabIndex = 0;
            label2.Text = "总计：";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(button1);
            groupBox2.Location = new Point(13, 105);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(370, 58);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 21);
            label5.Name = "label5";
            label5.Size = new Size(95, 17);
            label5.TabIndex = 1;
            label5.Text = "记得喝水哦~~~";
            // 
            // button1
            // 
            button1.AutoSize = true;
            button1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button1.Location = new Point(298, 16);
            button1.Name = "button1";
            button1.Size = new Size(66, 27);
            button1.TabIndex = 0;
            button1.Text = "开启提醒";
            button1.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBox1);
            groupBox3.Location = new Point(13, 169);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(370, 60);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(7, 22);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "搜索待办关键词";
            textBox1.Size = new Size(357, 23);
            textBox1.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(button2);
            groupBox4.Controls.Add(textBox2);
            groupBox4.Location = new Point(13, 235);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(370, 60);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            // 
            // button2
            // 
            button2.AutoSize = true;
            button2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button2.Location = new Point(322, 20);
            button2.Name = "button2";
            button2.Size = new Size(42, 27);
            button2.TabIndex = 1;
            button2.Text = "新增";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(7, 22);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "输入待办内容";
            textBox2.Size = new Size(309, 23);
            textBox2.TabIndex = 0;
            // 
            // ListViewTasks
            // 
            ListViewTasks.CheckBoxes = true;
            ListViewTasks.LabelEdit = true;
            ListViewTasks.Location = new Point(13, 301);
            ListViewTasks.Name = "ListViewTasks";
            ListViewTasks.Size = new Size(370, 346);
            ListViewTasks.TabIndex = 5;
            ListViewTasks.UseCompatibleStateImageBehavior = false;
            ListViewTasks.View = View.Details;
            // 
            // To_do
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(397, 661);
            Controls.Add(ListViewTasks);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "To_do";
            Text = "待办";
            Load += To_do_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private GroupBox groupBox2;
        private Button button1;
        private Label label5;
        private GroupBox groupBox3;
        private TextBox textBox1;
        private GroupBox groupBox4;
        private Button button2;
        private TextBox textBox2;
        private ListView ListViewTasks;
    }
}