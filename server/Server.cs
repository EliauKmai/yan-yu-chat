using Sunny.UI;
using System.Net.Sockets;
namespace server
{
    public partial class Server : UIAsideHeaderMainFooterFrame
    {
        private TcpListener? myListener;
        public Server()
        {
            InitializeComponent();
     
        }

        /// <summary> 关闭服务端窗口</summary>
        private void FormServer_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (myListener != null) myListener.Stop();
        }

        /// <summary>强制用户下机信息</summary>
        private void button1_Click(object sender, EventArgs e)//强制下机
        {
            try
            {
                string thisusername = UserlistBox.SelectedItem.ToString().Trim();
                for (int i = 0; i < CC.userList.Count; i++)
                {
                    if (CC.userList[i].userName == thisusername)
                    {
                        CC.RemoveUser1(CC.userList[i]);
                        CC.setname(UserlistBox);
                        break;
                    }
                }
            }
            catch
            {
                MessageBox.Show("未选中用户", "提示");
            }
        }

        /// <summary> 开始监听 </summary>
        private void btnStart_Click(object sender, EventArgs e)
        {
            CC.ChangeState(btnStart, false, btnStop, true);
            myListener = new TcpListener(CC.localIP, CC.port);
            myListener.Start();

            AddInfo(string.Format("开始在{0}:{1}监听客户连接", CC.localIP, CC.port));
            for (int i = 0; i < CC.userList.Count; i++)
            {

                Server.AddInfo1("用户" + CC.userList[i].userName + "登录成功。");
            }
            Thread myThread = new Thread(ListenClientConnect);
            myThread.IsBackground = true;
            myThread.Start();
        }

        /// <summary> 停止监听 </summary>
        private void btnStop_Click(object sender, EventArgs e)
        {
            myListener.Stop();
            AddInfo("\n监听已停止!");
            CC.ChangeState(btnStart, true, btnStop, false);
        }

        /// <summary> 监听客户端连接请求</summary>
        private void ListenClientConnect()
        {
            TcpClient? newClient = null;

            while (true)
            {
                try
                {
                    newClient = myListener.AcceptTcpClient();//循环调用AcceptTcpClient方法接收客户端的连接请求
                    User user = new User(newClient, false);
                    CC.userList.Add(user);
                    Thread.Sleep(100);//等待user类读取完成，再把用户名输出到服务端的面板上
                    CC.setname(UserlistBox);
                }
                catch { break; }
            }
        }


        /// <summary>添加服务端监听的启动终止信息</summary>
        private void AddInfo(string format, params object[] args)
        {
            UserMessageBox.Items.Add(string.Format(format, args) + "\n");
        }

        /// <summary>添加监听到的客户端信息</summary>
        public static void AddInfo1(string format, params object[] args)
        {
            UserMessageBox.Invoke(() =>
            {
                UserMessageBox.Items.Add(string.Format(format, args) + "\n");
            });
        }


    }
}
