using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.UserFolder
{
    public class UserTitle
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string MonsterName { get; set; } // К какому монстру относится
        public int TitleLevel { get; set; }      // Уровень титула
        
    }
}
