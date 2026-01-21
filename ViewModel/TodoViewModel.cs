using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChatBot_Sharky.Model.UserFolder;

namespace ChatBot_Sharky.ViewModel
{
    public class TodoViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        string userId;
        string userName;
        string todo;
        bool isClosed;


        public TodoViewModel()
        {

        }

        public async void GetUserName()
        {
           var user = await User.GetUserAsync(userId);
           if (user == null) return;
           UserName = user.Name;
        }

        public string UserId
        {
            get { return userId; }
            set
            {
                userId = value;
                OnPropertyChanged(nameof(userId));
                GetUserName();
            }
        }

        public string UserName
        {
            get { return userName; }
            set
            {
                userName = value;
                OnPropertyChanged(nameof(userName));
            }
        }
        public string Todo
        {
            get { return todo; }
            set
            {
                todo = value;
                OnPropertyChanged(nameof(todo));
            }
        }
        public bool IsClosed
        {
            get { return isClosed; }
            set
            {
                isClosed = value;
                OnPropertyChanged(nameof(isClosed));
            }
        }


        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }
    }
}
