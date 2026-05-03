using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace server
{
    internal class CC
    {
        public static List<User> userList { get; set; }  //保存连接的所有用户
        public static IPAddress localIP { get; set; }  //使用的本机IPv4地址
        public static int port { get; set; }   //监听端口

        static CC()
        {
            userList = new List<User>();
            port = 51888;
            IPAddress[] ips = Dns.GetHostAddresses(Dns.GetHostName());
            foreach (var v in ips)
            {
                if (v.AddressFamily == AddressFamily.InterNetwork)
                {
                    localIP = v;
                    break;
                }
            }

            //5位内置用户
            User[] users = new User[5]
                {

                    new User("悟空","男","21",Application.StartupPath+"\\Photo\\悟空.jpg","悟空的个性签名"),
                    new User("晨风扬丶","男","20",Application.StartupPath+"\\Photo\\吕博宇.jpg","喜欢悟空"),
                    new User("Buzz","女","19",Application.StartupPath+"\\Photo\\廖红英.jpg","喜欢晴天"),
                    new User("老鼠人","女","19",Application.StartupPath+"\\Photo\\徐晓欣.jpg","幸会"),
                    new User("YXUANL","男","21",Application.StartupPath+"\\Photo\\杨光.jpg","少年游"),


                };
            userList.AddRange(users);
        }

        /// <summary>用户退出登录或失去连接 </summary>
        public static void RemoveUser(User user)
        {
            //user.Close();
            userList.Remove(user);
            Server.AddInfo1("用户" + user.userName + "退出或失去连接。");
            //setname(Server.UserlistBox);
            SendNowuser();
            SendToAllClient("有用户退出或失去连接，当前用户数：" + userList.Count);

        }

        /// <summary> 服务端强制用户下机 </summary>
        public static void RemoveUser1(User user)//
        {
            SendToAllClient("有用户被强制下机，当前用户数：" + (userList.Count - 1));
            SendToOneClient("您被强制下机！", user.userName);
            userList.Remove(user);
            //user.Close();
            //setname(Server.textBlock2);
            SendNowuser();
            Server.AddInfo1("用户" + user.userName + "已被强制下线。");
            //SendToAllClient("有用户被强制下机，当前用户数：" + userList.Count);
        }

        /// <summary> 大厅群聊 </summary>
        public static void SendToAllClient(string message)
        {
            for (int i = 5; i < userList.Count; i++)
            {
                try
                {
                    userList[i].bw.Write(message);
                    userList[i].bw.Flush();
                }
                catch
                {
                    RemoveUser(userList[i]);
                }
            }
        }

        /// <summary> 单独私聊 </summary>
        public static void SendToOneClient(string message, string toUserName)
        {
            for (int i = 5; i < userList.Count; i++)
            {
                if (userList[i].userName == toUserName)
                {
                    try
                    {
                        userList[i].bw.Write("TalkOne," + message);
                        userList[i].bw.Flush();
                    }
                    catch
                    {
                        RemoveUser(userList[i]);
                    }
                    break;
                }
            }
        }

        /// <summary> 发送图片 </summary>
        public static void ImageToOneClient(string message, string toUserName)
        {
            for (int i = 0; i < userList.Count; i++)
            {
                if (userList[i].userName == toUserName)
                {
                    try
                    {
                        userList[i].bw.Write(message);
                        userList[i].bw.Flush();
                    }
                    catch
                    {
                        RemoveUser(userList[i]);
                    }
                    break;
                }
            }
        }

        /// <summary> 服务端用户列表信息填写</summary>
        public static void setname(ListBox UserlistBox)
        {
            for (int j = 0; j < userList.Count; j++)
            {
                if (j == 0)
                {
                    UserlistBox.Items.Clear();
                    UserlistBox.Items.Add(userList[j].userName);
                }
                else
                    UserlistBox.Items.Add(userList[j].userName);

            }
        }

        /// <summary>服务端界面“开始监听”和“停止监听”按钮状态设置</summary>
        public static void ChangeState(Button btn1, bool b1, Button btn2, bool b2)
        {
            btn1.Enabled = b1;
            btn2.Enabled = b2;
        }

        /// <summary>获取当前在线用户列表并发送给客户端</summary>
        public static void SendNowuser()
        {
            string str11 = "now0," + userList.Count + ",";
            for (int j = 0; j < userList.Count; j++)
            {
                str11 += userList[j].userName + "," + userList[j].gender + "," + userList[j].age + "," + userList[j].photo + "," + userList[j].signature + ",";
            }

            for (int i = 5; i < userList.Count; i++)
            {
                try
                {
                    userList[i].bw.Write(str11);
                    userList[i].bw.Flush();
                }
                catch
                {
                    RemoveUser(userList[i]);
                }
            }
        }
    }
}
