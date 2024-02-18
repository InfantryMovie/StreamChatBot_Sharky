using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class FundRaisingWindowViewModel : INotifyPropertyChanged
    {
        private FundRaisingViewModel _fundRaising;

        public FundRaisingViewModel FundRaising
        {
            get { return _fundRaising; }
            set
            {
                _fundRaising = value;
                OnPropertyChanged(nameof(FundRaising));
            }
        }

        public FundRaisingWindowViewModel(FundRaisingViewModel fundRaising)
        {
            FundRaising = fundRaising;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
