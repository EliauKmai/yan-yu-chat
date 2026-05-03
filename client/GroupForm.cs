using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace client
{
    public partial class GroupForm : UIPage
    {
        public GroupForm()
        {
            InitializeComponent();
        }

        /// <summary>大厅发送</summary>
        public static void btnSend_Click(object sender, EventArgs e)
        {
            if (textBoxSend.Text.ToString().Trim().Equals(""))
                MessageBox.Show("不能发送空白信息");
            else
            {
                ThreadClientWindow.SendMessage("Talk," + textBoxSend.Text);//格式：Talk,对话信息
                textBoxSend.Clear();
            }
        }

        public static void AddInfo(string format, params object[] args)//群聊
        {
            //textBlock1.Items.Add(string.Format(format, args) + "\n");
            textBlock1.Items.Add(string.Format(format, args) + "\n");
        }

        public static void Clear()//清空用户列表
        {
            flowLayoutPanel1.Controls.Clear();
        }


        /// <summary>向面板中添加用户框框</summary>
        public static void newpanel(Panel thispanel, ClientUsers cu)
        {
            thispanel = new Panel();
            PictureBox picturebox = new PictureBox();
            Label label = new Label();

            thispanel.BorderStyle = BorderStyle.FixedSingle;
            thispanel.Controls.Add(label);
            thispanel.Controls.Add(picturebox);
            thispanel.Location = new Point(59, 35);
            thispanel.Size = new Size(140, 210);
            thispanel.TabIndex = 12;

            picturebox.BorderStyle = BorderStyle.FixedSingle;
            picturebox.Location = new Point(24, 15);
            picturebox.Image = Image.FromFile(cu.photo);//头像
            picturebox.Size = new Size(90, 90);
            picturebox.SizeMode = PictureBoxSizeMode.StretchImage;
            picturebox.TabIndex = 10;
            picturebox.TabStop = false;

            label.Location = new Point(3, 108);
            label.Size = new Size(132, 90);
            label.TabIndex = 15;
            label.Text = cu.name + "\n" + cu.gender + "\n" + cu.age + "\n" + cu.signature;//介绍
            label.TextAlign = ContentAlignment.MiddleCenter;

            if (flowLayoutPanel1.InvokeRequired)
            {
                //委托解决“在某个线程上创建的控件不能成为在另一个线程上创建的控件的父级”问题
                flowLayoutPanel1.Invoke(new MethodInvoker(delegate
                {
                    flowLayoutPanel1.Controls.Add(thispanel);
                }));
            }
            else
            {
                flowLayoutPanel1.Controls.Add(thispanel);
            }

        }



    }
}
