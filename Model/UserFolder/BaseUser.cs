using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.UserFolder
{
    public abstract class BaseUser
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string UserId { get; set; }
   
      
    }
}
