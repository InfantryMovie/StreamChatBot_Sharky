using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class GoodGameStatViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        string viewers;

        public string Viewers
        {
            get { return viewers; }
            set
            {
                viewers = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Viewers)));
            }
        }
    }
}
