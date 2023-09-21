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
        private static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);

        public string Avatar { get; set; }
        public bool IsOwner { get; set; }
        public bool IsModerator { get; set; }
        public bool IsVip { get; set; }
        public bool IsSub { get; set; }
        public int Score { get; set; }   
        public int Karma { get; set; }
        public bool IsBan{ get; set; }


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
            await Semaphore.WaitAsync();
            try
            {
                if (amount < 0)
                {
                    return;
                }

                Score += amount;
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе AddUserScoreAsync");

            }
            finally { Semaphore.Release(); }

          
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
            await Semaphore.WaitAsync();
            int count = 0;
            try
            {
                 count = Users.Count();
                return count;
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе GetUserListCountAsync");
                return count;

            }
            finally 
            {
                Semaphore.Release();
            }
            
        }


    }
}
