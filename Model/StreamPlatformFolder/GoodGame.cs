using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using ChatBot_Sharky.ViewModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Interop;
using TwitchLib.Api.Helix.Models.Charity.GetCharityCampaign;
using Typography.OpenFont.Tables;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using WebSocketState = System.Net.WebSockets.WebSocketState;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public class GoodGame : StreamPlatform
    {
        int ChannelId = 211476; //запрос для получения id автоматом, требуется название канала, stream_id и есть ChannelId https://goodgame.ru/api/getchannelstatus?id=lnfantryman&fmt=json 
        //211476 infantrymovie // 5 miker

        int SharkyChannelId { get; set; } = 216149;
        string UserIdSharky { get; set; }
        string UserId { get; set; } //можно узнать при получении токена
        public ClientWebSocket _socket { get; set; }
        public ClientWebSocket _socketSharky { get; set; }
        string Token { get; set; }
        string TokenSharky { get; set; }
        public static int MessageCountToRepeat { get; set; }
        string Login { get; set; }
        string Password { get; set; }

        string LoginSharky { get; set; }
        string PasswordSharky { get; set; }
        static GoodGame _goodGame { get; set; }
        public static Dictionary<string, string> Emotes { get; set; } = new Dictionary<string, string>();
        CancellationTokenSource _cancellationTokenSource;
        Task _connectionTask;
        bool _isConnected;
        bool _isStop;

        bool _isConnectedSharky;
        bool _isStopSharky;
        SemaphoreSlim _semaphoreReconnect;
        SemaphoreSlim _semaphoreSendMessage;
        public static string PlatformUrl { get; set; } = "https://i.ibb.co/FLnSzkHD/Good-Game-New-Logov3.png";
        /*
         CREATED = 0;
         ACTIVE = 1;
         TAKEN = 2;
         REJECTED = 3;
         PERFORMED = 4;
         FAILED = 5;
         DISPUTE = 6; */

        public GoodGame() : base()
        {
            PlatformUrl = "https://i.ibb.co/FLnSzkHD/Good-Game-New-Logov3.png";
            StreamTags = new List<string>();
            PlatformName = "GoodGame";
            IsOnline = true;
            _goodGame = this;
            _isConnected = false;
            _isStop = false;
            _isConnectedSharky = false;
            _isStopSharky = false;
            _semaphoreReconnect = new SemaphoreSlim(1);
            _semaphoreSendMessage = new SemaphoreSlim(1);

            LoadConfig();
            LoadSmile();

            if (StreamPlatform.StreamPlatforms.Contains(this)) return;

            StreamPlatform.StreamPlatforms.Add(this);

        }

        public async void LoadSmile()
        {
            using (var client = new HttpClient())
            {
                try
                {
                    // Отправляем GET-запрос
                    var response = await client.GetStringAsync("http://goodgame.ru/js/minified/global.js");

                    // Используем регулярное выражение для извлечения JSON
                    var match = Regex.Match(response, @"var Global\s*=\s*(\{.*\});", RegexOptions.Singleline);
                    if (!match.Success)
                    {
                        throw new Exception("Не удалось найти JSON в ответе.");
                    }

                    var json = match.Groups[1].Value;

                    // Парсим JSON
                    var jsonObject = JObject.Parse(json);

                    // Обработка общедоступных смайлов
                    var smiles = jsonObject["Smiles"];
                    if (smiles != null)
                    {
                        foreach (var smile in smiles)
                        {
                            var name = smile["name"].ToString();

                            string animated = (string)smile["animated"] ?? "";

                            bool isGif = (animated == "True" || animated == "1");


                            if (isGif)
                            {
                                var imgBig = smile["img_gif"].ToString();
                                Emotes[$":{name}:"] = imgBig;
                            }
                            else
                            {
                                var imgBig = smile["img_big"].ToString();
                                Emotes[$":{name}:"] = imgBig;
                            }
                        }
                    }

                    // Обработка смайлов каналов
                    var channelSmiles = jsonObject["Channel_Smiles"];
                    if (channelSmiles != null)
                    {
                        foreach (var channel in channelSmiles)
                        {
                            foreach (var smile in channel.First)
                            {
                                var name = smile["name"].ToString();
                                string animated = (string)smile["animated"] ?? "";

                                bool isGif = (animated == "True" || animated == "1");


                                if (isGif)
                                {
                                    var imgBig = smile["img_gif"].ToString();
                                    Emotes[$":{name}:"] = imgBig;
                                }
                                else
                                {
                                    var imgBig = smile["img_big"].ToString();
                                    Emotes[$":{name}:"] = imgBig;
                                }
                            }
                        }
                    }

                    Service.SendMessage("GoodGame: смайлики загружены");

                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка: {ex.Message}, в GoodGame.LoadSmile");
                    Service.AddCrashlog(ex);
                }
            }
        }
        public static GoodGame? GetGoodGame()
        {
            return _goodGame;
        }
        private void LoadConfig()
        {
            string path = "./goodgameConfing.json";
            string jsonString = System.IO.File.ReadAllText(path);
            var credentials = System.Text.Json.JsonSerializer.Deserialize<GoodGameCredentials>(jsonString);
            if (credentials == null) return;

            Login = credentials.Login;
            Password = credentials.Password;

            LoginSharky = credentials.LoginSharky;
            PasswordSharky = credentials.PasswordSharky;
        }

        public async void Run()
        {

            if (_isConnected) return;

            _cancellationTokenSource = new CancellationTokenSource();
            await Task.Run(() =>
            {
                ConnectGoodGameChat(_cancellationTokenSource.Token);
                ConnectSharkyBotGoodGameChat(_cancellationTokenSource.Token);
            }, _cancellationTokenSource.Token);
        }
        async void ReConnect()
        {
            await _semaphoreReconnect.WaitAsync();
            try
            {
                while (!_isConnected)
                {
                    Service.SendMessage($"GoodGame: Переподключение...");
                    await Task.Delay(3000);

                    if (_isConnected) return;

                    Run();
                }
            }
            finally
            {
                _semaphoreReconnect.Release();
            }

        }

        async void ReConnectSharky()
        {
            await _semaphoreReconnect.WaitAsync();
            try
            {
                while (!_isConnectedSharky)
                {
                    Service.SendMessage($"GoodGame Sharky: Переподключение...");
                    await Task.Delay(3000);

                    if (_isConnectedSharky) return;

                    Run();
                }
            }
            finally
            {
                _semaphoreReconnect.Release();
            }

        }
        public async void ConnectGoodGameChat(CancellationToken cancellationToken)
        {
            using (var client = new ClientWebSocket())
            {
                try
                {
                    _socket = client;
                    Uri serverUri = new Uri("wss://chat-1.goodgame.ru/chat2/");
                    await client.ConnectAsync(serverUri, CancellationToken.None);
                    Service.SendMessage("GoodGame: Открыто соединение сокета");

                    // Отправка запроса на присоединение к каналу
                    var joinRequest = new
                    {
                        type = "join",
                        data = new
                        {
                            channel_id = ChannelId,
                            hidden = 0,
                            mobile = false,
                            reload = false
                        }
                    };

                    string jsonRequest = JsonConvert.SerializeObject(joinRequest);
                    await SendMessageToSocket(jsonRequest);

                    // Получение сообщений от сервера
                    await ReceiveMessages(client, cancellationToken);
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка {ex.Message} в методе ConnectGoodGameChat");
                    Service.AddCrashlog(ex);
                }
            }
        }

        public async void ConnectSharkyBotGoodGameChat(CancellationToken cancellationToken)
        {
            using (var client = new ClientWebSocket())
            {
                try
                {
                    _socketSharky = client;
                    Uri serverUri = new Uri("wss://chat-1.goodgame.ru/chat2/");
                    await client.ConnectAsync(serverUri, CancellationToken.None);
                    
                    // Отправка запроса на присоединение к каналу
                    var joinRequest = new
                    {
                        type = "join",
                        data = new
                        {
                            channel_id = ChannelId,
                            hidden = 0,
                            mobile = false,
                            reload = false
                        }
                    };

                    string jsonRequest = JsonConvert.SerializeObject(joinRequest);
                    await SendBotSharkyMessageToSocket(jsonRequest);

                    // Получение сообщений от сервера
                    await ReceiveSharkyBotMessages(client, cancellationToken);
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка {ex.Message} в методе ConnectGoodGameChat");
                    Service.AddCrashlog(ex);
                }
            }
        }

        async Task SendMessageToSocket(string message)
        {
            var bytesToSend = Encoding.UTF8.GetBytes(message);
            var buffer = new ArraySegment<byte>(bytesToSend);

            if (_socket.State == WebSocketState.Open)
            {
                await _socket.SendAsync(buffer, WebSocketMessageType.Text, true, CancellationToken.None);
            }

        }

        async Task SendBotSharkyMessageToSocket(string message)
        {
            var bytesToSend = Encoding.UTF8.GetBytes(message);
            var buffer = new ArraySegment<byte>(bytesToSend);

            if (_socketSharky.State == WebSocketState.Open)
            {
                await _socketSharky.SendAsync(buffer, WebSocketMessageType.Text, true, CancellationToken.None);
            }

        }

        async Task ReceiveSharkyBotMessages(ClientWebSocket client, CancellationToken cancellationToken)
        {
            var buffer = new ArraySegment<byte>(new byte[65536]);

            while (client.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
            {
                try
                {
                    _isConnectedSharky = true;

                    var result = await client.ReceiveAsync(buffer, CancellationToken.None);
                    var message = Encoding.UTF8.GetString(buffer.Array, 0, result.Count);
                    JObject jsonObject = JObject.Parse(message);
                    string messageType = (string)jsonObject["type"];

                    IsOnline = true;

                    if (messageType == "success_join")
                    {
                        Service.SendMessage("GoodGame Sharky: Подключен к чату.");
                        string token = await GetTokenSharky();
                        if (token != null)
                        {
                            AuthSocketSharky(token, Convert.ToInt64(UserIdSharky));
                        }
                        continue;
                    }
                    else if (messageType == "welcome")
                    {
                        Service.SendMessage("GoodGame Sharky: Подключен к серверу.");
                        continue;
                    }
                    else if (messageType == "success_auth")
                    {
                        Service.SendMessage("GoodGame Sharky: Авторизация прошла успешно.");
                        continue;
                    }
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка {ex.Message} в методе GoodGame.ReceiveBotSharkyMessages");
                    Service.AddCrashlog(ex);

                }
            }

            //соединение закрыто
            DisconnectSharky();
        }

        async Task ReceiveMessages(ClientWebSocket client, CancellationToken cancellationToken)
        {
            var buffer = new ArraySegment<byte>(new byte[65536]);

            while (client.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
            {
                try
                {
                    _isConnected = true;

                    var result = await client.ReceiveAsync(buffer, CancellationToken.None);
                    var message = Encoding.UTF8.GetString(buffer.Array, 0, result.Count);
                    JObject jsonObject = JObject.Parse(message);
                    string messageType = (string)jsonObject["type"];

                    if (messageType != "channel_counters") Service.AddJsonLog(jsonObject, "GoodGame", "");


                    IsOnline = true;

                    if (messageType == "success_join")
                    {
                        Service.SendMessage("GoodGame: Подключен к чату.");
                        string token = await GetToken();
                        if (token != null)
                        {
                            AuthSocket(token, Convert.ToInt64(UserId));
                        }
                        await SendMessage("Шарки подключился и готов к работе!");
                        continue;
                    }
                    else if (messageType == "message")
                    {
                        var chat = jsonObject["data"];
                        if (chat == null) continue;

                        var _private = chat["private"];

                        if (_private != null) continue;

                        string nick = (string)chat["user_name"] ?? "Анноним";
                        string msg = (string)chat["text"] ?? "";
                        string userId = (string)chat["user_id"];
                        string userAvatar = await GetUserAvatar(userId);
                        string messageId = (string)chat["message_id"];
                        int userRights = (int)chat["user_rights"];

                        var premiums = chat["premiums"]?.ToObject<string[]>();
                        bool isSub = false;

                        if (premiums != null)
                        {
                            if (premiums.Any(p => p == ChannelId.ToString()))
                            {
                                isSub = true;
                            }
                        }

                        //проверка новое ли это сообщение
                        if (await StreamMessage.ChekNewMessageAsync(messageId.ToString()))
                            break;

                        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds((int)chat["timestamp"]);
                        DateTime dateTimeMoscow = TimeZoneInfo.ConvertTimeFromUtc(dateTime, TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time"));
                        var dateTimeNow = DateTime.Now;

                        bool isModer = userRights == 0 ? false : true;
                        bool isOwner = userRights != 20 ? false : true;

                        string vipImg = "";
                        bool vipUser = false;
                        if (!vipUser)
                        {
                            vipUser = await VipUser.ChekContainsUser(userId);
                        }

                        if (vipUser)
                        {
                            vipImg = $"https://i.ibb.co/j6PTDq4/premium.png";
                        }

                        bool dedicated = false;
                        if (message.ToLower().Contains($"дамир") || (message.ToLower().Contains($"борода")))
                            dedicated = true;

                        string moderatorImg = "";

                        if (isModer)
                            moderatorImg = @"https://i.imgur.com/LcSr5PE.png";


                        msg = SmileHandler(msg);


                        StreamMessage newMessage = new StreamMessage();
                        newMessage.Id = messageId.ToString();
                        newMessage.DisplayName = nick;
                        newMessage.MessageText = msg;
                        newMessage.PublishedAt = dateTimeMoscow.ToString("t");
                        newMessage.IsChatOwner = isOwner;
                        newMessage.IsChatModerator = isModer;
                        newMessage.IsVipUser = vipUser;
                        newMessage.Dedicated = dedicated;
                        newMessage.ImageModerator = moderatorImg;
                        newMessage.ImageVip = vipImg;
                        newMessage.ChannelId = userId;
                        newMessage.PlatformName = "GoodGame";

                        if (newMessage != null && nick != "")
                        {
                            await StreamMessage.AddStreamMessageAsync(messageId.ToString(), nick, userAvatar, userId, isModer, isOwner, msg,
                                false, dateTimeMoscow, vipUser, moderatorImg, vipImg, dedicated, PlatformUrl, "GoodGame", new string[] { PlatformUrl }, isSub);

                        }

                        MessageCountToRepeat++;

                        continue;

                    }
                    else if (messageType == "welcome")
                    {
                        Service.SendMessage("GoodGame: Подключен к серверу.");
                        continue;
                    }
                    else if (messageType == "success_auth")
                    {
                        Service.SendMessage("GoodGame: Авторизация прошла успешно.");
                        continue;
                    }
                    else if (messageType == "payment")
                    {
                        HandlePayment(jsonObject);
                        continue;
                    }
                    else if (messageType == "premium")
                    {
                        var userName = (string)jsonObject["data"]["userName"];
                        var userId = (string)jsonObject["data"]["userId"];
                        var resub = (int)jsonObject["data"]["resub"];
                        var subtype = (int)jsonObject["data"]["subtype"];
                        double amount = 0;
                        if(subtype == null)
                        {
                            continue;
                        }
                        else
                        {
                            amount = (subtype / 30) * 79;

                        }
                        var user = await User.GetUserAsync(userId);
                        if (user == null) continue;

                        await user.AddUserScoreAsync(Convert.ToInt32(amount), "donation");
                        user.IsSub = true;

                        var isVip = await VipUser.ChekContainsUser(userId);
                        
                        if(!isVip)
                        {
                            var vipUser = new VipUser(userName, userId);
                            vipUser.SubLvl = 1;
                            await VipUser.AddUserList(vipUser);
                        }

                        string msgToSend = string.Empty;

                        switch ((subtype / 30))
                        {
                            case 1:
                                msgToSend = $"{userName} активировал премиум на GoodGame, на {(subtype / 30)} месяц,  месяцев подряд: {resub}";
                                break;

                                case 2:
                                msgToSend = $"{userName} активировал премиум на GoodGame, на {(subtype / 30)} месяца,  месяцев подряд: {resub}";
                                break;

                                case 3:
                                msgToSend = $"{userName} активировал премиум на GoodGame, на {(subtype / 30)} месяца,  месяцев подряд: {resub}";
                                break;

                                case 4:
                                msgToSend = $"{userName} активировал премиум на GoodGame, на {(subtype / 30)} месяца,  месяцев подряд: {resub}";
                                break;

                                case 5:
                                msgToSend = $"{userName} активировал премиум на GoodGame, на {(subtype / 30)} месяцев,  месяцев подряд: {resub}";
                                break;



                            default:
                                msgToSend = $"{userName} активировал премиум на GoodGame, на {(subtype / 30)} месяцев,  месяцев подряд: {resub}";
                                break;
                        }

                        var newDonation = new StreamSupport()
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = userName,
                            Message = $"GoodGame: {msgToSend}, за {(subtype / 30) * 79}",
                            Amount = amount,
                            Currency = "RUB",
                            Create_At = DateTime.Now,
                            Amount_in_user_currency = amount,
                            PlatformUrl = GoodGame.PlatformUrl
                        };

                        await StreamSupport.AddSupport(newDonation.Id, newDonation.Name, "sub", newDonation.Message, newDonation.Amount, newDonation.Amount_in_user_currency, newDonation.Currency, newDonation.Create_At, "GoodGame", PlatformUrl);
                        KassaSound kassaSound = new KassaSound();
                        await kassaSound.RunSound();
                        Service.SendMessage(msgToSend);
                        await Voice.VoiceRunAsync(msgToSend);

                        string pathToFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo", "gg.png");
                        SettingMainContext.AddNotification(new NotificationViewModel()
                        {
                            TitleMsg = "Премиум",
                            MainMsg = msgToSend
                        }, pathToFile);

                   

                        continue;

                    }
                    else if (messageType == "teleport_aim")
                    {
                        var raiderName = (string)jsonObject["data"]["streamerUsernameSrc"];
                        var userCnt = (int)jsonObject["data"]["usersCnt"];

                        if (raiderName != null) 
                        {
                            if (userCnt != 0)
                            {
                                Service.SendMessage($"GoodGame: Рейд от {raiderName} на {userCnt} зрителей.");

                                string pathToFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo", "gg.png");
                                SettingMainContext.AddNotification(new NotificationViewModel()
                                {
                                    TitleMsg = "РЕЙД",
                                    MainMsg = $"{raiderName} отправил рейд из {userCnt} зрителей."
                                }, pathToFile);

                                var toServer = new DonationPlatformFolder.StreamSupport()
                                {
                                    Message = $"{raiderName} отправил рейд из {userCnt} зрителей.",
                                    PlatformUrl = GoodGame.PlatformUrl,
                                    Type = "raid"
                                };
                                await Server.SendDonationMsg(toServer);
                            }
                        }
                    }
                    else if (messageType == "gifted_premiums")
                    {
                        var payer = (string)jsonObject["data"]["payer"];
                        var users = jsonObject["data"]["users"].ToList();
                        var title = (string)jsonObject["data"]["title"];
                        if (users == null) return;

                        Regex regex = new Regex(@"\d+");
                        Match match = regex.Match(title);

                        int subMonthsCount = match.Success ? int.Parse(match.Value) : 0; //подписка на сколько дней? 30, 60? 365 ?
                        subMonthsCount = subMonthsCount / 30; // получаем число месяцев

                        var giftedUsers = new List<GoodGameUser>();
                        StringBuilder sb = new StringBuilder();

                        foreach (var item in users)
                        {
                            sb.Append((string)item["username"] + " ");
                            giftedUsers.Add(
                                new GoodGameUser
                                {
                                    UserName = (string)item["username"],
                                    UserId = (string)item["id"]
                                }
                            );

                            var user = await User.GetUserAsync((string)item["id"]);
                            if (user == null) continue;

                            user.IsSub = true;
                            await user.AddUserScoreAsync(1, "donation");

                            var isVip = await VipUser.ChekContainsUser(user.UserId);

                            if (!isVip)
                            {
                                var vipUser = new VipUser(user.Name, user.UserId);
                                vipUser.SubLvl = 1;
                                await VipUser.AddUserList(vipUser);
                            }
                        }

                        int amount = GetMountAmount(subMonthsCount) * giftedUsers.Count();

                        var newDonation = new StreamSupport()
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = payer,
                            Message = $"{title}, гифт сабок {giftedUsers.Count()}",
                            Amount = amount,
                            Currency = "RUB",
                            Create_At = DateTime.Now,
                            Amount_in_user_currency = amount,
                            PlatformUrl = GoodGame.PlatformUrl
                        };

                        await StreamSupport.AddSupport(newDonation.Id, newDonation.Name, "giftsub", newDonation.Message, newDonation.Amount, newDonation.Amount_in_user_currency, newDonation.Currency, newDonation.Create_At, "GoodGame", PlatformUrl);
                        KassaSound kassaSound = new KassaSound();
                        await kassaSound.RunSound();
                        Service.SendMessage($"{payer} подарил {giftedUsers.Count} сабок, их получили: {sb.ToString()}");
                        await Voice.VoiceRunAsync($"{payer} подарил {giftedUsers.Count} сабок, их получили: {sb.ToString()}");
                        string pathToFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo", "gg.png");
                         SettingMainContext.AddNotification(new NotificationViewModel()
                        {
                            TitleMsg = "Подарочный Премиум",
                            MainMsg = $"{payer} подарил {giftedUsers.Count} сабок, их получили: {sb.ToString()}"
                        }, pathToFile);

                        continue;
                    }
                    else if (messageType == "new_job")
                    {
                        var job = jsonObject["data"]["job"];
                        if (job == null) continue;

                        var donators = job["donators"];
                        if (donators == null) continue;

                        string donatorId = (string)donators[0]["id"];
                        var amount = (double)donators[0]["amount"];
                        string nickname = (string)donators[0]["nickname"];
                        string userId = (string)donators[0]["id"];
                        string jobId = (string)job["id"];
                        string description = (string)job["description"];
                        string title = (string)job["title"] ?? "";

                        Service.SendMessage($"Пришло новое задание с GoodGame, от {nickname}, нужно сделать: {title} {description}, за {amount} рублей.");
                        await GameRequest.AddGameRequestAsync(new GameRequest(jobId, $"{title} {description}", userId, nickname, PlatformUrl, "goodgame"));
                        await Voice.VoiceRunAsync($"Пришло новое задание с GoodGame, от {nickname}, нужно сделать: {title} {description}, за {amount} рублей.");
                        string pathToFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo", "gg.png");
                         SettingMainContext.AddNotification(new NotificationViewModel()
                        {
                            TitleMsg = "Задание на GoodGame",
                            MainMsg = $"Пришло новое задание с GoodGame, от {nickname}, нужно сделать: {title} {description}, за {amount} рублей."
                        }, pathToFile);
                        continue;
                    }
                    else if (messageType == "update_job")
                    {
                        var job = jsonObject["data"]["job"];
                        if (job == null) continue;

                        if ((int)job["status"] == 4)
                        {
                            //задание выполнено
                            var donators = job["donators"];
                            if (donators == null) continue;
                            string description = (string)job["description"];
                            string title = (string)job["title"];

                            List<Donator> donatorList = donators.ToObject<List<Donator>>();
                            double allAmount = 0;

                            foreach (var donator in donatorList)
                            {
                                string donatorId = donator.Id;
                                var amount = donator.Amount;
                                allAmount += amount;
                                string nickname = donator.Nickname;

                                var user = await User.GetUserAsync(donatorId);
                                if (user == null) continue;

                                await user.AddUserScoreAsync(Convert.ToInt32(amount), "donation");

                                var newDonation = new StreamSupport()
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    Name = nickname,
                                    Message = "GoodGame задание " + title,
                                    Amount = amount,
                                    Currency = "RUB",
                                    Create_At = DateTime.Now,
                                    Amount_in_user_currency = amount
                                };

                                await StreamSupport.AddSupport(newDonation.Id, newDonation.Name, "donation", newDonation.Message, newDonation.Amount, newDonation.Amount_in_user_currency, newDonation.Currency, newDonation.Create_At, "GoodGame", PlatformUrl);

                            }

                            KassaSound kassaSound = new KassaSound();
                            await kassaSound.RunSound();
                            Service.SendMessage($"Задание от {job["creator"]["nickname"]} на GoodGame выполнено, и получено {allAmount} рублей.");
                            await Voice.VoiceRunAsync($"Задание от {job["creator"]["nickname"]} на GoodGame выполнено, и получено {allAmount} рублей.");
                        }
                        continue;
                    }
                    else if (messageType == "job_prize_increased")
                    {
                        var job = jsonObject["data"]["job"];
                        var data = jsonObject["data"];
                        if (job == null || data == null) continue;

                        //задание активно, увеличили сумму
                        var donators = job["donators"];
                        if (donators == null) continue;

                        string jobId = (string)job["id"];
                        string description = (string)job["description"];
                        string title = (string)job["title"] ?? "";

                        var amount = (double)data["amount"];
                        string nickname = (string)data["user"]["nickname"];
                        double jobAmount = (double)job["amount"];

                        Service.SendMessage($"{nickname} пополнил банк задания \"{title}\" на {amount} рублей, общий банк {jobAmount}");
                        await Voice.VoiceRunAsync($"{nickname} пополнил банк задания \"{title}\" на {amount} рублей");
                        continue;
                    }
                    else if (messageType == "follower")
                    {
                        var data = jsonObject["data"];
                        if (data == null) continue;

                        var userName = (string)data["userName"] ?? "";
                        Service.SendMessage($"{userName} Подписался на канал GoodGame");
                        continue;
                    }
                    else if (messageType == "channel_counters")
                    {
                        var chat = jsonObject["data"];
                        if (chat == null) continue;
                        if (chat["clients_in_channel"] == null) continue;

                        int viewers = (int)chat["clients_in_channel"];

                        MainContextViewModel.GoodGameStat.Viewers = viewers.ToString();
                        await MainContextViewModel.UpdateStreamViewersAsync(PlatformUrl, viewers);
                        var info = new
                        {
                            PlatformName = PlatformName,
                            PlatformUrl = PlatformUrl,
                            Viewers = viewers
                        };
                        await Server.SendMessage(info, "stream_viewers");
                        /*await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                        {
                            if (MainContextViewModel.StreamStats.Any(y => y.LogoUrl == PlatformUrl))
                            {
                                //уже добавлен
                                var streamStat = MainContextViewModel.StreamStats.FirstOrDefault(y => y.LogoUrl == PlatformUrl);
                                if (streamStat != null)
                                {
                                    streamStat.Viewers = viewers.ToString();
                                }
                            }
                            else
                            {
                                //еще не добавлен
                                MainContextViewModel.StreamStats.Add(new StreamStatViewersVM() { LogoUrl = PlatformUrl, Viewers = viewers.ToString() });
                            }

                        });*/


                        continue;
                    }

                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка {ex.Message} в методе GoodGame.ReceiveMessages");
                    Service.AddCrashlog(ex);

                }
            }

            //соединение закрыто
            Disconnect();
        }

        void Disconnect()
        {
            // Отменяем токен и закрываем соединение без реконнекта
            _isConnected = false;
            _cancellationTokenSource.Cancel();
            Service.SendMessage($"GoodGame: Соединение потеряно.");
            //если не ручной стоп, попытка реконнекта
            if (!_isStop) ReConnect();

        }

        void DisconnectSharky()
        {
            // Отменяем токен и закрываем соединение без реконнекта
            _isConnectedSharky = false;
            _cancellationTokenSource.Cancel();
            Service.SendMessage($"GoodGame Shark: Соединение потеряно.");
            //если не ручной стоп, попытка реконнекта
            if (!_isStopSharky) ReConnectSharky();

        }


        public void Stop()
        {
            //Ручной стоп, чтобы не было реконнекта

            if (!_isConnected)
            {
                Console.WriteLine("Нет активного соединения для отключения.");
                return; // Если не подключены, ничего не делаем
            }

            Service.SendMessage($"GoodGame: Ручная остановка процесса.");
            _isStop = true;
            Disconnect();


        }


        string SmileHandler(string msg)
        {
            // Регулярное выражение для поиска смайлов
            string pattern = @"(:\w+:)";

            // Проверяем, есть ли смайлы в строке
            if (Regex.IsMatch(msg, pattern))
            {
                // Заменяем все вхождения смайлов, добавляя пробелы после второго знака ":"
                return Regex.Replace(msg, pattern, " $1 ") + " ";
            }

            // Если смайлов нет, возвращаем исходную строку
            return msg;

        }

        async Task<string> GetUserAvatar(string userId)
        {
            string result = string.Empty;
            string url = $"https://goodgame.ru/api/4/users/{userId}";
            using (var client = new HttpClient())
            {
                try
                {
                    var response = await client.GetStringAsync(url);
                    var jsonObject = JObject.Parse(response);
                    result = "https://goodgame.ru" + (string)jsonObject["avatar"] ?? "";

                }
                catch (Exception ex)
                {
                    Service.SendMessage($"Ошибка: {ex.Message}. GoodGame.GetUserAvatar");
                    Service.AddCrashlog(ex);
                }

            }

            return result;
        }

        async void HandlePayment(JObject objeckt)
        {
            var data = objeckt["data"];
            if (data == null) return;

            try
            {
                var userId = (string)data["userId"];
                var userName = (string)data["userName"] ?? "Анноним";
                var channelId = (string)data["channel_id"];
                var amount = (double)data["amount"];
                string message = (string)data["message"];
                //var is_commission_covered = (bool)data["is_comission_covered"];

                var newDonation = new StreamSupport()
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = userName,
                    Message = message,
                    Amount = amount,
                    Currency = "RUB",
                    Create_At = DateTime.Now,
                    Amount_in_user_currency = amount,
                    PlatformUrl = GoodGame.PlatformUrl
                };


                await StreamSupport.AddSupport(newDonation.Id, newDonation.Name, "donation", newDonation.Message, newDonation.Amount, newDonation.Amount_in_user_currency, newDonation.Currency, newDonation.Create_At, "GoodGame", GoodGame.PlatformUrl);

                bool isScreamer = false;

                if(amount == 666 || amount == 999) isScreamer = true;

                if (!isScreamer)
                {
                    if (amount < 300)
                    {
                        KassaSound kassaSound = new KassaSound();
                        await kassaSound.RunSound();
                    }
                    if (amount >= 300 && amount < 2500)
                    {
                        Donation300Sound sound300 = new Donation300Sound();
                        await sound300.RunSound();
                    }
                    if (amount >= 2500 && amount < 5000)
                    {
                        Donation2500Sound sound2500 = new Donation2500Sound();
                        await sound2500.RunSound();
                    }
                    if (amount >= 5000)
                    {
                        Donation5000Sound sound5000 = new Donation5000Sound();
                        await sound5000.RunSound();
                    }

                    await Task.Delay(5000);

                    

                }
                else
                {
                    /*if(amount == 666)
                    {
                        string folderPath = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\screamers";
                        var mp3Files = Directory.GetFiles(folderPath, "GromkiyKrik.mp3");
                        var randomFilePath = mp3Files[0];
                        var fullPath = Path.GetFullPath(randomFilePath);
                        var name = Path.GetFileName(randomFilePath);
                        await SoundQueue.AddScreamerQueue(name, fullPath);
                    }
                    if (amount == 999)
                    {
                        string folderPath = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\screamers";
                        var mp3Files = Directory.GetFiles(folderPath, "DemonHourse.mp3");
                        var randomFilePath = mp3Files[0];
                        var fullPath = Path.GetFullPath(randomFilePath);
                        var name = Path.GetFileName(randomFilePath);
                        await SoundQueue.AddScreamerQueue(name, fullPath);
                    }*/
                }

                if (!string.IsNullOrEmpty(message))
                {
                    string msgToVoice = $"{userName} Отправил {(int)Math.Round(amount)} рублей и говорит: {message}";
                    //await Voice.VoiceRunAsync(msgToVoice);
                    string pathToFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo", "gg.png");
                    SettingMainContext.AddNotification(new NotificationViewModel()
                    {
                        TitleMsg = "Donation",
                        MainMsg = msgToVoice
                    }, pathToFile);
                }
                else
                {
                    if(amount != 666 || amount != 999)
                    {
                        string msgToVoice = $"{userName} Отправил {(int)Math.Round(amount)} рублей.";
                        //await Voice.VoiceRunAsync(msgToVoice);
                        string pathToFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo", "gg.png");
                        SettingMainContext.AddNotification(new NotificationViewModel()
                        {
                            TitleMsg = "Донат",
                            MainMsg = msgToVoice
                        }, pathToFile);

                    }
                }

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В GoodGame.HandlePayment");
                Service.AddCrashlog(ex);
            }

        }
        async Task<string?> GetToken()
        {
            using (var client = new HttpClient())
            {
                var url = "https://goodgame.ru/ajax/chatlogin";

                // Создаем содержимое запроса с данными формы
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("login", Login),
                    new KeyValuePair<string, string>("password", Password)
                });

                HttpResponseMessage response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                var jsonResponse = JObject.Parse(responseBody);

                if (jsonResponse["code"].Value<int>() == 4)
                {

                    Token = jsonResponse["token"].Value<string>();
                    UserId = jsonResponse["user_id"].Value<string>();

                }

                return Token;
            }
        }

        async Task<string?> GetTokenSharky()
        {
            using (var client = new HttpClient())
            {
                var url = "https://goodgame.ru/ajax/chatlogin";

                // Создаем содержимое запроса с данными формы
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("login", LoginSharky),
                    new KeyValuePair<string, string>("password", PasswordSharky)
                });

                HttpResponseMessage response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                var jsonResponse = JObject.Parse(responseBody);

                if (jsonResponse["code"].Value<int>() == 4)
                {

                    TokenSharky = jsonResponse["token"].Value<string>();
                    UserIdSharky = jsonResponse["user_id"].Value<string>();

                }

                return TokenSharky;
            }
        }
        async void AuthSocket(string token, long userId)
        {
            var authRequest = new
            {
                type = "auth",
                data = new
                {
                    user_id = userId,
                    token = token

                }
            };

            await SendMessageToSocket(JsonConvert.SerializeObject(authRequest));
        }

        async void AuthSocketSharky(string token, long userId)
        {
            var authRequest = new
            {
                type = "auth",
                data = new
                {
                    user_id = userId,
                    token = token

                }
            };

            await SendBotSharkyMessageToSocket(JsonConvert.SerializeObject(authRequest));
        }


        public async override Task SendMessage(string msg)
        {
            await _semaphoreSendMessage.WaitAsync();
            try
            {
                //делаем задержку в секунду чтобы не выбило соединение из за спама
                await Task.Delay(1000);

                if (msg.StartsWith('@'))
                {
                    //бот кому то отвечает, меняем @ на "" и добавляем ','
                    msg = msg.Replace("@", "");
                    string[] words = msg.Split(' ');
                    words[0] += ",";
                    msg = string.Join(" ", words);
                }

                var msgRequest = new
                {
                    type = "send_message",
                    data = new
                    {
                        channel_id = ChannelId,
                        text = msg,
                        color = "moderator",
                        icon = "staff",
                        role = "",
                        mobile = 0

                    }
                };

                await SendBotSharkyMessageToSocket(JsonConvert.SerializeObject(msgRequest));
            }
            finally
            {
                _semaphoreSendMessage.Release();
            }

        }

        public override async Task SendMessageToReapetMessage(string sendMessage)
        {
            await _semaphoreSendMessage.WaitAsync();
            try
            {
                //делаем задержку в секунду чтобы не выбило соединение из за спама
                await Task.Delay(1000);
                string msg = sendMessage;
                if (msg.StartsWith('@'))
                {
                    //бот кому то отвечает, меняем @ на "" и добавляем ','
                    msg = msg.Replace("@", "");
                    string[] words = msg.Split(' ');
                    words[0] += ",";
                    msg = string.Join(" ", words);
                }

                var msgRequest = new
                {
                    type = "send_message",
                    data = new
                    {
                        channel_id = ChannelId,
                        text = msg,
                        color = "streamer",
                        icon = "top1",
                        role = "",
                        mobile = 0

                    }
                };

                await SendMessageToSocket(JsonConvert.SerializeObject(msgRequest));
            }
            finally
            {
                _semaphoreSendMessage.Release();
            }
        }

        public async Task CloseRequest(string id)
        {
            var url = "https://goodgame.ru/api/4/jobs/process"; 

            var data = new
            {
                jobId = id,
                action = 4
            };

            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    var responseBody = await response.Content.ReadAsStringAsync();
                    Service.SendMessage("GoodGame Close Request Response: " + responseBody);
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        int GetMountAmount(int mountCount)
        {
            int amount = 0;
            switch (mountCount)
            {
                case 1:
                    amount = 79;
                    break;

                case 3:
                    amount = 237;
                    break;

                case 6:
                    amount = 474;
                    break;

                case 12:
                    amount = 948;
                    break;

                default:
                    amount = 79;
                    break;
            }

            return amount;
        }

        public class GoodGameCredentials
        {
            public string Login { get; set; }
            public string Password { get; set; }

            public string LoginSharky { get; set; }
            public string PasswordSharky { get; set; }
        }

        public class Donator
        {
            public string Id { get; set; }
            public string Nickname { get; set; }
            public double Amount { get; set; }


        }

        public class GoodGameUser
        {
            public string UserId { get; set; }
            public string UserName { get; set; }
        }

       
    }
}
        
