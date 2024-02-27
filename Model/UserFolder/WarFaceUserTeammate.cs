using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using ChatBot_Sharky.ViewModel;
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

        public static async Task AddTeammateAsync(User user, string nick)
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
                    UserIsVip = vip
                });

                await DbSqlite.SqlAddTeammateAsync(user.UserId, user.Name, nick);
                await Voice.VoiceRunAsync($"{user.Name} добавлен в очередь на игру");
                var youtube = YouTube.GetYouTube();
                if(youtube == null)
                    return;

                await youtube.SendMessage($"{user.Name} добавлен в очередь на игру");
                await WarFaceUserTeammateViewModel.AddTeammate(user.UserId, user.Name, nick, vip, _userVipStatus, "ожидает");

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе AddTeammate");
            }
            finally { Semaphore.Release(); }
        }

        public static async Task AddTeammateInDbAsync(User user, string nick)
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
                    UserIsVip = vip
                });


                Service.SendMessage($"{user.Name} добавлен в очередь на игру");
                await WarFaceUserTeammateViewModel.AddTeammate(user.UserId, user.Name, nick, vip, _userVipStatus, "ожидает");

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе AddTeammateInDbAsync");
            }
            finally { Semaphore.Release(); }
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
