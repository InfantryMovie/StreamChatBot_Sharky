using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.UserFolder
{
    public abstract class BaseUser
    {
        private int id;
        private string name;
        private string userId;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string UserId
        {
            get { return userId; }
            set { userId = value; }
        }


      
    }
}
