using ChatBot_Sharky.Model.CommandsFolder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class MinecraftBuffRateViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        string hp;
        string maxhp;
        string attackSpeed;
        string armor;
        string attackPower;
        string speed;

        public MinecraftBuffRateViewModel()
        {
            
        }

        public string Hp
        {
            get { return hp; }
            set
            {
                hp = value;
                OnPropertyChanged(nameof(hp));
            }
        }
        public string MaxHp
        {
            get { return maxhp; }
            set
            {
                maxhp = value;
                OnPropertyChanged(nameof(maxhp));
            }
        }
        public string AttackSpeed
        {
            get { return attackSpeed; }
            set
            {
                attackSpeed = value;
                OnPropertyChanged(nameof(attackSpeed));
            }
        }
        public string Armor
        {
            get { return armor; }
            set
            {
                armor = value;
                OnPropertyChanged(nameof(armor));
            }
        }
        public string AttackPower
        {
            get { return attackPower; }
            set
            {
                attackPower = value;
                OnPropertyChanged(nameof(attackPower));
            }
        }
        public string Speed
        {
            get { return speed; }
            set
            {
                speed = value;
                OnPropertyChanged(nameof(speed));
            }
        }


        public void LoadRateToViewModel()
        {
            if (string.IsNullOrEmpty(MinecraftCommand.BuffCommand)) return;

            string fullname = MinecraftCommand.BuffCommand;
            string[] parts = fullname.Split(' ');
            string fullRate = parts[2].Trim('"');
            string[] partsRate = fullRate.Split(",");
            Hp = partsRate[0];
            MaxHp = partsRate[1];
            AttackSpeed = partsRate[2];
            Armor = partsRate[3];
            AttackPower = partsRate[4];
            Speed = partsRate[5];
        }
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }
    }
}
