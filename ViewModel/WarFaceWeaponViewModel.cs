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

    public class RouletteWeaponViewModel : INotifyPropertyChanged
    {
        string weaponName;
        Uri weaponUri;
        bool isSelected;
        int id;
        public string WeaponName
        {
            get { return weaponName; }
            set
            {
                weaponName = value;
                OnPropertyChanged(nameof(weaponName));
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

        public Uri WeaponUri
        {
            get { return weaponUri; }
            set
            {
                weaponUri = value;
                OnPropertyChanged(nameof(weaponUri));
            }
        }

        public bool IsSelected
        {
            get { return isSelected; }
            set
            {
                isSelected = value;
                OnPropertyChanged(nameof(isSelected));
            }
        }



        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
