using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Interop;
using WebSocketSharp;
using static ChatBot_Sharky.Model.DonationPlatformFolder.DonatePay;
using static Google.Apis.Requests.BatchRequest;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ChatBot_Sharky.Model.DonationPlatformFolder
{
    
    public class DonatePay : BaseDonationPlatform
    {
        const string ApiKey = "Mjtj1gIl5OHsWS97IUlcEbV20zB5dcN8zkET6VUoBnXERpVjrQSn1tVUsI4x";
        const int UserId = 1127895;
        static string _wssToken { get; set; }
        static string _wssId { get; set; }
        public static bool IsCanseled { get; set; }
        static string _client { get; set; }
        static string _channelToken { get; set; }
        static WebSocketSharp.WebSocket _socket { get; set; }
        public static string PlatformUrl { get; set; } = @"https://i.ibb.co/ns7BwKQh/logo-new-mini.png";

        public DonatePay() : base()
        {
            Name = "DonatePay";
            PlatformLogoUrl = @"https://i.ibb.co/ns7BwKQh/logo-new-mini.png";
            PlatformUrl = PlatformLogoUrl;
        }

        public static async void Connect()
        {
            await Task.Run(async () =>
            {
                await CentrifugoConnectionAsync();
                //await GetNotifications(ApiKey, 25, null, null, null, "DESC", null, null);
                //Service.SendMessage($"DonatePay: вышел из цикла отслеживания донатов.");
            });
        }
        public static async Task GetNotifications(string accessToken, int? limit = null, int? before = null, int? after = null, int? skip = null, string order = "DESC", string type = null, string view = null)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    // Формирование URL с параметрами запроса
                    var builder = new UriBuilder("https://mobapi.donatepay.ru/api/v1/notifications");
                    var query = System.Web.HttpUtility.ParseQueryString(builder.Query);
                    query["access_token"] = accessToken;
                    if (limit.HasValue) query["limit"] = limit.Value.ToString();
                    if (before.HasValue) query["before"] = before.Value.ToString();
                    if (after.HasValue) query["after"] = after.Value.ToString();
                    if (skip.HasValue) query["skip"] = skip.Value.ToString();
                    if (!string.IsNullOrEmpty(order)) query["order"] = order;
                    if (!string.IsNullOrEmpty(type)) query["type"] = type;
                    if (!string.IsNullOrEmpty(view)) query["view"] = view;
                    builder.Query = query.ToString();

                    // Отправка запроса
                    var response = await httpClient.GetAsync(builder.Uri);
                    var content = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        // Обработка успешного ответа
                        var notificationResponse = JsonConvert.DeserializeObject<NotificationResponse>(content);
                        foreach (var notification in notificationResponse.data)
                        {
                            //Service.SendMessage($"{(notification.vars.name == null ? "Анноним" : notification.vars.name)} поддержал на сумму {notification.vars.sum} {notification.vars.currency} дата: {notification.created_at}");

                            var newDonation = new StreamSupport()
                            {
                                Id = notification.id.ToString(),
                                Name = notification.vars.name == null ? "Анноним" : notification.vars.name,
                                Message = notification.vars.comment == null ? "" : notification.vars.comment,
                                Amount = notification.vars.sum,
                                Currency = notification.vars.currency,
                                Create_At = notification.created_at,
                                Type = "donation",
                                PlatformUrl = DonatePay.PlatformUrl

                            };

                            await StreamSupport.CheckNewSupportAsync(newDonation, "basic", "DonatePay");

                        }
                    }
                    else
                    {
                        // Обработка ошибки
                        Service.SendMessage($"DonatePay: Error response {response.StatusCode.ToString()} ");
                        await Task.Delay(60000);
                    }

                }

                Service.SendMessage($"DonatePay: Завершил проверку новых донатов");



            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе DonatePay, GetNotifications");
            }
        }

        public static async Task CentrifugoConnectionAsync()
        {
            try
            {
                _wssToken = await GetTokenAsync();
                _wssId = await GetWssIdAsync();

                var ws = new WebSocketSharp.WebSocket("wss://centrifugo.donatepay.ru:443/connection/websocket");
                _socket = ws;
                ws.OnMessage += OnMessage;
                ws.OnClose += OnClose;
                ws.OnError += OnError;

                ws.OnOpen += (sender, e) =>
                {
                    string message = "{\"method\": 0, \"params\": {\"token\": \"" + _wssToken + "\", \"name\": \"cs\"}, \"id\": 1}";

                    var msg = new
                    {
                        method = 0,
                        @params = new
                        {
                            token = _wssToken,
                            name = "js"
                        },
                        id = 1
                    };
                    string openCommandJson = JsonConvert.SerializeObject(msg);

                    ws.Send(openCommandJson);


                };
                ws.OnClose += (sender, e) =>
                {
                    Service.SendMessage("DonatePay: Centrifuge connection off");
                };

                ws.Connect();

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. в методе DonatePay.CentrifugoConnectionAsync");
                Service.AddCrashlog(ex);
            }
        }

       
        static async void OnMessage(object sender, MessageEventArgs e)
        {
            try
            {
                var responseObject = JsonObject.Parse(e.Data);
                if (responseObject == null)
                    return;

                if (responseObject["result"] == null)
                {
                    return;
                }

                if (responseObject["result"]["client"] != null) // авторизация сокета
                {
                    _client = responseObject["result"]["client"].ToString();

                    var data = new
                    {
                        channels = new string[] { $"$public:{_wssId}" },
                        client = _client
                    };

                    _channelToken = await GetWssTokenAsync(JsonConvert.SerializeObject(data)); //получаем токен канала для сокета

                    var subData = new
                    {
                        method = 1,
                        @params = new
                        {
                            channel = $"$public:{_wssId}",
                            token = _channelToken

                        },
                        id = 2
                    };


                    _socket.Send(JsonConvert.SerializeObject(subData)); //подписываемся на отслеживание донатов
                    Service.SendMessage("DonatePay: wss соединение установлено.");

                }
                if (responseObject["result"]["data"] != null)
                {
                    if (responseObject["result"]["data"]["data"]["notification"] != null) // событие нового доната
                    {

                        var notification = responseObject["result"]["data"]["data"]["notification"];

                        var newDonation = new StreamSupport();
                        if (notification["id"] == null)
                        {
                            newDonation.Id = $"testId{Random.Shared.Next(0, 100000)}";
                        }
                        else
                        {
                            newDonation.Id = notification["id"].ToString();
                        }

                        if (notification["vars"]["name"] == null)
                        {
                            newDonation.Name = "Анноним";
                        }
                        else
                        {
                            newDonation.Name = notification["vars"]["name"].ToString();
                        }

                        if (notification["vars"]["comment"] == null)
                        {
                            newDonation.Message = "";
                        }
                        else
                        {
                            newDonation.Message = notification["vars"]["comment"].ToString();
                        }

                        newDonation.Amount = (double)notification["vars"]["sum"];
                        newDonation.Amount_in_user_currency = (double)notification["vars"]["sum"];


                        newDonation.Currency = notification["vars"]["currency"].ToString();
                        if (notification["created_at"] == null)
                        {
                            newDonation.Create_At = DateTime.Now;
                        }
                        else
                        {
                            newDonation.Create_At = DateTime.Parse(notification["created_at"].ToString());
                        }

                        newDonation.Type = "donation";
                        newDonation.PlatformUrl = DonatePay.PlatformUrl;

                        await StreamSupport.CheckNewSupportAsync(newDonation, "basic", "DonatePay");
                    }
                }


            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе DonatePay, DonatePay.OnMessage");
            }

        }

        
        static async void OnClose(object sender, CloseEventArgs e)
        {
            Console.WriteLine($"Соединение закрыто. Код: {e.Code}, Причина: {e.Reason}");
            Service.SendMessage($"DonatePay: Соединение закрыто. Код: {e.Code}, Причина: {e.Reason}");
            if(IsCanseled)
            {
                Connect();
            }

        }

        
        static void OnError(object sender, ErrorEventArgs e)
        {
            Console.WriteLine("Ошибка: " + e.Message);
            Service.SendMessage($"DonatePay: Ошибка {e.Message}");
        }

        static async Task<string> GetWssTokenAsync(string requestContent)
        {
            string result = string.Empty;
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var response = await httpClient.PostAsync(
                        $"https://donatepay.ru/api/v2/socket/token?access_token={ApiKey}",
                        new StringContent(requestContent, Encoding.UTF8, "application/json"));

                    string content = await response.Content.ReadAsStringAsync();
                    JObject jsonResponse = JObject.Parse(content);
                    // Service.SendMessage($"DonatePay: Получен wss токен {jsonResponse["channels"][0]["token"].ToString()}");
                    result = jsonResponse["channels"][0]["token"].ToString();

                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе DonatePay, DonatePay.GetWssTokenAsync");
            }
            return result;
        }
        static async Task<string> GetWssIdAsync()
        {
            string result = string.Empty;
            try
            {
                using (var httpClient = new HttpClient())
                {
                    string url = $"https://donatepay.ru/api/v1/user?access_token={ApiKey}";

                    var response = await httpClient.GetAsync(url);

                    string content = await response.Content.ReadAsStringAsync();
                    JObject jsonResponse = JObject.Parse(content);
                    if(jsonResponse["data"]["id"] != null)
                    {
                        result = jsonResponse["data"]["id"].ToString();
                    }

                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе DonatePay, DonatePay.GetWssIdAsync");
            }

            return result;
        }

        static async Task<string> GetTokenAsync()
        {
            string result = string.Empty;
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var requestContent = new JObject
                    {
                        { "access_token", ApiKey }
                    };

                    var response = await httpClient.PostAsync(
                        "https://donatepay.ru/api/v2/socket/token",
                        new StringContent(requestContent.ToString(), Encoding.UTF8, "application/json"));

                    string content = await response.Content.ReadAsStringAsync();
                    JObject jsonResponse = JObject.Parse(content);
                    result = jsonResponse["token"].ToString();
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе DonatePay, DonatePay.GetWssIdAsync");
            }

            return result;
        }

        public static void Stop()
        {
            _socket.Close();
            Service.SendMessage("DonatePay остановлен.");
        }

        public class Notification
        {
            public int id { get; set; }
            public string type { get; set; }
            public int view { get; set; }
            public DonatePayUser vars { get; set; }
            public DateTime created_at { get; set; }
        }

        public class DonatePayUser
        {
            public string? name { get; set; }
            public string? comment { get; set; }
            public double sum { get; set; }
            public string currency { get; set; }
        }

        public class NotificationResponse
        {
            public List<Notification> data { get; set; }
            public string? status { get; set; }
            public string message { get; set; }
        }
    }
}    


  
