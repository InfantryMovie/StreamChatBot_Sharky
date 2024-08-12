using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ChatBot_Sharky.ViewModel
{
    public class UserViewModel : BaseUserViewModel, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        UserViewModel _user;

        string avatar;
        bool isOwner;
        bool isModerator;
        bool isVip;
        bool isSub;
        int score;
        int karma;
        bool isBan;
        bool isOnline;
        string name;
        string userId;

        int totalDonateAllTime;
        int musicDonateCount;
        int elexirAllTime;
        int elexirThisStream;
        int manaAllTime;
        int manaThisStream;

        string lastLogin;        
        int totalDonateThisStream; 
        List<string> messages;     
        string platformUrl;
        string platformName;
        string alternativeName;
        string linkedAccountsId;
        string dateSub;
        string isLinked;
        string colorIsLinked;
        string gender;
        string additionalInformation;

        public string Gender
        {
            get { return gender; }
            set
            {
                gender = value;
                OnPropertyChanged(nameof(gender));
            }
        }

        public string AdditionalInformation
        {
            get { return additionalInformation; }
            set
            {
                additionalInformation = value;
                OnPropertyChanged(nameof(additionalInformation));
            }
        }

        public string ColorIsLinked
        {
            get { return colorIsLinked; }
            set
            {
                colorIsLinked = value;
                OnPropertyChanged(nameof(colorIsLinked));
            }
        }
        public string IsLinked
        {
            get { return isLinked; }
            set
            {
                isLinked = value;
                OnPropertyChanged(nameof(isLinked));
            }
        }
        public string DateSub
        {
            get { return dateSub; }
            set
            {
                dateSub = value;
                OnPropertyChanged(nameof(dateSub));
            }
        }


        public string LinkedAccountsId
        {
            get { return linkedAccountsId; }
            set
            {
                linkedAccountsId = value;
                if (string.IsNullOrEmpty(linkedAccountsId))
                {
                    ColorIsLinked = "White";
                    IsLinked = "unlinked";
                }
                else
                {
                    ColorIsLinked = "Green";
                    IsLinked = "linked";
                }
                OnPropertyChanged(nameof(linkedAccountsId));
            }
        }

        public int TotalDonateAllTime
        {
            get { return totalDonateAllTime; }
            set
            {
                totalDonateAllTime = value;
                OnPropertyChanged(nameof(totalDonateAllTime));
            }
        }

        public int MusicDonateCount
        {
            get { return musicDonateCount; }
            set
            {
                musicDonateCount = value;
                OnPropertyChanged(nameof(musicDonateCount));
            }
        }

        public int ElexirAllTime
        {
            get { return elexirAllTime; }
            set
            {
                elexirAllTime = value;
                OnPropertyChanged(nameof(elexirAllTime));
            }
        }

        public int ElexirThisStream
        {
            get { return elexirThisStream; }
            set
            {
                elexirThisStream = value;
                OnPropertyChanged(nameof(elexirThisStream));
            }
        }

        public int ManaAllTime
        {
            get { return manaAllTime; }
            set
            {
                manaAllTime = value;
                OnPropertyChanged(nameof(manaAllTime));
            }
        }

        public int ManaThisStream
        {
            get { return manaThisStream; }
            set
            {
                manaThisStream = value;
                OnPropertyChanged(nameof(manaThisStream));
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

        public string AlternativeName
        {
            get { return alternativeName; }
            set
            {
                alternativeName = value;
                OnPropertyChanged(nameof(alternativeName));
            }
        }

        public string UserId
        {
            get { return userId; }
            set
            {
                userId = value;
                OnPropertyChanged(nameof(userId));
            }
        }
        public string PlatformUrl
        {
            get { return platformUrl; }
            set
            {
                platformUrl = value;
                OnPropertyChanged(nameof(platformUrl));
            }
        }
        public UserViewModel User
        {
            get { return _user; }
            set
            {
                _user = value;
                OnPropertyChanged(nameof(User));
            }
        }
        public List<string> Messages
        {
            get { return messages; }
            set
            {
                messages = value;
                OnPropertyChanged(nameof(messages));
            }
        }

        public int TotalDonateThisStream
        {
            get { return totalDonateThisStream; }
            set
            {
                totalDonateThisStream = value;
                OnPropertyChanged(nameof(totalDonateThisStream));
            }
        }
        public string LastLogin
        {
            get { return lastLogin; }
            set
            {
                lastLogin = value;
                OnPropertyChanged(nameof(lastLogin));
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

        public string Avatar
        {
            get { return avatar; }
            set
            {
                avatar = value;
                OnPropertyChanged(nameof(avatar));
            }
        }

        public bool IsOwner
        {
            get { return isOwner; }
            set
            {
                isOwner = value;
                OnPropertyChanged(nameof(isOwner));
            }
        }

        public bool IsModerator
        {
            get { return isModerator; }
            set
            {
                isModerator = value;
                OnPropertyChanged(nameof(isModerator));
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

        public bool IsSub
        {
            get { return isSub; }
            set
            {
                isSub = value;
                OnPropertyChanged(nameof(isSub));
            }
        }

        public int Score
        {
            get { return score; }
            set
            {
                score = value;
                OnPropertyChanged(nameof(score));
            }
        }

        public int Karma
        {
            get { return karma; }
            set
            {
                karma = value;
                OnPropertyChanged(nameof(karma));
            }
        }

        public bool IsBan
        {
            get { return isBan; }
            set
            {
                isBan = value;
                OnPropertyChanged(nameof(isBan));
            }
        }

        public bool IsOnline
        {
            get { return isOnline; }
            set
            {
                isOnline = value;
                OnPropertyChanged(nameof(isOnline));
            }
        }



        public UserViewModel(User user)
        {
            Name = user.Name;
            Avatar = user.Avatar;
            Messages = new List<string>();
            Messages = user.Messages;
            TotalDonateThisStream = user.TotalDonateThisStream;
            TotalDonateAllTime = user.TotalDonateAllTime;
            LastLogin = user.LastLogin;
            IsBan = user.IsBan;
            IsModerator = user.IsModerator;
            IsOnline = user.IsOnline;
            IsOwner = user.IsOwner;
            IsSub = user.IsSub;
            IsVip = user.IsVip;
            Karma = user.Karma;
            Score = user.Score;
            User = this;
            PlatformName = user.PlatformName;
            PlatformUrl = user.PlatformUrl;
            MusicDonateCount = user.MusicDonateCount;
            ElexirAllTime = user.ElexirAllTime;
            ElexirThisStream = user.ElexirThisStream;
            ManaAllTime = user.ManaAllTime;
            ManaThisStream = user.ManaThisStream;
            MusicDonateCount = user.MusicDonateCount;
            AlternativeName = user.AlternativeName;
            UserId = user.UserId;
            LinkedAccountsId = user.LinkedAccountsId;
            DateSub = user.DateSub;
            Gender = user.Gender;
            AdditionalInformation = user.AdditionalInformation;

        }



        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public static UserViewModel AddAndGetUser(User user)
        {
            UserViewModel _user = new UserViewModel(user);

            return _user;
        }

        
    }
}
