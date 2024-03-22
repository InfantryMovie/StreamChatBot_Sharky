using System.ComponentModel;

namespace ChatBot_Sharky.ViewModel
{
    public class StreamChatInfo : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        string? time;
        string? dote;
        int currentIndex;
        int totalIndex;
        string? msgIndex;
        int progresIndex;

        public int ProgresIndex
        {
            get { return this.progresIndex; }
            set
            {
                progresIndex = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.ProgresIndex)));
            }
        }

        public string Time
        {
            get { return this.time; }
            set
            {
                time = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Time)));
            }
        }
        public string Dote
        {
            get { return this.dote; }
            set
            {
                dote = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Dote)));
            }
        }

        public int CurrentIndex
        {
            get { return this.currentIndex; }
            set
            {
                currentIndex = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.CurrentIndex)));
            }
        }

        public int TotalIndex
        {
            get { return this.totalIndex; }
            set
            {
                totalIndex = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.TotalIndex)));
            }
        }

        public string MsgIndex
        {
            get { return this.msgIndex; }
            set
            {
                msgIndex = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.MsgIndex)));
            }
        }


    }
}