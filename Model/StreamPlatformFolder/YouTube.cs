using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.ViewModel;
using Google;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Http;
using Google.Apis.Services;
using Google.Apis.Util;
using Google.Apis.Util.Store;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Threading;
using TwitchLib.Api.Helix.Models.Extensions.ReleasedExtensions;
using static ChatBot_Sharky.Model.StreamPlatformFolder.YouTube;
using IHttpClientFactory = Google.Apis.Http.IHttpClientFactory;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public class YouTube : StreamPlatform
    {
        public static Dictionary<string, string> youtubeEmojis { get; set; } = new Dictionary<string, string>();
        static CancellationTokenSource _cancellationTokenSource { get; set; } = null;
        static YouTube _youTube {get; set; }
        public static bool IsRun { get; set; }
        static YouTubeService? _youtubeService { get; set; }
        static YouTubeService? _youtubeServiceSharky;
        public static UserCredential? _userCredential;
        public static UserCredential? _userCredentialSharky;
        protected string LiveChatId { get; set; }
        protected string VideoId { get; set; }
        protected int DislikeCount { get; set; }
        public int MessageToRepeatCount { get; set; }
        public static int MessageCountToRepeat { get; set; }
        public static string ProfileName { get; set; } 


        public YouTube() : base()
        {
            StreamTags = new List<string>();
            PlatformName = "youtube";
            PlatformUrl = "https://i.postimg.cc/MK7cSq9P/youtube-New-Logo.png";
        }

        public static YouTube GetYouTube()
        {
            return _youTube;
        }

        static async Task ReStartStream()
        {
            Service.SendMessage("Переподключаюсь к YouTube...");
            await Task.Delay(5000);
            _cancellationTokenSource = new CancellationTokenSource();
            try
            {
                await Task.Run(async () =>
                {
                    YouTube youTube = new YouTube();
                    _youTube = youTube;
                    await _youTube.MainAuth();
                    await _youTube.SharkyAuth();
                    await _youTube.ConnectStream(); // запускаем новые циклы

                }, _cancellationTokenSource.Token);
            }
            catch (OperationCanceledException ex)
            {
                Service.AddCrashlog(ex);
            }
        }
        public static async void StartYouTube()
        {
            if(_youTube == null)
            {
                _cancellationTokenSource = new CancellationTokenSource();
                try
                {
                    await Task.Run(async () =>
                    {
                        YouTube youTube = new YouTube();
                        _youTube = youTube;
                        StreamPlatforms.Add(_youTube);
                        await _youTube.MainAuth();
                        await _youTube.SharkyAuth();
                        await _youTube.ConnectStream();

                    }, _cancellationTokenSource.Token);

                    Console.WriteLine("test");
                }
                catch (OperationCanceledException ex)
                {
                    Service.AddCrashlog(ex);

                }
            }
            else
            {
                _cancellationTokenSource.Cancel();
                await Task.Delay(2000); // делаем паузу в 2 секунды перед рестартом, чтобы выйти из циклов с прошлого токена
                _youTube = null;
                Service.SendMessage("YouTube: Переподключаюсь к стриму...");
                await ReStartStream();
            }
        }

        public static async Task LoadYouTubeEmojiAsync()
        {
            try
            {
                string folderPath = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\Images\emoji\youtube";

                string[] allFile = Directory.GetFiles(folderPath);

                foreach (string emoji in allFile)
                {
                    string name = ":" + Path.GetFileNameWithoutExtension(emoji) + ":";

                    if (!youtubeEmojis.ContainsKey(name))
                    {
                        youtubeEmojis.Add(name, emoji);
                    }
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе LoadYouTubeEmoji");
            }
        }
        async Task MainAuth()
        {
            try
            {
                string clientId = File.ReadAllText("C:/Users/Damir/Documents/Project/в разработке/Keys/clientId.TXT");
                string clientSecret = File.ReadAllText("C:/Users/Damir/Documents/Project/в разработке/Keys/clientSecret.TXT");

                // Указываем пользовательское место хранения данных
                var dataStore = new FileDataStore($"C:/custom/directory/{ProfileName}", true);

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
                var httpClientFactory = new ProxyHttpClientFactory();

                var youtubeService = new YouTubeService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = _userCredential, // или _userCredentialSharky
                    HttpClientFactory = httpClientFactory,
                    ApplicationName = "ChatBot Sharky"
                });
                _youtubeService = youtubeService;



                Service.SendMessage("Youtube: Owner успешно авторизирован");
            }
            catch (GoogleApiException ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"YouTube API ошибка: {ex.Message}");
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message}. В методе YouTube.MainAuth");
            }
        }
        async Task SharkyAuth()
        {
            try
            {
                string clientId = File.ReadAllText("C:/Users/Damir/Documents/Project/в разработке/Keys/clientId.TXT");
                string clientSecret = File.ReadAllText("C:/Users/Damir/Documents/Project/в разработке/Keys/clientSecret.TXT");

                // Указываем пользовательское место хранения данных

                var dataStore = new FileDataStore($"C:/custom/directory/{ProfileName} Sharky", true);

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
                    _youTube.AccessTokenSharky = _userCredentialSharky.Token.AccessToken;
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
                    _youTube.AccessTokenSharky = _userCredentialSharky.Token.AccessToken;
                    await dataStore.StoreAsync("sharkyToken", token);
                }
                else
                {
                    _userCredentialSharky = new UserCredential(new GoogleAuthorizationCodeFlow(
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

                    _youTube.AccessTokenSharky = _userCredentialSharky.Token.AccessToken;
                }

                var httpClientFactory = new ProxyHttpClientFactory();

                var youtubeService = new YouTubeService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = _userCredentialSharky, // или _userCredentialSharky
                    HttpClientFactory = httpClientFactory,
                    ApplicationName = "ChatBot Sharky"
                });
                _youtubeServiceSharky = youtubeService;

             

                Service.SendMessage("Youtube: Sharky успешно авторизирован");
            }
            catch (GoogleApiException ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"YouTube API ошибка: {ex.Message}");
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message}. В методе YouTube.SharkyAuth");
            }
        }
        async Task ConnectStream()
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
                    _youTube.IsOnline = false;
                    Service.SendMessage($"YouTube: Стрим не найден");
                    return;
                }

                var stream = listRequest.Items.FirstOrDefault(s => s.Status.LifeCycleStatus == "live" || s.Status.LifeCycleStatus == "ready");
                if (stream == null)
                {
                    _youTube.IsOnline = false;
                    Service.SendMessage($"YouTube: Стрим не найден");
                    return;
                }

                _youTube.IsOnline = true;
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

                    Service.SendMessage($"YouTube: Найден стрим - {stream.Snippet.Title}");
                }
                //GetLiveChatMessagesAsync(LiveChatId);
                StartUpdateYouTubeStat();
                ConnectChat();
                await SendMessage("Шарки подключился и готов к работе!");
                

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.AddCrashlog(ex, "YouTube");
                Service.SendMessage($"ошибка: {ex.Message} {ex.InnerException.Message}. В методе YouTube.ConnectStream");
            }
        }

        async Task GetLiveChatMessagesAsync(string liveChatId)
        {
            while (!_cancellationTokenSource.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(5000, _cancellationTokenSource.Token);

                    var httpClient = Service.CreateHttpClientWithProxy();
                    string part = "id,snippet,authorDetails"; // Указываем, какие части ответа мы хотим получить
                    int maxResults = 100;
                    string apiKey = "AIzaSyDaFjaRKrj7rbMCkrOsL-F3C-dpqgBdbOk";
                    string accessToken = AccessToken; // Токен доступа, 
                    string url = $"https://www.googleapis.com/youtube/v3/liveChat/messages?liveChatId={liveChatId}&part={part}&maxResults={maxResults}&key={apiKey}";
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    var response = await httpClient.GetAsync(url);
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        await RefreshMainAuthAndTokenAsync();
                        await RefreshBotAuthAndTokenAsync();
                        continue;
                    }
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var liveChatMessageListResponse = JsonConvert.DeserializeObject<LiveChatMessageListResponse>(content);

                        if (liveChatMessageListResponse == null) continue;

                        if (liveChatMessageListResponse.Items.Count == 0) continue;

                        await ChekNewMessageAsync(liveChatMessageListResponse.Items);
                    }
                }
                catch (Google.GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    // Обработка ошибки аутентификации или проблемы с токеном

                    Service.SendMessage($"YouTube: действия текущего токена закончилось.");
                    Service.AddCrashlog(ex);
                    await RefreshMainAuthAndTokenAsync();
                    await RefreshBotAuthAndTokenAsync();
                }
                catch (Exception ex)
                {
                   


                    Service.AddCrashlog(ex);
                    Service.SendMessage($"ошибка {ex.Message} в методе YouTube.GetLiveChatMessagesAsync");

                }


            }
        }
        protected async void ConnectChat()
        {
            /*
             * текущий метод раз в 5 секунд отправляет запрос ютубу, и получает весь чат со стрима.
             * далее весь этот чат отрпавляется в метод ChekNewMessage в котором мы сортируем новые сообщения от старых
             */
            try
            {
                
                while (!_cancellationTokenSource.IsCancellationRequested)
                {   
                    await Task.Delay(5000, _cancellationTokenSource.Token);

                    var request = _youtubeService.LiveChatMessages.List(LiveChatId, new Repeatable<string>(new string[3] { "id", "snippet", "authorDetails" }));
                    request.AddCredential(_userCredential);
                    request.MaxResults = 100;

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

                    await ChekNewMessageAsync(listRequest.Items);
                }

                Service.SendMessage("YouTube: вышел из цикла проверки новых сообщений");
            }
            catch (Google.GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                // Обработка ошибки аутентификации или проблемы с токеном

                Service.SendMessage($"YouTube: действия текущего токена закончилось.");
                Service.AddCrashlog(ex);
                Service.AddCrashlog(ex,"YouTube");
                await RefreshMainAuthAndTokenAsync();
                await RefreshBotAuthAndTokenAsync();
                ConnectStream();
            }
            catch (Google.Apis.Auth.OAuth2.Responses.TokenResponseException ex) when (ex.Error.ErrorDescription == "invalid_grant")
            {
                Service.SendMessage($"YouTube: токен истек или был отозван. Обновляю токены...");
                Service.AddCrashlog(ex);
                Service.AddCrashlog(ex, "YouTube");

                await RefreshMainAuthAndTokenAsync();
                await RefreshBotAuthAndTokenAsync();
                ConnectStream();
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе YouTube.ConnectChat");
                ConnectChat();

            }
        }

        public async Task<string> GetChannelAvatar(string channelId)
        {
            var request = _youtubeService.Channels.List("snippet");
            request.Id = channelId;
            var response = await request.ExecuteAsync();
          
            return await Task.FromResult(response.Items[0].Snippet.Thumbnails.High.Url.Replace("yt3", "yt4"));
        }


        async Task ChekNewMessageAsync(List<Item> messages)
        {
            try
            {
                if (messages == null)
                    return;

                foreach (var item in messages)
                {
                    if (await StreamMessage.ChekNewMessageAsync(item.Id.ToString()))
                        continue;


                    if (item.Snippet.TextMessageDetails == null)
                        continue;


                    if (item.Snippet.TextMessageDetails.MessageText == null && item.AuthorDetails.DisplayName == "Bot Sharky")
                        continue;


                    bool vipUser = false;
                    string moderatorImg = "";
                    string vipImg = "";
                    List<string> badges = new List<string>();
                    badges.Add(_youTube.PlatformUrl);

                    var msg = item.Snippet.TextMessageDetails.MessageText;
                    msg = SmileHandler(msg);

                    if (await VipUser.ChekContainsUser(item.AuthorDetails.ChannelId))
                    {
                        vipUser = true;
                        vipImg = $"https://i.ibb.co/j6PTDq4/premium.png";
                    }

                    bool dedicated = false;
                    if (item.Snippet.TextMessageDetails.MessageText.ToLower().Contains($"дамир") || (item.Snippet.TextMessageDetails.MessageText.ToLower().Contains($"борода")))
                        dedicated = true;

                    if (item.AuthorDetails.IsChatModerator == true)
                    {
                        moderatorImg = @"https://i.ibb.co/YjD6dKP/yt-moderator.png";
                        badges.Add(moderatorImg);

                    }

                    if (item.AuthorDetails.DisplayName == "Bot Sharky")
                    {
                        dedicated = false;
                        moderatorImg = "";
                        vipImg = "";
                    }
                    string avatar = "";
                    string itemAvatar = item.AuthorDetails.ProfileImageUrl.Replace("yt3", "yt4");
                    avatar = itemAvatar;
                    var user = await User.GetUserAsync(item.AuthorDetails.ChannelId);
                    if (user != null) //юзер есть
                    {
                        if (!string.IsNullOrEmpty(user.Avatar))
                        {
                            //если у юзера есть проставленный аватар, проверяем он совпадает с тем что в сообщении?

                            if (await ChekNewAvatar(user.Avatar, itemAvatar))
                            {
                                //аватарка изменилась
                                //avatar = await this.GetChannelAvatar(item.AuthorDetails.ChannelId);
                                user.Avatar = itemAvatar;
                            }
                            else
                            {
                                //аватарка не изменилась
                                avatar = user.Avatar;

                            }
                        }
                        else
                        {
                            //avatar = await this.GetChannelAvatar(item.AuthorDetails.ChannelId);
                            user.Avatar = avatar;
                        }

                    }
                    else // новый юзер без проставленной атаварки
                    {
                        //avatar = await this.GetChannelAvatar(item.AuthorDetails.ChannelId);
                        
                    }


                    await StreamMessage.AddStreamMessageAsync(item.Id, item.AuthorDetails.DisplayName, avatar, item.AuthorDetails.ChannelId, (bool)item.AuthorDetails.IsChatModerator,
                        (bool)item.AuthorDetails.IsChatOwner, msg, false, item.Snippet.PublishedAt,
                        vipUser, moderatorImg, vipImg, dedicated, _youTube.PlatformUrl, "youtube", badges.ToArray(), false);

                    MessageCountToRepeat++;
                    _youTube.MessageToRepeatCount++;
                }

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе ChekerNewMessage");
            }
        }

        async Task ChekNewMessageAsync(IList<LiveChatMessage> messages)
        {
            try
            {
                if (messages == null)
                    return;

                foreach (var item in messages)
                {

                    if (await StreamMessage.ChekNewMessageAsync(item.Id.ToString()))
                        continue;


                    if (item.Snippet.TextMessageDetails == null)
                        continue;


                    if (item.Snippet.TextMessageDetails.MessageText == null && item.AuthorDetails.DisplayName == "Bot Sharky")
                        continue;


                    bool vipUser = false;
                    string moderatorImg = "";
                    string vipImg = "";
                    List<string> badges = new List<string>();
                    badges.Add(_youTube.PlatformUrl);

                    var msg = item.Snippet.TextMessageDetails.MessageText;
                    msg = SmileHandler(msg);

                    if (await VipUser.ChekContainsUser(item.AuthorDetails.ChannelId))
                    {
                        vipUser = true;
                        vipImg = $"https://i.ibb.co/j6PTDq4/premium.png";
                    }

                    bool dedicated = false;
                    if (item.Snippet.TextMessageDetails.MessageText.ToLower().Contains($"дамир") || (item.Snippet.TextMessageDetails.MessageText.ToLower().Contains($"борода")))
                        dedicated = true;

                    if (item.AuthorDetails.IsChatModerator == true)
                    {
                        moderatorImg = @"https://i.ibb.co/YjD6dKP/yt-moderator.png";
                        badges.Add(moderatorImg);

                    }

                    if (item.AuthorDetails.DisplayName == "Bot Sharky")
                    {
                        dedicated = false;
                        moderatorImg = "";
                        vipImg = "";
                    }
                    string avatar = "";
                    string itemAvatar = item.AuthorDetails.ProfileImageUrl.Replace("yt3", "yt4");
                    var user = await User.GetUserAsync(item.AuthorDetails.ChannelId);
                    if (user != null) //юзер есть
                    {
                        if(!string.IsNullOrEmpty(user.Avatar))
                        {
                            //если у юзера есть проставленный аватар, проверяем он совпадает с тем что в сообщении?

                            if(await ChekNewAvatar(user.Avatar, itemAvatar))
                            {
                                //аватарка изменилась
                                avatar = await this.GetChannelAvatar(item.AuthorDetails.ChannelId);
                                user.Avatar = avatar;
                            }
                            else
                            {
                                //аватарка не изменилась
                                avatar = user.Avatar;

                            }                  
                        }
                        else
                        {
                            avatar = await this.GetChannelAvatar(item.AuthorDetails.ChannelId);
                            user.Avatar = avatar;
                        }
 
                    }
                    else // новый юзер без проставленной атаварки
                    {
                        avatar = await this.GetChannelAvatar(item.AuthorDetails.ChannelId);
                    }
                    

                    await StreamMessage.AddStreamMessageAsync(item.Id, item.AuthorDetails.DisplayName, avatar, item.AuthorDetails.ChannelId, (bool)item.AuthorDetails.IsChatModerator,
                        (bool)item.AuthorDetails.IsChatOwner, msg, false, item.Snippet.PublishedAt,
                        vipUser, moderatorImg, vipImg, dedicated, _youTube.PlatformUrl, "youtube", badges.ToArray(), false);

                    MessageCountToRepeat++;
                    _youTube.MessageToRepeatCount++;
                }

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе ChekerNewMessage");
            }
        }

        static string SmileHandler(string msg)
        {
            bool isClosed = false;
            int index = 0;
            StringBuilder sb = new StringBuilder();
            foreach (var item in msg)
            {
                if(item == ':')
                {
                    if(index == 1)
                    {
                        isClosed = true;
                        index = 0;
                    }
                    else
                    {
                        sb.Append(" ");
                        index = 1;
                    }
                }

                if(isClosed)
                {
                    sb.Append(item + " ");
                    isClosed = false;
                }
                else
                {
                    sb.Append(item);
                }
                
            }

            return sb.ToString();

            /*string pattern = @"(:\w+?:)";

            // Используем Regex.Replace с MatchEvaluator для добавления пробела после каждого смайлика
            return  Regex.Replace(msg, pattern, m => m.Value + " ");*/
        }
        private async Task<bool> ChekNewAvatar(string userAvatar, string itemAvatar)
        {
            /* текущий метод принимает текущий аватар пользователя и возможно новый полученный с нового сообщения
             * чтобы проверить изменился ли аватар, мы собираем 2 строки до знака =, потому что если аватар тот же
             * различия будут только в размере аватарки, что указывается после знака =, получается если 2 ссылка
             * одинаковые, тогда аватарка та же, если есть разница значит аватарка изменилась
             */

            StringBuilder oldAvatar = new StringBuilder();
            StringBuilder newAvatar = new StringBuilder();
            foreach (var item in userAvatar)
            {
                if (item == '=')
                    break;

                oldAvatar.Append(item);

            }

            foreach (var item in itemAvatar)
            {
                if (item == '=')
                    break;

                newAvatar.Append(item);

            }

            if(oldAvatar.ToString() == newAvatar.ToString())
            {
                return await Task.FromResult(false);
            }
            else
            {
                return await Task.FromResult(true);
            }
            

        }

        public static async Task RefreshMainAuthAndTokenAsync()
        {
            await GoogleWebAuthorizationBroker.ReauthorizeAsync(YouTube._userCredential, CancellationToken.None);
            _youTube.AccessToken = _userCredential.Token.AccessToken;
            Service.SendMessage($"YouTube: Авторизация канала обновлена.");
        }

        public static async Task RefreshBotAuthAndTokenAsync()
        {
            await GoogleWebAuthorizationBroker.ReauthorizeAsync(YouTube._userCredentialSharky, CancellationToken.None);
            _youTube.AccessTokenSharky = _userCredentialSharky.Token.AccessToken;
            Service.SendMessage($"YouTube: Авторизация бота обновлена.");
        }

        public static async Task<string> GetDateSubscribe(string channelId)
        {
            string date = "";
            try
            {
                var request = _youtubeService.Subscriptions.List("snippet");
                request.ChannelId = channelId;
                request.MaxResults = 50;
                var response = request.Execute();
                bool exit = false;
                while (response != null && response.Items != null)
                {
                    foreach ( var item in response.Items)
                    {
                        if(item == null)
                            continue;

                        if(item.Snippet.Title == "InfantryMovie Damir")
                        {

                            date = item.Snippet.PublishedAt.ToString();
                            if (!string.IsNullOrEmpty(date))
                            {
                                var user = await User.GetUserAsync(channelId);
                                if (user != null)
                                {
                                    date = DateTime.Parse(date).ToString("d");
                                    await user.AddDateSub(date);
                                }
                            }

                            exit = true; // выходим из цикла while чтобы не тратить лишнюю квоту на пролистывания оставшихся страниц
                            break;
                        } 
                    }

                    if(exit)
                    {
                        break;
                    }

                    // Получаем следующую страницу подписчиков
                    if (response.NextPageToken != null)
                    {
                        request.PageToken = response.NextPageToken;
                        response = request.Execute();
                    }
                    else
                    {
                        // Если больше страниц нет, выходим из цикла
                        break;
                    }
                }


               
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                //Service.SendMessage($"Ошибка: {ex.Message}. В методе YouTube.GetDateSubscribe");

            }

            return await Task.FromResult(date);
        }
        async void StartUpdateYouTubeStat()
        {
            try
            {
                while (!_cancellationTokenSource.IsCancellationRequested)
                {
                    
                    //отслеживаем лайки
                    var requestLike = _youtubeService.Videos.List("statistics");
                    requestLike.Id = VideoId;
                    VideoListResponse videoListResponse;
                    videoListResponse = await requestLike.ExecuteAsync();
                    foreach (var item in videoListResponse.Items)
                    {
                        if (item.Id == VideoId)
                        {

                            MainContextViewModel.YoutubeStat.Like = item.Statistics.LikeCount.ToString();
                            MainContextViewModel.YoutubeStat.Dislike = item.Statistics.DislikeCount.ToString();
                            break;
                        }
                    }

                    //отслеживаем кол-во зрителей
                    var requestViewers = _youtubeService.LiveBroadcasts.List("statistics");
                    requestViewers.Mine = true;
                    var viewersRequest = await requestViewers.ExecuteAsync();

                    if (viewersRequest == null)
                        continue;

                    foreach (var item in viewersRequest.Items)
                    {
                        if (item.Id == VideoId)
                        {
                            MainContextViewModel.YoutubeStat.Viewers = item.Statistics.ConcurrentViewers.ToString();
                            var info = new
                            {
                                PlatformName = PlatformName,
                                PlatformUrl = PlatformUrl,
                                Viewers = Convert.ToInt32(item.Statistics.ConcurrentViewers)
                            };
                            await Server.SendMessage(info, "stream_viewers");
                            await MainContextViewModel.UpdateStreamViewersAsync(PlatformUrl, Convert.ToInt32(item.Statistics.ConcurrentViewers));
                            await Server.SendMessage(item.Statistics.ConcurrentViewers.ToString(), "youtube_viewers");
                            break;
                        }
                    }

                    await Task.Delay(60000, _cancellationTokenSource.Token);
                }
                Service.SendMessage("YouTube: вышел из цикла проверки статистики стрима");
            }
            catch (GoogleApiException ex)
            {
                Service.AddCrashlog(ex);
                Service.AddCrashlog(ex, "YouTube");
                Service.SendMessage($"YouTube API ошибка: {ex.Message}. В методе YouTube.StartUpdateYouTubeStat");
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.AddCrashlog(ex, "YouTube");
                Service.SendMessage($"Ошибка: {ex.Message}. В методе YouTube.StartUpdateYouTubeStat");

                StartUpdateYouTubeStat();
            }
            
        }
        public override async Task SendMessageToReapetMessage(string sendMsg)
        {
            try
            {
                if (!IsOnline) return;
               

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
                    MessageToRepeatCount = 0;
                }
                else
                {
                    Service.SendMessage("YouTube: Попытка использовать метод YouTube.SendMessage, без авторизации бота, ожидаю авторизации...");
                }

            }
            catch (GoogleApiException ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"YouTube API ошибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message} в методе YouTube.SendMessage");
            }
        }
        public override async Task SendMessage(string sendMsg)
        {
            try
            {
                if (!IsOnline) return;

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
            catch (GoogleApiException ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"YouTube API ошибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message} в методе YouTube.SendMessage");
            }
        }

        public class LiveChatMessageListResponse
        {
            [JsonProperty("kind")]
            public string Kind { get; set; }

            [JsonProperty("etag")]
            public string Etag { get; set; }

            [JsonProperty("pollingIntervalMillis")]
            public long PollingIntervalMillis { get; set; }

            [JsonProperty("pageInfo")]
            public PageInfo PageInfo { get; set; }

            [JsonProperty("nextPageToken")]
            public string NextPageToken { get; set; }

            [JsonProperty("items")]
            public List<Item> Items { get; set; }
        }

        public class Item
        {
            [JsonProperty("kind")]
            public string Kind { get; set; }

            [JsonProperty("etag")]
            public string Etag { get; set; }

            [JsonProperty("id")]
            public string Id { get; set; }

            [JsonProperty("snippet")]
            public Snippet Snippet { get; set; }

            [JsonProperty("authorDetails")]
            public AuthorDetails AuthorDetails { get; set; }
        }

        public class PageInfo
        {
            [JsonProperty("totalResults")]
            public int TotalResults { get; set; }

            [JsonProperty("resultsPerPage")]
            public int ResultsPerPage { get; set; }
        }

        public class Snippet
        {
            [JsonProperty("type")]
            public string Type { get; set; }

            [JsonProperty("liveChatId")]
            public string LiveChatId { get; set; }

            [JsonProperty("authorChannelId")]
            public string AuthorChannelId { get; set; }

            [JsonProperty("publishedAt")]
            public DateTime PublishedAt { get; set; }

            [JsonProperty("hasDisplayContent")]
            public bool HasDisplayContent { get; set; }

            [JsonProperty("displayMessage")]
            public string DisplayMessage { get; set; }

            [JsonProperty("textMessageDetails")]
            public TextMessageDetails TextMessageDetails { get; set; }
        }

        public class AuthorDetails
        {
            [JsonProperty("channelId")]
            public string ChannelId { get; set; }

            [JsonProperty("channelUrl")]
            public string ChannelUrl { get; set; }

            [JsonProperty("displayName")]
            public string DisplayName { get; set; }

            [JsonProperty("profileImageUrl")]
            public string ProfileImageUrl { get; set; }

            [JsonProperty("isVerified")]
            public bool IsVerified { get; set; }

            [JsonProperty("isChatOwner")]
            public bool IsChatOwner { get; set; }

            [JsonProperty("isChatSponsor")]
            public bool IsChatSponsor { get; set; }

            [JsonProperty("isChatModerator")]
            public bool IsChatModerator { get; set; }
        }

        public class TextMessageDetails
        {
            [JsonProperty("messageText")]
            public string MessageText { get; set; }
        }

    }

    public class ProxyHttpClientFactory : IHttpClientFactory
    {
        private readonly WebProxy _proxy;

        public ProxyHttpClientFactory()
        {
            _proxy = new WebProxy("http://163.5.189.18:3922", false)
            {
                Credentials = new NetworkCredential("user173254", "afcvj4")
            };
        }

        public HttpClient CreateHttpClient(CreateHttpClientArgs args)
        {
            // 1. Создаем ВНУТРЕННИЙ HttpClientHandler с прокси
            var innerHandler = new HttpClientHandler
            {
                Proxy = _proxy,
                UseProxy = true,
                PreAuthenticate = true,
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            };

            // 2. Оборачиваем его в ConfigurableMessageHandler
            var handler = new ConfigurableMessageHandler(innerHandler);

            // 3. Создаем ConfigurableHttpClient
            var configurableClient = new ConfigurableHttpClient(handler);

            // 4. ПРИМЕНЯЕМ ВСЕ ИНИЦИАЛИЗАТОРЫ К КЛИЕНТУ
            if (args?.Initializers != null)
            {
                foreach (var initializer in args.Initializers)
                {
                    initializer.Initialize(configurableClient);
                }
            }

            // 5. Возвращаем обычный HttpClient (но он уже настроен)
            return new HttpClient(handler);
        }

        ConfigurableHttpClient IHttpClientFactory.CreateHttpClient(CreateHttpClientArgs args)
        {
            // То же самое для ConfigurableHttpClient
            var innerHandler = new HttpClientHandler
            {
                Proxy = _proxy,
                UseProxy = true,
                PreAuthenticate = true,
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            };

            var handler = new ConfigurableMessageHandler(innerHandler);
            var configurableClient = new ConfigurableHttpClient(handler);

            if (args?.Initializers != null)
            {
                foreach (var initializer in args.Initializers)
                {
                    initializer.Initialize(configurableClient);
                }
            }

            return configurableClient;
        }
    }

}
