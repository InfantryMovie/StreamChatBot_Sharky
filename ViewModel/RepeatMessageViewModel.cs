using ChatBot_Sharky.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class RepeatMessageViewModel : INotifyPropertyChanged, IComparable<RepeatMessageViewModel>
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public string message;
        public int delay;
        public bool isRun;
        public int id;
        public int messageCount;

        public string Message
        {
            get { return message; }
            set
            {
                message = value;
                OnPropertyChanged("Message");
            }
        }

        public int Delay
        {
            get { return delay; }
            set
            {
                delay = value;
                OnPropertyChanged("Delay");
            }
        }

        public bool IsRun
        {
            get { return isRun; }
            set
            {
                isRun = value;
                OnPropertyChanged("IsRun");
            }
        }

        public int Id
        {
            get { return id; }
            set
            {
                id = value;
                OnPropertyChanged("Id");
            }
        }

        public int MessageCount
        {
            get { return messageCount; }
            set
            {
                messageCount = value;
                OnPropertyChanged("MessageCount");
            }
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public int CompareTo(RepeatMessageViewModel? other)
        {
            return other.Id.CompareTo(this.Id);
        }

        public async Task Delete()
        {
            RepeatMessage.DeleteRepeatMessage(Id);
            await SettingMainContext.DeleteRepeatMessageViewModel(this);
        }
    }
}
