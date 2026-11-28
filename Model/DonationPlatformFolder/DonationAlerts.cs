using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Net.WebSockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Markup;
using TwitchLib.Communication.Interfaces;
using TwitchLib.PubSub.Models.Responses;
using static ChatBot_Sharky.Model.StreamPlatformFolder.GoodGame;
using WebSocket = WebSocketSharp.WebSocket;

namespace ChatBot_Sharky.Model.DonationPlatformFolder
{
    public class DonationAlerts : BaseDonationPlatform
    {
        private static DateTime localTime;
        private static DonationAlerts donationAlerts = new DonationAlerts();
        public static bool IsSocketWorck { get; set; } = false;
        public static string ApiKey { get; set; }
        public static int ClientId { get; set; }
        public static string RedirectUri { get; set; }
        public static string Code { get; set; }
        public static string AccessToken { get; set; }
        public static string RefreshAccessToken { get; set; }
        public static bool IsDonationListWork { get; set; }
        public static int UserId;
        public static string SocketConnectionToken { get; set; }
        public static string DaAccessTokenNew { get; set; }
        public static string CentrifugoClientId { get; set; }
        public static string CentrifugoChannelName { get; set; }
        public static string CentrifugoConnectionToken { get; set; }
        public static bool IsRun { get; set; }
        public static bool IsStoped { get; set; }
        static HttpListener listener { get; set; }
        public static List<DonationJToken> AllDonations { get; set; } = new List<DonationJToken>();
        public static string PlatformUrl { get; set; }
        public static WebSocket Sokect { get; set; }

        public DonationAlerts() : base()
        {
            Name = "DonationAlerts";
            PlatformLogoUrl = @"https://i.ibb.co/bRr5Cywp/donation-Alerts-Logo.png";
            PlatformUrl = PlatformLogoUrl;
        }


        public static async Task RefreshAccessTokenAsync()
        {
            string refreshToken = File.ReadAllText("C:/Users/Damir/Documents/Project/в разработке/Keys/DA_REFRESH_ACCESS_TOKEN_NEW.TXT");
            string baseAddress = "https://www.donationalerts.com/oauth/token";
            var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));

            var form = new Dictionary<string, string>
                {
                    {"grant_type", "refresh_token" },
                    {"client_id",ClientId.ToString() },
                    {"client_secret",ApiKey },
                    {"refresh_token", refreshToken},
                    {"scope", "oauth-donation-subscribe oauth-user-show oauth-donation-index"}
                    
                };

            HttpResponseMessage tokenResponse = await httpClient.PostAsync(baseAddress, new FormUrlEncodedContent(form));
            if (tokenResponse.StatusCode.HasFlag(HttpStatusCode.OK))
            {
                var jsonContent = await tokenResponse.Content.ReadAsStringAsync();
                Token tok = JsonConvert.DeserializeObject<Token>(jsonContent);
                AccessToken = tok.AccessToken;
                await File.WriteAllTextAsync("C:/Users/Damir/Documents/Project/в разработке/Keys/DA_ACCESS_TOKEN_NEW.TXT", AccessToken);
                Service.SendMessage("DA: AccessToken Обновлен");
            }
        }
        public static async Task GetAccessTokenAsync()
        {
            try
            {
                //этот метод обменивает code на access token
                //code одноразовый, а вот access token работает долго 1-5 года
                //чтобы получить code нужно открыть ссылку https://www.donationalerts.com/oauth/authorize?client_id=10079&redirect_uri=http://127.0.0.1/login&response_type=code&scope=oauth-donation-index+oauth-donation-index
                //получившийся код нужно поместить в словарь form ниже в коде "code", "полученный код"
                //на выходе получаем токен который используем пока не кончится

                ApiKey = await File.ReadAllTextAsync("C:/Users/Damir/Documents/Project/в разработке/Keys/API_Key.TXT");
                ClientId = Convert.ToInt32(
                    await File.ReadAllTextAsync("C:/Users/Damir/Documents/Project/в разработке/Keys/Client_ID.TXT"));
                RedirectUri = await File.ReadAllTextAsync("C:/Users/Damir/Documents/Project/в разработке/Keys/redirect_Uri.TXT");

                listener = new HttpListener();
                listener.Prefixes.Add("http://127.0.0.1/login/");
                listener.Start();
                string url = @$"https://www.donationalerts.com/oauth/authorize?client_id={ClientId}&redirect_uri=http://127.0.0.1/login&response_type=code&scope=oauth-donation-subscribe+oauth-user-show+oauth-donation-index";
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });

                Service.SendMessage("DA: Ожидание ответа от DonationAlerts...");
                // Ожидание запроса от Da
                var context = await listener.GetContextAsync();

                // Получение параметров из строки запроса
                var query = context.Request.Url.Query.TrimStart('?');
                var parameters = System.Web.HttpUtility.ParseQueryString(query);

                // Проверка наличия code в параметрах
                if (parameters["code"] != null)
                {
                    Code = parameters["code"];
                    Service.SendMessage("DA: Получен code");
                    listener.Close();
                    
                }


                string baseAddress = "https://www.donationalerts.com/oauth/token";
                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));

                var form = new Dictionary<string, string>
                {
                    {"grant_type", "authorization_code" },
                    {"client_id",ClientId.ToString() },
                    {"client_secret",ApiKey },
                    {"redirect_uri", "http://127.0.0.1/login" },
                    {"code", Code }
                };

                HttpResponseMessage tokenResponse = await httpClient.PostAsync(baseAddress, new FormUrlEncodedContent(form));
                if (tokenResponse.StatusCode.HasFlag(HttpStatusCode.OK))
                {
                    var jsonContent = await tokenResponse.Content.ReadAsStringAsync();
                    Token tok = JsonConvert.DeserializeObject<Token>(jsonContent);
                    AccessToken = tok.AccessToken;
                    DaAccessTokenNew = tok.AccessToken;
                    RefreshAccessToken = tok.RefreshToken;

                    await File.WriteAllTextAsync("C:/Users/Damir/Documents/Project/в разработке/Keys/DA_ACCESS_TOKEN_NEW.TXT", AccessToken);
                    await File.WriteAllTextAsync("C:/Users/Damir/Documents/Project/в разработке/Keys/DA_REFRESH_ACCESS_TOKEN_NEW.TXT", RefreshAccessToken);
                    Service.SendMessage("DA: AccessToken Обновлен");
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В DonationAlerts.GetAccessTokenAsync");
            }
        }

        public static async Task GetAllDonations()
        {
            
            string directoryPathAllDonation = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\DonationsJsonLog";

            foreach (string file in Directory.GetFiles(directoryPathAllDonation, "*.txt"))
            {
                string jsonContent = await File.ReadAllTextAsync(file);
                if (!string.IsNullOrEmpty(jsonContent))
                {
                    try
                    {
                        var token = JToken.Parse(jsonContent);
                        if (token is JObject obj && obj["data"] is JArray dataArray)
                        {
                            foreach (var item in dataArray)
                            {
                                var donation = item.ToObject<DonationJToken>();
                                if (donation != null)
                                {
                                    AllDonations.Add(donation);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка при чтении файла {file}: {ex.Message}");
                    }
                }
            }

            Service.SendMessage("Список всех донатов загружен!");


        }

        public static async Task<System.Text.Json.JsonElement[]> GetAllDonation()
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {DaAccessTokenNew} ");
            var allDonations = new JsonElement[0];
            int pageNumber = 1;
            int maxRequestPerMinute = 60;
            int reqeuestCounter = 0;
            int retryAttempts = 10; // Количество попыток повторить запрос в случае ошибки
            while (true)
            {
               

                await Task.Delay(500);
                reqeuestCounter++;
                if(reqeuestCounter >= maxRequestPerMinute)
                {
                    await Task.Delay(60000);
                    reqeuestCounter = 0;
                }

                for (int attempt = 1; attempt <= retryAttempts; attempt++)
                {
                    try
                    {
                        var response = await client.GetAsync($"https://www.donationalerts.com/api/v1/alerts/donations?page={pageNumber}");

                        if (response.IsSuccessStatusCode)
                        {
                            var content = await response.Content.ReadAsStringAsync();
                            var options = new JsonDocumentOptions { AllowTrailingCommas = true };
                            using var document = JsonDocument.Parse(content, options);

                            var currentPageDonations = document.RootElement.GetProperty("data").EnumerateArray().ToArray();

                            await Service.AddJsonLog(JToken.Parse(content), "Donations",$"Donations{pageNumber}");

                            allDonations = allDonations.Concat(currentPageDonations).ToArray();
                            int lastPage = document.RootElement.GetProperty("meta").GetProperty("last_page").GetInt32();
                            Service.SendMessage($"Загружена страница {pageNumber}/{lastPage}");

                            

                            if (pageNumber >= lastPage)
                            {
                                return allDonations; // Завершаем цикл, если достигли последней страницы
                            }

                            pageNumber++;
                            break; // Если запрос успешен, переходим к следующей странице
                        }
                        else
                        {
                            throw new HttpRequestException($"Ошибка: {(int)response.StatusCode} - {response.ReasonPhrase}");
                        }
                    }
                    catch (Exception ex)
                    {
                        if (attempt == retryAttempts)
                        {
                            // Если исчерпаны все попытки, выбрасываем исключение
                            throw new Exception($"Произошла ошибка при загрузке страницы {pageNumber}: {ex.Message}", ex);
                        }
                        else
                        {
                            // Ожидаем некоторое время перед новой попыткой
                            await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
                        }
                    }
                }
            }

            return allDonations;
        }


       

        public static List<DonationJToken> FilterByUsername(string username)
        {
            return AllDonations.Where(d => d.Username == username).ToList();
        }

        public static decimal CalculateTotalAmount(List<DonationJToken> filteredDonations)
        {
            return filteredDonations.Sum(d => d.Amount);
        }

        public static async void ChekNewDonation()
        {
            // метод кастыль, нужен когда у ДА проблемы и по сокетам донаты приходят с задержкой
            // используя текущий метод можно получить список последних донатов, если есть новые - записать.
            if(IsRun)
            {
                IsStoped = true;
                return;
            }

            DaAccessTokenNew = await File.ReadAllTextAsync("C:/Users/Damir/Documents/Project/в разработке/Keys/DA_ACCESS_TOKEN_NEW.TXT");
            string baseAddress = "https://www.donationalerts.com/api/v1/alerts/donations";
            Service.SendMessage("DA: Подключен.");
            try
            {
                while (true)
                {
                    IsRun = true;
                    if (IsStoped) break;
                    

                    await Task.Delay(5000);
                    using (var httpClient = new HttpClient())
                    {
                        string jsonContent = string.Empty;
                        try
                        {
                            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {DaAccessTokenNew} ");

                            HttpResponseMessage donationResponse = await httpClient.GetAsync(baseAddress);
                            if (!donationResponse.StatusCode.HasFlag(HttpStatusCode.OK))
                            {
                                //Service.SendMessage($"DA: {donationResponse.StatusCode}");
                                continue;
                            }

                            jsonContent = await donationResponse.Content.ReadAsStringAsync();

                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("Error while copying content to a stream")) continue;

                            Service.AddCrashlog(ex);
                            //Service.SendMessage($"Ошибка: {ex.Message} в ChekNewDonation");
                            continue;
                        }

                        if (string.IsNullOrEmpty(jsonContent)) continue;

                        JObject? donations = null;

                        try
                        {
                            donations = JObject.Parse(jsonContent);
                        }
                        catch (Exception)
                        {
                            if (donations == null) 
                            {
                                continue;
                            }
                            await Service.AddJsonLog(donations, "DonationAlerts", Guid.NewGuid() + "content");
                            Service.SendMessage("DA: ошибка, сохранил лог");
                            continue;
                        }

                        
                        if(donations == null) continue;

                        foreach (var item in donations["data"])
                        {
                            try
                            {
                                //var t = TimeZoneInfo.ConvertTimeFromUtc(DateTime.Parse((string)item["created_at"]), TimeZoneInfo.Local);
                                //localTime = TimeZoneInfo.ConvertTime(t, TimeZoneInfo.Local);

                                DateTime donationTime = (DateTime)item["created_at"];
                                var t = TimeZoneInfo.ConvertTimeFromUtc(donationTime, TimeZoneInfo.Local);
                                var localTime = TimeZoneInfo.ConvertTime(t, TimeZoneInfo.Local);

                                var donate = new StreamSupport();
                                donate.Id = item["id"].ToString();
                                donate.Type = "DonationAlerts";
                                donate.Message = (string)item["message"];
                                donate.Amount = Convert.ToDouble((decimal)item["amount"]);
                                donate.Currency = (string)item["currency"];
                                donate.Create_At = localTime;
                                donate.Name = (item["username"] != null && !string.IsNullOrEmpty((string)item["username"])) ? (string)item["username"] : "Аноним";
                                await Service.AddJsonLog(item, "DonationAlerts", donate.Id+ donate.Name);
                                donate.Amount_in_user_currency = Convert.ToDouble((decimal)item["amount_in_user_currency"]);
                                donate.Type = "donation";
                                donate.PlatformUrl = PlatformUrl;

                                await StreamSupport.CheckNewSupportAsync(donate, "basic", "DonationAlerts");

                            }
                            catch (Exception ex)
                            {

                                Service.AddCrashlog(ex);
                                Service.SendMessage($"ошибка: {ex.Message} в методе ChekNewDonation");
                            }

                        }
                    }

                }

                IsRun = false;

                

                if(IsStoped)
                {
                    Service.SendMessage("DA: Остановлен.");
                    IsStoped = false;
                }
                else
                {
                    Service.SendMessage("DA: Отключен.");
                    ChekNewDonation();
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message} в методе ChekNewDonation");
                Service.SendMessage($"DA: Отключен");

            }
            
        }

        public static async void GetLastDonationList()
        {
            //метод получает список последних донатов в DonationAlerts и выыводит их в UI

            try
            {
                DaAccessTokenNew = await File.ReadAllTextAsync("C:/Users/Damir/Documents/Project/в разработке/Keys/DA_ACCESS_TOKEN_NEW.TXT");

                string baseAddress = "https://www.donationalerts.com/api/v1/alerts/donations";
                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {DaAccessTokenNew} ");

                HttpResponseMessage donationResponse = await httpClient.GetAsync(baseAddress);
                if (!donationResponse.StatusCode.HasFlag(HttpStatusCode.OK))
                {
                    return;
                }

                var jsonContent = await donationResponse.Content.ReadAsStringAsync();

                JObject donations = JObject.Parse(jsonContent);

                var donate = new StreamSupport();
                var sortedList = new List<StreamSupport>();
                foreach (var item in donations["data"])
                {
                    try
                    {
                        var t = TimeZoneInfo.ConvertTimeFromUtc(DateTime.Parse((string)item["created_at"]), TimeZoneInfo.Local);
                        localTime = TimeZoneInfo.ConvertTime(t, TimeZoneInfo.Local);

                        sortedList.Add(new StreamSupport
                        {
                            Id = item["id"].ToString(),
                            Type = "DonationAlerts",
                            Message = (string)item["message"],
                            Amount = Convert.ToDouble((decimal)item["amount"]),
                            Currency = (string)item["currency"],
                            Create_At = localTime,
                            Name = (item["username"] != null && !string.IsNullOrEmpty((string)item["username"])) ? (string)item["username"] : "Аноним",
                            Amount_in_user_currency = Convert.ToDouble((decimal)item["amount_in_user_currency"])
                        });

                    }
                    catch (Exception ex)
                    {

                        Service.AddCrashlog(ex);
                        Service.SendMessage($"ошибка: {ex.Message} в методе GetDonationList");
                    }

                }

                sortedList = sortedList.OrderBy(item => item.Create_At).ToList();

                foreach (var item in sortedList)
                {
                    await StreamSupport.AddSupport(item.Id, item.Name, "donation", item.Message, item.Amount, item.Amount_in_user_currency, item.Currency, item.Create_At, "DonationAlerts", PlatformUrl);
                }


                Service.SendMessage("DonationAlerts: Получил список последних донатов.");
                IsRun = true;
                GetSocketConnectionToken();
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message} в методе GetDonationList");
            }
        }

        public static async void GetSocketConnectionToken()
        {
            try
            {
                using (HttpClient httpClient2 = new HttpClient())
                {
                    string urlUser = @"https://www.donationalerts.com/api/v1/user/oauth?scope=oauth-donation-subscribe+oauth-user-show+oauth-donation-index";
                    httpClient2.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient2.DefaultRequestHeaders.Add("Authorization", $"Bearer {DaAccessTokenNew}");
                    var response = await httpClient2.GetAsync(urlUser);

                    if (!response.StatusCode.HasFlag(HttpStatusCode.OK))
                    {
                        Service.SendMessage($"DA: {response.StatusCode}");
                        return;
                    }

                    var jsonContent = await response.Content.ReadAsStringAsync();
                    SocketConnectionTokenHelper auth = JsonConvert.DeserializeObject<SocketConnectionTokenHelper>(jsonContent);

                    if (auth == null)
                        return;

                    SocketConnectionToken = auth.data.socket_connection_token;
                    UserId = auth.data.Id;
                    GetCentrifugoClientIdAsync(SocketConnectionToken);
                    //GetCentrifugoClientIdOld(SocketConnectionToken);


                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе GetSocketCOnnectionToken");
            }
        }

        public static async Task GetCentrifugoClientIdAsync(string socketConnectionToken)
        {
            try
            {
                using (var clientWebSocket = new ClientWebSocket())
                {
                    var uri = new Uri("wss://centrifugo.donationalerts.com/connection/websocket");
                    await clientWebSocket.ConnectAsync(uri, CancellationToken.None);

                    Service.SendMessage("DonationAlerts: wss соединение установлено");

                    var message = new
                    {
                        @params = new
                        {
                            token = socketConnectionToken
                        },
                        id = 1
                    };
                    string json = JsonConvert.SerializeObject(message);
                    var encodedMessage = Encoding.UTF8.GetBytes(json);
                    await clientWebSocket.SendAsync(new ArraySegment<byte>(encodedMessage), WebSocketMessageType.Text, true, CancellationToken.None);
                    

                    var buffer = new byte[1024 * 4];

                    while (clientWebSocket.State == WebSocketState.Open)
                    {
                        var result = await clientWebSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                        if (result.MessageType == WebSocketMessageType.Close)
                        {
                            Service.SendMessage($"DonationAlerts: wss соединение закрыто...\n{result.CloseStatusDescription}");
                            break;
                        }

                        if (result.MessageType == WebSocketMessageType.Text)
                        {
                            var responseJson = Encoding.UTF8.GetString(buffer, 0, result.Count);
                            var response = JsonConvert.DeserializeObject<dynamic>(responseJson);

                            if (response != null && response.result?.client != null)
                            {
                                CentrifugoClientId = response.result.client.ToString();
                                await GetCentrifugoConnectionToken(DaAccessTokenNew, CentrifugoClientId);
                                break; // Завершаем цикл после получения clientId
                            }
                        }
                    }
                }
            }
            catch (WebSocketException ex)
            {
                Service.SendMessage($"DonationAlerts: ошибка в сокете {ex.Message}");
                await Task.Delay(5000);
                Service.SendMessage("DonationAlerts: восстанавливаю wss соединение...");
                GetSocketConnectionToken(); // запускает метод получения токена для сокета и запускает данный метод GetCentrifugoClientIdAsync
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе GetCentrifugoClientIdAsync");
            }
        }


        public static void GetCentrifugoClientIdOld(string socketConnectionToken)
        {
            try
            {
                var socket = new WebSocket("wss://centrifugo.donationalerts.com/connection/websocket");

                socket.OnOpen += (sender, e) =>
                {
                    var message = new
                    {
                        @params = new
                        {
                            token = socketConnectionToken
                        },
                        id = 1
                    };
                    string json = JsonConvert.SerializeObject(message);
                    socket.Send(json);

                    Service.SendMessage("DonationAlerts: wss соединение установлено");
                };
                socket.OnMessage += (sender, e) =>
                {   
                    var response = JsonConvert.DeserializeObject<dynamic>(e.Data);
                    if (response != null && response.result.client != null)
                    {
                        CentrifugoClientId = response.result.client.ToString();
                        GetCentrifugoConnectionToken(DaAccessTokenNew, CentrifugoClientId);
                    }
                };
                socket.OnClose += async (sender, e) =>
                {
                    Service.SendMessage("DonationAlerts: wss соединение закрыто...");
                    await Task.Delay(5000);
                    Service.SendMessage("DonationAlerts: восстанавливаю wss соединение...");
                    GetSocketConnectionToken();//запускает метод получения токена для сокета и запускает данный метод GetCentrifugoClientId()
                };
                socket.OnError += (sender, e) =>
                {
                    Service.SendMessage($"DonationAlerts: ошибка в сокете {e.Message}");
                    
                };
                socket.Connect();

                Sokect = socket;
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе StartNewDonationsListener");
            }
        }

        public static async Task GetCentrifugoConnectionToken(string token, string clientId)
        {
            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    string url = "https://www.donationalerts.com/api/v1/centrifuge/subscribe";
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                    var data = new { channels = new[] { $"$alerts:donation_{UserId}" }, client = clientId };
                    var jsonData = JsonConvert.SerializeObject(data);
                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    var response = await httpClient.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        var jsonContent = await response.Content.ReadAsStringAsync();
                        JObject obj = JObject.Parse(jsonContent);

                        if (obj != null && obj["channels"] != null && obj["channels"].Any())
                        {
                            JToken firstChannel = obj["channels"].First;
                            if (firstChannel != null && firstChannel["channel"] != null && firstChannel["token"] != null)
                            {
                                CentrifugoChannelName = (string)firstChannel["channel"];
                                CentrifugoConnectionToken = (string)firstChannel["token"];

                                SubscribeToNewDonationsAsync(UserId, CentrifugoConnectionToken);
                                //SubscribeToNewDonationsOld(UserId, CentrifugoConnectionToken);
                            }
                        }
                    }
                    else
                    {
                        Service.SendMessage($"POST request failed with status code {response.StatusCode}.");
                    }
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе GetTokenChannelForCentrifugo");
            }
        }

        public static async Task SubscribeToNewDonationsAsync(int userId, string connectionToken)
        {
            try
            {
                using (var subSocket = new ClientWebSocket())
                {
                    var uri = new Uri("wss://centrifugo.donationalerts.com/connection/websocket");
                    await subSocket.ConnectAsync(uri, CancellationToken.None); // Устанавливаем соединение

                    var message = new
                    {
                        @params = new
                        {
                            channel = $"$alerts:donation_{userId}",
                            token = connectionToken
                        },
                        method = 1,
                        id = 2
                    };

                    string json = JsonConvert.SerializeObject(message);
                    var encodedMessage = Encoding.UTF8.GetBytes(json);

                    // Отправка сообщения для подписки на канал
                    await subSocket.SendAsync(new ArraySegment<byte>(encodedMessage), WebSocketMessageType.Text, true, CancellationToken.None);

                    var receivedBytes = new byte[4096]; // Массив для получения данных
                    var receivedData = new ArraySegment<byte>(receivedBytes);
                    string rcvMsg = ""; // Строка для собирания данных
                    WebSocketReceiveResult result;

                    // Чтение данных в цикле
                    while (subSocket.State == WebSocketState.Open)
                    {
                        result = await subSocket.ReceiveAsync(receivedData, CancellationToken.None);

                        if (result.MessageType == WebSocketMessageType.Close)
                        {
                            Service.SendMessage($"DonationAlerts: wss соединение закрыто...\n{result.CloseStatusDescription}");
                            break;
                        }

                        // Проверка на отмену
                        if (result.CloseStatus.HasValue || CancellationToken.None.IsCancellationRequested)
                        {
                            break;
                        }

                        // Извлечение полученных байтов
                        byte[] msgBytes = receivedData.Skip(receivedData.Offset).Take(result.Count).ToArray();
                        rcvMsg += Encoding.UTF8.GetString(msgBytes);

                        // Если получено полное сообщение
                        if (result.EndOfMessage)
                        {
                            try
                            {
                                var response = JsonConvert.DeserializeObject<dynamic>(rcvMsg);

                                if (response != null && response.result?.data != null)
                                {
                                    if (response.result.data.data == null)
                                    {
                                        if (response.result.type != null && response.result.type == 1)
                                        {
                                            string client = response.result.data.info.client.ToString();
                                            string user = response.result.data.info.user.ToString();
                                        }
                                        else
                                        {
                                            Service.SendMessage($"DonationAlerts: новое сообщение в сокетах:\n{response.result}");
                                        }
                                    }
                                    else if (response.result.data.data.name == "Donations")
                                    {
                                        try
                                        {
                                            var data = response.result.data.data;
                                            DateTime donationTime = data.created_at;
                                            var t = TimeZoneInfo.ConvertTimeFromUtc(donationTime, TimeZoneInfo.Local);
                                            var localTime = TimeZoneInfo.ConvertTime(t, TimeZoneInfo.Local);

                                            int id = data.id;

                                            string userName = !string.IsNullOrEmpty((string)data.username?.ToString()) ? (string)data.username.ToString() : "Аноним";
                                            string messageText = data.message.ToString();
                                            double amountInUserCurrency = Math.Round((double)data.amount_in_user_currency);
                                            double amount = (double)data.amount;
                                            string currency = data.currency.ToString();

                                            var newDonation = new StreamSupport()
                                            {
                                                Id = id.ToString(),
                                                Name = userName,
                                                Message = messageText,
                                                Amount = amount,
                                                Currency = currency,
                                                Create_At = localTime,
                                                Amount_in_user_currency = amountInUserCurrency
                                            };

                                            await StreamSupport.AddSupport(newDonation.Id, newDonation.Name, "donation", newDonation.Message, newDonation.Amount, newDonation.Amount_in_user_currency, newDonation.Currency, newDonation.Create_At, "DonationAlerts", PlatformUrl);
                                        }
                                        catch (Exception ex)
                                        {
                                            Service.AddCrashlog(ex);
                                            Service.SendMessage($"ошибка {ex.Message} в методе DonationAlerts.SubscribeToNewDonations при попытке записать данные о новом донате в сокете");
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Service.AddCrashlog(ex);
                                Service.SendMessage($"Ошибка при обработке полученного сообщения: {ex.Message} в методе DonationAlerts.SubscribeToNewDonations");
                            }

                            // Очистка сообщения для следующей итерации
                            rcvMsg = "";
                        }
                    }

                    Service.SendMessage("DA: подписка на донаты завершена, соединение закрыто.");
                }

                // Попытка переподключения
                GetSocketConnectionToken();
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе DonationAlerts.SubscribeToNewDonations");
            }
        }



        public static async void SubscribeToNewDonationsOld(int userId, string connectionToken)
        {
            try
            {
                var message = new
                {
                    @params = new
                    {
                        channel = $"$alerts:donation_{userId}",
                        token = connectionToken
                    },
                    method = 1,
                    id = 2
                };
                string json = JsonConvert.SerializeObject(message);
                Sokect.Send(json);

                

                Sokect.OnMessage += async (sender, e) =>
                {
                    var response = JsonConvert.DeserializeObject<dynamic>(e.Data);

                    if (response != null && response.result.data != null && response.result.data.data == null)
                    {
                        if (response.result.type != null)
                        {
                            if (response.result.type == 1)
                            {
                               
                                string client = response.result.data.info.client.ToString();
                                string user = response.result.data.info.user.ToString();
                            }
                        }
                        else
                        {
                            Service.SendMessage($"DonationAlerts: новое сообщение в сокетах:\n{response.result}");
                        }
                    }
                    
                    if (response != null && response.result.data != null && response.result.data.data != null && response.result.data.data.name == "Donations")
                    {
                        try
                        {
                            var data = response.result.data.data;
                            DateTime donationTime = data.created_at;
                            var t = TimeZoneInfo.ConvertTimeFromUtc(donationTime, TimeZoneInfo.Local);
                            localTime = TimeZoneInfo.ConvertTime(t, TimeZoneInfo.Local);

                            int id = data.id;

                            string userName = (data.username.ToString() != null && !string.IsNullOrEmpty((string)data.username.ToString())) ? (string)data.username.ToString() : "Аноним";
                            string message = data.message.ToString();
                            double amountInUserCurrency = Math.Round((double)data.amount_in_user_currency);
                            double amount = (double)data.amount;
                            string currency = data.currency.ToString();

                            var newDonation = new StreamSupport()
                            {
                                Id = id.ToString(),
                                Name = userName,
                                Message = message,
                                Amount = amount,
                                Currency = currency,
                                Create_At = localTime,
                                Amount_in_user_currency = amountInUserCurrency
                            };

                            
                            await StreamSupport.AddSupport(newDonation.Id, newDonation.Name, "donation", newDonation.Message, newDonation.Amount, newDonation.Amount_in_user_currency, newDonation.Currency, newDonation.Create_At, "DonationAlerts", PlatformUrl);
                           
                        }
                        catch (Exception ex)
                        {
                            Service.AddCrashlog(ex);
                            Service.SendMessage($"ошибка {ex.Message} в методе DonationAlerts.SubscribeToNewDonations при попытке записать данные о новом донате в сокете");
                        }
                    }
                };
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе DonationAlerts.SubscribeToNewDonations");
            }
        }

        public static async  void Connect()
        {
            //await GetAccessTokenAsync();
            Thread thread = new Thread(async () =>
            {
                //await GetAccessTokenAsync();
                DaAccessTokenNew = await File.ReadAllTextAsync("C:/Users/Damir/Documents/Project/в разработке/Keys/DA_ACCESS_TOKEN_NEW.TXT");
                //GetSocketConnectionToken();

                await DonationAlerts.GetAllDonations();
                ChekNewDonation();

            });
            thread.Start();
        }
    }

    public class DonationListHelper
    {
        public List<StreamSupport> data { get; set; }
    }

    public class SocketConnectionTokenHelper
    {
        public DonationUserAutrh data;
    }

    public class DonationUserAutrh
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Avatar { get; set; }
        public string Email { get; set; }
        public string socket_connection_token { get; set; }
    }

    public class Token
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }
    }

    public class DonationJToken
    {
        public long Id { get; set; }
        public string Username { get; set; }
        public string Message { get; set; }
        public string PayinSystem { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string RecipientName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}