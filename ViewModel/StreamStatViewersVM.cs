using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitchLib.Api.Helix.Models.Charity.GetCharityCampaign;

namespace ChatBot_Sharky.ViewModel
{
    public class StreamStatViewersVM : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        string logoUrl;
        string viewers;

        public string LogoUrl
        {
            get { return logoUrl; }
            set
            {
                logoUrl = value;
                OnPropertyChanged(nameof(LogoUrl));
            }
        }

        public string Viewers
        {
            get { return viewers; }
            set
            {
                viewers = value;
                OnPropertyChanged(nameof(Viewers));
            }
        }



        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }
    }
}
