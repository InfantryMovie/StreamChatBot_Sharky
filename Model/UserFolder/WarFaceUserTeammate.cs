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
using TwitchLib.Api.Helix.Models.Charity.GetCharityCampaign;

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
        public int CountOfRecords { get; set; } 

        public static async Task AddTeammateAsync(User user, string nick, string userAvatar, string platformName, int countOfRecords)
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
                    UserAvatar = userAvatar,
                    CountOfRecords = countOfRecords
                });

                await WarFaceUserTeammateViewModel.AddTeammate(user.UserId, user.Name, nick, vip, _userVipStatus, "ожидает", userAvatar, countOfRecords);
                await DbSqlite.SqlAddTeammateAsync(user.UserId, user.Name, nick, userAvatar, countOfRecords);
                string msgCountGame = GetPhraseWithCorrectEnding(countOfRecords);
                string msg = $"{user.Name} добавлен в очередь на {msgCountGame}";
                if(user.Gender == "Ж")
                {
                    msg = $"{user.Name} добавлена в очередь на {msgCountGame}";
                }
                await StreamPlatform.SendMessageHandler(msg, platformName);
                await Voice.VoiceRunAsync(msg);

                

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе AddTeammate");
            }
            finally { Semaphore.Release(); }
        }
        static string GetPhraseWithCorrectEnding(int number)
        {
            int lastDigit = number % 10;
            int secondLastDigit = (number / 10) % 10;

            if (secondLastDigit == 1) // Исключения для чисел от 11 до 19
                return $"{number} игр";

            switch (lastDigit)
            {
                case 1:
                    return $"{number} игру";
                case 2:
                case 3:
                case 4:
                    return $"{number} игры";
                default:
                    return $"{number} игр";
            }
        }
        public static async Task AddTeammateInDbAsync(User user, string nick, string avatar, int countOfRecords)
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
                    UserAvatar = avatar,
                    CountOfRecords = countOfRecords
                });
                string msgCountGame = GetPhraseWithCorrectEnding(countOfRecords);
                string msg = $"{user.Name} добавлен в очередь на {msgCountGame}";
                if (user.Gender == "Ж")
                {
                    msg = $"{user.Name} добавлена в очередь на {msgCountGame}";
                }

                
                await WarFaceUserTeammateViewModel.AddTeammate(user.UserId, user.Name, nick, vip, _userVipStatus, "ожидает", avatar, countOfRecords);

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе AddTeammateInDbAsync");
            }
            finally { Semaphore.Release(); }
        }

        public static async Task<WarFaceUserTeammate?> GetTeammate(string userId)
        {
            await Semaphore.WaitAsync();
            WarFaceUserTeammate userTeammate = null;
            try
            {
                if(Teammates.Any(u => u.UserId == userId))
                {
                    userTeammate = Teammates.FirstOrDefault(u => u.UserId == userId);
                }
                   
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе GetTeammate");

            }
            finally { Semaphore.Release(); }

            return userTeammate;
        }

        public async Task UpdateAsync()
        {
            await WarFaceUserTeammateViewModel.UpdateTeammate(this.UserId, this.CountOfRecords);
            await DbSqlite.SqlUpdateTeammateAsync(this.UserId, this.UserName, this.UserNick, this.UserAvatar, this.CountOfRecords);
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
