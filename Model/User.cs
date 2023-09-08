using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace ChatBot_Sharky.Model
{
    public class User
    {
        private static List<User> Users = new List<User>();
        private static object BlockUser = new object();

        private int Id { get; set; }

        private string Name { get; set; }

        private string UserId { get; set; }

        private string Avatar { get; set; }

        private bool IsOwner { get; set; }

        private bool IsModerator { get; set; }

        private bool IsVip { get; set; }

        private bool IsSub { get; set; }
        private int SubLvl { get; set; }

        private int Score { get; set; }
        private int Karma { get; set; }
        private bool IsBan { get; set; }

        public User()
        {

        }

        public User(string name, string userId, string avatar, bool isOwner, bool isModerator, bool isVip, bool isSub, int subLvl, int score, int karma, bool isBan)
        {
            int id = Users.Count() + 1;
            Id = id;
            Name = name;
            UserId = userId;
            Avatar = avatar;
            IsOwner = isOwner;
            IsModerator = isModerator;
            IsVip = isVip;
            IsSub = isSub;
            SubLvl = subLvl;
            Score = score;
            Karma = karma;
            IsBan = isBan;
        }

        public async Task<bool> GetUserIsBan()
        {
            return await Task.FromResult(IsBan);
        }

        public async Task<int> GetUserKarma()
        {
            return await Task.FromResult(Karma);
        }
        public async Task<int> GetUserSubLvl()
        {
            return await Task.FromResult(SubLvl);
        }
        public async Task<string> GetUserName()
        {
            return await Task.FromResult(Name);
        }

        public async Task<string> GetUserId()
        {
            return await Task.FromResult(UserId);
        }

        public async Task<string> GetAtavar()
        {
            return await Task.FromResult(Avatar);
        }
        public async Task<bool> GetIsVip()
        {
            return await Task.FromResult(IsVip);
        }

        public async Task<bool> GetIsModerator()
        {
            return await Task.FromResult(IsModerator);
        }

        public async Task<bool> GetIsSub()
        {
            return await Task.FromResult(IsSub);
        }

        public async Task<bool> GetIsOwner()
        {
            return await Task.FromResult(IsOwner);
        }

        public async Task AddUserList(User user)
        {
            await Task.Run(() => 
            {
                lock (BlockUser)
                {
                    Users.Add(user);
                }
            });
            
        }

        public async Task<int> GetUserScoreAsync()
        {
            return await Task.FromResult(Score);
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
            await Task.Run(() => 
            {
                if (amount < 0)
                {

                    return;
                }

                lock (BlockUser) { Score -= amount; }

            });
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
