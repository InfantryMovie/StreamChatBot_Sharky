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
    public class DonationHistoryViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        int id;
        int fundRaisingId;
        string donationId;
        string type;
        int amount;
        string create_At;
        string userName;

        public DonationHistoryViewModel() { }
        public int Id
        {
            get { return id; }
            set
            {
                id = value;
                OnPropertyChanged(nameof(id));
            }
        }

        public string UserName
        {
            get { return userName; }
            set
            {
                userName = value;
                OnPropertyChanged(nameof(userName));
            }
        }

        public int FundRaisingId
        {
            get { return fundRaisingId; }
            set
            {
                fundRaisingId = value;
                OnPropertyChanged(nameof(fundRaisingId));
            }
        }

        public string? DonationId
        {
            get { return donationId; }
            set
            {
                donationId = value;
                OnPropertyChanged(nameof(donationId));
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

        public int Amount
        {
            get { return amount; }
            set
            {
                amount = value;
                OnPropertyChanged(nameof(amount));
            }
        }

        public string Create_At
        {
            get { return create_At; }
            set
            {
                create_At = value;
                OnPropertyChanged(nameof(create_At));
            }
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }

        public async Task DeleteAsync()
        {
            await BaseFundRaising.DeleteDonation(this);
            await DbSqlite.DeleteMainFundRaisingHistoryAsync(FundRaisingId, DonationId);
        }
    }
}
