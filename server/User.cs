using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace server
{
    internal class User
    {
        public BinaryReader br { get; private set; }
        public BinaryWriter bw { get; private set; }
        private TcpClient client;

        public string? userName;//姓名
        public string? gender;//性别
        public string? age;//年龄
        public string? photo;//头像
        public string? signature;//个性签名

        /// <summary>构造函数</summary>
        public User(TcpClient client, bool isTask)
        {
            this.client = client;
            NetworkStream networkStream = client.GetStream();
            br = new BinaryReader(networkStream);
            bw = new BinaryWriter(networkStream);
            if (isTask)
            {
                Task.Run(() => ReceiveFromClient());
            }
            else
            {
                Thread t = new Thread(ReceiveFromClient);
                t.Start();
            }
        }

        /// <summary>构造函数</summary>
        public User(string? name, string? gender, string? age, string? photo, string? signature)
        {
            this.userName = name;
            this.gender = gender;
            this.age = age;
            this.photo = photo;
            this.signature = signature;
        }

        /// <summary>关闭流和TcpClient对象</summary>
        public void Close()
        {
            br.Close();
            bw.Close();
            client.Close();
        }

        /// <summary>处理接收的客户端数据</summary>
        public void ReceiveFromClient()
        {
            while (true)
            {
                string? receiveString = null;
                try
                {
                    receiveString = br.ReadString();
                }
                catch
                {
                    //CC.RemoveUser(this); return;
                }
                string[] split = receiveString.Split(',');
                switch (split[0])
                {
                    case "Login":  //格式：Login，用户名
                        userName = split[1];
                        gender = split[2];
                        age = split[3];
                        photo = split[4];
                        signature = split[5];
                        CC.SendToAllClient(split[1] + "登录成功，当前用户数：" + CC.userList.Count);
                        Server.AddInfo1("用户" + split[1] + "登录成功。");
                        CC.SendNowuser();
                        break;
                    case "Logout":  //格式：Logout,用户名
                        CC.RemoveUser(this);
                        this.Close();
                        //CC.setname(Server.textBlock2);
                        return;
                    case "Talk":  //格式：Talk，对话信息
                        CC.SendToAllClient(userName + "说：" + receiveString.Remove(0, 5));
                        Server.AddInfo1(userName + "在聊天大厅说：" + receiveString.Remove(0, 5));
                        break;
                    case "Talkto":  //格式：Talk，对话信息
                        CC.SendToOneClient(userName + " 对你私聊说：" + split[2], split[1]);
                        Server.AddInfo1(userName + " 对" + split[1] + "私聊说：" + split[2]);
                        break;

                    default:
                        throw new Exception("无法解析：" + receiveString);
                }
            }
        }

    }
}
