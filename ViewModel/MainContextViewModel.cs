using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms.VisualStyles;
using System.Windows.Media;

namespace ChatBot_Sharky.ViewModel
{
    public  class MainContextViewModel 
    {
        public static ObservableCollection<WarFaceUserTeammateViewModel> warFaceUserTeammates { get; set; } = new ObservableCollection<WarFaceUserTeammateViewModel>();
        public static ObservableCollection<StreamMessageViewModel> Messages { get; set; } = new ObservableCollection<StreamMessageViewModel>();
        public static ObservableCollection<StreamSupportViewModel> StreamSupports { get; set; } = new ObservableCollection<StreamSupportViewModel>();
        public static bool IsBusy { get; set; }
        public static ObservableCollection<UserThisStreamViewModel> ListUsersThisStream { get; set; } = new ObservableCollection<UserThisStreamViewModel>();
        public static YouTubeStatViewModel YoutubeStat { get; set; } = new YouTubeStatViewModel();
        public static VkPlayLiveViewModel VkPlayLiveStat { get; set; } = new VkPlayLiveViewModel();
        public static TrovoStatViewModel TrovoStat { get; set; } = new TrovoStatViewModel();

        public static StreamChatInfo Info { get; set; } = new StreamChatInfo();
        

        public static async void GetRealTimeToView()
        {
            await Task.Run(async () =>
            {
                while (!MainWindow.CancellationTokenSource.Token.IsCancellationRequested)
                {
                    Info.Time = DateTime.Now.ToString("t");
                    await Task.Delay(1000);
                }
            });
            //MainWindow.Threads.Add(thread);
        }
        public  static async Task AddStreamMessageViewModelAsync(StreamMessage message, string nickColor, string msgColor, bool dedicated)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    Messages.Add(new StreamMessageViewModel(message.Id, message.MessageText, message.DisplayName, message.PublishedAt, message.ProfileImageUrl, message.PlatformUrl, message.PlatformName, msgColor, nickColor, message.IsChatModerator,
                    message.IsChatOwner, message.IsVipUser, message.PublishedAt, dedicated, message.ImageModerator, message.ImageVip, message.ChannelId));

                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка: {ex.Message}. В методе MainContextViewModel.AddStreamMessageViewModel");
                    Service.AddCrashlog(ex);
                }

                if (VisualTreeHelper.GetChildrenCount(MainWindow.listChat) > 0)
                {
                    Decorator border = VisualTreeHelper.GetChild(MainWindow.listChat, 0) as Decorator;
                    ScrollViewer scrollViewer = border.Child as ScrollViewer;
                    scrollViewer.ScrollToEnd();
                }
            });
        }


        public static async Task AddStreamSupportViewModel(StreamSupport support)
        {
            try
            {
                var view = new StreamSupportViewModel()
                {
                    Type = support.Type,
                    Message = support.Message,
                    Amount = support.Amount,
                    Created_at = support.Create_At.ToString("dd.MM HH:mm"),
                    Currency = support.Currency,
                    Id = support.Id,
                    Name = support.Name,
                };

                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { StreamSupports.Insert(0, view); });
                
            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка: {ex.Message}. В методе MainContextViewModel.AddStreamSupportViewModel");
                Service.AddCrashlog(ex);
            }
           
        }

        public static async Task AddStreamSupportViewModel(ObservableCollection<StreamSupportViewModel> supportList)
        {
            try
            {
                foreach (var item in supportList)
                {
                    await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { StreamSupports.Insert(0, item); });

                    
                }

                // Преобразование строковых дат в объекты DateTimeOffset и сортировка
                //StreamSupports = new ObservableCollection<StreamSupportViewModel>(StreamSupports.OrderByDescending(support => DateTimeOffset.Parse(support.Created_at)));

            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка: {ex.Message}. В методе MainContextViewModel.AddStreamSupportViewModel");
                Service.AddCrashlog(ex);
            }
        }

    }
}
