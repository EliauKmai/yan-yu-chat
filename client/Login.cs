using Sunny.UI;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Security.Cryptography.Xml;
using System.Xml.Linq;

namespace client
{
    public partial class Login : UIEditForm
    {
        public string? Pic_dir = null;//图片路径
        
        public Login()
        {
            InitializeComponent();
            radioButton1.Checked = true;
        }

        /// <summary>用户添加头像 </summary>
        private void pic_show_Click(object sender, EventArgs e)
        {
            Pic_dir = null;//图片路径
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "图片文件(*.jpg,*.gif,*.bmp,*.png)|*.jpg;*.gif;*.bmp;*.png";
            DialogResult result = fileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                Pic_dir = fileDialog.FileName;//Pic_dir就是一个string来存放图片地址
                pic_show_login.Image = Image.FromFile(Pic_dir);
            }
        }

        /// <summary>用户填写信息并登录</summary>
        private void btnOK_Click(object sender, EventArgs e)
        {
            
            string? name = login_name.Text.ToString();
            //string? name = "666";
            string? gender;
            string? age = login_age.Text.ToString();
            string? photo = Pic_dir;
            string? signature = login_signature.Text.ToString();

            if (radioButton1.Checked)
                gender = "男";
            else
                gender = "女";

            if (name.Equals("") || age.Equals("") || photo.Equals("") || signature.Equals(""))
                MessageBox.Show("请检查输入信息是否完整", "Error!");
            else
            {
                ClientUsers cu = new ClientUsers(name, gender, age, photo, signature);
                Form fm = new ThreadClientWindow(cu);
                this.Hide();
                fm.ShowDialog();
            }
            
            /*
            ClientUsers cu = new ClientUsers("6666", "男", "17", "C:\\Users\\27780\\Desktop\\wordmeet\\client\\Photo\\徐晓欣.jpg", "signature");
            Form fm = new ThreadClientWindow(cu);
            this.Hide();
            fm.ShowDialog();
            */
        }
    }
}
