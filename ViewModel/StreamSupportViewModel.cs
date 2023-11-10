using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class StreamSupportViewModel : INotifyPropertyChanged, IEquatable<StreamMessageViewModel>
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        string id;
        string type;
        string message;
        string created_at;
        double amount;
        string currency;

        public string Id
        {
            get { return id; }
            set
            {
                id = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Id)));
            }
        }
        public string Type
        {
            get { return type; }
            set
            {
                type = value;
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


        public bool Equals(StreamMessageViewModel other) => other.Id == this.id;
    }
}
