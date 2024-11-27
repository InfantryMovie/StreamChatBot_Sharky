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
using System.Windows.Controls;
using System.Windows.Media;

namespace ChatBot_Sharky.ViewModel
{
    public class UserThisStreamViewModel : BaseUser, INotifyPropertyChanged, IComparable<UserThisStreamViewModel>
    {
        public event PropertyChangedEventHandler PropertyChanged;
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);

        string userAvatar;
        bool isVip;
        string platformName;
        int id;
        string name;
        public string UserAvatar
        {
            get { return userAvatar; }
            set
            {
                userAvatar = value;
                OnPropertyChanged(nameof(userAvatar));
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                OnPropertyChanged(nameof(name));
            }
        }

        public bool IsVip
        {
            get { return isVip; }
            set
            {
                isVip = value;
                OnPropertyChanged(nameof(isVip));
            }
        }

        public string PlatformName
        {
            get { return platformName; }
            set
            {
                platformName = value;
                OnPropertyChanged(nameof(platformName));
            }
        }

        public int Id
        {
            get { return id; }
            set
            {
                id = value;
                OnPropertyChanged(nameof(id));
            }
        }


        public UserThisStreamViewModel() : base()
        {
            
        }

        public static async Task AddUserOnlineViewList(UserThisStream user)
        {
            await Semaphore.WaitAsync();
            try
            {
                int id = MainContextViewModel.ListUsersThisStream.Count() + 1;
                var _user = new UserThisStreamViewModel()
                {
                    UserId = user.UserId,
                    Name = user.Name,
                    IsVip = user.IsVip,
                    UserAvatar = user.UserAvatar,
                    PlatformName = user.PlatformName,
                    Id = id
                };

                await Application.Current.Dispatcher.BeginInvoke(() => 
                {
                    MainContextViewModel.ListUsersThisStream.Add(_user);

                    if (VisualTreeHelper.GetChildrenCount(MainWindow.listOnStream) > 0)
                    {
                        Decorator border = VisualTreeHelper.GetChild(MainWindow.listOnStream, 0) as Decorator;
                        ScrollViewer scrollViewer = border.Child as ScrollViewer;
                        scrollViewer.ScrollToEnd();
                    }

                });

                

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе AddUserOnlineList");

            }
            finally { Semaphore.Release(); }

        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }

        public int CompareTo(UserThisStreamViewModel? other)
        {
            return other.Id.CompareTo(this.Id);
        }
    }
}
