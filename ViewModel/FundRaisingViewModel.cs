using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.FundRaisingFolder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class FundRaisingViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        string? name;
        int targetAmount;
        int currentAmount;
        int id;
        bool isClosed;
        string type;
        bool isDonationEnabled;
        string donationEnabled;
        string typeView;
        string selectedChallenge;

        public string SelectedChallenge
        {
            get { return selectedChallenge; }
            set
            {
                selectedChallenge = value;
                OnPropertyChanged(nameof(selectedChallenge));
            }
        }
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
                if (Type == "MainFundRaising")
                {
                    TypeView = "Обычный";
                }
                else
                {
                    TypeView = "Рулетка";
                }
                OnPropertyChanged(nameof(type));
            }
        }

        public string TypeView
        {
            get { return typeView; }
            set
            {
                typeView = value;
                OnPropertyChanged(nameof(typeView));
            }
        }

        public bool IsDonationEnabled
        {
            get { return isDonationEnabled; }
            set
            {
                isDonationEnabled = value;
                if (isDonationEnabled)
                {
                    DonationEnabled = "Активный";
                }
                else
                {
                    DonationEnabled = "Не Активный";
                }
                OnPropertyChanged(nameof(IsDonationEnabled));
            }
        }


        public string DonationEnabled
        {
            get { return donationEnabled; }
            set
            {
                donationEnabled = value;
                OnPropertyChanged(nameof(DonationEnabled));
            }
        }




        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }

        public async void DisableDonation()
        {
            IsDonationEnabled = false;

            if(Type == "MainFundRaising")
            {
                var fundRaising = await MainFundRaising.GetFundRaising(Id);
                fundRaising.DisableDonation();
            }
            if(Type == "FundRaisingToRandomChallenge")
            {
                var fundRaising = await FundRaisingToRandomChallenge.GetFundRaising(Id);
                fundRaising.DisableDonation();
            }
           
        }

        

        public async void EnableDonation()
        {
            IsDonationEnabled = true;

            if (Type == "MainFundRaising")
            {
                var fundRaising = await MainFundRaising.GetFundRaising(Id);
                fundRaising.EnableDonation();
            }
            if (Type == "FundRaisingToRandomChallenge")
            {
                var fundRaising = await FundRaisingToRandomChallenge.GetFundRaising(Id);
                fundRaising.EnableDonation();
            }
        }

        public async void Delete()
        {
            await Task.Run(() => { DisableDonation(); });
            IsClosed = true;
            if (Type == "MainFundRaising")
            {
                var fundRaising = await MainFundRaising.GetFundRaising(Id);
                await fundRaising.Delete();
            }
            if (Type == "FundRaisingToRandomChallenge")
            {
                var fundRaising = await FundRaisingToRandomChallenge.GetFundRaising(Id);
                await fundRaising.Delete();
            }
            SettingMainContext.FundRaisings.Remove(this);

        }
    }
}
