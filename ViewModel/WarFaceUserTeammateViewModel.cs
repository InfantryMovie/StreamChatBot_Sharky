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
        private string userName;
        private string userId;
        private string status;
        private string userNick;
        private bool userIsVip;
        private string userVipStatus;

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
        public string UserId
        {
            get { return this.userId; }
            set
            {
                userId = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.userId)));
            }
        }

        public static async Task AddTeammate(string userId, string userName, string nick, bool isVip, string userVipStatus, string status)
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
                        Status = status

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

        public bool Equals(WarFaceUserTeammateViewModel other) => other.UserId == this.userId;

        internal async void Delete()
        {
            await Task.Run(() => { WarFaceUserTeammate.Delete(this); });
            MainContextViewModel.warFaceUserTeammates.Remove(this);
        }
    }
}
