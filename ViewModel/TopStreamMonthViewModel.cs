using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class TopStreamMonthViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        ObservableCollection<TopStreamMonthViewModel> topStreamMonths = new ObservableCollection<TopStreamMonthViewModel>();
        string name;
        string amount;

        public ObservableCollection<TopStreamMonthViewModel> TopStreamMonths
        {
            get => topStreamMonths;
            set
            {
                topStreamMonths = value;
                OnPropertyChanged(nameof(topStreamMonths));
            }
        }
        public string Amount
        {
            get { return amount; }
            set
            {
                amount = value;
                OnPropertyChanged(nameof(amount));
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



        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }
    }
}
