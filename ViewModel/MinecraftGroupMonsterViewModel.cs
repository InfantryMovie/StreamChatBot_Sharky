using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class MinecraftGroupMonsterViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        int id;
        string groupName;
        string command;
        Uri groupImageUrl;
        bool isOn;
        double donationCost;
        string lastUse;


        public int Id
        {
            get { return id; }
            set
            {
                id = value;
                OnPropertyChanged("Id");
            }
        }

        public string GroupName
        {
            get { return groupName; }
            set
            {
                groupName = value;
                OnPropertyChanged("GroupName");
            }
        }

        public string Command
        {
            get { return command; }
            set
            {
                command = value;
                OnPropertyChanged("Command");
            }
        }

        public Uri GroupImageUrl
        {
            get { return groupImageUrl; }
            set
            {
                groupImageUrl = value;
                OnPropertyChanged("GroupImageUrl");
            }
        }

        public bool IsOn
        {
            get { return isOn; }
            set
            {
                isOn = value;
                OnPropertyChanged("IsOn");
            }
        }

        public double DonationCost
        {
            get { return donationCost; }
            set
            {
                donationCost = value;
                OnPropertyChanged("DonationCost");
            }
        }

        public string LastUse
        {
            get { return lastUse; }
            set
            {
                lastUse = value;
                OnPropertyChanged("LastUse");
            }
        }


        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
