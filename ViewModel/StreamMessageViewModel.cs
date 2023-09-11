using ChatBot_Sharky.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace ChatBot_Sharky.ViewModel
{
    public class StreamMessageViewModel : INotifyPropertyChanged, IEquatable<StreamMessageViewModel>
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public static ObservableCollection<StreamMessageViewModel> viewMessages = new ObservableCollection<StreamMessageViewModel>();
        private static object BlockStreamMessage = new object();

        private string userMessage;
        private string userName;
        private string id;
        private string createdAt;
        private string userAvatar;
        private string platformAvatar;
        private string messageColor;
        private string nickNameColor;
        private bool isModerator;
        private bool isAdmin;
        private bool isBoostySub;
        private bool isVipUser;
        private string messageDate;
        private bool messageDedicated;
        private string moderatorAvatar;
        private string vipAvatar;
        private string platformName;
        public string UserId { get; set; }

        public string PlatformName
        {
            get { return platformName; }
            set
            {
                platformName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.PlatformName)));
            }
        }
        public string NickNameColor
        {
            get { return nickNameColor; }
            set
            {
                nickNameColor = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.NickNameColor)));
            }
        }

        public string VipAvatar
        {
            get { return vipAvatar; }
            set
            {
                vipAvatar = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.VipAvatar)));
            }
        }

        public string PlatformAvatar
        {
            get { return platformAvatar; }
            set
            {
                platformAvatar = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.PlatformAvatar)));
            }
        }

        public string ModeratorAvatar
        {
            get { return moderatorAvatar; }
            set
            {
                moderatorAvatar = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.ModeratorAvatar)));
            }
        }

        public bool MessageDedicated
        {
            get { return messageDedicated; }
            set
            {
                messageDedicated = value;
                if (MessageDedicated == true) MessageColor = "#3d3d3d";
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.MessageDedicated)));
            }
        }

        public string MessageDate
        {
            get { return messageDate; }
            set
            {
                messageDate = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.MessageDate)));
            }
        }

        public string UserAvatar
        {
            get { return userAvatar; }
            set
            {
                userAvatar = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.UserAvatar)));
            }
        }

        public string MessageColor
        {
            get { return messageColor; }
            set
            {
                messageColor = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.MessageColor)));
            }
        }

        public string _CreatedAt
        {
            get { return this.createdAt; }
            set
            {
                createdAt = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this._CreatedAt)));
            }
        }

        public string UserMessage
        {
            get { return this.userMessage; }
            set
            {
                userMessage = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.UserMessage)));
            }
        }

        public string UserName
        {
            get { return this.userName; }
            set
            {
                userName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.UserName)));
            }
        }

        public string Id
        {
            get { return this.id; }
            set
            {
                id = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Id)));
            }
        }

        public bool UserIsModerator
        {
            get { return this.isModerator; }
            set
            {
                isModerator = value;
                if (isModerator == true) MessageColor = "#3d3d3d";
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.UserIsModerator)));
            }
        }

        public bool UserIsAdmin
        {
            get { return this.isAdmin; }
            set
            {
                isAdmin = value;
                if (isAdmin == true) MessageColor = "#3d3d3d";
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.UserIsAdmin)));
            }
        }

        public bool UserIsBoostySub
        {
            get { return this.isBoostySub; }
            set
            {
                isBoostySub = value;
                if (isBoostySub == true) MessageColor = "#3d3d3d";
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.UserIsBoostySub)));
            }
        }

        public bool IsVipUser
        {
            get { return this.isVipUser; }
            set
            {
                isVipUser = value;
                if (isVipUser == true) MessageColor = "#3d3d3d";
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.IsVipUser)));
            }
        }


        public StreamMessageViewModel(string id, string userMessage, string userName, string createdAt, string userAvatar, string platformAvatar,string platformName, string messageColor,
            string nickNameColor, bool isModerator, bool isAdmin, bool isVipUser, string messageDate, bool messageDedicated, string moderatorAvatar, string vipAvatar)
        {
            this.id = id;
            this.userMessage = userMessage;
            this.userName = userName;
            this.createdAt = createdAt;
            this.userAvatar = userAvatar;
            this.platformAvatar = platformAvatar;
            this.platformName = platformName;
            this.messageColor = messageColor;
            this.nickNameColor = nickNameColor;
            this.isModerator = isModerator;
            this.isAdmin = isAdmin;
            this.isVipUser = isVipUser;
            this.messageDate = messageDate;
            this.messageDedicated = messageDedicated;
            this.moderatorAvatar = moderatorAvatar;
            this.vipAvatar = vipAvatar;

        }

        public static async Task<bool> ChekNewMessageAsync(string id)
        {
            bool result = false;
            await Task.Run(() =>
            {
                lock (BlockStreamMessage)
                {
                    result = viewMessages.Any(m => m.Id == id);
                }
            });
            return await Task.FromResult(result);
        }
        public static async Task AddStreamMessageViewModelAsync(string id, string userMessage, string userName, string createdAt, string userAvatar, string platformAvatar, string platformName,
            string messageColor, string nickNameColor, bool isModerator, bool isAdmin, bool isVipUser, string messageDate, bool messageDedicated,
            string moderatorAvatar, string vipAvatar)
        {
            await Task.Run(async () => 
            {
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => 
                {
                    lock(BlockStreamMessage)
                    {
                        try
                        {
                            viewMessages.Add(new StreamMessageViewModel(id, userMessage, userName, createdAt, userAvatar, platformAvatar, platformName, messageColor, nickNameColor, isModerator,
                            isAdmin, isVipUser, messageDate, messageDedicated, moderatorAvatar, vipAvatar));

                        }
                        catch (Exception ex)
                        {
                            Service.SendMessage($"ошибка: {ex.Message}. В методе AddStreamMessageViewModel");
                            Service.AddCrashlog(ex);
                        }
                    }

                    if (VisualTreeHelper.GetChildrenCount(MainWindow.listChat) > 0)
                    {
                        Decorator border = VisualTreeHelper.GetChild(MainWindow.listChat, 0) as Decorator;
                        ScrollViewer scrollViewer = border.Child as ScrollViewer;
                        scrollViewer.ScrollToEnd();
                    }
                });
                
            });
        }
        public bool Equals(StreamMessageViewModel other) => other.Id == this.id;
    }
}
