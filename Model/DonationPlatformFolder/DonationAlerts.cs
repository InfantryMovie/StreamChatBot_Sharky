using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Markup;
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
        public static bool IsDonationListWork { get; set; }
        public static int UserId;
        public static string SocketConnectionToken { get; set; }
        public static string DaAccessTokenNew { get; set; }
        public static string CentrifugoClientId { get; set; }
        public static string CentrifugoChannelName { get; set; }
        public static string CentrifugoConnectionToken { get; set; }
        public static bool IsRun { get; set; } 

        public static WebSocket Sokect { get; set; }

        public DonationAlerts() : base()
        {
            Name = "DonationAlerts";
            PlatformLogoUrl = @"https://i.ibb.co/Tc2nx1K/donation-Alerts-Logo.png";
        }

        public static async Task GetAccessTokenAsync()
        {
            try
            {
                //этот метод обменивает code на access token
                //code одноразовый, а вот access token работает долго 1-5 года
                //чтобы получить code нужно открыть ссылку https://www.donationalerts.com/oauth/authorize?client_id=10079&redirect_uri=http://127.0.0.1/login&response_type=code&scope=oauth-donation-index
                //получившийся код нужно поместить в словарь form ниже в коде "code", "полученный код"
                //на выходе получаем токен который используем пока не кончится

                ApiKey = await File.ReadAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/API_Key.TXT");
                ClientId = Convert.ToInt32(await File.ReadAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/Client_ID.TXT"));
                RedirectUri = await File.ReadAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/redirect_Uri.TXT");

                string baseAddress = "https://www.donationalerts.com/oauth/token";
                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));

                var form = new Dictionary<string, string>
                {
                    {"grant_type", "authorization_code" },
                    {"client_id",ClientId.ToString() },
                    {"client_secret",ApiKey },
                    {"redirect_uri", "http://127.0.0.1/login" },
                    {"code", "def50200a115075f3480f02ea3f3fb9222fcc3214ed8b402432ca8f8378d6524f7fad6cecae523a802645d9cf509344b0753e7183f7ef47ea75bd90a0a31e3a2911e03566dbe2b3ab356a5ab964db5cf8a907fa9c4a035a0f5ee0c10a4574d3dcf44a0927355594a5381387b7b595421fc4252899a878c4a57119350d31b4be221ff86f1aef1296b20210632381a2ac08a13b7c0b23cd55a88744e77c2a909788ace816899310141517a16dbaf8535fe159a0cc7da4abe8ee8f75afd6df0b26d39549e1d4f4ec988e0ec936012df7ed796bc9e98840b21e78752fb4be6161b4fb2d66d3e533e7da349a4d66d2359e3e25237eb44d2b67af7a051ce1ae439ff61c62c0522f5594e14c4ab50f113b73b9fd6ce7c5a9a04a954495e45f1f58a7b6eecd29b23c9aae2fd4e883537e02288ed115ffe834f25461f819bcfd440d9d5f33594d0438cf92046dd40822e87fe2832bdcea7560cc668d6c1c4e22d198634d4f6465ed7c2380c432283f64bcbc8d5a580237931" }
                };

                HttpResponseMessage tokenResponse = await httpClient.PostAsync(baseAddress, new FormUrlEncodedContent(form));
                if (tokenResponse.StatusCode.HasFlag(HttpStatusCode.OK))
                {
                    var jsonContent = await tokenResponse.Content.ReadAsStringAsync();
                    Token tok = JsonConvert.DeserializeObject<Token>(jsonContent);
                    AccessToken = tok.AccessToken;
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В DonationAlerts.GetAccessTokenAsync");
            }
        }

        public static async void ChekNewDonation()
        {
            // метод кастыль, нужен когда у ДА проблемы и по сокетам донаты приходят с задержкой
            // используя текущий метод можно получить список последних донатов, если есть новые - записать.

            try
            {
               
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


                foreach (var item in donations["data"])
                {
                    try
                    {
                        var t = TimeZoneInfo.ConvertTimeFromUtc(DateTime.Parse((string)item["created_at"]), TimeZoneInfo.Local);
                        localTime = TimeZoneInfo.ConvertTime(t, TimeZoneInfo.Local);


                        var donate = new StreamSupport();
                        donate.Id = item["id"].ToString();
                        donate.Type = "DonationAlerts";
                        donate.Message = (string)item["message"];
                        donate.Amount = Convert.ToDouble((decimal)item["amount"]);
                        donate.Currency = (string)item["currency"];
                        donate.Create_At = localTime;
                        donate.Name = (item["username"] != null && !string.IsNullOrEmpty((string)item["username"])) ? (string)item["username"] : "Аноним";
                        donate.Amount_in_user_currency = Convert.ToDouble((decimal)item["amount_in_user_currency"]);
                        donate.Type = "donation";

                        await StreamSupport.CheckNewSupportAsync(donate, "basic");

                    }
                    catch (Exception ex)
                    {

                        Service.AddCrashlog(ex);
                        Service.SendMessage($"ошибка: {ex.Message} в методе ChekNewDonation");
                    }

                }

                
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message} в методе ChekNewDonation");
            }
        }

        public static async void GetLastDonationList()
        {
            //метод получает список последних донатов в DonationAlerts и выыводит их в UI

            try
            {
                DaAccessTokenNew = await File.ReadAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/DA_ACCESS_TOKEN_NEW.TXT");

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
                    await StreamSupport.AddSupport(item.Id, item.Name, "donation", item.Message, item.Amount, item.Amount_in_user_currency, item.Currency, item.Create_At);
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
                    string urlUser = @"https://www.donationalerts.com/api/v1/user/oauth?scope=oauth-user-show";
                    httpClient2.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient2.DefaultRequestHeaders.Add("Authorization", $"Bearer {DaAccessTokenNew}");
                    var response = await httpClient2.GetAsync(urlUser);

                    if (!response.StatusCode.HasFlag(HttpStatusCode.OK))
                        return;

                    var jsonContent = await response.Content.ReadAsStringAsync();
                    SocketConnectionTokenHelper auth = JsonConvert.DeserializeObject<SocketConnectionTokenHelper>(jsonContent);

                    if (auth == null)
                        return;

                    SocketConnectionToken = auth.data.socket_connection_token;
                    UserId = auth.data.Id;
                    GetCentrifugoClientId(SocketConnectionToken);
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе GetSocketCOnnectionToken");
            }
        }

        public static void GetCentrifugoClientId(string socketConnectionToken)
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
                socket.OnClose += (sender, e) =>
                {
                    Service.SendMessage("DonationAlerts: wss соединение закрыто...");
                    Service.SendMessage("DonationAlerts: восстанавливаю wss соединение...");
                    GetSocketConnectionToken();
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

        public static async void GetCentrifugoConnectionToken(string token, string clientId)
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
                                SubscribeToNewDonations(UserId, CentrifugoConnectionToken);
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

        public static async void SubscribeToNewDonations(int userId, string connectionToken)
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

                            
                            await StreamSupport.AddSupport(newDonation.Id, newDonation.Name, "donation", newDonation.Message, newDonation.Amount, newDonation.Amount_in_user_currency, newDonation.Currency, newDonation.Create_At);
                           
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

        public static  void Connect()
        {
            Thread thread = new Thread(async () =>
            {
                // GetLastDonationList();
                DaAccessTokenNew = await File.ReadAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/DA_ACCESS_TOKEN_NEW.TXT");
                IsRun = true;
                GetSocketConnectionToken();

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
}