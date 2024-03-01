using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.UserFolder
{
    public class UserThisStream : BaseUser
    {
        static List<UserThisStream> UsersOnline = new List<UserThisStream>();
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);
        public string UserAvatar { get; set; }
        public bool IsVip { get; set; }
        public string PlatformName { get; set; }

        public UserThisStream() : base()
        {
            
        }

        public static async Task<bool> ChekContainsUser(string userId)
        {
            await Semaphore.WaitAsync();
            bool result = false;
            try
            {
                result = UsersOnline.Any(u => u.UserId == userId);
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе ChekContainsUser");
                return await Task.FromResult(result);

            }
            finally { Semaphore.Release(); }

            return await Task.FromResult(result);
        }
        public static async Task AddUserOnlineList(StreamMessage message)
        {
            await Semaphore.WaitAsync();
            try
            {
                var user = new UserThisStream() 
                {
                    UserId = message.ChannelId,
                    Name = message.DisplayName,
                    IsVip = message.IsVipUser,
                    UserAvatar = message.ProfileImageUrl,
                    PlatformName = message.PlatformName
                };

                UsersOnline.Add(user);
                await UserThisStreamViewModel.AddUserOnlineViewList(user);
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе AddUserOnlineList");
               
            }
            finally { Semaphore.Release(); }
        }
    }
}
