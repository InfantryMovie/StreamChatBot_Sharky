using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.UserFolder
{
    public class VipUser : BaseUser
    {
        private int subLvl;
        public int SubLvl { get { return subLvl; } set { subLvl = value; } }

        private static List<VipUser> Users = new List<VipUser>();
        private static object BlockUser = new object();
        public static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);
        public VipUser(string name, string userId) : base()
        {
            int id = Users.Count() + 1;
            this.Id = id;
            this.Name = name;
            this.UserId = userId;
        }

        public static async Task<bool> ChekContainsUser(string userId)
        {
            await Semaphore.WaitAsync();
            bool exist = false;
            try
            {
               exist = Users.Any(u => u.UserId == userId);
            }
            finally 
            {
                Semaphore.Release();
            }

            return await Task.FromResult(exist);

        }
        public static async Task AddUserList(VipUser user)
        {
            await Semaphore.WaitAsync();
            try
            {
                Users.Add(user);
            }
            finally 
            {
                Semaphore.Release();


            }

            

        }

    }
}
