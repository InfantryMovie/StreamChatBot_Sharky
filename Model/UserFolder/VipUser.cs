using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.UserFolder
{
    public class VipUser : BaseUser
    {
        private static List<VipUser> Users = new List<VipUser>();
        public static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);

        public int SubLvl { get; set; }

        public VipUser(string name, string userId) : base()
        {
            
            this.Id = Random.Shared.Next(1,1000000);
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

        public static async Task AddUserInDbList(VipUser user)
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

            var basicUser = await User.GetUserAsync(user.UserId);
            if(basicUser != null)
            {
                basicUser.IsVip = true; 
            }
        }

        public async Task DeleteVipUser()
        {
            await Semaphore.WaitAsync();
            try
            {
                Users.Remove(this);
            }
            finally
            {
                Semaphore.Release();
            }

            await DbSqlite.SqlDeleteVipUserAsync(UserId, Name);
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

            await DbSqlite.SqlAddVipUserAsync(user.UserId, user.Name);
        }
    }
}