using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Util;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;
using Newtonsoft.Json.Linq;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Threading.Channels;
using ChatBot_Sharky.Model.User;

namespace ChatBot_Sharky.Model.StreamPlatform
{
    public class YouTube : StreamPlatform
    {
        private Dictionary<string, string> youtubeEmojis = new Dictionary<string, string>();

        private YouTube _youTube;
        private static YouTubeService _youtubeService;
        private static YouTubeService _youtubeServiceSharky;
        private static UserCredential _userCredential;
        private static UserCredential _userCredentialSharky;

        private int dislikeCount;
        private string _videoId;
        private string _liveChatId;

        private bool chekerNewMessageStatus;

        public bool ChekerNewMessageStatus
        {
            get { return chekerNewMessageStatus; }
            set { chekerNewMessageStatus = value; }
        }
        public string LiveChatId
        {
            get { return _liveChatId; }
            set { _liveChatId = value; }
        }
        public string VideoId
        {
            get { return _videoId; }
            set { _videoId = value; }
        }
        public int DislikeCount
        {
            get { return dislikeCount; }
            set { dislikeCount = value; }
        }

        public YouTube(string platformUrl) : base()
        {
            PlatformUrl = platformUrl;
        }

        public override async Task ConnectStream()
        {
            await Task.Run(async () =>
            {
                try
                {
                    _youTube = new YouTube("https://i.ibb.co/mXmDXQN/youtube.png");
                    string clientId = File.ReadAllText("C:/Users/Дамир/Documents/Project/в разработке/Keys/clientId.TXT");
                    string clientSecret = File.ReadAllText("C:/Users/Дамир/Documents/Project/в разработке/Keys/clientSecret.TXT");
                    //извлекаем токен
                    string[] scopes = { "https://www.googleapis.com/auth/youtube.readonly", "https://www.googleapis.com/auth/youtube" };
                    var credentials = GoogleWebAuthorizationBroker.AuthorizeAsync(
                        new ClientSecrets
                        {
                            ClientId = clientId,
                            ClientSecret = clientSecret,
                        },
                        scopes, "user", CancellationToken.None).Result;
                    await GoogleWebAuthorizationBroker.ReauthorizeAsync(credentials, CancellationToken.None);

                    //если токен устарел, обновляем его
                    if (credentials.Token.IsExpired(SystemClock.Default))
                        credentials.RefreshTokenAsync(CancellationToken.None).Wait();

                    _userCredential = credentials;
                    _youTube.AccessToken = _userCredential.Token.AccessToken;

                    var youtubeService = new YouTubeService(new BaseClientService.Initializer()
                    {
                        HttpClientInitializer = credentials
                    });
                    _youtubeService = youtubeService;
                    Service.SendMessage("Youtube: Owner успешно авторизирован");

                    string[] streamInfo = { "snippet", "statistics", "status" };
                    var request = youtubeService.LiveBroadcasts.List(streamInfo);
                    request.Mine = true;
                    var listRequest = await request.ExecuteAsync();

                    if (listRequest == null)
                    {
                        return;
                    }

                    foreach (var item in listRequest.Items)
                    {
                        if (item.Status == null)
                        {
                            continue;
                        }

                        if (item.Status.LifeCycleStatus == "live" || item.Status.LifeCycleStatus == "ready") // если стрим уже запущен или ожидает запуска
                        {
                            _videoId = item.Id;
                            LiveChatId = item.Snippet.LiveChatId;
                            ChannelId = item.Snippet.ChannelId;

                            //получаем теги стрима
                            var videosListRequest = _youtubeService.Videos.List("snippet");
                            videosListRequest.Id = VideoId;
                            var videoListResponse = await videosListRequest.ExecuteAsync();
                            var videoTags = videoListResponse.Items[0].Snippet.Tags;
                            if (videoTags.Count > 0)
                            {
                                await AddStreamTag(videoTags.ToList());

                                Service.SendMessage($"YouTube: Найден стрим по игре ... ");
                            }

                            //await PaidCommand.LoadPaidCommand();

                            ConnectChat();
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {

                    Service.AddCrashlog(ex);
                    Service.SendMessage($"ошибка: {ex.Message}. В методе YouTube.ConnectStream");
                }
                
            });
        }

        public override Task ReConnectStream()
        {
            throw new NotImplementedException();
        }

        public override void ConnectChat()
        {
            /*
            * текущий метод раз в 5 секунд отправляет запрос ютубу, и получает весь чат со стрима.
            * далее весь этот чат отрпавляется в метод ChekNewMessage в котором мы сортируем новые сообщения от старых
            */

            Thread thread = new Thread(async () =>
            {

                while (true)
                {
                    try
                    {
                        var request = _youtubeService.LiveChatMessages.List(LiveChatId, new Repeatable<string>(new string[3] { "id", "snippet", "authorDetails" }));
                        request.AddCredential(_userCredential);
                        request.MaxResults = 500;

                        var listRequest = await request.ExecuteAsync();
                        listRequest.PollingIntervalMillis = 5000;
                        if (listRequest == null)
                        {
                            continue;
                        }

                        if (!listRequest.Items.Any())
                        {
                            continue;
                        }

                        if (ChekerNewMessageStatus == false)
                        {
                            ChekNewMessage(listRequest.Items);
                        }
                        else
                        {
                            while (true)
                            {
                                if (ChekerNewMessageStatus == false)
                                {
                                    ChekNewMessage(listRequest.Items);
                                    break;
                                }
                                else
                                    await Task.Delay(100);
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        Service.AddCrashlog(ex);
                        Service.SendMessage($"ошибка {ex.Message} в методе YouTubeGetLiveChatMessagesAsync");
                    }

                    await Task.Delay(5000);
                }
            });
            thread.Start();

        }

        public void ChekNewMessage(IList<LiveChatMessage> messages)
        {
            if (messages == null)
                return;

            Thread thread = new Thread(async () =>
            {
                try
                {
                    ChekerNewMessageStatus = true;
                    foreach (var item in messages)
                    {
                        if (item.Snippet.TextMessageDetails == null)
                            continue;


                        if (item.Snippet.TextMessageDetails.MessageText == null && item.AuthorDetails.DisplayName == "Bot Sharky")
                            continue;


                        if (await StreamMessage.ChekNewMessageAsync(item.Id.ToString()))
                            continue;


                        bool vipUser = false;
                        string moderatorImg = "";
                        string vipImg = "";               

                        if(await VipUser.ChekContainsUser(item.AuthorDetails.ChannelId))
                        {
                            vipUser = true;
                            vipImg = $"https://i.ibb.co/j6PTDq4/premium.png";
                        }

                        bool dedicated = false;
                        if (item.Snippet.TextMessageDetails.MessageText.ToLower().Contains($"дамир") || (item.Snippet.TextMessageDetails.MessageText.ToLower().Contains($"борода")))
                            dedicated = true;

                        if (item.AuthorDetails.IsChatModerator == true)
                            moderatorImg = @"https://i.ibb.co/syx3Nd4/wrench.png";

                        if (item.AuthorDetails.DisplayName == "Bot Sharky")
                        {
                            dedicated = false;
                            moderatorImg = "";
                            vipImg = "";
                        }

                        string avatar = item.AuthorDetails.ProfileImageUrl.Replace("yt3", "yt4");

                        await StreamMessage.AddStreamMessageAsync(item.Id, item.AuthorDetails.DisplayName, avatar, item.AuthorDetails.ChannelId, (bool)item.AuthorDetails.IsChatModerator,
                            (bool)item.AuthorDetails.IsChatOwner, item.Snippet.TextMessageDetails.MessageText, false, Convert.ToString(DateTime.Parse(item.Snippet.PublishedAt.ToString()).ToString("t")),
                            vipUser, moderatorImg, vipImg, dedicated, _youTube.PlatformUrl, "youtube");

                        /*
                        //проверяем первое ли сообщение от этого пользователя, если первое то добавляем его в спиоск зрителей этого стрима
                        ChekUserOnStream(item.AuthorDetails.ChannelId);

                        //проверяем есть ли текущий пользователь в нашей базе, если нет - добавляем, если есть то запускаем обработку баллов за сообщение.
                        ChekNewUser(item.Snippet.AuthorChannelId, item.Snippet.PublishedAt, item.Snippet.TextMessageDetails.MessageText, item.AuthorDetails.DisplayName, newMessage);

                        //если пришло сообщение от человека который уже в базе и в списке Users но у него изменился ник, вносим изменения в текущий список и обновляем данные в базе
                        ChekReNameUser(item.AuthorDetails.ChannelId, item.AuthorDetails.DisplayName);

                        //далее запускаем проверку тещкущего сообщения на наличие команд

                        if (item.Snippet.TextMessageDetails.MessageText != null)
                            _ = Task.Run(() => ChatCommandCheker(item.Snippet.TextMessageDetails.MessageText,
                                item.Snippet.PublishedAt,
                                item.AuthorDetails.DisplayName,
                                (bool)item.AuthorDetails.IsChatModerator,
                                (bool)item.AuthorDetails.IsChatOwner,
                                item.AuthorDetails.ChannelId,
                                "youtube", newMessage)); */
                    }

                    ChekerNewMessageStatus = false;
                }
                catch (Exception ex)
                {
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"ошибка {ex.Message} в методе ChekerNewMessage");
                    ChekerNewMessageStatus = false;
                }
            });
            thread.Start();
        }

        public override void ReConnectChat()
        {
            throw new NotImplementedException();
        }

        public override Task GetStreamStat()
        {
            throw new NotImplementedException();
        }

        public override Task SendMessage()
        {
            throw new NotImplementedException();
        }
    }
}
