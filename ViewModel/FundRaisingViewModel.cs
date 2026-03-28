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
        string procent;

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

        public string Procent
        {
            get { return procent; }
            set
            {
                procent = value;
                OnPropertyChanged(nameof(Procent));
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

                if (currentAmount == 0)
                {
                    Procent = "0% (0 РУБ)";
                }
                else
                {
                    Procent = Math.Round((double)CurrentAmount / (double)TargetAmount * 100,0).ToString() + $"% ({CurrentAmount}/{TargetAmount} РУБ)";
                }
                    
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
            MainFundRaising f = await MainFundRaising.GetFundRaising(Id);
            if (f == null) return;

            f.DisableDonation();
        }

        public async void UpdateTargetAmount(int targetAmount)
        {
            int oldTargetAmount = TargetAmount;
            TargetAmount = targetAmount;
            var fundRaising = await MainFundRaising.GetFundRaising(Id);
            if (fundRaising != null)
            {
                await fundRaising.UpdateTargetAmount(Id, targetAmount);

                Service.SendMessage($"Для сбора {Name}, увеличена сумма сбора c {oldTargetAmount} до {targetAmount}");
                return;
            }
            else
            {
                var fundRaisingRandomChallange = await FundRaisingToRandomChallenge.GetFundRaising(Id);
                if(fundRaisingRandomChallange == null)
                {
                    Service.SendMessage($"Не найден сбора для увеличения суммы сбора!");
                    return;
                } 
                    

                await fundRaisingRandomChallange.UpdateTargetAmount(Id, targetAmount);
                Service.SendMessage($"Для сбора {Name}, увеличена сумма сбора c {oldTargetAmount} до {targetAmount}");
                return;
            }

            

        }

        internal async Task UpdateNameAsync(string text)
        {
            var fundRaising = await MainFundRaising.GetFundRaising(Id);
            if (fundRaising != null)
            {
                await fundRaising.UpdateName(Id, text);

                Service.SendMessage($"Для сбора {Name}, изменили название на {text}");
                return;
            }
        }

        internal async Task UpdateCurrentAmountAsync(int currentAmount)
        {

            var fundRaising = await MainFundRaising.GetFundRaising(Id);
            if (fundRaising != null)
            {
                await fundRaising.UpdateCurrentAmount(Id, currentAmount);

                Service.SendMessage($"Для сбора {Name}, установлен параметр currentAmount на {currentAmount}");
                return;
            }
            
        }

        public async void EnableDonation()
        {
            IsDonationEnabled = true;
            MainFundRaising f = await MainFundRaising.GetFundRaising(Id);
            if (f == null) return;

            f.EnableDonation();
        }

        public async void Delete()
        {
            IsDonationEnabled = false;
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
