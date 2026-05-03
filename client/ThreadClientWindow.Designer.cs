namespace client
{
    partial class ThreadClientWindow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ThreadClientWindow));
            nicheng = new Label();
            pic_show = new PictureBox();
            uiCalendar1 = new Sunny.UI.UICalendar();
            Header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic_show).BeginInit();
            SuspendLayout();
            // 
            // Aside
            // 
            Aside.BackColor = Color.LightGray;
            Aside.HoverColor = Color.Black;
            Aside.LineColor = Color.Black;
            Aside.Location = new Point(0, 215);
            Aside.MenuStyle = Sunny.UI.UIMenuStyle.Custom;
            Aside.Size = new Size(294, 827);
            // 
            // Header
            // 
            Header.Controls.Add(uiCalendar1);
            Header.Controls.Add(pic_show);
            Header.Controls.Add(nicheng);
            Header.Size = new Size(1387, 180);
            // 
            // nicheng
            // 
            nicheng.AutoSize = true;
            nicheng.Location = new Point(37, 17);
            nicheng.Margin = new Padding(5, 0, 5, 0);
            nicheng.Name = "nicheng";
            nicheng.Size = new Size(58, 24);
            nicheng.TabIndex = 1;
            nicheng.Text = "昵称";
            // 
            // pic_show
            // 
            pic_show.BorderStyle = BorderStyle.FixedSingle;
            pic_show.Image = (Image)resources.GetObject("pic_show.Image");
            pic_show.Location = new Point(233, 17);
            pic_show.Margin = new Padding(5, 4, 5, 4);
            pic_show.Name = "pic_show";
            pic_show.Size = new Size(157, 156);
            pic_show.SizeMode = PictureBoxSizeMode.StretchImage;
            pic_show.TabIndex = 8;
            pic_show.TabStop = false;
            // 
            // uiCalendar1
            // 
            uiCalendar1.Date = new DateTime(2024, 6, 5, 0, 0, 0, 0);
            uiCalendar1.FillColor = Color.White;
            uiCalendar1.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point);
            uiCalendar1.Location = new Point(928, 0);
            uiCalendar1.MinimumSize = new Size(240, 180);
            uiCalendar1.Name = "uiCalendar1";
            uiCalendar1.PrimaryColor = Color.FromArgb(80, 160, 255);
            uiCalendar1.Size = new Size(456, 180);
            uiCalendar1.TabIndex = 9;
            uiCalendar1.Text = "uiCalendar1";
            uiCalendar1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // ThreadClientWindow
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1387, 1042);
            Name = "ThreadClientWindow";
            Text = "客户端";
            ZoomScaleRect = new Rectangle(22, 22, 877, 622);
            FormClosing += ThreadClientWindow_FormClosing;
            Header.ResumeLayout(false);
            Header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pic_show).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pic_show;
        private Label nicheng;
        private Sunny.UI.UICalendar uiCalendar1;
    }
}