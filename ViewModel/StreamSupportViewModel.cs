using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class StreamSupportViewModel : INotifyPropertyChanged, IEquatable<StreamSupportViewModel>
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        string id;
        string type;
        string message;
        string created_at;
        double amount;
        string currency;
        string name;
        double amount_in_user_currency;
        string borderColor;
        string platformName;

        public string Id
        {
            get { return id; }
            set
            {
                id = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Id)));
            }
        }

        public string PlatformName
        {
            get { return platformName; }
            set
            {
                platformName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.PlatformName)));
            }
        }




        public string BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.BorderColor)));
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Name)));
            }
        }
        public string Type
        {
            get { return type; }
            set
            {
                type = value;
                if(Type == "music" || Type == "music_promo")
                {
                    BorderColor = "#11adff";
                }

                if (Type == "donation")
                {
                    BorderColor = "DarkOrange";
                }

                if (Type == "TrovoSpell")
                {
                    BorderColor = "#03ff77";
                }

                if (Type == "TrovoGirfSub")
                {
                    BorderColor = "#ac2dff";
                }

                if (Type == "TrovoRaid")
                {
                    BorderColor = "#03ff77";
                }

                if (Type == "TrovoSub")
                {
                    BorderColor = "#ac2dff";
                }



                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Type)));
            }
        }

        public string Message
        {
            get { return message; }
            set
            {
                message = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Message)));
            }
        }

        public string Created_at
        {
            get { return created_at; }
            set
            {
                created_at = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Created_at)));
            }
        }

        public double Amount_in_user_currency
        {
            get { return amount_in_user_currency; }
            set
            {
                amount_in_user_currency = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Amount_in_user_currency)));
            }
        }

        public double Amount
        {
            get { return amount; }
            set
            {
                amount = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Amount)));
            }
        }

        public string Currency
        {
            get { return currency; }
            set
            {
                currency = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Currency)));
            }
        }


        public bool Equals(StreamSupportViewModel other) => other.Id == this.id;
    }
}
