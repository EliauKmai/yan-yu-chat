using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace client
{
    public partial class SingleForm : UIPage
    {

        public SingleForm()
        {
            InitializeComponent();
        }

        /// <summary>私聊发送</summary>
        private void btnSendOne_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1siliao.Text.ToString().Trim().Equals(""))
                    MessageBox.Show("不能发送空白信息。");
                else
                {
                    string thisUser = "Talkto," + textBlock2.SelectedItem.ToString().Trim() + "," + textBox1siliao.Text;
                    textBox1siliao.Clear();
                    string[] split = thisUser.Split(',');
                    AddInfosiliao("你对 " + split[1] + " 私聊说：" + split[2]);
                    ThreadClientWindow.SendMessage(thisUser);
                }
            }
            catch
            {
                MessageBox.Show("请选中发送对象。");
            }

        }

        public static void AddInfosiliao(string format, params object[] args)//私聊
        {
            //this.listBox1.Items.Add(string.Format(format, args) + "\n");
            listBox1.Items.Add(string.Format(format, args) + "\n");
        }

        public static void AddInfoNow(string format, params object[] args)//当前在线用户
        {
            textBlock2.Items.Add(string.Format(format, args) + "\n");
        }

        public static void Clear()//清空用户列表
        {
            textBlock2.Items.Clear();
        }


        /// <summary>快速匹配</summary>
        public static void kuaisupipei_Click(object sender, EventArgs e)
        {
            xuntapanel.Visible = true;
            mita1.Checked = true;
        }

        /// <summary>选择想要匹配的用户的性别</summary>
        private void xuntaqueren_Click(object sender, EventArgs e)
        {

            string? xuntagender;//匹配性别
            string? maxusername = "";//匹配成功的用户name
            double maxscore = 0;//最大匹配得分

            if (mita1.Checked)
                xuntagender = "男";
            else
                xuntagender = "女";

            //ThreadClientWindow.xuntaqueren_Click(xuntagender, maxusername, maxscore);
            maxusername  = ThreadClientWindow.xuntaqueren_Click(xuntagender, maxusername, maxscore);

            xuntapanel.Visible = false;

            if (maxusername.Equals(""))
                MessageBox.Show("          暂无合适用户匹配" + maxusername, "匹配失败");
            else
                MessageBox.Show("匹配用户为:" + maxusername, "匹配成功");
        }

        /// <summary>快速匹配算法</summary>
        /*public double Algorithm(ClientUsers alcu, string xuntagender)
        {
            return ThreadClientWindow.Algorithm(alcu, xuntagender);
        }*/

    }
}
