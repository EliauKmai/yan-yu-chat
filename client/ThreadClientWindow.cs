using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace client
{
    public partial class ThreadClientWindow : UIHeaderAsideMainFrame
    {
        private bool isExit = false;
        private TcpClient? client;
        private static BinaryReader? br;
        private static BinaryWriter? bw;
        private string? remoteHost;
        private int remotePort = 51888;
        string? thisusername;
        public static  ClientUsers cu;
        public Panel[] panels = new Panel[100];
        int panelcet = 0;
        public static ClientUsers[] cus = new ClientUsers[100];
        public static int cucet = 0;

        public ThreadClientWindow(ClientUsers cus)
        {
            InitializeComponent();

            //设置关联
            Aside.TabControl = MainTabControl;

            //增加单聊和聊天大厅页面到Main
            AddPage(new GroupForm(), 1001);
            AddPage(new SingleForm(), 1002);

            //设置Header节点索引
            Aside.CreateNode("聊天大厅", 1001);
            Aside.CreateNode("通讯录", 1002);

            //显示默认界面
            Aside.SelectFirst();

            remoteHost = Dns.GetHostName();
            cu = new ClientUsers(cus);
            //cu = cu; 

            try
            {
                Login1();
            }
            catch (Exception ex) 
            { 
                MessageBox.Show(ex.Message+"--loginError");
            }
                        
            
        }

        /// <summary>用户退出登录 </summary>
        private void ThreadClientWindow_FormClosing(object? sender, CancelEventArgs e)
        {
            if (client != null)
            {
                SendMessage("Logout," + cu.name);//格式：Logout,用户名
                isExit = true;
                br.Close();
                bw.Close();
                client.Close();
            }
        }

        /// <summary>初始化用户主页（考虑添加时间、天气）</summary>
        private void Login1()//初始化
        {
            try
            {
                client = new TcpClient();
                client.Connect(remoteHost, remotePort);
                //client = new TcpClient(remoteHost, remotePort);
                AddInfo("与服务端连接成功");
            }
            catch
            {
                AddInfo("与服务端连接失败");
                return;
            }
            NetworkStream networkStream = client.GetStream();
            br = new BinaryReader(networkStream);
            bw = new BinaryWriter(networkStream);
            SendMessage("Login," + cu.name + "," + cu.gender + "," + cu.age + "," + cu.photo + "," + cu.signature);//格式：Login,用户名
            Thread threadReceive = new Thread(ReceiveData);
            threadReceive.IsBackground = true;
            threadReceive.Start();
            string nichengtext = "你好，" + cu.name + "!";
            //MessageBox.Show("Login," + cu.name + "," + cu.gender + "," + cu.age + "," + cu.photo + "," + cu.signature);
            nicheng.Text = nichengtext;
            pic_show.Image = Image.FromFile(cu.photo);
        }

        /// <summary>客户端聊天和在线用户信息添加</summary>
        private void AddInfo(string format, params object[] args)//群聊
        {
            //GroupForm.textBlock1.Items.Add(string.Format(format, args) + "\n");
            GroupForm.AddInfo (string.Format(format, args) );
        }
        private void AddInfosiliao(string format, params object[] args)//私聊
        {
            //SingleForm.listBox1.Items.Add(string.Format(format, args) + "\n");
            SingleForm.AddInfosiliao(string.Format(format, args) + "\n");
        }
        private void AddInfoNow(string format, params object[] args)//当前在线用户
        {
            //SingleForm.textBlock2.Items.Add(string.Format(format, args) + "\n");
            SingleForm.AddInfoNow(string.Format(format, args) + "\n");
        }


        /// <summary>客户端接收并处理服务端发送过来的信息</summary>
        private void ReceiveData()
        {
            string? receiveString = null;
            while (isExit == false)
            {
                try
                {
                    receiveString = br.ReadString();
                    string[] split = receiveString.Split(',');

                    if (split[0] == "now0")//更新当前在线用户列表信息
                    {
                        SingleForm.Clear();
                        GroupForm.Clear();
                        panelcet = 0;//面板计数器
                        cucet = 0;//用户计数器

                        try
                        {
                            int a = int.Parse(split[1]);
                            for (int i = 0; i < a; i++)
                            {
                                int k = i * 5;//索引偏移量k,每个用户的信息由5个部分组成（用户名、性别、年龄、照片路径、个性签名）
                                cus[cucet] = new ClientUsers(split[k + 2], split[k + 3], split[k + 4], split[k + 5], split[k + 6]);
                                AddInfoNow(cus[cucet].name);
                                newpanel(panels[panelcet++], cus[cucet++]);
                            }
                        }
                        catch (Exception e)
                        {
                            MessageBox.Show(e.Message);
                        }

                    }
                    else if (split[0] == "TalkOne")//更新私聊界面信息
                    {
                        AddInfosiliao(receiveString.Remove(0, 8));
                    }
                    else//更新聊天大厅界面信息
                    {
                        AddInfo(receiveString);
                    }
                }
                catch
                {
                    if (isExit == false) AddInfo("与服务器失去联系。");
                    break;
                }

                if (receiveString.Equals("TalkOne,您被强制下机！"))
                {
                    MessageBox.Show("          您被强制下机！", "用户" + cu.name);
                    this.Close();
                }

            }
        }

        /// <summary>向服务器端发送信息</summary>
        public static void SendMessage(string message)
        {
            try
            {
                //将字符串写入网络流，此方法会自动附加字符串长度前缀
                bw.Write(message);
                bw.Flush();
            }
            catch
            {
                GroupForm.AddInfo("发送失败!");
            }
        }
       
        /// <summary>向面板中添加用户框框</summary>
        public void newpanel(Panel thispanel, ClientUsers cu)
        {
            GroupForm.newpanel(thispanel, cu);          
        }

        /// <summary>选择想要匹配的用户的性别</summary>
        /*public static  void xuntaqueren_Click(string? xuntagender, string? maxusername, double maxscore )
        {

            for (int i = 0; i < ThreadClientWindow.cucet; i++)
            {
                if (cus[i].Equals1(cu))
                    continue;
                maxscore = Math.Max(maxscore, Algorithm(cus[i], xuntagender));
                if (Algorithm(cus[i], xuntagender) >= maxscore)
                {
                    maxscore = Algorithm(cus[i], xuntagender);
                    maxusername = cus[i].name;

                }
            }

        }*/

        public static string xuntaqueren_Click(string? xuntagender, string? maxusername, double maxscore)
        {
            maxusername = "";
            for (int i = 0; i < ThreadClientWindow.cucet; i++)
            {
                if (cus[i].Equals1(cu))
                    continue;
                maxscore = Math.Max(maxscore, Algorithm(cus[i], xuntagender));
                if (Algorithm(cus[i], xuntagender) >= maxscore)
                {
                    maxscore = Algorithm(cus[i], xuntagender);
                    maxusername = cus[i].name;
                }
            }
            return maxusername;
        }

        /// <summary>快速匹配算法</summary>
        public static  double Algorithm(ClientUsers alcu, string xuntagender)
        {
            if (!alcu.gender.Equals(xuntagender))
                return 0;

            double similarityscore = 0;//定义匹配相似得分
            double ageDifference = Math.Abs(int.Parse(cu.age) - int.Parse(alcu.age));
            double maxAgeDifference = 10;
            similarityscore += 1 - (ageDifference / maxAgeDifference);

            HashSet<string> ExtractCharactersHashSet(string signature)
            {
                HashSet<string> characters = new HashSet<string>();
                foreach (char c in signature)
                {
                    // 将每个字符作为单个字符串添加到 HashSet 中
                    characters.Add(c.ToString());
                }
                return characters;
            }

            // 使用示例
            HashSet<string> words1 = ExtractCharactersHashSet(cu.signature);
            HashSet<string> words2 = ExtractCharactersHashSet(alcu.signature);

            HashSet<string> intersection = new HashSet<string>(words1);
            intersection.IntersectWith(words2);

            HashSet<string> union = new HashSet<string>(words1);
            union.UnionWith(words2);
            similarityscore += intersection.Count / (double)union.Count;

            return similarityscore;
        }

    }
}
