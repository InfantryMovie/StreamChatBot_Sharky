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
        public event PropertyChangedEventHandler? PropertyChanged;

        string userMessage;
        string userName;
        string id;
        string createdAt;
        string userAvatar;
        string platformAvatar;
        string messageColor;
        string nickNameColor;
        bool isModerator;
        bool isAdmin;
        bool isBoostySub;
        bool isVipUser;
        bool isSub;
        string messageDate;
        bool messageDedicated;
        string moderatorAvatar;
        string vipAvatar;
        string platformName;
        string[] badges;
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

        public bool IsSub
        {
            get { return isSub; }
            set
            {
                isSub = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.IsSub)));
            }
        }

        public string[] Badges
        {
            get { return badges; }
            set
            {
                badges = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Badges)));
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
                if (MessageDedicated == true)
                {
                    MessageColor = "#474747";
                }    
                else
                {
                    MessageColor = "#212121";
                }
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

        public string CreatedAt
        {
            get { return this.createdAt; }
            set
            {
                createdAt = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.CreatedAt)));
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

        public StreamMessageViewModel()
        {

        }

        public StreamMessageViewModel(string id, string userMessage, string userName, string createdAt, string userAvatar, string platformAvatar,string platformName, string messageColor,
            string nickNameColor, bool isModerator, bool isAdmin, bool isVipUser, string messageDate, bool messageDedicated, string moderatorAvatar, string vipAvatar, string userId, string[] badges, bool isSub)
        {
            this.Id = id;
            this.UserMessage = userMessage;
            this.UserName = userName;
            this.CreatedAt = createdAt;
            this.UserAvatar = userAvatar;
            this.PlatformAvatar = platformAvatar;
            this.PlatformName = platformName;
            this.MessageColor = messageColor;
            this.NickNameColor = nickNameColor;
            this.UserIsModerator = isModerator;
            this.UserIsAdmin = isAdmin;
            this.IsVipUser = isVipUser;
            this.MessageDate = messageDate;
            this.MessageDedicated = messageDedicated;
            this.ModeratorAvatar = moderatorAvatar;
            this.VipAvatar = vipAvatar;
            this.UserId = userId;
            this.Badges = badges;

        }

        
        public bool Equals(StreamMessageViewModel other) => other.Id == this.id;
    }
}
