using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
        public event PropertyChangedEventHandler? PropertyChanged;
        public static ObservableCollection<WarFaceUserTeammateViewModel> warFaceUserTeammates { get; set; } = new ObservableCollection<WarFaceUserTeammateViewModel>();
        public static ObservableCollection<StreamMessageViewModel> Messages { get; set; } = new ObservableCollection<StreamMessageViewModel>();
        public static ObservableCollection<StreamMessageViewModel> MessagesOnScreen { get; set; } = new ObservableCollection<StreamMessageViewModel>();
        public static bool IsBusy { get; set; }
        public static ObservableCollection<UserThisStreamViewModel> ListUsersThisStream { get; set; } = new ObservableCollection<UserThisStreamViewModel>();
        public static ObservableCollection<GameRequestViewModel> GameRequests { get; set; } = new ObservableCollection<GameRequestViewModel>();
        public static YouTubeStatViewModel YoutubeStat { get; set; } = new YouTubeStatViewModel();
        public static VkPlayLiveViewModel VkPlayLiveStat { get; set; } = new VkPlayLiveViewModel();
        public static TrovoStatViewModel TrovoStat { get; set; } = new TrovoStatViewModel();
        public static GoodGameStatViewModel GoodGameStat { get; set; } = new GoodGameStatViewModel();
        public static TwitchStatViewModel TwitchStat { get; set; } = new TwitchStatViewModel();
        public static VkVideoStatViewModel VkVideoStat { get; set; } = new VkVideoStatViewModel();
        public static StreamChatInfo Info { get; set; } = new StreamChatInfo();
        public static ObservableCollection<StreamSupportViewModel> StreamSupports { get ; set; } = new ObservableCollection<StreamSupportViewModel>();
        public static ObservableCollection<UserViewModel> Users { get; set; } = new ObservableCollection<UserViewModel>();
        public static ObservableCollection<BoostyUserViewModel> BoostyUsers { get; set; } = new ObservableCollection<BoostyUserViewModel>();
        public static FilteredUsersViewModel FiltredUser { get; set; } = new FilteredUsersViewModel();
        public static FilteredBoostyUsersViewModel BoostyFiltredUser { get; set; } = new FilteredBoostyUsersViewModel();
        public static FundRaisingViewModel FundRaising { get; set; } = new FundRaisingViewModel();
        public static TopStreamViewModel TopStreams { get; set; } = new TopStreamViewModel();
        public static TopStreamViewModel TopStreamsMonths { get; set; } = new TopStreamViewModel();
        public static ObservableCollection<StreamStatViewersVM> StreamStats { get; set; } = new ObservableCollection<StreamStatViewersVM>();

        public static async Task UpdateStreamViewersAsync(string logoUrl, int viewers)
        {
            //метод для обновления счетчика онлайна рядом с вебкой

            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                if (StreamStats.Any(y => y.LogoUrl == logoUrl))
                {
                    //уже добавлен, обновляем кол-во зрителей
                    var streamStat = StreamStats.FirstOrDefault(y => y.LogoUrl == logoUrl);
                    if (streamStat != null)
                    {
                        streamStat.Viewers = viewers.ToString();
                    }
                }
                else
                {
                    //еще не добавлен
                    StreamStats.Add(new StreamStatViewersVM() { LogoUrl = logoUrl, Viewers = viewers.ToString() });
                }

                //сортировка списка от числа зрителей
                var sortedList = StreamStats.OrderByDescending(x => int.Parse(x.Viewers)).ToList();
                StreamStats.Clear(); 
                foreach (var item in sortedList)
                {
                    StreamStats.Add(item); 
                }


            });
        }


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
        public  static async Task AddStreamMessageViewModelAsync(StreamMessage message, string nickColor, string msgColor, bool dedicated, string[] badges)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    Messages.Add(new StreamMessageViewModel(message.Id, message.MessageText, message.DisplayName, message.PublishedAt, message.ProfileImageUrl, message.PlatformUrl, message.PlatformName, msgColor, nickColor, message.IsChatModerator,
                    message.IsChatOwner, message.IsVipUser, message.PublishedAt, dedicated, message.ImageModerator, message.ImageVip, message.ChannelId, badges, message.IsSub));

                    
                    if(!message.Id.StartsWith("bot_id") &&  !message.DisplayName.Contains("Sharky") && !message.DisplayName.Contains("InfantryMan") && !message.DisplayName.Contains("InfantryMovie"))
                    {
                        MessagesOnScreen.Add(new StreamMessageViewModel(message.Id, message.MessageText, message.DisplayName, message.PublishedAt, message.ProfileImageUrl, message.PlatformUrl, message.PlatformName, msgColor, nickColor, message.IsChatModerator,
                        message.IsChatOwner, message.IsVipUser, message.PublishedAt, dedicated, message.ImageModerator, message.ImageVip, message.ChannelId, badges, message.IsSub));

                    }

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

                if (message.Id == "bot_id") return;


                if(OnScreenChatWindow._window != null)
                {
                    await OnScreenChatWindow._window.MessageAndScrollToBottom(MessagesOnScreen);
                }


                

               
            });
        }


        public static async Task AddGameRequestAsync(GameRequest req)
        {
            try
            {
                var view = new GameRequestViewModel() 
                {
                    Id = req.Id,
                    Request = req.Request,
                    UserId = req.UserId,
                    UserName = req.UserName,
                    UserAvatar = req.UserAvatar
                };

                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { GameRequests.Add(view); });

            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка: {ex.Message}. В методе MainContextViewModel.AddStreamSupportViewModel");
                Service.AddCrashlog(ex);
            }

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
                    Created_at = support.Create_At.ToString(),
                    Currency = support.Currency,
                    Id = support.Id,
                    Name = support.Name,
                    PlatformName = support.PlatformName
                };

                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { StreamSupports.Insert(0, view); });
                
            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка: {ex.Message}. В методе MainContextViewModel.AddStreamSupportViewModel");
                Service.AddCrashlog(ex);
            }
           
        }

        

    }
}
