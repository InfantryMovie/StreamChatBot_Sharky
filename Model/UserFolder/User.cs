using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace ChatBot_Sharky.Model.UserFolder
{
    public class User : BaseUser
    {
        private static List<User> Users = new List<User>();
        private static object BlockUser = new object();
        private static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);
        private string avatar;
        private bool isOwner;
        private bool isModerator;
        private bool isVip;
        private bool isSub;
        private int score;
        private int karma;
        private bool isBan;

        public string Avatar { get { return avatar; } set { avatar = value; } }
        public bool IsOwner { get { return isOwner; } set { isOwner = value; } }
        public bool IsModerator { get { return isModerator; } set { isModerator = value; } }
        public bool IsVip { get { return isVip; } set { isVip = value; } }
        public bool IsSub { get { return isSub; } set { isSub = value; } }
        public int Score { get { return score; } set { score = value; } }   
        public int Karma { get { return karma; } set { karma = value; } }
        public bool IsBan{ get { return isBan; } set { isBan = value; } }


        public User() : base() 
        {
            /*int id = Users.Count() + 1;
            Id = id;
            Name = name;
            UserId = userId;
            Avatar = avatar;
            IsOwner = isOwner;
            IsModerator = isModerator;
            IsVip = isVip;
            IsSub = isSub;
            Score = score;
            Karma = karma;
            IsBan = isBan;*/
        }


        public async Task AddUserList(User user)
        {
            if (user == null)
                return;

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

        
        public async Task AddUserScoreAsync(int amount)
        {
            if (amount < 0)
            {
                return;
            }

            await Task.Run(() =>
            {
                lock (BlockUser) { Score += amount; }
            });
        }

        public async Task SubtractUserScoreAsync(int amount)
        {
            await Semaphore.WaitAsync();
            try
            {
                if (amount < 0)
                {
                    return;
                }

                Score -= amount;
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе SubtractUserScoreAsync");

            }
            finally
            {

                Semaphore.Release();
            }

        }

        public static async Task<User> GetUser(string userId)
        {
            await Semaphore.WaitAsync();
            var user = new User();
            try
            {
                user = Users.FirstOrDefault(u => u.UserId == userId);
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе GetUser");
            }
            finally { Semaphore.Release(); }
            

            return await Task.FromResult(user);
        }

        public static Task<List<User>> GetUserListAsync()
        {
            return Task.FromResult(Users);
        }

        public static async Task<int> GetUserListCountAsync()
        {
            int count = 0;
            await Task.Run(() =>
            {
                lock (BlockUser) { count = Users.Count(); }
            });
            return count;
        }


    }
}
