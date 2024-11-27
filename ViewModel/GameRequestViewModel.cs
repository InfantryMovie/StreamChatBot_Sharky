using ChatBot_Sharky.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatBot_Sharky.ViewModel
{
    public class GameRequestViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        string id;
        string request;
        string userId;
        string userName;
        string userAvatar;
        string type;

        public string Id
        {
            get { return id; }
            set
            {
                id = value;
                OnPropertyChanged(id);
            }
        }

        public string Type
        {
            get { return type; }
            set
            {
                type = value;
                OnPropertyChanged(type);
            }
        }

        public string Request
        {
            get { return request; }
            set
            {
                request = value;
                OnPropertyChanged(request);
            }
        }

        public string UserId
        {
            get { return userId; }
            set
            {
                userId = value;
                OnPropertyChanged(userId);
            }
        }

        public string UserName
        {
            get { return userName; }
            set
            {
                userName = value;
                OnPropertyChanged(userName);
            }
        }

        public string UserAvatar
        {
            get { return userAvatar; }
            set
            {
                userAvatar = value;
                OnPropertyChanged(userAvatar);
            }
        }
        public async Task Delete()
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { MainContextViewModel.GameRequests.Remove(this); });
            await GameRequest.DeleteGameRequestAsync(Id);
        }


        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
