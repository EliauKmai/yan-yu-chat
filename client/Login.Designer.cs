namespace client
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            groupBox1 = new GroupBox();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            login_name = new TextBox();
            login_age = new TextBox();
            login_signature = new TextBox();
            pic_show_login = new PictureBox();
            pnlBtm.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic_show_login).BeginInit();
            SuspendLayout();
            // 
            // pnlBtm
            // 
            pnlBtm.Location = new Point(1, 592);
            pnlBtm.Size = new Size(933, 55);
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(805, 12);
            // 
            // btnOK
            // 
            btnOK.Location = new Point(690, 12);
            btnOK.Click += btnOK_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("宋体", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(255, 255, 192);
            label1.Location = new Point(169, 90);
            label1.Name = "label1";
            label1.Size = new Size(99, 28);
            label1.TabIndex = 2;
            label1.Text = "昵称：";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("宋体", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.FromArgb(255, 255, 192);
            label2.Location = new Point(169, 156);
            label2.Name = "label2";
            label2.Size = new Size(99, 28);
            label2.TabIndex = 3;
            label2.Text = "性别：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("宋体", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.FromArgb(255, 255, 192);
            label3.Location = new Point(169, 252);
            label3.Name = "label3";
            label3.Size = new Size(99, 28);
            label3.TabIndex = 4;
            label3.Text = "年龄：";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("宋体", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.FromArgb(255, 255, 192);
            label4.Location = new Point(169, 393);
            label4.Name = "label4";
            label4.Size = new Size(99, 28);
            label4.TabIndex = 5;
            label4.Text = "头像：";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("宋体", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label5.ForeColor = Color.FromArgb(255, 255, 192);
            label5.Location = new Point(96, 517);
            label5.Name = "label5";
            label5.Size = new Size(157, 28);
            label5.TabIndex = 6;
            label5.Text = "个性签名：";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Location = new Point(259, 124);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(217, 72);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("宋体", 12F, FontStyle.Bold, GraphicsUnit.Point);
            radioButton2.Location = new Point(118, 34);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(60, 28);
            radioButton2.TabIndex = 1;
            radioButton2.TabStop = true;
            radioButton2.Text = "女";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("宋体", 12F, FontStyle.Bold, GraphicsUnit.Point);
            radioButton1.Location = new Point(27, 34);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(60, 28);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "男";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // login_name
            // 
            login_name.Location = new Point(259, 83);
            login_name.Name = "login_name";
            login_name.Size = new Size(375, 35);
            login_name.TabIndex = 8;
            // 
            // login_age
            // 
            login_age.Location = new Point(259, 245);
            login_age.Name = "login_age";
            login_age.Size = new Size(87, 35);
            login_age.TabIndex = 9;
            // 
            // login_signature
            // 
            login_signature.Location = new Point(259, 517);
            login_signature.Name = "login_signature";
            login_signature.Size = new Size(459, 35);
            login_signature.TabIndex = 10;
            // 
            // pic_show_login
            // 
            pic_show_login.BorderStyle = BorderStyle.FixedSingle;
            pic_show_login.Image = (Image)resources.GetObject("pic_show_login.Image");
            pic_show_login.Location = new Point(259, 313);
            pic_show_login.Margin = new Padding(5, 4, 5, 4);
            pic_show_login.Name = "pic_show_login";
            pic_show_login.Size = new Size(203, 181);
            pic_show_login.SizeMode = PictureBoxSizeMode.StretchImage;
            pic_show_login.TabIndex = 12;
            pic_show_login.TabStop = false;
            pic_show_login.Click += pic_show_Click;
            // 
            // Login
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(935, 650);
            Controls.Add(pic_show_login);
            Controls.Add(login_signature);
            Controls.Add(login_age);
            Controls.Add(login_name);
            Controls.Add(groupBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Login";
            Text = "Login";
            Controls.SetChildIndex(pnlBtm, 0);
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(label2, 0);
            Controls.SetChildIndex(label3, 0);
            Controls.SetChildIndex(label4, 0);
            Controls.SetChildIndex(label5, 0);
            Controls.SetChildIndex(groupBox1, 0);
            Controls.SetChildIndex(login_name, 0);
            Controls.SetChildIndex(login_age, 0);
            Controls.SetChildIndex(login_signature, 0);
            Controls.SetChildIndex(pic_show_login, 0);
            pnlBtm.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pic_show_login).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private GroupBox groupBox1;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private TextBox login_name;
        private TextBox login_age;
        private TextBox login_signature;
        private PictureBox pic_show_login;
    }
}
