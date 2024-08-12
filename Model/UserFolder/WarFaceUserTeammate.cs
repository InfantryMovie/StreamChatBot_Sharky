using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using ChatBot_Sharky.ViewModel;
using Microsoft.VisualBasic.ApplicationServices;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.UserFolder
{
    public class WarFaceUserTeammate
    {
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);
        public static List<WarFaceUserTeammate> Teammates = new List<WarFaceUserTeammate>();
        public string UserName { get; set; }
        public bool UserIsVip { get; set; }
        public string UserNick { get; set; }
        public string UserId { get; set; }
        public string Status { get; set; }
        public bool IsGame { get; set; }
        public string UserAvatar { get; set; }

        public static async Task AddTeammateAsync(User user, string nick, string userAvatar, string platformName)
        {
            
            try
            {
                bool vip = await VipUser.ChekContainsUser(user.UserId);
                string _userVipStatus = "";
                if (vip)
                    _userVipStatus = "Vip";
                else
                    _userVipStatus = "Basic";
                await Semaphore.WaitAsync();
                Teammates.Add(new WarFaceUserTeammate()
                {
                    UserName = user.Name,
                    UserId = user.UserId,
                    Status = "ожидает",
                    IsGame = false,
                    UserNick = nick,
                    UserIsVip = vip,
                    UserAvatar = userAvatar
                });

                await WarFaceUserTeammateViewModel.AddTeammate(user.UserId, user.Name, nick, vip, _userVipStatus, "ожидает", userAvatar);
                await DbSqlite.SqlAddTeammateAsync(user.UserId, user.Name, nick, userAvatar);
                string msg = $"{user.Name} добавлен в очередь на игру";
                if(user.Gender == "Ж")
                {
                    msg = $"{user.Name} добавлена в очередь на игру";
                }
                await StreamPlatform.SendMessageHandler($"{user.Name} добавлен в очередь на игру", platformName);
                await Voice.VoiceRunAsync($"{user.Name} добавлен в очередь на игру");

                

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе AddTeammate");
            }
            finally { Semaphore.Release(); }
        }

        public static async Task AddTeammateInDbAsync(User user, string nick, string avatar)
        {

            try
            {
                bool vip = await VipUser.ChekContainsUser(user.UserId);
                string _userVipStatus = "";
                if (vip)
                    _userVipStatus = "Vip";
                else
                    _userVipStatus = "Basic";
                await Semaphore.WaitAsync();
                Teammates.Add(new WarFaceUserTeammate()
                {
                    UserName = user.Name,
                    UserId = user.UserId,
                    Status = "ожидает",
                    IsGame = false,
                    UserNick = nick,
                    UserIsVip = vip,
                    UserAvatar = avatar
                });


                Service.SendMessage($"{user.Name} добавлен в очередь на игру");
                await WarFaceUserTeammateViewModel.AddTeammate(user.UserId, user.Name, nick, vip, _userVipStatus, "ожидает", avatar);

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе AddTeammateInDbAsync");
            }
            finally { Semaphore.Release(); }
        }

        public static async Task<bool> ChekContainTeammateAsync(string userId)
        {
            bool result = false;
            await Semaphore.WaitAsync();
            try
            {
                result = Teammates.Any(u => u.UserId == userId);
                
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе ChekContainTeammateAsync");

            }
            finally { Semaphore.Release(); }

            return result;
        }

        internal async static void Delete(WarFaceUserTeammateViewModel user)
        {
            await Semaphore.WaitAsync();
            try
            {
                bool exist = Teammates.Any(u => u.UserId == user.UserId);
                if (!exist) return;

                var teammate = Teammates.FirstOrDefault(u => u.UserId == user.UserId);
                if (teammate != null)
                {
                    Teammates.Remove(teammate);
                    DbSqlite.DeleteTeammate(teammate);
                }
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе Delete");

            }
            finally { Semaphore.Release(); }
        }
    }
        
    
}
