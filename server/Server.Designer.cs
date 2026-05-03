namespace server
{
    partial class Server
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
            groupBox1 = new GroupBox();
            button1 = new Button();
            UserlistBox = new ListBox();
            label1 = new Label();
            UserMessageBox = new ListBox();
            btnStart = new Button();
            btnStop = new Button();
            uiWaitingBar1 = new Sunny.UI.UIWaitingBar();
            Footer.SuspendLayout();
            Header.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // Footer
            // 
            Footer.Controls.Add(btnStop);
            Footer.Controls.Add(btnStart);
            Footer.Controls.Add(UserMessageBox);
            Footer.Location = new Point(0, 92);
            Footer.Size = new Size(1419, 674);
            // 
            // Header
            // 
            Header.Controls.Add(uiWaitingBar1);
            Header.Controls.Add(label1);
            Header.Location = new Point(264, 35);
            Header.Size = new Size(1155, 57);
            // 
            // Aside
            // 
            Aside.Size = new Size(264, 57);
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(UserlistBox);
            groupBox1.Font = new Font("宋体", 14F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox1.Location = new Point(0, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(264, 731);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "用户列表";
            // 
            // button1
            // 
            button1.BackColor = Color.LightCoral;
            button1.Font = new Font("宋体", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button1.Location = new Point(45, 659);
            button1.Name = "button1";
            button1.Size = new Size(170, 54);
            button1.TabIndex = 1;
            button1.Text = "强制下线";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // UserlistBox
            // 
            UserlistBox.Font = new Font("宋体", 14F, FontStyle.Regular, GraphicsUnit.Point);
            UserlistBox.FormattingEnabled = true;
            UserlistBox.ItemHeight = 28;
            UserlistBox.Location = new Point(6, 38);
            UserlistBox.Name = "UserlistBox";
            UserlistBox.Size = new Size(252, 592);
            UserlistBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("宋体", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(25, 23);
            label1.Name = "label1";
            label1.Size = new Size(186, 28);
            label1.TabIndex = 0;
            label1.Text = "用户信息监听";
            // 
            // UserMessageBox
            // 
            UserMessageBox.FormattingEnabled = true;
            UserMessageBox.ItemHeight = 24;
            UserMessageBox.Location = new Point(270, 3);
            UserMessageBox.Name = "UserMessageBox";
            UserMessageBox.Size = new Size(1133, 580);
            UserMessageBox.TabIndex = 0;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.DarkSeaGreen;
            btnStart.Font = new Font("宋体", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnStart.Location = new Point(439, 601);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(267, 62);
            btnStart.TabIndex = 2;
            btnStart.Text = "开始监听";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.FromArgb(255, 224, 192);
            btnStop.Font = new Font("宋体", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnStop.Location = new Point(888, 600);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(306, 64);
            btnStop.TabIndex = 3;
            btnStop.Text = "停止监听";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // uiWaitingBar1
            // 
            uiWaitingBar1.FillColor = Color.FromArgb(243, 249, 255);
            uiWaitingBar1.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point);
            uiWaitingBar1.ForeColor = Color.FromArgb(80, 160, 255);
            uiWaitingBar1.Location = new Point(217, 7);
            uiWaitingBar1.MinimumSize = new Size(70, 23);
            uiWaitingBar1.Name = "uiWaitingBar1";
            uiWaitingBar1.Size = new Size(922, 44);
            uiWaitingBar1.TabIndex = 4;
            uiWaitingBar1.Text = "uiWaitingBar1";
            // 
            // Server
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1419, 766);
            Controls.Add(groupBox1);
            Name = "Server";
            Text = "服务端";
            ZoomScaleRect = new Rectangle(22, 22, 1419, 766);
            FormClosing += FormServer_FormClosing;
            Controls.SetChildIndex(Footer, 0);
            Controls.SetChildIndex(Aside, 0);
            Controls.SetChildIndex(Header, 0);
            Controls.SetChildIndex(groupBox1, 0);
            Footer.ResumeLayout(false);
            Header.ResumeLayout(false);
            Header.PerformLayout();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button button1;
        //private ListBox UserlistBox;
        public ListBox UserlistBox;
        private Label label1;
        private Button btnStart;
        private Button btnStop;
        private Sunny.UI.UIWaitingBar uiWaitingBar1;
        private static ListBox UserMessageBox;
    }
}
