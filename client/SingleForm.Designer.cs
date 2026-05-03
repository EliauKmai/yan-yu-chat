namespace client
{
    partial class SingleForm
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
            groupBox2 = new GroupBox();
            xuntapanel = new Panel();
            maskedTextBox1 = new MaskedTextBox();
            mita1 = new RadioButton();
            xuntaqueren = new Button();
            mita2 = new RadioButton();
            kuaisupipei = new Button();
            textBlock2 = new ListBox();
            groupBox3 = new GroupBox();
            btnSendOne = new Button();
            textBox1siliao = new TextBox();
            listBox1 = new ListBox();
            groupBox2.SuspendLayout();
            xuntapanel.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(xuntapanel);
            groupBox2.Controls.Add(kuaisupipei);
            groupBox2.Controls.Add(textBlock2);
            groupBox2.Location = new Point(25, 13);
            groupBox2.Margin = new Padding(5, 4, 5, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(5, 4, 5, 4);
            groupBox2.Size = new Size(337, 781);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "当前在线用户";
            // 
            // xuntapanel
            // 
            xuntapanel.BorderStyle = BorderStyle.FixedSingle;
            xuntapanel.Controls.Add(maskedTextBox1);
            xuntapanel.Controls.Add(mita1);
            xuntapanel.Controls.Add(xuntaqueren);
            xuntapanel.Controls.Add(mita2);
            xuntapanel.Location = new Point(21, 625);
            xuntapanel.Margin = new Padding(5, 4, 5, 4);
            xuntapanel.Name = "xuntapanel";
            xuntapanel.Size = new Size(294, 144);
            xuntapanel.TabIndex = 16;
            xuntapanel.Visible = false;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(164, 140);
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(150, 35);
            maskedTextBox1.TabIndex = 17;
            // 
            // mita1
            // 
            mita1.AutoSize = true;
            mita1.Location = new Point(46, 44);
            mita1.Margin = new Padding(5, 4, 5, 4);
            mita1.Name = "mita1";
            mita1.Size = new Size(83, 28);
            mita1.TabIndex = 14;
            mita1.TabStop = true;
            mita1.Text = "寻她";
            mita1.UseVisualStyleBackColor = true;
            // 
            // xuntaqueren
            // 
            xuntaqueren.Location = new Point(86, 80);
            xuntaqueren.Margin = new Padding(5, 4, 5, 4);
            xuntaqueren.Name = "xuntaqueren";
            xuntaqueren.Size = new Size(118, 32);
            xuntaqueren.TabIndex = 16;
            xuntaqueren.Text = "确认";
            xuntaqueren.UseVisualStyleBackColor = true;
            xuntaqueren.Click += xuntaqueren_Click;
            // 
            // mita2
            // 
            mita2.AutoSize = true;
            mita2.Location = new Point(164, 44);
            mita2.Margin = new Padding(5, 4, 5, 4);
            mita2.Name = "mita2";
            mita2.Size = new Size(83, 28);
            mita2.TabIndex = 15;
            mita2.TabStop = true;
            mita2.Text = "寻他";
            mita2.UseVisualStyleBackColor = true;
            // 
            // kuaisupipei
            // 
            kuaisupipei.Location = new Point(108, 585);
            kuaisupipei.Margin = new Padding(5, 4, 5, 4);
            kuaisupipei.Name = "kuaisupipei";
            kuaisupipei.Size = new Size(118, 32);
            kuaisupipei.TabIndex = 15;
            kuaisupipei.Text = "快速匹配";
            kuaisupipei.UseVisualStyleBackColor = true;
            kuaisupipei.Click += kuaisupipei_Click;
            // 
            // textBlock2
            // 
            textBlock2.FormattingEnabled = true;
            textBlock2.ItemHeight = 24;
            textBlock2.Location = new Point(10, 36);
            textBlock2.Margin = new Padding(5, 4, 5, 4);
            textBlock2.Name = "textBlock2";
            textBlock2.Size = new Size(306, 532);
            textBlock2.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnSendOne);
            groupBox3.Controls.Add(textBox1siliao);
            groupBox3.Controls.Add(listBox1);
            groupBox3.Location = new Point(399, 23);
            groupBox3.Margin = new Padding(5, 4, 5, 4);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(5, 4, 5, 4);
            groupBox3.Size = new Size(662, 781);
            groupBox3.TabIndex = 15;
            groupBox3.TabStop = false;
            groupBox3.Text = "单独聊天";
            // 
            // btnSendOne
            // 
            btnSendOne.Location = new Point(454, 724);
            btnSendOne.Margin = new Padding(5, 4, 5, 4);
            btnSendOne.Name = "btnSendOne";
            btnSendOne.Size = new Size(118, 32);
            btnSendOne.TabIndex = 6;
            btnSendOne.Text = "发送";
            btnSendOne.UseVisualStyleBackColor = true;
            btnSendOne.Click += btnSendOne_Click;
            // 
            // textBox1siliao
            // 
            textBox1siliao.Location = new Point(9, 721);
            textBox1siliao.Margin = new Padding(5, 4, 5, 4);
            textBox1siliao.Name = "textBox1siliao";
            textBox1siliao.Size = new Size(423, 35);
            textBox1siliao.TabIndex = 7;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 24;
            listBox1.Location = new Point(9, 31);
            listBox1.Margin = new Padding(5, 4, 5, 4);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(643, 676);
            listBox1.TabIndex = 0;
            // 
            // SingleForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Thistle;
            ClientSize = new Size(1093, 827);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Name = "SingleForm";
            Text = "SingleForm";
            groupBox2.ResumeLayout(false);
            xuntapanel.ResumeLayout(false);
            xuntapanel.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Button btnSendOne;
        private TextBox textBox1siliao;
        private MaskedTextBox maskedTextBox1;
        private Button xuntaqueren;
        private RadioButton mita2;
        private Button kuaisupipei;
        private static Panel xuntapanel;
        private static RadioButton mita1;
        private static ListBox textBlock2;
        private static ListBox listBox1;
    }
}