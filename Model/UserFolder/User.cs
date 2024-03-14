using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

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
        public bool IsOnline { get; set; }

        public List<string> Messages { get; set; } = new List<string>();
        public int TotalDonateThisStream { get; set; }
        public string LastLogin { get; set; }
        public string PlatformName { get; set; }
        public string PlatformUrl { get; set; }

        public int TotalDonateAllTime { get; set; }
        public int MusicDonateCount { get; set; }
        public int ElexirAllTime { get; set; }
        public int ElexirThisStream { get; set; }
        public int ManaAllTime { get; set; }
        public int ManaThisStream { get; set; }
        public string AlternativeName { get; set; }
        public string? DateSub { get; set; }

        public User() : base() 
        {
            
        }

        public async Task ChekReNameUserAync(StreamMessage message)
        {
            try
            {
                if (Name == message.DisplayName)
                    return;

                Name = message.DisplayName;
                await DbSqlite.EditUserNameAsync(UserId, Name);
                
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе User.ChekReNameUserAync");
            }
        }

        public static async Task ChekUserFirstMessage(StreamMessage message, User user)
        {
            //метод получает id пользователя с любого стрима в параметрах
            //целью метода является проверка, текущий пользователь написал первое сообщение на стриме? или уже ранее что то писал
            //если это первое сообщение, то добавить его в список ListUsersThisStream, если не первое - ничего не делать

            try
            {
                if (await UserThisStream.ChekContainsUser(message.ChannelId))
                    return;
                
                await UserThisStream.AddUserOnlineList(message);

                if(user.IsVip || user.IsSub )
                {
                    TimeZoneInfo moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
                    DateTimeOffset moscowTime = TimeZoneInfo.ConvertTime(DateTime.Parse(message.PublishedAt), moscowTimeZone);
                    DateTime dateTime = moscowTime.DateTime;

                    if (MyStream.StartedTime < dateTime)
                    {
                        // юзер из списка вип, первый раз написал сообщение на стриме, добавляем приветствие 
                        await StreamPlatform.SendMessageHandler($"@{user.Name}, добро пожаловать дорогой! усаживайся поудобнее, бери вкусняшки и приятного просмотра, тебе тут рады :)", message.PlatformName);

                    }
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе User.ChekUserFirstMessage");
            }
        }
        public static async Task ChekNewUserAsync(StreamMessage message)
        {
            //метод проверяет есть ли текущий пользователь в списке/базе? если нет то добавляем и загружаем в базу
            
            try
            {
                var user = await GetUserAsync(message.ChannelId);

                if (user != null) // такой юзер есть, проверяем не нужно ли изменить ник и делаем проверку на первое сообщение, выходим из метода
                {
                    if(!user.IsOnline)
                        user.IsOnline = true;

                    if(message.IsChatModerator)
                        user.IsModerator = true;

                    user.Avatar = message.ProfileImageUrl;
                    user.PlatformName = message.PlatformName;
                    user.PlatformUrl = message.PlatformUrl;
                    user.LastLogin = DateTime.Parse(message.PublishedAt).ToString("g");
                    user.Messages.Add(DateTime.Parse(message.PublishedAt).ToString("g") + " " +message.MessageText.Trim());
                    await DbSqlite.AddUserMessagesAsync(user.UserId, DateTime.Parse(message.PublishedAt).ToString("g") + " " + message.MessageText.Trim(), user.Name);

                    await user.ChekReNameUserAync(message);
                    await ChekUserFirstMessage(message, user);
                    await user.AddUserScoreAsync(await GetScoreForMessage(message.MessageText),"message");
                    return;
                }
                else //новый юзер, создаем и добавляем в список
                {
                    user = new User()
                    {
                        Id = await User.GetUserListCountAsync() + 1,
                        Avatar = message.ProfileImageUrl,
                        UserId = message.ChannelId,
                        Name = message.DisplayName,
                        IsModerator = message.IsChatModerator,
                        IsBan = false,
                        IsOwner = message.IsChatOwner,
                        IsSub = message.IsVipUser,
                        IsVip = message.IsVipUser,
                        Karma = 0,
                        Score = await GetScoreForMessage(message.MessageText),
                        IsOnline = true,
                        PlatformUrl = message.PlatformUrl,
                        PlatformName = message.PlatformName,
                        LastLogin = DateTime.Parse(message.PublishedAt).ToString("g"),
                        Messages = new List<string> { DateTime.Parse(message.PublishedAt).ToString("g") + " " + message.MessageText.Trim() },
                    };

                    if (message.IsChatModerator)
                        user.IsModerator = true;

                    await user.AddUserList(user, message.PlatformName);
                    await DbSqlite.AddUserMessagesAsync(user.UserId, DateTime.Parse(message.PublishedAt).ToString("g") + " " + message.MessageText.Trim(), user.Name);
                    await ChekUserFirstMessage(message, user);

                }

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе User.ChekNewUser");

            }
            
        }

        public static async Task<int> GetScoreForMessage(string message)
        {
            int result = 0;
            try
            {
                int length = message.Length;
                if (message == null)
                    return await Task.FromResult(result);

                if(!Regex.IsMatch(message, @"^[a-zA-Az-яА-Я]") && length < 10)
                    return await Task.FromResult(result);


                if (length >= 10)
                {
                    result = length / 10 * 2;
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе User.GetScoreForMessage");
                return await Task.FromResult(result);
            }

            return await Task.FromResult(result);

        }

        public async Task AddUserListInDb(User user, string platform)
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


        public async Task AddUserList(User user, string platform)
        {
            if (user == null)
                return;

            await Semaphore.WaitAsync();
            try
            {
                Users.Add(user);
                await DbSqlite.AddUserAsync(user, platform);
            }
            finally
            {

                Semaphore.Release();
            }
        }

        public async Task AddDateSub(string dateSub)
        {
            
            await Semaphore.WaitAsync();
            try
            {
                DateSub = dateSub;
                await DbSqlite.AddUserDateSubAsync(this);
            }
            finally
            {

                Semaphore.Release();
            }
        }


        public async Task AddUserScoreAsync(int amount, string type)
        {
            //в type нужно передавать тип операции из за которой мы увеличиваем кол-во баллов
            //вариации type: donation,message,system,music
            await Semaphore.WaitAsync();
            try
            {
                if (amount < 0)
                {
                    return;
                }

                var user = this;

                Score += amount;
                if(type == "donation" || type == "music")
                {
                    TotalDonateAllTime += amount;
                    TotalDonateThisStream += amount;

                    if(type == "music")
                    {
                        MusicDonateCount++;
                    }
                }
                
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе AddUserScoreAsync");

            }
            finally { Semaphore.Release(); }

            await DbSqlite.EditUserScoreInDonationsAsync(UserId, Score, TotalDonateAllTime, TotalDonateThisStream, MusicDonateCount);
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

            await DbSqlite.EditUserScoreInDonationsAsync(UserId, Score);

        }

        public async Task EditAlternativeNameAsync (string name)
        {
            await Semaphore.WaitAsync();
            try
            {
               AlternativeName = name;
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе User.EditAlternativeName");

            }
            finally
            {

                Semaphore.Release();
            }

            await DbSqlite.EditUserAlternativeNameAsync(UserId, AlternativeName);

        }

        public static async Task<User> GetUserInNameAsync(string name)
        {
            await Semaphore.WaitAsync();
            var user = new User();
            user = null;
            try
            {
                var matchingUsers = Users.Where(u => u.Name == name).ToList();
                if (matchingUsers.Count == 1)
                {
                    user = matchingUsers.FirstOrDefault();
                }
                else 
                {
                    //Service.SendMessage($"Не могу начислить пользователю {name} баллы за поддержку, потому что пользователей с таким именем больше одного. Нужно начислить баллы вручную.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе GetUser");
            }
            finally { Semaphore.Release(); }


            return await Task.FromResult(user);
        }

        public static async Task<User?> GetUserAsync(string userId)
        {
            await Semaphore.WaitAsync();
            User user = null;
            try
            {
                bool exist = Users.Any(u => u.UserId == userId);
                if(exist)
                {
                    user = Users.FirstOrDefault(u => u.UserId == userId);
                }
                
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе GetUser");
            }
            finally { Semaphore.Release(); }
            

            return user;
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

        public static async Task AddLoadAllMessageAsync(string userId, string message)
        {
            await Semaphore.WaitAsync();
            
            try
            {
                var user = Users.FirstOrDefault(u => u.UserId == userId);
                if(user == null) {
                    //Service.SendMessage($"Пользователь не найден, в методе User.AddLoadAllMessageAsync");
                    return;
                }
                user.Messages.Add(message);
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе User.AddLoadAllMessageAsync");

            }
            finally
            {
                Semaphore.Release();
            }
        }

        public async Task EditScoreAsync(int amount)
        {
            await Semaphore.WaitAsync();
            try
            {
                if (amount < 0)
                {
                    return;
                }

                Score = amount;
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе EditScoreAsync");

            }
            finally
            {

                Semaphore.Release();
            }

            await DbSqlite.EditUserScoreAsync(UserId, Score);
        }
    }
}
