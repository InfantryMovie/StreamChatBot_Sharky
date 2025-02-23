using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class WarFaceUserTeammateViewModel : INotifyPropertyChanged, IEquatable<WarFaceUserTeammateViewModel>
    {
        public event PropertyChangedEventHandler PropertyChanged;
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);
        string userName;
        string userId;
        string status;
        string userNick;
        bool userIsVip;
        string userVipStatus;
        string userAvatar;
        int countOfRecords;

        public string UserAvatar
        {
            get { return this.userAvatar; }
            set
            {
                userAvatar = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.userAvatar)));
            }
        }

        public string UserVipStatus
        {
            get { return this.userVipStatus; }
            set
            {
                userVipStatus = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.userVipStatus)));
            }
        }

        public bool UserIsVip
        {
            get { return this.userIsVip; }
            set
            {
                userIsVip = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.userIsVip)));
            }
        }
        public string UserNick
        {
            get { return this.userNick; }
            set
            {
                userNick = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.userNick)));
            }
        }
        public string UserName
        {
            get { return this.userName; }
            set
            {
                userName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.userName)));
            }
        }

        public string Status
        {
            get { return this.status; }
            set
            {
                status = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.status)));
            }
        }

        public int CountOfRecords
        {
            get { return this.countOfRecords; }
            set
            {
                countOfRecords = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.countOfRecords)));
            }
        }
        public string UserId
        {
            get { return this.userId; }
            set
            {
                userId = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.userId)));
            }
        }

        public static async Task AddTeammate(string userId, string userName, string nick, bool isVip, string userVipStatus, string status, string userAvatar, int countOfRecords)
        {
            await Semaphore.WaitAsync();
            try
            {
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    MainContextViewModel.warFaceUserTeammates.Add(new WarFaceUserTeammateViewModel() 
                    {
                        UserId = userId,
                        UserName = userName,
                        UserNick = nick,
                        UserIsVip = isVip,
                        UserVipStatus = userVipStatus,
                        Status = status,
                        UserAvatar = userAvatar,
                        CountOfRecords = countOfRecords

                    });
                });
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе WarFaceUserTeammateViewModel.AddTeammate");
                
            }
            finally { Semaphore.Release(); }
            
            
        }

        public static async Task UpdateTeammate(string userId, int countOfRecords)
        {
            await Semaphore.WaitAsync();
            try
            {
                await System.Windows.Application.Current.Dispatcher.InvokeAsync(async () =>
                {
                    var user = MainContextViewModel.warFaceUserTeammates.FirstOrDefault(u => u.UserId == userId);
                    if (user != null)
                    {
                        user.CountOfRecords = countOfRecords;
                    }
                });
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе WarFaceUserTeammateViewModel.UpdateTeammate");
            }
            finally
            {
                Semaphore.Release();
            }


        }

        public bool Equals(WarFaceUserTeammateViewModel other) => other.UserId == this.userId;

        internal async void Delete()
        {
            await Task.Run(() => { WarFaceUserTeammate.Delete(this); });
            MainContextViewModel.warFaceUserTeammates.Remove(this);
        }

        public async Task UpdateAsync()
        {
            await DbSqlite.SqlUpdateTeammateAsync(this.UserId, this.UserName, this.UserNick, this.userAvatar, this.CountOfRecords);
        }
    }
}
