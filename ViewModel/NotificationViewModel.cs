using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using TwitchLib.Api.Helix.Models.Extensions.ReleasedExtensions;

namespace ChatBot_Sharky.ViewModel
{
    public class NotificationViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        BitmapImage imageSource;
        string titleMsg;
        string mainMsg;

        public BitmapImage ImageSource
        {
            get { return imageSource; }
            set
            {
                imageSource = value;
                OnPropertyChanged(nameof(ImageSource));
            }
        }
        public string TitleMsg
        {
            get { return titleMsg; }
            set
            {
                titleMsg = value;
                OnPropertyChanged(nameof(TitleMsg));
            }
        }
        public string MainMsg
        {
            get { return mainMsg; }
            set
            {
                mainMsg = value;
                OnPropertyChanged(nameof(MainMsg));
            }
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }
    }
}
