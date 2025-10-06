using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class MinecraftCommandViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        string name;
        bool negative;
        int amount;
        int donationCost;
        int coolDownTime;
        bool isCoolDown;
        string type; // roulette / chat / all
        string? command;
        int commandCount;
        string[]? groupCommand;
        Uri imgPath;

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                OnPropertyChanged("Name");
            }
        }

        public Uri ImgPath
        {
            get { return imgPath; }
            set
            {
                imgPath = value;
                OnPropertyChanged("ImgPath");
            }
        }

        public bool Negative
        {
            get { return negative; }
            set
            {
                negative = value;
                OnPropertyChanged("Negative");
            }
        }

        public int Amount
        {
            get { return amount; }
            set
            {
                amount = value;
                OnPropertyChanged("Amount");
            }
        }

        public int DonationCost
        {
            get { return donationCost; }
            set
            {
                donationCost = value;
                OnPropertyChanged("DonationCost");
            }
        }

        public int CoolDownTime
        {
            get { return coolDownTime; }
            set
            {
                coolDownTime = value;
                OnPropertyChanged("CoolDownTime");
            }
        }

        public bool IsCoolDown
        {
            get { return isCoolDown; }
            set
            {
                isCoolDown = value;
                OnPropertyChanged("IsCoolDown");
            }
        }

        public string Type
        {
            get { return type; }
            set
            {
                type = value;
                OnPropertyChanged("Type");
            }
        }

        public string? Command
        {
            get { return command; }
            set
            {
                command = value;
                OnPropertyChanged("Command");
            }
        }

        public int CommandCount
        {
            get { return commandCount; }
            set
            {
                commandCount = value;
                OnPropertyChanged("CommandCount");
            }
        }

        public string[]? GroupCommand
        {
            get { return groupCommand; }
            set
            {
                groupCommand = value;
                OnPropertyChanged("GroupCommand");
            }
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
