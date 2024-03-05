using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class WarFaceWeaponViewModel : INotifyPropertyChanged
    {
         string weaponName;
         Uri weaponUri;

        public string WeaponName
        {
            get { return weaponName; }
            set
            {
                weaponName = value;
                OnPropertyChanged(nameof(weaponName));
            }
        }

        public Uri WeaponUri
        {
            get { return weaponUri; }
            set
            {
                weaponUri = value;
                OnPropertyChanged(nameof(weaponUri));
            }
        }



        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
