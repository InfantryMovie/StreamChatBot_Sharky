using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace ChatBot_Sharky.Model.User
{
    public class User : BaseUser
    {
        private static List<User> Users = new List<User>();
        private static object BlockUser = new object();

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


        public User(string name, string userId, string avatar, bool isOwner, bool isModerator, bool isVip, bool isSub, int score, int karma, bool isBan) : base() 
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
            Score = score;
            Karma = karma;
            IsBan = isBan;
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
