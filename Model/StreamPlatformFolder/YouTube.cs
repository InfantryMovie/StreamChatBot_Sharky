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
using ChatBot_Sharky.Model.UserFolder;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Util.Store;
using ChatBot_Sharky.Model.CommandsFolder;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public class YouTube : StreamPlatform
    {
        private Dictionary<string, string> youtubeEmojis = new Dictionary<string, string>();

        private static YouTube _youTube = new YouTube();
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

        public YouTube() : base()
        {
            StreamTags = new List<string>();
        }

        public static async Task<YouTube> GetYouTube()
        {
            return await Task.FromResult(_youTube);
        }
        public static async Task StartYouTube()
        {
            await Task.Run(async () => 
            {
                YouTube youTube = new YouTube();
                youTube.PlatformUrl = "https://i.ibb.co/mXmDXQN/youtube.png";
                _youTube = youTube;
                await _youTube.MainAuth();
                await _youTube.SharkyAuth();
                await _youTube.ConnectStream();
                await BaseCommand.LoadAllCommands();
            });
        }
        async Task MainAuth()
        {
            await Task.Run(async () => 
            {
                try
                {
                    string clientId = File.ReadAllText("C:/Users/Дамир/Documents/Project/в разработке/Keys/clientId.TXT");
                    string clientSecret = File.ReadAllText("C:/Users/Дамир/Documents/Project/в разработке/Keys/clientSecret.TXT");

                    // Указываем пользовательское место хранения данных
                    var dataStore = new FileDataStore("C:/custom/directory", true);

                    // Проверяем наличие токена в хранилище
                    TokenResponse token = await dataStore.GetAsync<TokenResponse>("mainToken");

                    // Если токен отсутствует или устарел, перевыполняем авторизацию
                    if (token == null || token.IsExpired(SystemClock.Default))
                    {
                        // Инициализируем OAuth2 авторизацию
                        UserCredential credential;
                        credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                                new ClientSecrets
                                {
                                    ClientId = clientId,
                                    ClientSecret = clientSecret,
                                },
                                new[] { "https://www.googleapis.com/auth/youtube.readonly", "https://www.googleapis.com/auth/youtube" },
                                "main",
                                CancellationToken.None,
                                dataStore
                            ).Result;

                        // Получаем и сохраняем новый токен
                        token = credential.Token;
                        _userCredential = credential;
                        _youTube.AccessToken = _userCredential.Token.AccessToken;
                        await dataStore.StoreAsync("mainToken", token);
                    }


                    // Если токен устарел, обновляем его
                    if (token.IsExpired(SystemClock.Default))
                    {
                        var refreshToken = token.RefreshToken;
                        var credential = new UserCredential(new GoogleAuthorizationCodeFlow(
                            new GoogleAuthorizationCodeFlow.Initializer()
                            {
                                ClientSecrets = new ClientSecrets
                                {
                                    ClientId = clientId,
                                    ClientSecret = clientSecret
                                },
                                DataStore = dataStore
                            }
                        ), "main", token);
                        credential.RefreshTokenAsync(CancellationToken.None).Wait();
                        _userCredential = credential;
                        _youTube.AccessToken = _userCredential.Token.AccessToken;
                        await dataStore.StoreAsync("mainToken", token);
                    }
                    else
                    {
                        _userCredential = new UserCredential(new GoogleAuthorizationCodeFlow(
                            new GoogleAuthorizationCodeFlow.Initializer
                            {
                                ClientSecrets = new ClientSecrets
                                {
                                    ClientId = clientId,
                                    ClientSecret = clientSecret
                                }
                            }),
                            "main",
                            token);

                        _youTube.AccessToken = _userCredential.Token.AccessToken;
                    }

                    var youtubeService = new YouTubeService(new BaseClientService.Initializer()
                    {
                        HttpClientInitializer = _userCredential
                    });
                    _youtubeService = youtubeService;

                    Service.SendMessage("Youtube: Owner успешно авторизирован");
                }
                catch (Exception ex)
                {

                    Service.AddCrashlog(ex);
                    Service.SendMessage($"ошибка: {ex.Message}. В методе YouTube.MainAuth");
                }
                
            });
        }

        async Task SharkyAuth()
        {
            await Task.Run(async () =>
            {
                try
                {
                    string clientId = File.ReadAllText("C:/Users/Дамир/Documents/Project/в разработке/Keys/clientId.TXT");
                    string clientSecret = File.ReadAllText("C:/Users/Дамир/Documents/Project/в разработке/Keys/clientSecret.TXT");

                    // Указываем пользовательское место хранения данных
                    var dataStore = new FileDataStore("C:/custom/directory", true);

                    // Проверяем наличие токена в хранилище
                    TokenResponse token = await dataStore.GetAsync<TokenResponse>("sharkyToken");

                    // Если токен отсутствует или устарел, перевыполняем авторизацию
                    if (token == null || token.IsExpired(SystemClock.Default))
                    {
                        // Инициализируем OAuth2 авторизацию
                        UserCredential credential;
                        credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                                new ClientSecrets
                                {
                                    ClientId = clientId,
                                    ClientSecret = clientSecret,
                                },
                                new[] { "https://www.googleapis.com/auth/youtube.readonly", "https://www.googleapis.com/auth/youtube" },
                                "sharky",
                                CancellationToken.None,
                                dataStore
                            ).Result;

                        // Получаем и сохраняем новый токен
                        token = credential.Token;
                        _userCredentialSharky = credential;
                        _youTube.AccessTokenSharky = _userCredential.Token.AccessToken;
                        await dataStore.StoreAsync("sharkyToken", token);
                    }


                    // Если токен устарел, обновляем его
                    if (token.IsExpired(SystemClock.Default))
                    {
                        var refreshToken = token.RefreshToken;
                        var credential = new UserCredential(new GoogleAuthorizationCodeFlow(
                            new GoogleAuthorizationCodeFlow.Initializer()
                            {
                                ClientSecrets = new ClientSecrets
                                {
                                    ClientId = clientId,
                                    ClientSecret = clientSecret
                                },
                                DataStore = dataStore
                            }
                        ), "sharky", token);
                        credential.RefreshTokenAsync(CancellationToken.None).Wait();
                        _userCredentialSharky = credential;
                        _youTube.AccessTokenSharky = _userCredential.Token.AccessToken;
                        await dataStore.StoreAsync("sharkyToken", token);
                    }
                    else
                    {
                        _userCredential = new UserCredential(new GoogleAuthorizationCodeFlow(
                            new GoogleAuthorizationCodeFlow.Initializer
                            {
                                ClientSecrets = new ClientSecrets
                                {
                                    ClientId = clientId,
                                    ClientSecret = clientSecret
                                }
                            }),
                            "sharky",
                            token);

                        _youTube.AccessTokenSharky = _userCredential.Token.AccessToken;
                    }

                    var youtubeService = new YouTubeService(new BaseClientService.Initializer()
                    {
                        HttpClientInitializer = _userCredential
                    });
                    _youtubeServiceSharky = youtubeService;

                    Service.SendMessage("Youtube: Sharky успешно авторизирован");
                }
                catch (Exception ex)
                {

                    Service.AddCrashlog(ex);
                    Service.SendMessage($"ошибка: {ex.Message}. В методе YouTube.SharkyAuth");
                }
                
            });
        }

        public override async Task ConnectStream()
        {
            await Task.Run(async () =>
            {
                try
                {
                    string[] streamInfo = { "snippet", "statistics", "status" };
                    var request = _youtubeService.LiveBroadcasts.List(streamInfo);
                    request.Mine = true;
                    var listRequest = await request.ExecuteAsync();

                    if (listRequest == null)
                    {
                        return;
                    }

                    bool streamExist = listRequest.Items.Any(s => s.Status.LifeCycleStatus == "live" || s.Status.LifeCycleStatus == "ready");

                    if (!streamExist)
                    {
                        Service.SendMessage($"YouTube: Стрим не найден");
                        return;
                    }

                    var stream = listRequest.Items.FirstOrDefault(s => s.Status.LifeCycleStatus == "live" || s.Status.LifeCycleStatus == "ready");
                    if(stream == null)
                    {
                        Service.SendMessage($"YouTube: Стрим не найден");
                        return;
                    }

                    VideoId = stream.Id;
                    LiveChatId = stream.Snippet.LiveChatId;
                    ChannelId = stream.Snippet.ChannelId;
                    IsOnline = true;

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

                   

                    ConnectChat();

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

                        //проверяем есть ли текущий пользователь в нашей базе, если нет - добавляем, если есть то запускаем обработку баллов за сообщение.
                        ChekNewUser(item.Snippet.AuthorChannelId, item.Snippet.PublishedAt, item.Snippet.TextMessageDetails.MessageText, item.AuthorDetails.DisplayName, newMessage);

                        //если пришло сообщение от человека который уже в базе и в списке Users но у него изменился ник, вносим изменения в текущий список и обновляем данные в базе
                        ChekReNameUser(item.AuthorDetails.ChannelId, item.AuthorDetails.DisplayName);

                        //проверяем первое ли сообщение от этого пользователя, если первое то добавляем его в спиоск зрителей этого стрима
                        ChekUserOnStream(item.AuthorDetails.ChannelId);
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

        public override async Task SendMessage(string sendMsg)
        {
            await Task.Run(async () => 
            {
                try
                {
                    if (_youtubeServiceSharky != null)
                    {

                        LiveChatMessage liveChatMessage = new LiveChatMessage();
                        LiveChatMessageSnippet snippet = new LiveChatMessageSnippet();
                        snippet.LiveChatId = LiveChatId;
                        snippet.PublishedAt = DateTime.Now;
                        LiveChatTextMessageDetails textMessageDetails = new LiveChatTextMessageDetails();
                        textMessageDetails.MessageText = $"{sendMsg}";
                        snippet.TextMessageDetails = textMessageDetails;
                        snippet.Type = "textMessageEvent";
                        liveChatMessage.Snippet = snippet;

                        var request = _youtubeServiceSharky.LiveChatMessages.Insert(liveChatMessage, "snippet");
                        var response = await request.ExecuteAsync();
                        
                    }
                    else
                    {
                        Service.SendMessage("YouTube: Попытка использовать метод YouTube.SendMessage, без авторизации бота, ожидаю авторизации...");
                    }

                }
                catch (Exception ex)
                {
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"ошибка: {ex.Message} в методе YouTube.SendMessage");
                }
            });
        }
    }
}
