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
using System.Windows;

namespace ChatBot_Sharky.ViewModel
{
    public class UserThisStreamViewModel : BaseUser, INotifyPropertyChanged, IComparable<UserThisStreamViewModel>
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public static ObservableCollection<UserThisStreamViewModel> ListUsersThisStream = new ObservableCollection<UserThisStreamViewModel>();
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
        public string UserAvatar { get; set; }
        public bool IsVip { get; set; }
        public string PlatformName { get; set; }
        public int Id { get; set; }

        public UserThisStreamViewModel() : base()
        {

        }

        public static async Task AddUserOnlineViewList(UserThisStream user)
        {
            await Semaphore.WaitAsync();
            try
            {
                int id = ListUsersThisStream.Count() + 1;
                var _user = new UserThisStreamViewModel()
                {
                    UserId = user.UserId,
                    Name = user.Name,
                    IsVip = user.IsVip,
                    UserAvatar = user.UserAvatar,
                    PlatformName = user.PlatformName,
                    Id = id
                };

                await Application.Current.Dispatcher.BeginInvoke(() => { ListUsersThisStream.Add(_user); });
                
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе AddUserOnlineList");

            }
            finally { Semaphore.Release(); }

        }

        public int CompareTo(UserThisStreamViewModel? other)
        {
            return other.Id.CompareTo(this.Id);
        }
    }
}
