namespace client
{
    partial class GroupForm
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
            groupBox1 = new GroupBox();
            btnSend = new Button();
            textBoxSend = new TextBox();
            textBlock1 = new ListBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSend);
            groupBox1.Controls.Add(textBoxSend);
            groupBox1.Controls.Add(textBlock1);
            groupBox1.Location = new Point(644, 28);
            groupBox1.Margin = new Padding(5, 4, 5, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5, 4, 5, 4);
            groupBox1.Size = new Size(429, 756);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "聊天大厅";
            // 
            // btnSend
            // 
            btnSend.Location = new Point(345, 696);
            btnSend.Margin = new Padding(5, 4, 5, 4);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(82, 32);
            btnSend.TabIndex = 7;
            btnSend.Text = "发送";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // textBoxSend
            // 
            textBoxSend.Location = new Point(13, 696);
            textBoxSend.Margin = new Padding(5, 4, 5, 4);
            textBoxSend.Name = "textBoxSend";
            textBoxSend.Size = new Size(322, 35);
            textBoxSend.TabIndex = 6;
            // 
            // textBlock1
            // 
            textBlock1.FormattingEnabled = true;
            textBlock1.ItemHeight = 24;
            textBlock1.Location = new Point(13, 36);
            textBlock1.Margin = new Padding(5, 4, 5, 4);
            textBlock1.Name = "textBlock1";
            textBlock1.Size = new Size(438, 652);
            textBlock1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Location = new Point(24, 28);
            flowLayoutPanel1.Margin = new Padding(5, 4, 5, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(610, 756);
            flowLayoutPanel1.TabIndex = 15;
            // 
            // GroupForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1093, 827);
            Controls.Add(groupBox1);
            Controls.Add(flowLayoutPanel1);
            Name = "GroupForm";
            RectColor = Color.DodgerBlue;
            Text = "GroupForm";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnSend;
        private GroupBox groupBox1;
        private static FlowLayoutPanel flowLayoutPanel1;
        private static ListBox textBlock1;
        private static TextBox textBoxSend;
    }
}