using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using ChatBot_Sharky.ViewModel;
using Microsoft.Xaml.Behaviors.Media;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;
using TwitchLib.Client.Models;
using TwitchLib.PubSub.Models.Responses.Messages.AutomodCaughtMessage;
using WebSocketSharp;
using static System.Net.WebRequestMethods;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public class Trovo : StreamPlatform
    {
        private static HttpListener listener;
        public static WebSocket _socket { get; set; }
        public static string _trovoIcon = @"https://i.postimg.cc/NGr9d1mw/trovonew-Logo.png";
        public static string ClientId { get; set; }
        public static string ClientSecret { get; set; }
        public static string PublicKeyd { get; set; }
        public static string OauthUrl { get; set; }
        public static DateTime timeStartSocket { get; set; }
        public int MessageToRepeatCount { get; set; }
        public static int MessageCountToRepeat { get; set; }

        static Trovo _trovo { get; set; }

        //живет 10 дней
        public static string Access_token { get; set; }
        public static string Access_token_Sharky { get; set; }

        //токен нужен для удержания подключения к сокету, живет до 20 секунд (вроде 2 секунды, в документации написано 20 сек)
        public static string Chat_token { get; set; }

        // в Expires_in хранится информация о том сколько живет Access_token
        public static int Expires_in { get; set; }
        public static string PlatformUrl { get; set; }

        const double Tier1 = 1.99;
        const double Tier2 = 4.99;
        const double Tier3 = 8.99;

        public Trovo() : base()
        {
            StreamTags = new List<string>();
            PlatformName = "trovo";
            PlatformUrl = "https://i.postimg.cc/NGr9d1mw/trovonew-Logo.png";
        }

        public static void Start()
        {
            Thread thread = new Thread(() => {
                Trovo trovo = new Trovo();
                _trovo = trovo;
                StreamPlatform.StreamPlatforms.Add(_trovo);
                GetChatToken(); 
            });
            thread.Start();
        }
        public static async Task LoadTrovoKey()
        {
            await Task.Run(async () =>
            {
                try
                {
                    string filepath = @"C:\Users\Damir\Documents\Project\в разработке\Keys\TrovoKey.json";
                    string jsonString = System.IO.File.ReadAllText(filepath);

                    JObject jsonObject = JObject.Parse(jsonString);
                    ClientId = (string)jsonObject["clientId"];
                    ClientSecret = (string)jsonObject["clientSecret"];
                    PublicKeyd = (string)jsonObject["publicKeyd"];
                    OauthUrl = (string)jsonObject["oauthUrl"];
                    Access_token = await System.IO.File.ReadAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\TrovoAccessToken.TXT");
                    Access_token_Sharky = await System.IO.File.ReadAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\TrovoAccessTokenSharky.TXT");

                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка {ex.Message} в методе LoadTrovoKey");
                    Service.AddCrashlog(ex);
                }
            });
        }

        public static async void GetAccessToken()
        {
            await Task.Run(async () =>
            {
                try
                {
                    //по клику на кнопку вызывается этот метод, который открывает ссылку в переменной url, в ответ же мы должны получить токен, чтобы его получить ниже мы используем HttpListener
                    //если все хорошо, мы записываем данные токена и данные о том как долго он храниться

                    string url = @$"https://open.trovo.live/page/login.html?client_id={ClientId}&response_type=token&scope=channel_details_self+channel_update_self+user_details_self+chat_connect+send_to_my_channel+chat_send_self&redirect_uri={OauthUrl}";
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });

                    listener = new HttpListener();
                    listener.Prefixes.Add(OauthUrl + "/");
                    listener.Start();
                    Service.SendMessage("Trovo: Ожидание ответа от Trovo...");
                    // Ожидание запроса от Trovo
                    var context = await listener.GetContextAsync();

                    // Получение параметров из строки запроса
                    var query = context.Request.Url.Query.TrimStart('?');
                    // myStream.PrintSystemMessage(($"Query string: {query}"));
                    var parameters = System.Web.HttpUtility.ParseQueryString(query);

                    // Проверка наличия accesstoken в параметрах
                    if (parameters["access_token"] != null)
                    {
                        Access_token = parameters["access_token"];
                        Expires_in = Convert.ToInt32(parameters["expires_in"]);
                        //string result = $"{Access_token}\n{Expires_in.ToString()}";
                        Service.SendMessage("Trovo: Новый Access_token получен");
                        await System.IO.File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\TrovoAccessToken.TXT", Access_token);
                    }
                    else
                    {
                        Service.SendMessage("Отсутствует accesstoken в ответе от Trovo");
                    }

                    // Закрытие HttpListener
                    listener.Close();
                    GetChatToken();
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка {ex.Message} в методе Trovo.GetAccessToken");
                    Service.AddCrashlog(ex);
                    
                }
            });
        }

        public static async void GetAccessTokenForSharky()
        {
            await Task.Run(async () =>
            {
                try
                {
                    //по клику на кнопку вызывается этот метод, который открывает ссылку в переменной url, в ответ же мы должны получить токен, чтобы его получить ниже мы используем HttpListener
                    //если все хорошо, мы записываем данные токена и данные о том как долго он храниться

                    string url = @$"https://open.trovo.live/page/login.html?client_id={ClientId}&response_type=token&scope=chat_send_self&redirect_uri={OauthUrl}";
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });

                    listener = new HttpListener();
                    listener.Prefixes.Add(OauthUrl + "/");
                    listener.Start();
                    Service.SendMessage("Trovo: Ожидание ответа от Trovo...");
                    // Ожидание запроса от Trovo
                    var context = await listener.GetContextAsync();

                    // Получение параметров из строки запроса
                    var query = context.Request.Url.Query.TrimStart('?');
                    // myStream.PrintSystemMessage(($"Query string: {query}"));
                    var parameters = System.Web.HttpUtility.ParseQueryString(query);

                    // Проверка наличия accesstoken в параметрах
                    if (parameters["access_token"] != null)
                    {
                        Access_token_Sharky = parameters["access_token"];
                        Expires_in = Convert.ToInt32(parameters["expires_in"]);
                        //string result = $"{Access_token}\n{Expires_in.ToString()}";
                        Service.SendMessage("Trovo: Новый Access_token_Sharky получен");
                        await System.IO.File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\TrovoAccessTokenSharky.TXT", Access_token_Sharky);
                    }
                    else
                    {
                        Service.SendMessage("Отсутствует accesstoken в ответе от Trovo");
                    }

                    // Закрытие HttpListener
                    listener.Close();
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка {ex.Message} в методе Trovo.GetAccessTokenForSharky");
                    Service.AddCrashlog(ex);
                }
            });
        }

        public static async void GetChatToken()
        {
            try
            {
                if (ClientId == null || Access_token == null)
                {
                    Service.SendMessage($"Попытка получения ChatToken для Trovo, ClientId или Access_token == null");
                    return;
                }

                string baseAddress = "https://open-api.trovo.live/openplatform/chat/token";
                var httpClient = new HttpClient();

                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Client-ID", ClientId);
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"OAuth {Access_token}");

                HttpResponseMessage tokenResponse = await httpClient.GetAsync(baseAddress);
                if (tokenResponse.IsSuccessStatusCode)
                {
                    var jsonContent = await tokenResponse.Content.ReadAsStringAsync();
                    JObject obj = JObject.Parse(jsonContent);

                    if (obj != null && obj["token"] != null)
                    {
                        Chat_token = (string)obj["token"];
                        
                        if(_trovo != null)
                        {
                            ConnectTrovoChat(Chat_token);
                        }
                    }
                }
                else
                {
                    Service.SendMessage($"Trovo: при попытке получить ChatToken, в ответ получена ошибка:\n{await tokenResponse.Content.ReadAsStringAsync()}");
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе GetChatToken");
                Service.AddCrashlog(ex);
            }
        }

        public override async Task SendMessage(string sendMessage)
        {
            try
            {
                if (!IsOnline) return;

                string baseAddress = @"https://open-api.trovo.live/openplatform/chat/send";
                var httpClient = new HttpClient();

                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Client-ID", ClientId);
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"OAuth {Access_token_Sharky}");
                string chatContent = $"{{\"content\": \"{sendMessage}\", \"channel_id\": \"108135578\"}}";
                HttpContent httpContent = new StringContent(chatContent, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PostAsync(baseAddress, httpContent);
                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    // обработка успешного ответа сервера
                }
                if(response.StatusCode != HttpStatusCode.OK)
                {
                    Service.SendMessage($"Trovo: При попытки отправить сообщение: {response.StatusCode}");
                }
                if(response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    Service.SendMessage($"Trovo: Access Token закончился");
                }

                //Service.SendMessage($"Trovo: StatusCode == {response.StatusCode}");

            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе SendMessageToStream");
                Service.AddCrashlog(ex);
            }
        }

        public override async Task SendMessageToReapetMessage(string sendMessage)
        {
            try
            {
                if (!IsOnline) return;


                string baseAddress = @"https://open-api.trovo.live/openplatform/chat/send";
                var httpClient = new HttpClient();

                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Client-ID", ClientId);
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"OAuth {Access_token_Sharky}");
                string chatContent = $"{{\"content\": \"{sendMessage}\", \"channel_id\": \"108135578\"}}";
                HttpContent httpContent = new StringContent(chatContent, Encoding.UTF8, "application/json");

                HttpResponseMessage tokenResponse = await httpClient.PostAsync(baseAddress, httpContent);
                if (tokenResponse.IsSuccessStatusCode)
                {
                    var jsonContent = await tokenResponse.Content.ReadAsStringAsync();
                    // обработка успешного ответа сервера
                }
                MessageToRepeatCount = 0;

            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе SendMessageToStream");
                Service.AddCrashlog(ex);
            }
        }

        public static async void CloseSocket()
        {
            await Task.Run(() => {
                _socket.Close();
                Service.SendMessage("Trovo: wss socket closed");
            });
        }

        public static void LoadTrovoSmile()
        {
            Thread thread = new Thread(async () =>
            {
                try
                {
                    string _url = "https://open-api.trovo.live/openplatform/getemotes";

                    List<int> channelIds = new List<int> { 100000253, 10231, 108135578, 107957996, 108176016, 109177694 }; // Список идентификаторов каналов, для которых вы хотите получить смайлики

                    // Параметры запроса
                    var requestData = new
                    {
                        emote_type = 0, // Выберите тип смайликов, которые вы хотите получить (0 - все смайлики, 1 - пользовательские смайлики, 2 - платформенные смайлики)
                        channel_id = channelIds
                    };

                    // Конвертируем параметры запроса в JSON
                    string requestDataJson = Newtonsoft.Json.JsonConvert.SerializeObject(requestData);

                    // Создаем HttpClient
                    HttpClient client = new HttpClient();
                    client.DefaultRequestHeaders.Add("Accept", "application/json");
                    client.DefaultRequestHeaders.Add("Client-ID", ClientId);

                    // Отправляем POST-запрос
                    var response = await client.PostAsync(_url, new StringContent(requestDataJson, Encoding.UTF8, "application/json"));

                    // Читаем ответ
                    var responseJson = await response.Content.ReadAsStringAsync();

                    // Распарсиваем JSON-ответ
                    dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(responseJson);

                    // Обрабатываем полученные смайлики
                    var channels = json.channels;
                    var customizedEmotes = channels.customizedEmotes;
                    var eventEmotes = channels.eventEmotes;
                    var globalEmotes = channels.globalEmotes;

                    // Выводим информацию о смайликах
                    foreach (var channel in customizedEmotes.channel)
                    {
                        var channel_id = channel.channel_id;
                        var emotes = channel.emotes;

                        foreach (var emote in emotes)
                        {
                            string name = (string)emote.name;
                            var description = emote.description;
                            string url = (string)emote.url;
                            //myStream.PrintSystemMessage($"Смайлик {name}: {url}");

                            await DownloadImage(url, name);
                        }
                    }

                    foreach (var emote in eventEmotes)
                    {
                        string name = (string)emote.name;
                        var description = emote.description;
                        string url = (string)emote.url;
                        //myStream.PrintSystemMessage($"Смайлик {name}: {url}");

                        await DownloadImage(url, name);
                    }

                    foreach (var emote in globalEmotes)
                    {
                        string name = (string)emote.name;
                        var description = emote.description;
                        string url = (string)emote.url;
                        //myStream.PrintSystemMessage($"Смайлик {name}: {url}");

                        await DownloadImage(url, name);
                    }
                }
                catch (Exception ex)
                {

                    Service.SendMessage($"ошибка {ex.Message} в методе LoadTrovoSmile");
                    Service.AddCrashlog(ex);

                }
            });

            thread.Start();
        }

        public static async void TrovoRandomGiftSubHandler(JToken chat)
        {
            if (chat == null)
                return;

            try
            {
                long send_time = Convert.ToInt64((string)chat["send_time"]);
                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(send_time);
                TimeZoneInfo moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
                DateTimeOffset moscowTime = TimeZoneInfo.ConvertTime(dateTimeOffset, moscowTimeZone);
                DateTime dateTime = moscowTime.DateTime;
                if (dateTime > timeStartSocket)
                {
                    string content = (string)chat["content"];
                    string gifterName = (string)chat["nick_name"];
                    string messageId = (string)chat["message_id"];
                    string subTier = (string)chat["sub_tier"];
                    string userId = (string)chat["sender_id"].ToString();
                    string[] role = chat["roles"].ToObject<string[]>();

                    if (Convert.ToInt32(subTier) == 0)
                        return;

                    if (Convert.ToInt32(content) > 1)
                    {
                        Service.SendMessage($"{gifterName} подарил {content} подарочных подписок {subTier} уровня рандомным зрителям!");
                        await Voice.VoiceRunAsync($"{gifterName} подарил {content} подарочных подписок {subTier} уровня рандомным зрителям!");
                        int subCount = Convert.ToInt32(content);
                        int index = 0;
                        while (true)
                        {
                            if (index >= subCount)
                            {
                                break;
                            }
                            else
                            {
                                await GetScoreForSub(userId, subTier);

                                index++;
                            }
                        }
                    }

                    if (Convert.ToInt32(content) == 1)
                    {
                        Service.SendMessage($"{gifterName} подарил одну подарочную подписку {subTier} уровня рандомному зрителю!");
                        await Voice.VoiceRunAsync($"{gifterName} подарил одну подарочную подписку {subTier} уровня рандомному зрителю!");

                        await GetScoreForSub(userId, subTier);

                        
                    }
                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе TrovoGiftSubHandler");
                Service.AddCrashlog(ex);
                Service.AddJsonLog(chat);
            }
        }

        public static async void TrovoGiftSubHandler(JToken chat)
        {
            if (chat == null)
                return;

            try
            {
                long send_time = Convert.ToInt64((string)chat["send_time"]);
                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(send_time);
                TimeZoneInfo moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
                DateTimeOffset moscowTime = TimeZoneInfo.ConvertTime(dateTimeOffset, moscowTimeZone);
                DateTime dateTime = moscowTime.DateTime;
                if (dateTime > timeStartSocket)
                {
                    string content = (string)chat["content"];
                    string gifterName = (string)chat["nick_name"];
                    string messageId = (string)chat["message_id"];
                    string subTier = (string)chat["sub_tier"];
                    string[] role = chat["roles"].ToObject<string[]>();
                    string userId = (string)chat["sender_id"].ToString();
                    string[] contents = content.Split(',');
                    string giftForName = contents[1];
                    double amount = 0;
                    if (subTier == "1")
                        amount = Tier1;

                    if (subTier == "2")
                        amount = Tier2;

                    if (subTier == "3")
                        amount = Tier3;


                    if (Convert.ToInt32(subTier) == 0)
                        return;

                    Service.SendMessage($"{gifterName} подарил сабку {subTier} уровня {giftForName}у");
                    await Voice.VoiceRunAsync($"{gifterName} подарил сабку {subTier} уровня {giftForName}у");
                    await GetScoreForSub(userId, subTier);


                    await StreamSupport.AddSupport(messageId, gifterName, "TrovoGirfSub", $"{gifterName} подарил сабку {giftForName}-у {subTier}уровня", amount, amount * Service.CurseDollarToRuble, "USD", DateTime.Now, "Trovo", PlatformUrl);

                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе TrovoGiftSubHandler");
                Service.AddCrashlog(ex);
                Service.AddJsonLog(chat);
            }
        }

        public static async void TrovoFollowHandler(JToken chat)
        {

            if (chat == null)
                return;

            try
            {
                long send_time = Convert.ToInt64((string)chat["send_time"]);
                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(send_time);
                TimeZoneInfo moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
                DateTimeOffset moscowTime = TimeZoneInfo.ConvertTime(dateTimeOffset, moscowTimeZone);
                DateTime dateTime = moscowTime.DateTime;
                if (dateTime > timeStartSocket)
                {
                    string content = (string)chat["content"];
                    string name = (string)chat["nick_name"];
                    string messageId = (string)chat["message_id"];
                    string userId = (string)chat["sender_id"].ToString();

                    Service.SendMessage($"{name} подписался на канал");
                    //await GetScoreForFollow(userId);
                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе TrovoRaidHandler");
                Service.AddCrashlog(ex);
                Service.AddJsonLog(chat);
            }
        }

        public static void TrovoUnfollowHandler(JToken chat)
        {

            if (chat == null)
                return;

            try
            {
                long send_time = Convert.ToInt64((string)chat["send_time"]);
                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(send_time);
                TimeZoneInfo moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
                DateTimeOffset moscowTime = TimeZoneInfo.ConvertTime(dateTimeOffset, moscowTimeZone);
                DateTime dateTime = moscowTime.DateTime;
                if (dateTime > timeStartSocket)
                {
                    string content = (string)chat["content"];
                    string name = (string)chat["nick_name"];
                    string messageId = (string)chat["message_id"];
                    string userId = (string)chat["sender_id"].ToString();

                    Service.SendMessage($"{name} отписался от канала");

                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе TrovoRaidHandler");
                Service.AddCrashlog(ex);
                Service.AddJsonLog(chat);
            }
        }

        public static async void TrovoRaidHandler(JToken chat)
        {

            if (chat == null)
                return;

            try
            {
                long send_time = Convert.ToInt64((string)chat["send_time"]);
                int createdTime = Convert.ToInt32((string)chat["send_time"]);
                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(send_time);
                TimeZoneInfo moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
                DateTimeOffset moscowTime = TimeZoneInfo.ConvertTime(dateTimeOffset, moscowTimeZone);
                DateTime dateTime = moscowTime.DateTime;
                if (dateTime > timeStartSocket)
                {
                    string content = (string)chat["content"];
                    string name = (string)chat["nick_name"];
                    string messageId = (string)chat["message_id"];
                    string userId = (string)chat["sender_id"].ToString();
                    if (chat["content_data"] == null)
                        return;

                    var contentData = chat["content_data"];

                    if (chat["content_data"] == null)
                        return;

                    if (contentData["raiderNum"] == null)
                        return;

                    int viewersCount = (int)contentData["raiderNum"];
                    await Voice.VoiceRunAsync($"{name} приводит {viewersCount} рейдеров!");
                    GetScoreForRaid(userId, viewersCount);

                    await StreamSupport.AddSupport(messageId, name, "TrovoRaid", $"{name} приводит {viewersCount} рейдеров", viewersCount, viewersCount, "Рейдеры", DateTime.Now, "Trovo", PlatformUrl);
                    /*var newDonation = new StreamDonations()
                    {
                        Id = randomNumber,
                        Username = name,
                        Amount = viewersCount,
                        Created_at = DateTime.Now,
                        Currency = "рейдеров",
                        Message = $"",
                        Amount_in_user_currency = viewersCount,
                        BorderColor = "#80ff5d"
                    };

                    */
                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе TrovoRaidHandler");
                Service.AddCrashlog(ex);
                Service.AddJsonLog(chat);
                
            }
        }

        public static async void TrovoSubscribeHandler(JToken chat)
        {
            try
            {
                long send_time = Convert.ToInt64((string)chat["send_time"]);
                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(send_time);
                TimeZoneInfo moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
                DateTimeOffset moscowTime = TimeZoneInfo.ConvertTime(dateTimeOffset, moscowTimeZone);
                DateTime dateTime = moscowTime.DateTime;
                if (dateTime > timeStartSocket)
                {

                    string content = (string)chat["content"];
                    string nickName = (string)chat["nick_name"];
                    string messageId = (string)chat["message_id"];
                    string avatar = (string)chat["avatar"];
                    string userId = (string)chat["sender_id"].ToString();
                    string[] role = chat["roles"].ToObject<string[]>();
                    string subTier = (string)chat["sub_tier"];
                    //string medals = (string)chat["medals"];

                    if (Convert.ToInt32(subTier) == 0)
                        return;

                    Service.SendMessage($"{nickName} оформил сабку {subTier}");
                    await GetScoreForSub(userId, subTier);
                    await Voice.VoiceRunAsync($"{nickName} оформил сабку {subTier} уровня");

                    double amount = 0;
                    if (subTier == "1")
                    {
                        amount = Math.Round(Tier1 * Service.CurseDollarToRuble);
                    }
                    if (subTier == "2")
                    {
                        amount = Math.Round(Tier2 * Service.CurseDollarToRuble);
                    }

                    if (subTier == "3")
                    {
                        amount = Math.Round(Tier3 * Service.CurseDollarToRuble);
                    }


                    long createdTime = Convert.ToInt64((string)chat["send_time"]);
                    await StreamSupport.AddSupport(messageId, nickName, "TrovoSub", $"{nickName} оформил сабку {subTier} уровня за {amount} руб", amount, amount, "RUB", DateTime.Now, "Trovo", PlatformUrl);

                    /*var newDonation = new StreamDonations()
                    {
                        Id = randomNumber,
                        Username = nickName,
                        Amount = amount,
                        Created_at = DateTime.Now,
                        Currency = "RUB",
                        Message = $"оформил сабку {subTier} уровня",
                        Amount_in_user_currency = amount,
                        BorderColor = "DarkOrange"
                    };

                    myStream.PrintNewDonationAsync(newDonation);*/

                }

            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе TrovoSubscribeHandler");
                Service.AddCrashlog(ex);
                Service.AddJsonLog(chat);
            }
        }

        public static async void TorovoNewSpellHandler(JToken chat)
        {
            //если на трово отправили ману или эликсиры
            //1 - нужно отобразить это в чате и проиграть звук, для маны/эликов отдельный звук
            //2 - 50% от стоимости эликов накинуть в баллы канала

            try
            {
                long send_time = Convert.ToInt64((string)chat["send_time"]);
                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(send_time);
                TimeZoneInfo moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
                DateTimeOffset moscowTime = TimeZoneInfo.ConvertTime(dateTimeOffset, moscowTimeZone);
                DateTime dateTime = moscowTime.DateTime;
                if (dateTime > timeStartSocket)
                {
                    string content = (string)chat["content"];
                    JObject contentObject = JObject.Parse(content);
                    string sendTime = dateTimeOffset.TimeOfDay.ToString(@"hh\:mm");
                    int giftId = (int)contentObject["gift_id"];
                    string giftName = (string)contentObject["gift"]; //название спелла
                    int giftCount = (int)contentObject["num"]; // кол-во спелов
                    int giftValue = (int)contentObject["gift_value"]; //сумма эликов или маны в спелле
                    string valueType = (string)contentObject["value_type"]; //тип спелла мана или элики
                    string nickName = (string)chat["nick_name"];
                    string avatar = (string)chat["avatar"];
                    string messageId = (string)chat["message_id"];
                    string userId = (string)chat["sender_id"].ToString();
                    

                    if (giftCount == 1)
                    {
                        string borderColor = "";
                        if (valueType.ToLower() == "mana")
                            borderColor = "#00e0ff";

                        if (valueType.ToLower() == "elixir")
                            borderColor = "#fb61cb";

                        await StreamSupport.AddSupport(messageId, nickName, "TrovoSpell", $"{nickName} отправил {giftName} за {giftValue * giftCount} {valueType}", giftValue * giftCount, giftValue * giftCount, valueType, DateTime.Now, "Trovo", PlatformUrl);

  
                    }



                    if (giftCount > 1)
                    {
                        string borderColor = "";
                        if (valueType.ToLower() == "mana")
                            borderColor = "#00e0ff";

                        if (valueType.ToLower() == "elixir")
                            borderColor = "#fb61cb";

                        await StreamSupport.AddSupport(messageId, nickName, "TrovoSpell", $"{nickName} отправил {giftCount}x {giftName} за {giftValue * giftCount} {valueType}", giftValue * giftCount, giftValue * giftCount, valueType, DateTime.Now, "Trovo", PlatformUrl);

                        
                    }


                    if (valueType.ToLower() == "mana" && giftValue >= 500)
                    {
                        ManaSound manaSound = new ManaSound();
                        await manaSound.RunSound();
                        
                    }

                    if (valueType.ToLower() == "elixir")
                    {
                        ElexirSound elexir = new ElexirSound();
                        await elexir.RunSound();

                        var user = await User.GetUserAsync(userId);
                        if(user != null)
                        {
                            //пользователь уже в базе
                            await user.AddUserScoreAsync(giftValue / 2, "elexir");
                        }
                        else
                        {
                            //новый пользователь
                            bool moder = false;
                            bool owner = false;
                            bool vipUser = await VipUser.ChekContainsUser(userId);
                            string vipImg = "";
                            if(vipUser)
                            {
                               vipImg = $"https://i.ibb.co/KqD723k/vip2.png";
                            }
                            bool dedicated = true;
                            string moderatorImg = "";

                            if (moder == true)
                                moderatorImg = "Images/moderator.png";

                            StreamMessage newMessage = new StreamMessage(messageId, nickName, avatar, userId, moder, owner, content, false, sendTime,
                                vipUser, moderatorImg, vipImg, dedicated, @"https://i.ibb.co/QHhcPm2/trovologo.png", "trovo", false);

                            await User.ChekNewUserAsync(newMessage);

                            var newUser = await User.GetUserAsync(userId);
                            if (newUser != null)
                            {
                                //пользователь уже в базе
                                await newUser.AddUserScoreAsync(giftValue / 2, "elexir");
                            }

                        }
                          
                    }

                }

            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе TorovoNewSpellHandler");
                Service.AddCrashlog(ex);
                Service.AddJsonLog(chat);
            }
        }

        public static async void TrovoNewMessageHandler(JToken chat)
        {
            try
            {
                long send_time = Convert.ToInt64((string)chat["send_time"]);
                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(send_time);

                // Получить информацию о часовом поясе Москвы
                TimeZoneInfo moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");

                // Конвертировать в московское время
                DateTimeOffset moscowTime = TimeZoneInfo.ConvertTime(dateTimeOffset, moscowTimeZone);

                DateTime dateTime = moscowTime.DateTime;

                string sendTime = dateTimeOffset.TimeOfDay.ToString(@"hh\:mm");
                if (dateTime > StreamUpTime)
                {
                    string content = (string)chat["content"];
                    string nickName = (string)chat["nick_name"];
                    string messageId = (string)chat["message_id"];
                    string avatar = (string)chat["avatar"];
                    string userId = (string)chat["sender_id"].ToString();
                    int subTier = Convert.ToInt32((string)chat["sub_tier"]);
                    string[] role = chat["roles"].ToObject<string[]>();

                    List<string> badges = new List<string>();
                    badges.Add("https://i.ibb.co/QHhcPm2/trovologo.png");
                    if(chat["medals"] != null)
                    {
                        string[] medals = chat["medals"].ToObject<string[]>();

                        if(medals != null && medals.Length > 0)
                        {
                            foreach (var item in medals)
                            {
                                string badgesName = item.ToString();

                                if (badgesName == "ace_adventurer")
                                {
                                    badges.Add("https://img.trovo.live/imgupload/application/20220906_x5gzbj3ozr.webp");
                                }
                                else if (badgesName == "ace_knight")
                                {
                                    badges.Add("https://img.trovo.live/imgupload/application/20220907_p4jw3wqa6wp.webp");
                                }
                                else if (badgesName == "ace_duke")
                                {
                                    badges.Add("https://img.trovo.live/imgupload/application/20221010_ozmkpbxeqds.webp");
                                }
                                else if (badgesName == "ace_king")
                                {
                                    badges.Add("https://img.trovo.live/imgupload/application/20220908_e3cnd5u8yyb.gif");
                                }
                                else if (badgesName == "ace_emperor")
                                {
                                    badges.Add("https://img.trovo.live/imgupload/application/20220908_unx49rqnum.gif");
                                }
                                else if (badgesName == "creator")
                                {
                                    badges.Add("https://static.trovo.live/imgupload/application/20200423_yp9vmkduxdBroadcaster.png");
                                }
                                else if (badgesName == "moderator")
                                {
                                    badges.Add("https://static.trovo.live/imgupload/application/20200421_iz479k1142n2x.png");
                                }
                                else if (badgesName == "supermod")
                                {
                                    badges.Add("https://img.trovo.live/imgupload/application/20210513_pdfg0v26ef,20210513_pdfg0v26ef.png");
                                }

                                else if (badgesName == "ace2-2badge")
                                {
                                    badges.Add("https://img.trovo.live/imgupload/application/20231020_pd27z7tx5u.png");
                                }

                                else if (badgesName == "wealth16badge")
                                {
                                    badges.Add("https://img.trovo.live/imgupload/application/20240126_wedrfdqbvgg.png");
                                }
                            }

                        }

                    }

                    bool moder = false;
                    bool owner = false;
                    bool vipUser = false;
                    string vipImg = "";
                    bool exist;

                    //проверка новое ли это сообщение
                    if (await StreamMessage.ChekNewMessageAsync(messageId.ToString()))
                        return;




                    if (role.Contains("mod") || role.Contains("editor") || role.Contains("supermod") || role.Contains("subscriber"))
                        moder = true;

                    if (role.Contains("streamer"))
                        owner = true;

                    vipUser = await VipUser.ChekContainsUser(userId);


                    if (vipUser || subTier > 0)
                    {
                        vipUser = true;
                        vipImg = $"https://i.ibb.co/j6PTDq4/premium.png";
                    }

                    bool dedicated = false;
                    if (content.ToLower().Contains($"дамир") || (content.ToLower().Contains($"борода")))
                        dedicated = true;

                    string moderatorImg = "";

                    

                    //проверка на смайлики, + сборка ссылки на смайлы
                    if ((JObject)chat["content_data"] != null)
                    {
                        JObject contentDataObject = (JObject)chat["content_data"];
                        var normalEmoteEnabled = contentDataObject["normal_emote_enabled"];
                        var emojiRegex = new Regex("(?<=:)(\\w+)");
                        var matches = emojiRegex.Matches(content);

                        if (matches.Count <= 0)
                        {
                            MessageCountToRepeat++;
                            _trovo.MessageToRepeatCount++;
                            await StreamMessage.AddStreamMessageAsync(messageId, nickName, avatar, userId, moder, owner, content,
                                false, dateTime, vipUser, moderatorImg, vipImg, dedicated, @"https://i.ibb.co/QHhcPm2/trovologo.png", "trovo", badges.ToArray(), role.Contains("subscriber"));

                            return;
                        }
                        else
                        {
                            content = content.Replace(":", " :");
                            var parts = content.Split();
                            await Task.Run(() => { AddSmileInMessage(parts, normalEmoteEnabled); });
                            await StreamMessage.AddStreamMessageAsync(messageId, nickName, avatar, userId, moder, owner, content,
                                false, dateTime, vipUser, moderatorImg, vipImg, dedicated, @"https://i.ibb.co/QHhcPm2/trovologo.png", "trovo", badges.ToArray(), role.Contains("subscriber"));

                        }

                    }

                    MessageCountToRepeat++;
                    _trovo.MessageToRepeatCount++;
                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе TrovoNewMessageHanlder");
                Service.AddCrashlog(ex);
                Service.AddJsonLog(chat);
            }
        }

        private static void AddSmileInMessage(string[] parts, JToken? normalEmoteEnabled)
        {
            try
            {
                foreach (var item in parts)
                {
                    string format = ".png";
                    if (item.StartsWith(":"))
                    {
                        string emojiId = item.Substring(1).ToString();
                        if (emojiId.StartsWith("sub_"))
                        {
                            if (!StreamMessage.Emotes.ContainsKey(emojiId))
                            {
                                int uid = 0;
                                foreach (var emote in normalEmoteEnabled)
                                {

                                    if ((string)emote["id"] == emojiId)
                                    {
                                        if (emote["format"] != null)
                                            format = ".gif";

                                        if (emote["uid"] != null)
                                            uid = (int)emote["uid"];

                                        break;
                                    }
                                }

                                if (uid == 0)
                                {

                                }
                                else
                                {
                                    var emojiPath = $"https://custom-file.trovo.live/file/custom_emote/{uid}/{emojiId}{format}";
                                    StreamMessage.Emotes.Add(emojiId, emojiPath);
                                }


                            }

                        }
                        else
                        {
                            if (!StreamMessage.Emotes.ContainsKey(emojiId))
                            {
                                foreach (var emote in normalEmoteEnabled)
                                {
                                    if ((string)emote["id"] == emojiId)
                                    {
                                        if (emote["format"] != null)
                                            format = ".gif";
                                        break;
                                    }
                                }

                                var emojiPath = $"https://img.trovo.live/emotes/{emojiId}{format}";
                                StreamMessage.Emotes.Add(emojiId, emojiPath);
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе Trovo.AddSmileInMessage");
                Service.AddCrashlog(ex);

            }
            
        }

        public static async void RunPingPongMessage(WebSocket socket, int gap)
        {
            await Task.Run(async () =>
            {
                try
                {
                    if (socket == null)
                    {
                        Service.SendMessage($"Trovo: сокет == null");
                        return;
                    }
                    await Task.Delay(gap * 1000);

                    string nonce = Guid.NewGuid().ToString();
                    string pingRequest = @"
                     {
                        ""type"": ""PING"",
                        ""nonce"": """ + nonce + @"""
                     }";

                    socket.Send(pingRequest);
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка {ex.Message} в методе RunPingPongMessage");
                    Service.AddCrashlog(ex);
                }
            });
        }

        public static async void ChekValidateAccessToken()
        {
            await Task.Run(async () =>
            {
                string baseAddress = "https://open-api.trovo.live/openplatform/validate";
                var httpClient = new HttpClient();

                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Client-ID", ClientId);
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"OAuth {Access_token}");

                HttpResponseMessage tokenResponse = await httpClient.GetAsync(baseAddress);
                if (tokenResponse.IsSuccessStatusCode)
                {
                    Service.SendMessage("Trovo: запрос Validate AccessToken успешен");
                    var jsonContent = await tokenResponse.Content.ReadAsStringAsync();
                    JObject obj = JObject.Parse(jsonContent);

                    if (obj != null && obj["expire_ts"] != null)
                    {
                        Service.SendMessage($"Trovo: Токену остлось {(string)obj["expire_ts"]} секунд");
                    }
                }
                else
                {
                    Service.SendMessage("Trovo: запрос Validate AccessToken не успешен");
                }
            });
        }
        public static async void GetScoreForRaid(string userId, int viewersCount)
        {
            try
            {
                int scoreUp = viewersCount * 25;
                var user = await User.GetUserAsync(userId);
                if(user == null)
                {
                    await _trovo.SendMessage($"При попытке добавить баллов за рейд, не получилось найти пользователя");
                    return;
                }

                await user.AddUserScoreAsync(scoreUp,"raid");
                await _trovo.SendMessage($"@{user.Name} получает {scoreUp} баллов за {viewersCount} рейдеров!");
            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе GetScoreForRaid");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task GetScoreForFollow(string userId)
        {
            try
            {
                var user = await User.GetUserAsync(userId);
                if(user == null)
                {
                    Service.SendMessage($"При попытке добавить баллов за фоллоу, не получилось найти пользователя");
                    return;
                }

                await user.AddUserScoreAsync(300, "follow");
                await _trovo.SendMessage($"@{user.Name} получает 300 приветственных баллов!");
            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе Trovo.GetScoreForRaid");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task GetScoreForSub(string userId, string subTier)
        {
            try
            {
                var user = await User.GetUserAsync(userId);

                if (user == null && Service.CurseDollarToRuble == 0)
                {
                    Service.SendMessage($"При попытке добавить баллов за сабку, не получилось найти пользователя");
                    return;
                }

                if (subTier == "1")
                {
                    await user.AddUserScoreAsync(Convert.ToInt32(Math.Round(Tier1 * Service.CurseDollarToRuble)),"trovo_sub");

                }
                if (subTier == "2")
                {
                    await user.AddUserScoreAsync(Convert.ToInt32(Math.Round(Tier2 * Service.CurseDollarToRuble)), "trovo_sub");
                }
                if (subTier == "3")
                {
                    await user.AddUserScoreAsync(Convert.ToInt32(Math.Round(Tier3 * Service.CurseDollarToRuble)), "trovo_sub");
                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе GetScoreForSub");
                Service.AddCrashlog(ex);
            }
        }

        public static async Task DownloadImage(string url, string name)
        {
            try
            {
                string filePath = Path.Combine("C:\\Users\\Damir\\Documents\\Project\\в разработке\\ChatBotEditVersion\\Images\\emoji\\", name + ".png");
                using (WebClient client = new WebClient())
                {
                    // Скачиваем изображение по указанному URL и сохраняем его по указанному пути
                    Uri uri = new Uri(url);
                    await client.DownloadFileTaskAsync(uri, filePath);
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе DownloadImage");
                Service.AddCrashlog(ex);
            }
        }
        public static  void ConnectTrovoChat(string chatToken)
        {
            try
            {
                WebSocket ws = new WebSocket("wss://open-chat.trovo.live/chat");

                ws.OnOpen += (sender, e) =>
                {


                    string nonce = Guid.NewGuid().ToString(); // Создание случайного значения nonce

                    string authRequest = @"
                        {
                            ""type"": ""AUTH"",
                            ""nonce"": """ + nonce + @""",
                            ""data"": {
                                ""token"": """ + chatToken + @"""
                            }
                        }";

                    ws.Send(authRequest);
                    

                    timeStartSocket = DateTime.Now;
                };

                var pingTimeout = new Stopwatch();
                pingTimeout.Start();

                int gap = 30;

                ws.OnMessage += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        
                        // Проверяем тип сообщения
                        JObject jsonObject = JObject.Parse(e.Data);
                        string messageType = (string)jsonObject["type"];
                        _trovo.IsOnline = true;

                        if (messageType == "RESPONSE")
                        {
                            //Обработка успешного Auth запроса
                            Service.SendMessage("Trovo: Auth запрос был успешен.");
                            SendMessageHandler("Шарки подключился и готов к работе!", "trovo");
                            RunPingPongMessage(ws, gap);

                        }
                        else if (messageType == "PONG")
                        {
                            // Обработка ответа на PONG запрос
                            int serverGap = (int)jsonObject["data"]["gap"];
                            gap = serverGap;
                            RunPingPongMessage(ws, gap);
                        }
                        else if (messageType == "CHAT")
                        {
                            // Обработка сообщений из чата
                            JArray chatsArray = (JArray)jsonObject["data"]["chats"];
                            if (chatsArray == null) return;

                            foreach (JToken chat in chatsArray)
                            {
                                //myStream.PrintSystemMessage(chat.ToString());
                                string _messageType = (string)chat["type"];
                                if (_messageType == "0")
                                {
                                    TrovoNewMessageHandler(chat);
                                }

                                if (_messageType == "5" || _messageType == "5009")
                                {
                                    TorovoNewSpellHandler(chat);
                                }

                                if (_messageType == "5001")
                                {
                                    TrovoSubscribeHandler(chat);
                                }

                                if (_messageType == "5005")
                                {
                                    //randomGiftSub
                                    //TrovoRandomGiftSubHandler(chat);
                                }


                                if (_messageType == "5006")
                                {
                                    //giftSub
                                    TrovoGiftSubHandler(chat);
                                }

                                if (_messageType == "5007")
                                {
                                    TrovoSystemHandler(chat);
                                }

                                if (_messageType == "5008")
                                {
                                    TrovoRaidHandler(chat);
                                }

                                if (_messageType == "5013")
                                {
                                    TrovoUnfollowHandler(chat);
                                }

                                if (_messageType == "5004")
                                {
                                    TrovoFollowHandler(chat);
                                }
                            }
                        }
                    }
                };

                ws.OnClose += (sender, e) =>
                {
                    // myStream.PrintSystemMessage("Trovo: wss соединение закрыто с кодом: " + e.Code);
                    _trovo.IsOnline = false;
                    GetChatToken();

                };

                ws.OnError += (sender, e) =>
                {
                    _trovo.IsOnline = false;
                    Service.SendMessage($"Trovo: ошибка {e.Message}");
                };

                ws.Connect();
                _socket = ws;
                GetCurrentViewers();
            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе ConnectTrovoChat");
                Service.AddCrashlog(ex);

            }
        }

        public static async void TrovoSystemHandler(JToken chat)
        {
            if (chat == null) return;

            try
            {
                long send_time = Convert.ToInt64((string)chat["send_time"]);
                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(send_time);
                if (dateTimeOffset < StreamUpTime)
                {
                    return;
                }

                var content = (string)chat["content"];
                if (content == null) return;

                Service.AddJsonLog(chat, content);

                //ожидаемые активности/ивенты
                string[] events = 
                {
                    "has just created a Treasure Box", //создал коробку
                    "Treasure Box has been unleashed! The winners is", //коробка завершена, победитель 1
                    "Treasure Box has been unleashed! The winners are", //коробка завершена победителей несколько
                    "just defeated the Space Boss", //победил босса пространства
                    "has cast a space booster", //использовал буст пространства
                    "just completed Star Level", //повысили Star Level
                };


                if (content.Contains("has just created a Treasure Box"))
                {
                    string boxCreaterName = (string)chat["content_data"]["activity_ext"]["title"]["content"];
                   // Service.SendMessage($"Пользователь {boxCreaterName} создал коробку на Трово");


                    return;
                }

                if (content.Contains("Treasure Box has been unleashed! The winner is"))
                {
                    string winnerName = (string)chat["content_data"]["activity_ext"]["0"]["content"];
                    //Service.SendMessage($"Пользователь {winnerName} победил в коробке!");
                    //await Voice.VoiceRunAsync($"Пользователь {winnerName} победил в коробке!");
                    return;
                }

                if (content.Contains("Treasure Box has been unleashed! The winners are"))
                {
                    string winners = string.Empty;
                    var activityExt = chat["content_data"]["activity_ext"];
                    if (activityExt == null) return;

                    int winnersCount = 0;

                    while (activityExt[$"{winnersCount}"] != null)
                    {
                        string winner = (string)activityExt[$"{winnersCount}"]["content"];
                        if (!string.IsNullOrEmpty(winner))
                        {
                            winners += winner + " ";
                        }
                        winnersCount++;
                    }

                    //Service.SendMessage($"Пользователи {winners.Trim()} победили в коробке!");
                   // await Voice.VoiceRunAsync($"Пользователи {winners.Trim()} победили в коробке!");
                    return;
                }

                if (content.Contains("just defeated the Space Boss"))
                {
                    string nickName = (string)chat["nick_name"];
                    if (!string.IsNullOrEmpty(nickName))
                    {
                        //Service.SendMessage($"Пользователь {nickName} победил спейс босса!");
                       // await Voice.VoiceRunAsync($"Пользователь {nickName} победил спейс босса!");
                    }
                    return;
                }

                if (content.Contains("has cast a space booster"))
                {
                    var activityExt = chat["content_data"]["activity_ext"];
                    if (activityExt == null) return;

                    string name = (string)activityExt["user_name"]["content"];
                    string pts = (string)activityExt["pts"]["content"];
                    //Service.SendMessage($"Пользователь {name} использует бустер на {pts} очков.");
                    return;
                }

                if (content.Contains("just completed Star Level"))
                {
                    var activityExt = chat["content_data"]["activity_ext"];
                    if (activityExt == null) return;

                    string name = (string)activityExt["name"]["content"];
                    string starLevel = (string)activityExt["level"]["content"];

                   // Service.SendMessage($"{name} повысил свой звездный уровень до {starLevel}");

                    return;
                }


                //-----------------------------------------------------------------------
                //далее проверяем собития арены
                if (chat["content_data"] == null) return;

                var activity_Ext = chat["content_data"]["activity_ext"];
                if (activity_Ext == null) return;

                var botName = (string)activity_Ext["nickname"]["content"];
                

                if(botName != null)
                {
                    
                    if(botName == "Arena Bot")
                    {
                        var avatar = (string)activity_Ext["avatar"];
                        var check = activity_Ext["check"];

                        if (avatar == null)
                        {
                            return;
                        }

                        if (check != null)
                        {
                            var pkWinners = activity_Ext["check"]["i18nParams"];
                            
                            if (pkWinners != null)
                            {
                               if (avatar == "PK_Win")
                                {
                                    /*Service.SendMessage($"Арена завершилась нашей победой! Отличились {string.Join(' ', pkWinners)}");

                                    var at = chat["content_data"]["at"];
                                    if(at != null)
                                    {
                                        foreach (var item in at)
                                        {
                                            string uid = item["uid"].ToString().Trim(); 
                                            var user = await User.GetUserAsync(uid);
                                            if(user != null)
                                            {
                                                await user.AddUserScoreAsync(1000, "arena");
                                                await StreamPlatform.SendMessageToAllPlatforms($"{user.Name} получает 1000 баллов за активность на арене", "all");
                                            }
                                        }
                                    }*/


                                    //await Voice.VoiceRunAsync($"Арена завершилась нашей победой! Отличились {string.Join(' ', pkWinners)}");
                                    return;
                                }

                                if (avatar == "PK_Lose")
                                {
                                    /*Service.SendMessage($"Арена завершилась поражением! Отличились {string.Join(' ', pkWinners)}");
                                    var at = chat["content_data"]["at"];
                                    if (at != null)
                                    {
                                        foreach (var item in at)
                                        {
                                            string uid = item["uid"].ToString(); // Используйте тип long, предполагая, что uid - это большое число
                                            var user = await User.GetUserAsync(uid);
                                            if (user != null)
                                            {
                                                await user.AddUserScoreAsync(300, "arena");
                                                await StreamPlatform.SendMessageToAllPlatforms($"{user.Name} получает 300 баллов за активность на арене", "all");
                                            }
                                        }
                                    }*/
                                    //await Voice.VoiceRunAsync($"Арена завершилась поражением! Отличились {string.Join(' ', pkWinners)}");
                                    return;
                                }

                            }
                        }
    

                        if (avatar == "LiveArena")
                        {
                           /* if (activity_Ext["title"] == null) return;

                            if (activity_Ext["title"]["content"] == null) return;

                            string titleContent = (string)activity_Ext["title"]["content"];
                            if (!string.IsNullOrEmpty(titleContent))
                            {
                                if (titleContent == "First Blood from")
                                {
                                    Service.SendMessage($"Первую кровь на арене пустил {(string)activity_Ext["username"]["content"]}");
                                   // await Voice.VoiceRunAsync($"Первую кровь на арене пустил {(string)activity_Ext["username"]["content"]}");
                                    return;
                                }

                                if (titleContent == "Live Arena end in 60 sec")
                                {
                                    Service.SendMessage("Арена закончится через 60 секунд!");
                                    //await Voice.VoiceRunAsync("Арена закончится через 60 секунд, держим напругу!");
                                    return;
                                }
                            }

                            var titleA = activity_Ext["titleA"];
                            if (titleA != null)
                            {
                                if ((string)titleA["content"] != null && (string)titleA["content"] == "Matched rival")
                                {

                                    Service.SendMessage($"Противник {(string)activity_Ext["username"]["content"]} прибыл на арену!");
                                   // await Voice.VoiceRunAsync($"Противник {(string)activity_Ext["username"]["content"]}  прибыл на арену! Поднять щиты");
                                    return;
                                }
                            }
                           */
                            return;
                        }
                    }  

                } 


            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе TrovoSystemHandler");
                Service.AddCrashlog(ex);
            }
        }

        public static Trovo GetTrovo()
        {
            return _trovo;
        }
        public static async void GetCurrentViewers()
        {
            try
            {
                while (true)
                {
                    string baseAddress = @"https://open-api.trovo.live/openplatform/channels/id";
                    var httpClient = new HttpClient();

                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Client-ID", ClientId);
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"OAuth {Access_token_Sharky}");
                    string content = $"{{\"username\": \"InfantryMovie\"}}";
                    HttpContent httpContent = new StringContent(content, Encoding.UTF8, "application/json");

                    HttpResponseMessage tokenResponse = await httpClient.PostAsync(baseAddress, httpContent);
                    if (tokenResponse.IsSuccessStatusCode)
                    {
                        var jsonContent = await tokenResponse.Content.ReadAsStringAsync();
                        JObject obj = JObject.Parse(jsonContent);

                        if (obj != null && obj["current_viewers"] != null)
                        {
                            int viewers = (int)obj["current_viewers"];
                            bool isLive = (bool)obj["is_live"];
                            string category = (string)obj["category_name"];
                            _trovo.IsOnline = true;

                            if (!StreamTags.Contains(category))
                                StreamTags.Add(category);

                            MainContextViewModel.TrovoStat.Viewers = viewers.ToString();
                            await MainContextViewModel.UpdateStreamViewersAsync(_trovoIcon, viewers);
                            /*await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                            {
                                if (MainContextViewModel.StreamStats.Any(y => y.LogoUrl == _trovoIcon))
                                {
                                    //уже добавлен
                                    var streamStat = MainContextViewModel.StreamStats.FirstOrDefault(y => y.LogoUrl == _trovoIcon);
                                    if (streamStat != null)
                                    {
                                        streamStat.Viewers = viewers.ToString();
                                    }
                                }
                                else
                                {
                                    //еще не добавлен
                                    MainContextViewModel.StreamStats.Add(new StreamStatViewersVM() { LogoUrl = _trovoIcon, Viewers = viewers.ToString() });
                                }

                            });*/
                            await Server.SendMessage(viewers.ToString(), "trovo_viewers");

                        }
                    }
                    await Task.Delay(60000);
                }


            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе SendMessageToStream");
                Service.AddCrashlog(ex);
            }
        }

    }
}
