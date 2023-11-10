using ChatBot_Sharky.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace ChatBot_Sharky.ViewModel
{
    public  class MainContextViewModel
    {
        public static ObservableCollection<StreamMessageViewModel> Messages = new ObservableCollection<StreamMessageViewModel>();

        public static YouTubeStatViewModel YoutubeStat { get; set; } = new YouTubeStatViewModel();

        public static StreamChatInfo Info { get; set; } = new StreamChatInfo();

        public static void GetRealTimeToView()
        {
            Thread thread = new Thread(async () =>
            {
                while (true)
                {
                    Info.Time = DateTime.Now.ToString("t");
                    await Task.Delay(1000);
                }
            });
            thread.Start();
        }
        public  static async Task AddStreamMessageViewModelAsync(string id, string userMessage, string userName, string createdAt, string userAvatar, string platformAvatar, string platformName,
           string messageColor, string nickNameColor, bool isModerator, bool isAdmin, bool isVipUser, string messageDate, bool messageDedicated,
           string moderatorAvatar, string vipAvatar)
        {
            await Task.Run(async () =>
            {
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    try
                    {
                        Messages.Add(new StreamMessageViewModel(id, userMessage, userName, createdAt, userAvatar, platformAvatar, platformName, messageColor, nickNameColor, isModerator,
                        isAdmin, isVipUser, messageDate, messageDedicated, moderatorAvatar, vipAvatar));

                    }
                    catch (Exception ex)
                    {
                        Service.SendMessage($"ошибка: {ex.Message}. В методе AddStreamMessageViewModel");
                        Service.AddCrashlog(ex);
                    }

                    if (VisualTreeHelper.GetChildrenCount(MainWindow.listChat) > 0)
                    {
                        Decorator border = VisualTreeHelper.GetChild(MainWindow.listChat, 0) as Decorator;
                        ScrollViewer scrollViewer = border.Child as ScrollViewer;
                        scrollViewer.ScrollToEnd();
                    }
                });

            });
        }
    }
}
