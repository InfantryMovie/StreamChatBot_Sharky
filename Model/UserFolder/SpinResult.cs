using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.UserFolder
{
    public class SpinResult
    {
        public int Id { get; set; }        
        public string UserId { get; set; }  
        public string MonsterName { get; set; } // Название монстра
        public int MonsterSpinCount { get; set; } // Количество выпадений монстра
    }
}
