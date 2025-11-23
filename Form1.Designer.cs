namespace test
{
    partial class Form1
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
            button1 = new Button();
            label1 = new Label();
            textBoxUrl = new TextBox();
            label2 = new Label();
            numericUpDownConcurrent = new NumericUpDown();
            label3 = new Label();
            numericUpDownRequests = new NumericUpDown();
            textBoxResult = new TextBox();
            label4 = new Label();
            label5 = new Label();
            comboBoxMethod = new ComboBox();
            label6 = new Label();
            comboBoxUA = new ComboBox();
            label7 = new Label();
            textBoxCustomUA = new TextBox();
            label8 = new Label();
            textBoxPostData = new TextBox();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownConcurrent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRequests).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.Location = new Point(668, 240);
            button1.Name = "button1";
            button1.Size = new Size(120, 35);
            button1.TabIndex = 9;
            button1.Text = "开始测试";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(35, 17);
            label1.TabIndex = 1;
            label1.Text = "URL:";
            // 
            // textBoxUrl
            // 
            textBoxUrl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxUrl.Location = new Point(53, 12);
            textBoxUrl.Name = "textBoxUrl";
            textBoxUrl.Size = new Size(735, 23);
            textBoxUrl.TabIndex = 2;
            textBoxUrl.Text = "https://suapi.net/api/phone/getArea?&phone={randphone}";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 50);
            label2.Name = "label2";
            label2.Size = new Size(59, 17);
            label2.TabIndex = 3;
            label2.Text = "并发数:";
            // 
            // numericUpDownConcurrent
            // 
            numericUpDownConcurrent.Location = new Point(77, 48);
            numericUpDownConcurrent.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownConcurrent.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownConcurrent.Name = "numericUpDownConcurrent";
            numericUpDownConcurrent.Size = new Size(100, 23);
            numericUpDownConcurrent.TabIndex = 4;
            numericUpDownConcurrent.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(200, 50);
            label3.Name = "label3";
            label3.Size = new Size(71, 17);
            label3.TabIndex = 5;
            label3.Text = "总请求数:";
            // 
            // numericUpDownRequests
            // 
            numericUpDownRequests.Location = new Point(277, 48);
            numericUpDownRequests.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownRequests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownRequests.Name = "numericUpDownRequests";
            numericUpDownRequests.Size = new Size(100, 23);
            numericUpDownRequests.TabIndex = 6;
            numericUpDownRequests.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // textBoxResult
            // 
            textBoxResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxResult.Location = new Point(12, 315);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(776, 223);
            textBoxResult.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 295);
            label4.Name = "label4";
            label4.Size = new Size(59, 17);
            label4.TabIndex = 8;
            label4.Text = "测试结果:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(400, 50);
            label5.Name = "label5";
            label5.Size = new Size(71, 17);
            label5.TabIndex = 10;
            label5.Text = "请求方法:";
            // 
            // comboBoxMethod
            // 
            comboBoxMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxMethod.FormattingEnabled = true;
            comboBoxMethod.Items.AddRange(new object[] { "GET", "POST" });
            comboBoxMethod.Location = new Point(477, 48);
            comboBoxMethod.Name = "comboBoxMethod";
            comboBoxMethod.Size = new Size(100, 23);
            comboBoxMethod.TabIndex = 11;
            comboBoxMethod.SelectedIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 85);
            label6.Name = "label6";
            label6.Size = new Size(71, 17);
            label6.TabIndex = 12;
            label6.Text = "User-Agent:";
            // 
            // comboBoxUA
            // 
            comboBoxUA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxUA.FormattingEnabled = true;
            comboBoxUA.Location = new Point(89, 83);
            comboBoxUA.Name = "comboBoxUA";
            comboBoxUA.Size = new Size(150, 23);
            comboBoxUA.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 120);
            label7.Name = "label7";
            label7.Size = new Size(83, 17);
            label7.TabIndex = 14;
            label7.Text = "自定义UA:";
            // 
            // textBoxCustomUA
            // 
            textBoxCustomUA.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxCustomUA.Location = new Point(101, 118);
            textBoxCustomUA.Name = "textBoxCustomUA";
            textBoxCustomUA.Size = new Size(687, 23);
            textBoxCustomUA.TabIndex = 15;
            textBoxCustomUA.Text = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 155);
            label8.Name = "label8";
            label8.Size = new Size(59, 17);
            label8.TabIndex = 16;
            label8.Text = "POST数据:";
            // 
            // textBoxPostData
            // 
            textBoxPostData.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxPostData.Enabled = false;
            textBoxPostData.Location = new Point(77, 153);
            textBoxPostData.Multiline = true;
            textBoxPostData.Name = "textBoxPostData";
            textBoxPostData.ScrollBars = ScrollBars.Vertical;
            textBoxPostData.Size = new Size(711, 60);
            textBoxPostData.TabIndex = 17;
            textBoxPostData.Text = "key1=value1&key2=value2";
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label9.AutoSize = false;
            label9.ForeColor = SystemColors.GrayText;
            label9.Location = new Point(12, 220);
            label9.Name = "label9";
            label9.Size = new Size(776, 17);
            label9.TabIndex = 18;
            label9.Text = "支持的变量: {randphone} {timestamp} {timestampms} {datetime} {date} {time} {random} {uuid} {randstr:length} {random:min:max}";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 550);
            MinimumSize = new Size(600, 400);
            Controls.Add(label9);
            Controls.Add(textBoxPostData);
            Controls.Add(label8);
            Controls.Add(textBoxCustomUA);
            Controls.Add(label7);
            Controls.Add(comboBoxUA);
            Controls.Add(label6);
            Controls.Add(comboBoxMethod);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBoxResult);
            Controls.Add(numericUpDownRequests);
            Controls.Add(label3);
            Controls.Add(numericUpDownConcurrent);
            Controls.Add(label2);
            Controls.Add(textBoxUrl);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "HTTP并发测试工具";
            ((System.ComponentModel.ISupportInitialize)numericUpDownConcurrent).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private TextBox textBoxUrl;
        private Label label2;
        private NumericUpDown numericUpDownConcurrent;
        private Label label3;
        private NumericUpDown numericUpDownRequests;
        private TextBox textBoxResult;
        private Label label4;
        private Label label5;
        private ComboBox comboBoxMethod;
        private Label label6;
        private ComboBox comboBoxUA;
        private Label label7;
        private TextBox textBoxCustomUA;
        private Label label8;
        private TextBox textBoxPostData;
        private Label label9;
    }
}
