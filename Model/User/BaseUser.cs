using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.User
{
    public abstract class BaseUser
    {
        private int id;
        private string name;
        private string userId;
        protected int Id
        {
            get { return id; }
            set { id = value; }
        }

        protected string Name
        {
            get { return name; }
            set { name = value; }
        }

        protected string UserId
        {
            get { return userId; }
            set { userId = value; }
        }


      
    }
}
