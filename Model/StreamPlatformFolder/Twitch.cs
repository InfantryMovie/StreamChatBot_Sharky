using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Shapes;
using TwitchLib.Client.Models;
using TwitchLib.Client;
using static Google.Apis.Requests.BatchRequest;
using TwitchLib.Client.Events;
using TwitchLib.Api.Core.Enums;
using TwitchLib.Api;
using ChatBot_Sharky.Model.UserFolder;
using TwitchLib.PubSub.Models.Responses.Messages.AutomodCaughtMessage;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Net.Http.Headers;
using System.Windows.Forms;
using ChatBot_Sharky.ViewModel;
using ChatBot_Sharky.Model.VoiceFolder;
using TwitchLib.PubSub;
using System.Windows.Threading;
using TwitchLib.Api.Helix.Models.Extensions.ReleasedExtensions;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public class Twitch : StreamPlatform
    {
        TwitchClient _twiClient { get; set; }
        static Twitch? _twitch { get; set; } = null;
        string ClientId { get; set; }
        string ClientSecret { get; set; }
        string AppAccessToken { get; set; }
        int AppExpiresIn { get; set; }

        string UserAccessToken { get; set; }
        int UserExpiresIn { get; set; }
        string UserRefreshToken { get; set; }
        public static int MessageToRepeatCount { get; set; }
        public static int MessageCountToRepeat { get; set; }
        public static string OwnerChannelId { get; set; }
        public static string OwnerChannelName { get; set; }
        public static Dictionary<string, string> Emotes { get; set; } = new Dictionary<string, string>();
        public static List<TwitchGlobalBadgesResponse> GlobalBadges { get; set; } = new List<TwitchGlobalBadgesResponse>();
        CancellationTokenSource cts { get; set; }
        static bool IsRun { get; set; }
        HttpListener listener;
        DateTime UserTokenObtainedAt { get; set; }
        DateTime AppTokenObtainedAt { get; set; }

        public  Twitch() : base()
        {
            PlatformUrl = "https://i.postimg.cc/wMJ13pgB/twitch-Newlogo.png";
            StreamTags = new List<string>();
            PlatformName = "twitch";
            cts = new CancellationTokenSource();
            LoadTwitchConfig();
            _twitch = this;

            if (!StreamPlatform.StreamPlatforms.Contains(this))
            {
                StreamPlatform.StreamPlatforms.Add(this);

            }
        }

        public static Twitch? GetTwitch()
        {
            return _twitch;
        }

        bool TwitchClientDiconnected()
        {
            if (_twiClient == null) return false;

            _twiClient.OnConnected -= Client_OnConnected;
            _twiClient.OnMessageReceived -= Client_OnMessageReceived;
            _twiClient.OnDisconnected -= _twiClient_OnDisconnected;
            _twiClient.OnError -= _twiClient_OnError;
            _twiClient.OnNewSubscriber -= _twiClient_OnNewSubscriber;
            _twiClient.OnReSubscriber -= _twiClient_OnReSubscriber;
            _twiClient.OnGiftedSubscription -= _twiClient_OnGiftedSubscription;
            _twiClient.OnCommunitySubscription -= _twiClient_OnCommunitySubscription;
            _twiClient.OnRaidNotification -= _twiClient_OnRaidNotification;
            _twiClient.Disconnect();

            Service.SendMessage("Twitch: Disconnect");
            return true;
        }

        async void TwitchClientConnect()
        {
            
            IsRun = true;
            await LoadAllBadges();
            var credentials = new ConnectionCredentials(OwnerChannelName, $"oauth:{UserAccessToken}");
            var client = new TwitchClient();
            _twiClient = client;
            _twiClient.Initialize(credentials, OwnerChannelName);
            _twiClient.OnConnected += Client_OnConnected;
            _twiClient.OnMessageReceived += Client_OnMessageReceived;
            _twiClient.OnDisconnected += _twiClient_OnDisconnected;
            _twiClient.OnError += _twiClient_OnError;
            _twiClient.OnNewSubscriber += _twiClient_OnNewSubscriber;
            _twiClient.OnReSubscriber += _twiClient_OnReSubscriber;
            _twiClient.OnGiftedSubscription += _twiClient_OnGiftedSubscription;
            _twiClient.OnCommunitySubscription += _twiClient_OnCommunitySubscription;
            _twiClient.OnRaidNotification += _twiClient_OnRaidNotification;
            client.Connect();
            

        }
        public void TaskCansel()
        {
            IsOnline = false;
            cts.Cancel();

            var isDisconnect = TwitchClientDiconnected();
            
        }

        public static async Task LoadTwitchAccountConfig()
        {
            try
            {
                string json = File.ReadAllText("./twitchAccountConfig.json");

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                };

                Channels channels = System.Text.Json.JsonSerializer.Deserialize<Channels>(json, options);



                if (channels.Checked.Equals("InfantryMovie", StringComparison.OrdinalIgnoreCase))
                {
                    OwnerChannelId = channels.InfantryMovie.ChannelId;
                    OwnerChannelName = channels.InfantryMovie.ChannelName;
                }
                else if (channels.Checked.Equals("infantryblock", StringComparison.OrdinalIgnoreCase))
                {
                    OwnerChannelId = channels.InfantryBlock.ChannelId;
                    OwnerChannelName = channels.InfantryBlock.ChannelName;
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message} в методе LoadTwitchAccountConfig");

            }
            


        }
        
        public async Task LoadTwitchConfig()
        {
            try
            {
                string path = "./twitchconfig2.json";
                string jsonString = File.ReadAllText(path);
                var twitchConfigContainer = System.Text.Json.JsonSerializer.Deserialize<TwitchConfigContainer>(jsonString);


                TwitchConfig selectedConfig = null;

                if (OwnerChannelName.ToLower() == "infantrymovie")
                {
                    selectedConfig = twitchConfigContainer?.InfantryMovie;
                }
                else if (OwnerChannelName.ToLower() == "infantryblock")
                {
                    selectedConfig = twitchConfigContainer?.InfantryBlock;
                }

                if (selectedConfig == null)
                {
                    Service.SendMessage("Twitch: Конфиг не найден");
                    return;
                }

                ClientId = selectedConfig.ClientId;
                ClientSecret = selectedConfig.ClientSecret;

                AppAccessToken = selectedConfig.AppAccessToken;
                AppExpiresIn = selectedConfig.AppExpiresIn;

                UserAccessToken = selectedConfig.UserAccessToken;
                UserRefreshToken = selectedConfig.UserRefreshToken;
                UserExpiresIn = selectedConfig.UserExpiresIn;

                Console.WriteLine($"Client ID: {ClientId}");
                Console.WriteLine($"Client Secret: {ClientSecret}");
                if (!string.IsNullOrEmpty(AppAccessToken))
                {
                    // Сохраняем текущее время как время получения токена при загрузке
                    AppTokenObtainedAt = DateTime.Now;

                    // Проверяем, не истек ли токен (с запасом в 5 минут)
                    if (AppExpiresIn <= 300) // меньше 5 минут
                    {
                        Service.SendMessage("Twitch: App Access Token скоро истечет, запускаю обновление токена.");
                        await GetAppAccessTokenAsync();
                    }
                    else
                    {
                        if (AppExpiresIn <= 60)
                        {
                            Console.WriteLine($"App токен действителен еще {AppExpiresIn} секунд");
                        }
                        else
                        {
                            Console.WriteLine($"App токен действителен еще {AppExpiresIn * 60} минут");
                        }
                        
                    }
                }
                else
                {
                    await GetAppAccessTokenAsync();
                }

                // Проверка User Access Token
                if (!string.IsNullOrEmpty(UserAccessToken))
                {
                    // Сохраняем текущее время как время получения токена при загрузке
                    UserTokenObtainedAt = DateTime.Now;

                    // Проверяем, не истек ли токен (с запасом в 5 минут)
                    if (UserExpiresIn <= 300) // меньше 5 минут
                    {
                        Service.SendMessage("Twitch: User Access Token скоро истечет, запускаю обновление токена.");
                        await RefreshUserAccessTokenAsync();
                    }
                    else
                    {
                        if (AppExpiresIn <= 60)
                        {
                            Console.WriteLine($"User токен действителен еще {AppExpiresIn} секунд");
                        }
                        else
                        {
                            Console.WriteLine($"User токен действителен еще {AppExpiresIn * 60} минут");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message} в методе LoadTwitchConfig");
            }
            /*if (!string.IsNullOrEmpty(AppAccessToken))
            {
                DateTime currentTime = DateTime.Now;
                DateTime expirationTime = currentTime.AddSeconds(AppExpiresIn);

                Console.WriteLine($"Текущее время: {currentTime}");
                Console.WriteLine($"Время истечения срока действия токена: {expirationTime}");

                if (currentTime > expirationTime)
                {
                    Service.SendMessage("Twitch: App Access Token закончился, запускаю обновление токена.");
                    GetAppAccessTokenAsync();
                }
                else
                {
                    Console.WriteLine("Токен действителен.");
                }

            }
            else
            {
                Console.WriteLine("Access Token is not available.");
                GetAppAccessTokenAsync();
            }

            if (UserExpiresIn > 0)
            {
                DateTime currentTime = DateTime.Now;
                // Рассчитываем время истечения срока действия токена (добавляем секунды к текущему времени)
                DateTime expirationTime = currentTime.AddSeconds(UserExpiresIn);

                Console.WriteLine($"Текущее время: {currentTime}");
                Console.WriteLine($"Время истечения срока действия токена: {expirationTime}");

                if (currentTime > expirationTime)
                {
                    Service.SendMessage("Twitch: User Access Token закончился, запускаю обновление токена.");
                    RefreshUserAccessTokenAsync();
                }
                else
                {
                    Console.WriteLine("Токен действителен.");
                }
            }

        }
        catch (Exception ex)
        {
            Service.SendMessage($"Ошибка {ex.Message} в методе LoadTwitchConfig");
        }*/
        }

        private bool IsTokenExpired(int expiresIn, DateTime obtainedAt)
        {
            var expirationTime = obtainedAt.AddSeconds(expiresIn);
            // Добавляем запас в 5 минут (300 секунд)
            return DateTime.Now.AddMinutes(5) >= expirationTime;
        }

        public void UpdateAppTwitchConfig(string newAppAccessToken, int newAppExpiresIn)
        {
            try
            {
                string path = "./twitchconfig2.json";
                var jsonString = File.ReadAllText(path);
                var twitchConfigContainer = System.Text.Json.JsonSerializer.Deserialize<TwitchConfigContainer>(jsonString);

                if(twitchConfigContainer == null)
                {
                    Service.SendMessage("Twitch: При попытки обновить конфигурацию не удалось десериализовать конфигурацию, видимо json файл не корректно оформлен.");
                    return;
                }

                TwitchConfig selectedConfig = null;
                if (OwnerChannelName.ToLower() == "infantrymovie")
                {
                    selectedConfig = twitchConfigContainer?.InfantryMovie;
                }
                else if (OwnerChannelName.ToLower() == "infantryblock")
                {
                    selectedConfig = twitchConfigContainer?.InfantryBlock;
                }

                if (selectedConfig == null)
                {
                    Service.SendMessage("Twitch: При нобновлении конфига, выбранный конфиг не найден");
                    return;
                }
                // Обновляем accessToken и expiresIn
                selectedConfig.AppAccessToken = newAppAccessToken;
                selectedConfig.AppExpiresIn = newAppExpiresIn;

                // Сериализуем обновленный объект обратно в строку JSON
                var updatedJsonString = System.Text.Json.JsonSerializer.Serialize(twitchConfigContainer, new JsonSerializerOptions { WriteIndented = true });

                // Перезаписываем файл с обновленной информацией
                File.WriteAllText(path, updatedJsonString);

                Service.SendMessage("Twitch: Обновлена конфигурация.");
            }
            catch (Exception ex)
            {
                Service.SendMessage($"An error occurred while updating the Twitch config: {ex.Message}");
                
            }
        }

        public void UpdateUserTwitchConfig(string newUserAccessToken, int newUserExpiresIn, string newUserRefreshToken)
        {
            try
            {
                string path = "./twitchconfig2.json";
                var jsonString = File.ReadAllText(path);
                var twitchConfigContainer = System.Text.Json.JsonSerializer.Deserialize<TwitchConfigContainer>(jsonString);

                if (twitchConfigContainer == null)
                {
                    Service.SendMessage("Twitch: При попытки обновить конфигурацию пользователя не удалось десериализовать конфигурацию, видимо json файл не корректно оформлен.");
                    return;
                }

                TwitchConfig selectedConfig = null;
                if (OwnerChannelName.ToLower() == "infantrymovie")
                {
                    selectedConfig = twitchConfigContainer?.InfantryMovie;
                }
                else if (OwnerChannelName.ToLower() == "infantryblock")
                {
                    selectedConfig = twitchConfigContainer?.InfantryBlock;
                }

                if (selectedConfig == null)
                {
                    Service.SendMessage("Twitch: При нобновлении конфига, выбранный конфиг не найден");
                    return;
                }
                // Обновляем accessToken и expiresIn
                selectedConfig.UserAccessToken = newUserAccessToken;
                selectedConfig.UserExpiresIn = newUserExpiresIn;
                selectedConfig.UserRefreshToken = newUserRefreshToken;

                // Сериализуем обновленный объект обратно в строку JSON
                var updatedJsonString = System.Text.Json.JsonSerializer.Serialize(twitchConfigContainer, new JsonSerializerOptions { WriteIndented = true });

                // Перезаписываем файл с обновленной информацией
                File.WriteAllText(path, updatedJsonString);

                Service.SendMessage("Twitch: Обновлена конфигурация.");

            }
            catch (Exception ex)
            {
                Service.SendMessage($"An error occurred while updating the Twitch config: {ex.Message}");

            }
        }

        public async Task RefreshUserAccessTokenAsync()
        {
            using (var client = new HttpClient())
            {
                var postData = new List<KeyValuePair<string, string>>
        {
             new KeyValuePair<string, string>("client_id", ClientId),
            new KeyValuePair<string, string>("client_secret", ClientSecret),
            new KeyValuePair<string, string>("grant_type", "refresh_token"),
            new KeyValuePair<string, string>("refresh_token", UserRefreshToken),
        };

                var content = new FormUrlEncodedContent(postData);

                var response = await client.PostAsync("https://id.twitch.tv/oauth2/token", content);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var tokenResponse = JsonConvert.DeserializeObject<TwitchTokenResponse>(jsonResponse);
                    UserAccessToken = tokenResponse.AccessToken;
                    UserExpiresIn = tokenResponse.ExpiresIn;
                    UserRefreshToken = tokenResponse.RefreshToken;
                    UserTokenObtainedAt = DateTime.Now; // Сохраняем время получения
                    Service.SendMessage("Twitch: User Access Token обновлен.");
                    UpdateUserTwitchConfig(UserAccessToken, UserExpiresIn, UserRefreshToken);

                    // Переподключаемся с новым токеном
                    IsOnline = false;
                    var dis = TwitchClientDiconnected();

                    // Небольшая задержка перед переподключением
                    await Task.Delay(1000);
                    TwitchClientConnect();
                }
                else
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    Service.SendMessage("Twitch: не получилось обновить refresh token:\n" + jsonResponse.ToString());

                    // Если не удалось обновить через refresh_token, возможно нужна полная авторизация
                    if (response.StatusCode == HttpStatusCode.BadRequest)
                    {
                        await GetUserAccessTonekAsync();
                    }
                }
            }
            /*using (var client = new HttpClient())
            {
                var postData = new List<KeyValuePair<string, string>> 
                { 
                    new KeyValuePair<string, string>("client_id", ClientId),
                    new KeyValuePair<string, string>("client_secret", ClientSecret),
                    new KeyValuePair<string, string>("grant_type", "refresh_token"),
                    new KeyValuePair<string, string>("refresh_token", UserRefreshToken),
                };

                var content = new FormUrlEncodedContent(postData);

                var response = await client.PostAsync("https://id.twitch.tv/oauth2/token", content);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var tokenResponse = JsonConvert.DeserializeObject<TwitchTokenResponse>(jsonResponse);
                    UserAccessToken = tokenResponse.AccessToken;
                    UserExpiresIn = tokenResponse.ExpiresIn;
                    UserRefreshToken = tokenResponse.RefreshToken;
                    Service.SendMessage("Twitch: User Access Token получен.");
                    UpdateUserTwitchConfig(UserAccessToken, UserExpiresIn, UserRefreshToken);
                    IsOnline = false;
                    var dis = TwitchClientDiconnected();
                }
                else
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    Service.SendMessage("Twitch: не получилось использовать рефреш токен:\n" + jsonResponse.ToString());
                }
            }*/
        }

        public async Task GetUserAccessTonekAsync()
        {
            string url = $"https://id.twitch.tv/oauth2/authorize?" +
            $"response_type=code&" +
            $"client_id={ClientId}&" +
            $"redirect_uri=http://localhost:8094/login/&" +
            $"scope=channel%3Amanage%3Apolls+channel%3Aread%3Apolls+chat%3Aread+chat%3Aedit+channel%3Aread%3Aredemptions&";


            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });


            listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8094/login/");
            listener.Start();
            Service.SendMessage("Twitch: Ожидание ответа от Twitch...");
            // Ожидание запроса от Twitch
            var context = await listener.GetContextAsync();


            // Получение параметров из строки запроса
            var query = context.Request.Url.Query.TrimStart('?');
            var parameters = System.Web.HttpUtility.ParseQueryString(query);
            listener.Close();
            // Проверка наличия accesstoken в параметрах
            if (parameters["code"] != null)
            {
                string code = parameters["code"];
                Service.SendMessage($"Twitch: получен code");

                using (var client = new HttpClient())
                {
                    var postData = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("client_id", ClientId),
                            new KeyValuePair<string, string>("client_secret", ClientSecret),
                            new KeyValuePair<string, string>("code", code),
                            new KeyValuePair<string, string>("grant_type", "authorization_code"),
                            new KeyValuePair<string, string>("redirect_uri", "https://127.0.0.1:8094/login/")
                        };

                    var content = new FormUrlEncodedContent(postData);

                    var response = await client.PostAsync("https://id.twitch.tv/oauth2/token", content);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var jsonResponse = await response.Content.ReadAsStringAsync();
                        var tokenResponse = JsonConvert.DeserializeObject<TwitchTokenResponse>(jsonResponse);
                        UserAccessToken = tokenResponse.AccessToken;
                        UserExpiresIn = tokenResponse.ExpiresIn;
                        UserRefreshToken = tokenResponse.RefreshToken;
                        Service.SendMessage($"Twitch: получен User Access Token");
                        UpdateUserTwitchConfig(UserAccessToken, UserExpiresIn, UserRefreshToken);

                    }
                    else
                    {
                        var jsonResponse = await response.Content.ReadAsStringAsync();
                        Service.SendMessage(jsonResponse.ToString());
                    }
                }

            }
            else
            {
                Service.SendMessage($"Отсутствует code в ответе от Twitch.\n{parameters.ToString()}");

            }


        }
        public async Task  GetAppAccessTokenAsync()
        {
            using (var client = new HttpClient())
            {
                var postData = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("client_id", ClientId),
            new KeyValuePair<string, string>("client_secret", ClientSecret),
            new KeyValuePair<string, string>("grant_type", "client_credentials")
        };

                var content = new FormUrlEncodedContent(postData);

                var response = await client.PostAsync("https://id.twitch.tv/oauth2/token", content);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var tokenResponse = JsonConvert.DeserializeObject<TwitchTokenResponse>(jsonResponse);
                    AppAccessToken = tokenResponse.AccessToken;
                    AppExpiresIn = tokenResponse.ExpiresIn;
                    AppTokenObtainedAt = DateTime.Now; // Сохраняем время получения
                    Service.SendMessage("Twitch: App Access Token получен.");
                    UpdateAppTwitchConfig(tokenResponse.AccessToken, tokenResponse.ExpiresIn);
                }
                else
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    Service.SendMessage(jsonResponse.ToString());
                }
            }
            /*using (var client = new HttpClient())
            {
                var postData = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("client_id", ClientId),
                    new KeyValuePair<string, string>("client_secret", ClientSecret),
                    new KeyValuePair<string, string>("grant_type", "client_credentials")
                };

                var content = new FormUrlEncodedContent(postData);

                var response = await client.PostAsync("https://id.twitch.tv/oauth2/token", content);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var tokenResponse = JsonConvert.DeserializeObject<TwitchTokenResponse>(jsonResponse);
                    AppAccessToken = tokenResponse.AccessToken;
                    AppExpiresIn = tokenResponse.ExpiresIn;
                    Service.SendMessage("Twitch: App Access Token получен.");
                    UpdateAppTwitchConfig(tokenResponse.AccessToken, tokenResponse.ExpiresIn);
                }
                else
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    Service.SendMessage(jsonResponse.ToString());
                }
            }*/
        }



        public async Task TestFirstCall()
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {AccessToken}");
                client.DefaultRequestHeaders.Add("Client-Id", ClientId);

                try
                {
                    // Отправляем GET запрос
                    var response = await client.GetAsync("https://api.twitch.tv/helix/users?login=infantrymovie");
                    if(response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();


                    }
                    else
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                    }
                   
                }
                catch (HttpRequestException ex)
                {
                    Service.SendMessage($"Ошибка {ex.Message}");
                }
            }
        }

        public async Task Run()
        {
            _ = TokenRefreshMonitor();
            await Task.Run(async () => 
            {
                try
                {
                    var twitchChatClient = new TwitchChatClient();
                    if (string.IsNullOrEmpty(UserAccessToken))
                    {
                        await GetUserAccessTonekAsync();

                        GetStreamInfo();
                        await LoadAllBadges();
                        TwitchClientConnect();
                        //PubSub();
                    }
                    else
                    {
                        GetStreamInfo();
                        await LoadAllBadges();
                        TwitchClientConnect();
                        //PubSub();
                    }
                }
                catch (TaskCanceledException)
                {
                    return; 
                }
                catch (Exception ex)
                {
                    if(ex.Message == "Your request was blocked due to bad credentials (Do you have the right scope for your access token?)." || ex.Message.Contains("401") || ex.Message.Contains("Unauthorized"))
                    {
                        await RefreshUserAccessTokenAsync();
                        return;
                    }
                    Service.SendMessage($"Ошибка в Twitch.Run: {ex.Message}");
                    Service.AddCrashlog(ex);

                }
                

            }, cts.Token);

           
                 
        }

        async void PubSub()
        {
            var pubSub = new TwitchPubSub();
            pubSub.OnPubSubServiceError += (sender, e) => {
                Service.SendMessage($"Ошибка подключения к PubSub: {e.Exception.Message}");
            };
            pubSub.OnPubSubServiceConnected += (sender, e) => {

                //Service.SendMessage("Подключено к PubSub, слушаем баллы канала...");
                pubSub.SendTopics($"oauth:{UserAccessToken}");
                pubSub.ListenToChannelPoints(ChannelId);
            };

            pubSub.OnRewardRedeemed += async (sender, e) => {
                var rewardTitle = e.RewardTitle;
                var rewardCost = e.RewardCost;
                var displayName = e.DisplayName;
                Service.SendMessage($"Награда \"{rewardTitle}\" использована пользователем {displayName}");

                if (rewardTitle == "Поздороваться")
                {
                    // Воспроизвести звук приветствия
                }
                else if (rewardTitle == "Озвучка сообщения")
                {
                    await Voice.VoiceRunAsync("Твич озвучка тест");
                }
            };
          
            pubSub.Connect();
        }


        async void GetStreamInfo()
        {
            await Task.Run(async() => 
            {
                while(!cts.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(30000, cts.Token);
                        var api = new TwitchAPI();
                        api.Settings.ClientId = ClientId;
                        api.Settings.AccessToken = UserAccessToken;
                        var streams = await api.Helix.Streams.GetStreamsAsync(userIds: new List<string> { OwnerChannelId });
                        var stream = streams.Streams.FirstOrDefault();
                        if (stream != null)
                        {
                            MainContextViewModel.TwitchStat.Viewers = stream.ViewerCount.ToString();
                            await MainContextViewModel.UpdateStreamViewersAsync(PlatformUrl, stream.ViewerCount);
                        }


                    }
                    catch (TaskCanceledException)
                    {
                        return;
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message == "Your request was blocked due to bad credentials (Do you have the right scope for your access token?)." || ex.Message.Contains("401") || ex.Message.Contains("Unauthorized"))
                        {
                            Service.SendMessage($"Ошибка в Twitch.GetStreamInfo: {ex.Message}");
                            await RefreshUserAccessTokenAsync();
                            return;
                        }
                        Service.SendMessage($"Ошибка в Twitch.GetStreamInfo: {ex.Message}");
                        Service.AddCrashlog(ex);
                    }
                }
            }, cts.Token);
        }

        private async void _twiClient_OnCommunitySubscription(object? sender, OnCommunitySubscriptionArgs e)
        {
            try
            {
                var subAmount = 0;
                var multiplier = e.GiftedSubscription.MsgParamMassGiftCount; // Получаем количество подаренных подписок

                if (e.GiftedSubscription.MsgParamSubPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier1)
                {
                    subAmount = 130 * multiplier;
                }
                else if (e.GiftedSubscription.MsgParamSubPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier2)
                {
                    subAmount = 260 * multiplier;
                }
                else if (e.GiftedSubscription.MsgParamSubPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier3)
                {
                    subAmount = 650 * multiplier;
                }

                Service.SendMessage($"{e.GiftedSubscription.DisplayName} подарил {multiplier} подписок! Уровень: {e.GiftedSubscription.MsgParamSubPlan}");
                await Voice.VoiceRunAsync($"{e.GiftedSubscription.DisplayName} подарил {multiplier} подписок! Уровень: {e.GiftedSubscription.MsgParamSubPlan}");

                if (subAmount > 0)
                {
                    var user = await User.GetUserAsync(e.GiftedSubscription.UserId);
                    if (user == null) return;
                    await user.AddUserScoreAsync(subAmount, "donation");

                    Service.SendMessage($"{e.GiftedSubscription.DisplayName} получает {subAmount} Баллов.");
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе _twiClient_OnCommunitySubscription");
            }
        }

        private void _twiClient_OnRaidNotification(object? sender, OnRaidNotificationArgs e)
        {
            try
            {
                Service.SendMessage($"{e.RaidNotification.DisplayName} рейдит канал с {e.RaidNotification.MsgParamViewerCount} зрителями!");

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе _twiClient_OnRaidNotification");
            }
        }

        private async void _twiClient_OnGiftedSubscription(object? sender, OnGiftedSubscriptionArgs e)
        {
            try
            {
                Service.SendMessage($"{e.GiftedSubscription.DisplayName} подарил подписку {e.GiftedSubscription.MsgParamRecipientDisplayName}! Уровень: {e.GiftedSubscription.MsgParamSubPlan}");
                await Voice.VoiceRunAsync($"{e.GiftedSubscription.DisplayName} подарил подписку {e.GiftedSubscription.MsgParamRecipientDisplayName}! Уровень: {e.GiftedSubscription.MsgParamSubPlanName}");

                int subAmount = 0;
                if (e.GiftedSubscription.MsgParamSubPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier1)
                {
                    subAmount = 130;
                }
                else if (e.GiftedSubscription.MsgParamSubPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier2)
                {
                    subAmount = 260;
                }
                else if (e.GiftedSubscription.MsgParamSubPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier3)
                {
                    subAmount = 650;
                }

                if (subAmount > 0)
                {
                    var user = await User.GetUserAsync(e.GiftedSubscription.UserId);
                    if (user == null) return;
                    await user.AddUserScoreAsync(subAmount, "donation");

                    Service.SendMessage($"{e.GiftedSubscription.DisplayName} получает {subAmount} Баллов.");
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе _twiClient_OnGiftedSubscription");
            }
        }

        private async void _twiClient_OnReSubscriber(object? sender, OnReSubscriberArgs e)
        {
            try
            {
                Service.SendMessage($"{e.ReSubscriber.DisplayName} продлил подписку! Месяцев подряд: {e.ReSubscriber.Months} Уровень: {e.ReSubscriber.SubscriptionPlan}");
                await Voice.VoiceRunAsync($"{e.ReSubscriber.DisplayName} продлил подписку! Месяцев подряд: {e.ReSubscriber.Months} Уровень: {e.ReSubscriber.SubscriptionPlanName}");
                int subAmount = 0;
                if (e.ReSubscriber.SubscriptionPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier1)
                {
                    subAmount = 130;
                }
                else if (e.ReSubscriber.SubscriptionPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier2)
                {
                    subAmount = 260;
                }
                else if (e.ReSubscriber.SubscriptionPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier3)
                {
                    subAmount = 650;
                }

                if (subAmount > 0)
                {
                    var user = await User.GetUserAsync(e.ReSubscriber.UserId);
                    if (user == null) return;
                    await user.AddUserScoreAsync(subAmount, "donation");
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе _twiClient_OnReSubscriber");
            }
        }

        private async void _twiClient_OnNewSubscriber(object? sender, OnNewSubscriberArgs e)
        {
            try
            {
                //tir 1 130p / tir2 260p / tir3 650p
                Service.SendMessage($"Новая платная подписка от {e.Subscriber.DisplayName}! Уровень: {e.Subscriber.SubscriptionPlan}");
                await Voice.VoiceRunAsync($"Новая платная подписка от {e.Subscriber.DisplayName}! Уровень: {e.Subscriber.SubscriptionPlanName}");
            
                int subAmount = 0;
                if(e.Subscriber.SubscriptionPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier1)
                {
                    subAmount = 130;
                }
                else if (e.Subscriber.SubscriptionPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier2)
                {
                    subAmount = 260;
                }
                else if (e.Subscriber.SubscriptionPlan == TwitchLib.Client.Enums.SubscriptionPlan.Tier3)
                {
                    subAmount = 650;
                }

                if(subAmount > 0)
                {
                    var user = await User.GetUserAsync(e.Subscriber.UserId);
                    if (user == null) return;
                    await user.AddUserScoreAsync(subAmount, "donation");
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе _twiClient_OnNewSubscriber");
            }

        }

        private void _twiClient_OnError(object? sender, TwitchLib.Communication.Events.OnErrorEventArgs e)
        {
            try
            {
                Service.SendMessage($"Twitch: Ошибка {e.Exception.Message}");

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе _twiClient_OnError");
            }
        }



        private async void _twiClient_OnDisconnected(object? sender, TwitchLib.Communication.Events.OnDisconnectedEventArgs e)
        {
            try
            {
                IsOnline = false;
                var dis = TwitchClientDiconnected();
                Service.SendMessage("Twitch: Disconnected...");

                await Task.Delay(2000);

                // Проверяем, не истек ли токен
                if (IsTokenExpired(UserExpiresIn, UserTokenObtainedAt))
                {
                    Service.SendMessage("Twitch: Токен истек, обновляю...");
                    await RefreshUserAccessTokenAsync();
                }
                else
                {
                    // Токен еще действителен, просто переподключаемся
                    TwitchClientConnect();
                    Service.SendMessage("Twitch: Переподключение выполнено успешно.");
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе _twiClient_OnDisconnected");
            }
            /* try
             {
                 IsOnline = false;
                 var dis = TwitchClientDiconnected();
                 Service.SendMessage("Twitch: Disconnected...");

                 // Задержка, чтобы убедиться, что сокет полностью закрылся
                 await Task.Delay(2000);

                 // Проверяем и обновляем токен, если истек
                 if (UserExpiresIn <= 0)
                 {
                     await RefreshUserAccessTokenAsync();
                 }

                 TwitchClientConnect();
                 Service.SendMessage("Twitch: Переподключение выполнено успешно.");

             }
             catch (Exception ex)
             {

                 Service.AddCrashlog(ex);
                 Service.SendMessage($"Ошибка {ex.Message} в методе _twiClient_OnDisconnected");
             }*/
        }

        private async Task TokenRefreshMonitor()
        {
            while (!cts.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(60000, cts.Token); // Проверяем каждую минуту

                    if (IsTokenExpired(UserExpiresIn, UserTokenObtainedAt))
                    {
                        Service.SendMessage("Twitch: Обнаружено истечение токена, запускаю обновление...");
                        await RefreshUserAccessTokenAsync();
                    }
                }
                catch (TaskCanceledException)
                {
                    return;
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"Ошибка в мониторинге токена: {ex.Message}");
                }
            }
        }


        // Обработчик события успешного подключения к чату
        private async void Client_OnConnected(object sender, OnConnectedArgs e)
        {
            try
            {
                IsOnline = true;
                await SendMessage("Шарки подключился и готов к работе!");
                Service.SendMessage("Twitch: Сonnect");
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе Client_OnConnected");
            }
        }

        // Обработчик события получения сообщения в чате
        private  async void Client_OnMessageReceived(object sender, OnMessageReceivedArgs e)
        {
            try
            {
                var (userId, userAvatar) = await GetUserAvatarAsync(e.ChatMessage.Username);

                bool vipUser = false;
                vipUser = await VipUser.ChekContainsUser(userId);

                if(e.ChatMessage.IsSubscriber)
                {
                    vipUser = true;
                }

                bool dedicated = false;
                if (e.ChatMessage.Message.ToLower().Contains($"дамир") || (e.ChatMessage.Message.ToLower().Contains($"борода")))
                    dedicated = true;

                var timestamp = long.Parse(e.ChatMessage.TmiSentTs);
                var dateTimeOffset = DateTimeOffset.FromUnixTimeMilliseconds(timestamp);
                var messageDateTimeUtc = dateTimeOffset.UtcDateTime;
                var moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");
                var messageDateTimeMoscow = TimeZoneInfo.ConvertTimeFromUtc(messageDateTimeUtc, moscowTimeZone);
                string msg = e.ChatMessage.Message;

                if (e.ChatMessage.EmoteSet.Emotes.Count > 0)
                {
                    await ChekEmotesAsync(e.ChatMessage.EmoteSet.Emotes);
                    msg = ProcessMessageWithEmotes(msg, e.ChatMessage.EmoteSet.Emotes);
                }

                

                MessageCountToRepeat++;
                MessageToRepeatCount++;

                string[] badges = await GetBadges(e.ChatMessage.Badges, @"https://i.ibb.co/YRP31Hs/twitch-logo-png-1858.png");


                await StreamMessage.AddStreamMessageAsync(e.ChatMessage.Id, e.ChatMessage.DisplayName, userAvatar, userId, e.ChatMessage.IsModerator, e.ChatMessage.IsBroadcaster, msg,
                    false, messageDateTimeMoscow, vipUser, @"https://i.ibb.co/bLMhsXy/32-OAq-R1a-M4-I.jpg", "", dedicated, PlatformUrl, "twitch", badges, e.ChatMessage.IsSubscriber); 

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе Client_OnMessageReceived");
            }
        }

        async Task LoadAllBadges()
        {
            try
            {
                if(GlobalBadges.Count > 0)
                {
                    GlobalBadges.Clear();
                }

                string badgesApiUrl = "https://api.twitch.tv/helix/chat/badges/global";

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", UserAccessToken);
                    client.DefaultRequestHeaders.Add("Client-ID", ClientId);

                    var response = await client.GetAsync(badgesApiUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        // Обрабатываем JSON-ответ, чтобы извлечь URL изображений бейджей
                        var badgesData = JsonConvert.DeserializeObject<TwitchGlobalBadgesResponse>(content);

                        if (badgesData == null)
                        {
                            return;
                        }

                        foreach (var item in badgesData.Data)
                        {
                            var badgeSet = new BadgeSet()
                            {
                                SetId = item.SetId,
                                Versions = new List<BadgeVersion>()
                            };

                            foreach (var vers in item.Versions)
                            {
                                var badgeVersion = new BadgeVersion()
                                {
                                    Id = vers.Id,
                                    ImageUrl = vers.ImageUrl
                                };

                                badgeSet.Versions.Add(badgeVersion);
                            }

                            var twitchGlobalBadgesResponse = new TwitchGlobalBadgesResponse()
                            {
                                Data = new List<BadgeSet>() { badgeSet }
                            };

                            GlobalBadges.Add(twitchGlobalBadgesResponse);
                        }
                    }
                    else if(response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        await RefreshUserAccessTokenAsync();

                    }
                }

                var (userId, userAvatar) = await GetUserAvatarAsync(OwnerChannelName);

                ChannelId = userId;
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", UserAccessToken);
                    client.DefaultRequestHeaders.Add("Client-ID", ClientId);

                    var response = await client.GetAsync($"https://api.twitch.tv/helix/chat/badges?broadcaster_id={userId}");
                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        // Обрабатываем JSON-ответ, чтобы извлечь URL изображений бейджей
                        var badgesData = JsonConvert.DeserializeObject<TwitchGlobalBadgesResponse>(content);
                        foreach (var item in badgesData.Data)
                        {
                            var badgeSet = new BadgeSet()
                            {
                                SetId = item.SetId,
                                Versions = new List<BadgeVersion>()
                            };

                            foreach (var vers in item.Versions)
                            {
                                var badgeVersion = new BadgeVersion()
                                {
                                    Id = vers.Id,
                                    ImageUrl = vers.ImageUrl
                                };

                                badgeSet.Versions.Add(badgeVersion);
                            }

                            var twitchGlobalBadgesResponse = new TwitchGlobalBadgesResponse()
                            {
                                Data = new List<BadgeSet>() { badgeSet }
                            };

                            GlobalBadges.Add(twitchGlobalBadgesResponse);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message == "Your request was blocked due to bad credentials (Do you have the right scope for your access token?)." || ex.Message.Contains("401") || ex.Message.Contains("Unauthorized"))
                {
                    await RefreshUserAccessTokenAsync();
                    return;
                }

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе LoadAllBadges");
            }
            
        }

        private async Task<string[]> GetBadges(List<KeyValuePair<string, string>> badges, string Platformlogo)
        {
            List<string> result = new List<string>();
            result.Add(Platformlogo);
            try
            {
                if(badges.Count == 0)
                {
                    return result.ToArray();
                }


                foreach (var userBadges in badges)
                {
                    bool exist = GlobalBadges.Any(g => g.Data.Any(d => d.SetId == userBadges.Key));
                    if (!exist)
                    {
                        break;
                    }


                    foreach (var gb in GlobalBadges)
                    {
                        foreach(var data in gb.Data)
                        {
                            string id = data.SetId;

                            if(userBadges.Key == id)
                            {
                                foreach (var version in data.Versions)
                                {
                                    if(version.Id == userBadges.Value)
                                    {
                                        result.Add(version.ImageUrl.Replace("300x300","600x600"));

                                    }

                                }

                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка в {ex.Message} в GetBadges");
            }

            return result.ToArray();


        }

        private string ProcessMessageWithEmotes(string msg, List<Emote> emotes)
        {
           
            //метод добавляет к названию смайлов знак : в начале для более удобной интеграции в нашу систему.
            var words = msg.Split(' ');

            for (int i = 0; i < words.Length; i++)
            {
                // Проверяем, есть ли текущее слово в списке эмоций
                if (emotes.Any(emote => words[i].Equals(emote.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    // Если да, добавляем ':' к слову
                    words[i] = ":" + words[i];
                }
            }

            // Собираем обратно строку
            var message = string.Join(" ", words);

            return message;


        }

        async Task ChekEmotesAsync(List<Emote> emotes)
        {
            foreach (var item in emotes)
            {

                if(!Emotes.ContainsKey(":" + item.Name))
                {
                    //ожидается что все emoticons/ v1 это гифки, по дефолту из апи приходят в статическом виде
                    //по этому меняем ссылку вручную, КАСТЫЛИЩЕ!

                    if (item.ImageUrl.Contains("emoticons/v1"))
                    {
                        if (!item.ImageUrl.EndsWith("/default/dark/2.0"))
                        {
                            string[] urlSplit = item.ImageUrl.Split("/");
                            var v1Index = Array.FindIndex(urlSplit, x => x.Contains("v1"));

                            if (v1Index != -1)
                            {
                                urlSplit[v1Index] = "v2";
                            }

                            var endStringIndex = Array.FindIndex(urlSplit, x => x.Contains("1.0"));  

                            if(endStringIndex != -1)
                            {
                                urlSplit[endStringIndex] = "default/dark/2.0";
                            }

                            string newUrl = string.Join ("/", urlSplit);
                            Emotes.Add(":" + item.Name, newUrl);
                            continue;
                        }
                    }

                    Emotes.Add(":" + item.Name, item.ImageUrl);
                }
            }
        }

        async Task<(string UserId, string UserAvatar)> GetUserAvatarAsync(string userName)
        {
            string userAvatar = string.Empty;
            try
            {
                var api = new TwitchAPI();
                api.Settings.ClientId = ClientId;
                api.Settings.AccessToken = UserAccessToken;

                var users = await api.Helix.Users.GetUsersAsync(logins: new List<string> { userName });
                var user = users.Users.FirstOrDefault();
                if (user != null)
                {
                    return (user.Id, user.ProfileImageUrl.Replace("300x300", "600x600"));
                }

                


            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка в {ex.Message} в GetUserAvatarAsync");
                throw;
            }

            return (string.Empty, string.Empty);
        }

        public override async Task SendMessage(string msg)
        {
            try
            {
                // Проверяем, подключен ли клиент к чату
                if (_twiClient.IsConnected)
                {
                    // Получаем имя канала, к чату которого мы подключены
                    // Это нужно, потому что для отправки сообщения в чат требуется знать, в какой чат отправлять
                    string channelName = _twiClient.JoinedChannels.FirstOrDefault()?.Channel;

                    // Проверяем, что имя канала не пустое
                    if (!string.IsNullOrEmpty(channelName))
                    {
                        // Отправляем сообщение в чат
                        _twiClient.SendMessage(channelName, msg);
                    }
                    else
                    {
                        // Если имя канала не установлено, выводим ошибку
                        Service.SendMessage("Twitch Error: Не удалось отправить сообщение, так как бот не подключен к каналу.");
                    }
                }
                else
                {
                    // Если клиент не подключен к чату, выводим ошибку
                    Service.SendMessage("Twitch Error: Не удалось отправить сообщение, так как бот не подключен к Twitch Chat.");
                }

            }
            catch (Exception ex)
            {


                Service.SendMessage($"Ошибка {ex.Message} в методе Twitch.SendMessage");
                Service.AddCrashlog(ex);
            }
        }

        public override async Task SendMessageToReapetMessage(string sendMessage)
        {
            try
            {
                if (!IsOnline) return;

                // Проверяем, подключен ли клиент к чату
                if (_twiClient.IsConnected)
                {
                    // Получаем имя канала, к чату которого мы подключены
                    // Это нужно, потому что для отправки сообщения в чат требуется знать, в какой чат отправлять
                    string channelName = _twiClient.JoinedChannels.FirstOrDefault()?.Channel;

                    // Проверяем, что имя канала не пустое
                    if (!string.IsNullOrEmpty(channelName))
                    {
                        // Отправляем сообщение в чат
                        _twiClient.SendMessage(channelName, sendMessage);
                    }
                    else
                    {
                        // Если имя канала не установлено, выводим ошибку
                        Service.SendMessage("Twitch Error: Не удалось отправить сообщение, так как бот не подключен к каналу.");
                    }
                }
                else
                {
                    // Если клиент не подключен к чату, выводим ошибку
                    Service.SendMessage("Twitch Error: Не удалось отправить сообщение, так как бот не подключен к Twitch Chat.");
                }

                MessageToRepeatCount = 0;

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message} в методе Twitch.SendMessageToReapetMessage");
                Service.AddCrashlog(ex);
            }
        }
    }

    public class TwitchChatClient
    {
        ClientWebSocket _client = new ClientWebSocket();
        Uri _serverUri = new Uri("wss://irc-ws.chat.twitch.tv:443");
        bool _isConnected = false;
        string _accessToken;
        string _nickname;
        string _channel;



        public async Task ConnectAsync(string accessToken, string nickname, string channel)
        {
            _accessToken = accessToken;
            _nickname = nickname;
            _channel = channel;

            await TryConnectAsync();

            // Запуск цикла для автоматического переподключения
            Task.Run(async () => await ReconnectIfNeededAsync());
        }

        async Task TryConnectAsync()
        {
            if (_client.State != WebSocketState.Open)
            {
                _client.Dispose();
                _client = new ClientWebSocket();
                try
                {
                    await _client.ConnectAsync(_serverUri, CancellationToken.None);
                    // Отправка запроса для регистрации бота с дополнительными возможностями
                    await SendCommandAsync("CAP REQ :twitch.tv/membership twitch.tv/tags twitch.tv/commands");
                    await SendCommandAsync($"PASS oauth:{_accessToken}");
                    await SendCommandAsync($"NICK {_nickname}");
                    await SendCommandAsync($"JOIN #{_channel}");
                    _isConnected = true;
                    Service.SendMessage("Connected to the chat!");

                    await ReceiveMessagesAsync();
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"An error occurred in TryConnectAsync: {ex.Message}");
                    _isConnected = false;
                }
            }
        }


        async Task ReconnectIfNeededAsync()
        {
            while (true)
            {
                if (!_isConnected || _client.State != WebSocketState.Open)
                {
                    Service.SendMessage("Attempting to reconnect...");
                    await TryConnectAsync();
                }
                await Task.Delay(10000); // Проверка состояния каждые 10 секунд
            }
        }


        private async Task SendCommandAsync(string message)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(message + "\r\n");
            await _client.SendAsync(new ArraySegment<byte>(buffer), WebSocketMessageType.Text, true, CancellationToken.None);
        }

        public async Task SendMessageAsync(string channel, string message)
        {
            await SendCommandAsync($"PRIVMSG #{channel} :{message}");
        }

        private async Task SendPongAsync()
        {
            await SendCommandAsync("PONG :tmi.twitch.tv");
            Service.SendMessage("PONG sent");
        }


        private async Task ReceiveMessagesAsync()
        {
            var buffer = new byte[4096];

            try
            {
                while (_client.State == WebSocketState.Open)
                {
                    var result = await _client.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await _client.CloseAsync(WebSocketCloseStatus.NormalClosure, string.Empty, CancellationToken.None);
                    }
                    else
                    {
                        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                        // Обработка PING сообщений
                        if (message.StartsWith("PING"))
                        {
                            await SendPongAsync();
                            Service.SendMessage($"Twitch Message: {message}");
                            continue;
                        }

                        Service.SendMessage($"Twitch Message: {message}");

                    }
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Error in ReceiveMessagesAsync: {ex.Message}");
                _isConnected = false; // Обновляем статус соединения
            }
        }

    }

    public class Channels
    {
        [JsonPropertyName("infantrymovie")]
        public Channel InfantryMovie { get; set; }

        [JsonPropertyName("infantryblock")]
        public Channel InfantryBlock { get; set; }

        [JsonPropertyName("Cheked")]
        public string Checked { get; set; }
    }

    public class Channel
    {
        [JsonPropertyName("ChannelId")]
        public string ChannelId { get; set; }

        [JsonPropertyName("ChannelName")]
        public string ChannelName { get; set; }
    }

    public class TwitchTokenResponse
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }
    }

    public class TwitchConfigContainer
    {
        [JsonPropertyName("infantrymovie")]
        public TwitchConfig InfantryMovie { get; set; }

        [JsonPropertyName("infantryblock")]
        public TwitchConfig InfantryBlock { get; set; }
    }

    public class TwitchConfig
    {
        [JsonPropertyName("clientId")]
        public string ClientId { get; set; }

        [JsonPropertyName("clientSecret")]
        public string ClientSecret { get; set; }

        [JsonPropertyName("appAccessToken")]
        public string AppAccessToken { get; set; }

        [JsonPropertyName("appExpiresIn")]
        public int AppExpiresIn { get; set; }

        [JsonPropertyName("userAccessToken")]
        public string UserAccessToken { get; set; }

        [JsonPropertyName("userRefreshToken")]
        public string UserRefreshToken { get; set; }

        [JsonPropertyName("userExpiresIn")]
        public int UserExpiresIn { get; set; }
    }

    public class TwitchGlobalBadgesResponse
    {
        [JsonProperty("data")]
        public List<BadgeSet> Data { get; set; }
    }

    public class BadgeSet
    {
        [JsonProperty("set_id")]
        public string SetId { get; set; }

        [JsonProperty("versions")]
        public List<BadgeVersion> Versions { get; set; }
    }

    public class BadgeVersion
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("image_url_1x")]
        public string ImageUrl { get; set; }
    }

}
