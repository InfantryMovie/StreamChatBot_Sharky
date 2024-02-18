using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class FundRaisingViewModelToRandomChallenge : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        string? name;
        int targetAmount;
        int currentAmount;
        int id;
        bool isClosed;
        string type;
        bool isDonationEnabled;

        public string? Name
        {
            get { return name; }
            set
            {
                name = value;
                OnPropertyChanged(nameof(name));
            }
        }

        public int TargetAmount
        {
            get { return targetAmount; }
            set
            {
                targetAmount = value;
                OnPropertyChanged(nameof(targetAmount));
            }
        }

        public int CurrentAmount
        {
            get { return currentAmount; }
            set
            {
                currentAmount = value;
                OnPropertyChanged(nameof(currentAmount));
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

        public bool IsClosed
        {
            get { return isClosed; }
            set
            {
                isClosed = value;
                OnPropertyChanged(nameof(isClosed));
            }
        }

        public string Type
        {
            get { return type; }
            set
            {
                type = value;
                OnPropertyChanged(nameof(type));
            }
        }

        public bool IsDonationEnabled
        {
            get { return isDonationEnabled; }
            set
            {
                isDonationEnabled = value;
                OnPropertyChanged(nameof(isDonationEnabled));
            }
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
