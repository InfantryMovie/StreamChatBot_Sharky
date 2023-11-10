using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class YouTubeStatViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        string viewers;
        string dislike;
        string like;
        bool isOnlie;

        public bool IsOnlie
        {
            get { return isOnlie; }
            set
            {
                isOnlie = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.isOnlie)));
            }
        }

        public string Viewers
        {
            get { return viewers; }
            set
            {
                viewers = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.viewers)));
            }
        }

        public string Dislike
        {
            get { return dislike; }
            set
            {
                dislike = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.dislike)));
            }
        }



        public string Like
        {
            get { return like; }
            set
            {
                like = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.like)));
            }
        }
    }
}
