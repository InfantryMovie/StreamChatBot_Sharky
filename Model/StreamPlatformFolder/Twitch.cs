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

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public class Twitch : StreamPlatform
    {
        TwitchClient _twiClient { get; set; }
        Twitch _twitch { get; set; }
        string ClientId { get; set; }
        string ClientSecret { get; set; }
        string AppAccessToken { get; set; }
        int AppExpiresIn { get; set; }

        string UserAccessToken { get; set; }
        int UserExpiresIn { get; set; }
        string UserRefreshToken { get; set; }

        HttpListener listener;
        public  Twitch() : base()
        {
            StreamTags = new List<string>();
            PlatformName = "twitch";
            LoadTwitchConfig();
            _twitch = this;
        }

        public async Task LoadTwitchConfig()
        {
            try
            {
                string path = "./twitchconfig.json";

                string jsonString = File.ReadAllText(path);
                var twitchConfig = System.Text.Json.JsonSerializer.Deserialize<TwitchConfig>(jsonString);

                if (twitchConfig != null)
                {
                    ClientId = twitchConfig.ClientId;
                    ClientSecret = twitchConfig.ClientSecret;

                    AppAccessToken = twitchConfig.AppAccessToken;
                    AppExpiresIn = twitchConfig.AppExpiresIn;

                    UserAccessToken = twitchConfig.UserAccessToken;
                    UserRefreshToken = twitchConfig.UserRefreshToken;
                    UserExpiresIn = twitchConfig.UserExpiresIn;

                    Console.WriteLine($"Client ID: {ClientId}");
                    Console.WriteLine($"Client Secret: {ClientSecret}");
                    if (!string.IsNullOrEmpty(AppAccessToken))
                    {
                        DateTime currentTime = DateTime.Now;
                        // Рассчитываем время истечения срока действия токена (добавляем секунды к текущему времени)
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

                    if(UserExpiresIn > 0)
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
                else
                {
                    Service.SendMessage("Failed to load Twitch config.");

                }


            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message} в методе LoadTwitchConfig");
            }
        }

        public void UpdateAppTwitchConfig(string newAppAccessToken, int newAppExpiresIn)
        {
            try
            {
                // Считываем существующий конфиг
                string path = "./twitchconfig.json";
                var jsonString = File.ReadAllText(path);
                var twitchConfig = System.Text.Json.JsonSerializer.Deserialize<TwitchConfig>(jsonString);

                if (twitchConfig != null)
                {
                    // Обновляем accessToken и expiresIn
                    twitchConfig.AppAccessToken = newAppAccessToken;
                    twitchConfig.AppExpiresIn = newAppExpiresIn;

                    // Сериализуем обновленный объект обратно в строку JSON
                    var updatedJsonString = System.Text.Json.JsonSerializer.Serialize(twitchConfig, new JsonSerializerOptions { WriteIndented = true });

                    // Перезаписываем файл с обновленной информацией
                    File.WriteAllText(path, updatedJsonString);

                    Service.SendMessage("Twitch App Config updated successfully.");
                    
                }
                else
                {
                    Service.SendMessage("Failed to deserialize Twitch config.");
                   
                }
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
                // Считываем существующий конфиг
                string path = "./twitchconfig.json";
                var jsonString = File.ReadAllText(path);
                var twitchConfig = System.Text.Json.JsonSerializer.Deserialize<TwitchConfig>(jsonString);

                if (twitchConfig != null)
                {
                    // Обновляем accessToken и expiresIn
                    twitchConfig.UserAccessToken = newUserAccessToken;
                    twitchConfig.UserExpiresIn = newUserExpiresIn;
                    twitchConfig.UserRefreshToken = newUserRefreshToken;

                    // Сериализуем обновленный объект обратно в строку JSON
                    var updatedJsonString = System.Text.Json.JsonSerializer.Serialize(twitchConfig, new JsonSerializerOptions { WriteIndented = true });

                    // Перезаписываем файл с обновленной информацией
                    File.WriteAllText(path, updatedJsonString);

                    Service.SendMessage("Twitch User Config updated successfully.");

                }
                else
                {
                    Service.SendMessage("Failed to deserialize Twitch config.");

                }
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
                    Service.SendMessage("Twitch: User Access Token получен.");
                    UpdateUserTwitchConfig(UserAccessToken, UserExpiresIn, UserRefreshToken);

                }
                else
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    Service.SendMessage("Twitch: не получилось использовать рефреш токен:\n" + jsonResponse.ToString());
                }
            }
        }

        public async Task GetUserAccessTonekAsync()
        {
            string url = $"https://id.twitch.tv/oauth2/authorize?" +
                $"response_type=code&" +
                $"client_id={ClientId}&" +
                $"redirect_uri=https://127.0.0.1:8094/login/&" +
                $"scope=channel%3Amanage%3Apolls+channel%3Aread%3Apolls+chat%3Aread+chat%3Aedit&";

            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });


            listener = new HttpListener();
            listener.Prefixes.Add("https://127.0.0.1:8094/login/");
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
                    Service.SendMessage("Twitch: App Access Token получен.");
                    UpdateAppTwitchConfig(tokenResponse.AccessToken, tokenResponse.ExpiresIn);
                }
                else
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    Service.SendMessage(jsonResponse.ToString());
                }
            }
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
            await Task.Run(async () => 
            {
                var twitchChatClient = new TwitchChatClient();
                if(string.IsNullOrEmpty(UserAccessToken))
                {
                    try
                    {
                        await GetUserAccessTonekAsync();

                        //await twitchChatClient.ConnectAsync(UserAccessToken, "InfantryMovie", "infantrymovie");



                        //тест либы:

                        // Создаём объект ConnectionCredentials для аутентификации в Twitch Chat
                        var credentials = new ConnectionCredentials("infantrymovie", $"oauth:{UserAccessToken}");

                        // Инициализируем клиента чата
                        var client = new TwitchClient();
                        _twiClient = client;
                        _twiClient.Initialize(credentials, "infantrymovie"); // Укажите здесь имя канала, к чату которого вы хотите подключиться

                        // Подписываемся на события
                        _twiClient.OnConnected += Client_OnConnected;
                        _twiClient.OnMessageReceived += Client_OnMessageReceived;

                        // Подключаемся к чату
                        client.Connect();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"Ошибка в Twitch.Run: {ex.Message}");
                        Service.AddCrashlog(ex);
                    }
                }
                else
                {
                    //await twitchChatClient.ConnectAsync(UserAccessToken, "InfantryMovie", "infantrymovie");

                    //тест либы:

                    // Создаём объект ConnectionCredentials для аутентификации в Twitch Chat
                    var credentials = new ConnectionCredentials("infantrymovie", $"oauth:{UserAccessToken}");

                    // Инициализируем клиента чата
                    var client = new TwitchClient();
                    _twiClient = client;
                    _twiClient.Initialize(credentials, "infantrymovie"); // Укажите здесь имя канала, к чату которого вы хотите подключиться

                    // Подписываемся на события
                    _twiClient.OnConnected += Client_OnConnected;
                    _twiClient.OnMessageReceived += Client_OnMessageReceived;

                    // Подключаемся к чату
                    client.Connect();
                }

            });

            Service.SendMessage($"поток твича закрыт");
                 
        }

        // Обработчик события успешного подключения к чату
        private static void Client_OnConnected(object sender, OnConnectedArgs e)
        {
            Service.SendMessage("Подключено к чату Twitch!");
        }

        // Обработчик события получения сообщения в чате
        private static void Client_OnMessageReceived(object sender, OnMessageReceivedArgs e)
        {
            // Выводим в консоль имя пользователя и его сообщение
            Service.SendMessage($"{e.ChatMessage.Username}: {e.ChatMessage.Message}");
        }

        public override Task SendMessage(string msg)
        {
            throw new NotImplementedException();
        }

        public override Task SendMessageToReapetMessage(string sendMessage)
        {
            throw new NotImplementedException();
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

}
