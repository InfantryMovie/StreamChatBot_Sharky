using System.ComponentModel;

namespace ChatBot_Sharky.ViewModel
{
    public class StreamChatInfo : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        string? time;
        public string Time
        {
            get { return this.time; }
            set
            {
                time = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Time)));
            }
        }
    }
}