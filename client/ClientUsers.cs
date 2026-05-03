using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace client
{
    public class ClientUsers
    {

        public string? name;
        public string? gender;
        public string? age;
        public string? photo;
        public string? signature;
        public ClientUsers(string name, string gender, string age, string photo, string signature)
        {
            this.name = name;
            this.gender = gender;
            this.age = age;
            this.photo = photo;
            this.signature = signature;
        }
        public ClientUsers(ClientUsers cu)
        {
            this.name = cu.name;
            this.gender = cu.gender;
            this.age = cu.age;
            this.photo = cu.photo;
            this.signature = cu.signature;
        }

        public bool Equals1(ClientUsers other)
        {
            if (other.name.Equals(this.name) && other.age.Equals(this.age) && other.gender.Equals(this.gender) && other.photo.Equals(this.photo) && other.signature.Equals(this.signature))
                return true;
            else return false;

        }

    }
}
