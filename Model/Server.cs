using ChatBot_Sharky.Model.CommandsFolder;
using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.FundRaisingFolder;
using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Interop;

namespace ChatBot_Sharky.Model
{
    public class Server
    {
        private const int Port = 7474;
        private static WebSocket socket;
        private static List<WebSocket> webSockets = new List<WebSocket>();
        readonly static SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);

        public void Start()
        {
            Thread thread = new Thread(async () =>
            {
                var listener = new HttpListener();

                try
                {
                    listener.Prefixes.Add($"http://localhost:{Port}/");
                    listener.Start();
                    Console.WriteLine("Сервер запущен на порту " + Port);

                    while (listener != null)
                    {
                        var context = await listener.GetContextAsync();
                        if (context.Request.IsWebSocketRequest)
                        {
                            var webSocketContext = await context.AcceptWebSocketAsync(null);
                            socket = webSocketContext.WebSocket;
                            webSockets.Add(socket);

                            HandleWebSocket(socket);
                        }
                        else
                        {
                            context.Response.StatusCode = 400;
                            context.Response.Close();
                        }

                        await Task.Delay(1000);
                    }

                }
                catch (Exception ex)
                {
                    try
                    {
                        // обработка ошибки, например, закрытие соединения
                        await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Connection closed due to error", CancellationToken.None);
                        webSockets.Remove(socket);

                    }
                    catch (Exception ex2)
                    {

                        Service.SendMessage($"Ошибка {ex2} в Server.Start в первом try/catch");
                    }
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"Server: socket connection lost: {ex.Message} в Server.Start"); ;
                }

                Service.SendMessage("Сервер больше не сервер, перезапускай ботаика !");
            });

            thread.Start();
        }

        private async Task HandleWebSocket(WebSocket webSocket)
        {
            var buffer = new byte[1024];
            while (webSocket.State == WebSocketState.Open)
            {
                try
                {
                    var receiveResult = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                    if (receiveResult.MessageType == WebSocketMessageType.Text)
                    {
                        var request = Encoding.UTF8.GetString(buffer, 0, receiveResult.Count);

                        // Определение типа сообщения и выполнение соответствующего действия
                        if (request == "chat_connect")
                        {
                          //Service.SendMessage($"Server chat: получено сообщение от клиента: {request}");
                            string[] response = { "connection successful" };
                            string jsonResponse = JsonConvert.SerializeObject(response);
                            var responseBytes = Encoding.UTF8.GetBytes(jsonResponse);
                            await webSocket.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, true, CancellationToken.None);


                        }
                        if (request == "chin_chin")
                        {
                         // Service.SendMessage($"Server chat: получено сообщение от клиента: {request}");
                            string[] response = { "connection successful" };
                            string jsonResponse = JsonConvert.SerializeObject(response);
                            var responseBytes = Encoding.UTF8.GetBytes(jsonResponse);
                            await webSocket.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, true, CancellationToken.None);
                        }
                        if (request == "minecraft_command")
                        {
                         // Service.SendMessage($"Server chat: получено сообщение от клиента: {request}");
                            string[] response = { "connection successful" };
                            string jsonResponse = JsonConvert.SerializeObject(response);
                            var responseBytes = Encoding.UTF8.GetBytes(jsonResponse);
                            await webSocket.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, true, CancellationToken.None);
                            SendMessageMinecraftCommandList(MinecraftCommand.minecraftCommands, "minecraft_command", MinecraftCommand.DeadCountChangeIndex);
                        }
                        if (request == "vintagestory_command")
                        {
                            // Service.SendMessage($"Server chat: получено сообщение от клиента: {request}");
                            string[] response = { "connection successful" };
                            string jsonResponse = JsonConvert.SerializeObject(response);
                            var responseBytes = Encoding.UTF8.GetBytes(jsonResponse);
                            await webSocket.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, true, CancellationToken.None);
                            SendMessageVintageStoryCommandList(VintageStoryCommand.VintageStoryCommands, "vintagestory_command", VintageStoryCommand.DeadCountChangeIndex);
                        }
                        if (request == "vintagestory_groupmonster")
                        {
                            // Service.SendMessage($"Server chat: получено сообщение от клиента: {request}");
                            string[] response = { "connection successful" };
                            string jsonResponse = JsonConvert.SerializeObject(response);
                            var responseBytes = Encoding.UTF8.GetBytes(jsonResponse);
                            await webSocket.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, true, CancellationToken.None);
                            SendMessageVintageStoryGroupMonsterList(VintageStoryGroupMonster.Monsters);
                        }
                        if (request == "stream_viewers")
                        {
                          //Service.SendMessage($"Server chat: получено сообщение от клиента: {request}");
                            string[] response = { "connection successful" };
                            string jsonResponse = JsonConvert.SerializeObject(response);
                            var responseBytes = Encoding.UTF8.GetBytes(jsonResponse);
                            await webSocket.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                        }
                        if (request == "pochta")
                        {
                         // Service.SendMessage($"Server chat: получено сообщение от клиента: {request}");
                            string[] response = { "connection successful" };
                            string jsonResponse = JsonConvert.SerializeObject(response);
                            var responseBytes = Encoding.UTF8.GetBytes(jsonResponse);
                            await webSocket.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                        }
                        if (request == "donation" || request == "sub" || request == "giftsub"|| request == "raid")
                        {
                            string[] response = { "connection successful" };
                            string jsonResponse = JsonConvert.SerializeObject(response);
                            var responseBytes = Encoding.UTF8.GetBytes(jsonResponse);
                            await webSocket.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                        }
                        if (request == "donationprogressbar")
                        {
                            // Service.SendMessage($"Server chat: получено сообщение от клиента: {request}");
                            string[] response = { "connection successful" };
                            string jsonResponse = JsonConvert.SerializeObject(response);
                            var responseBytes = Encoding.UTF8.GetBytes(jsonResponse);
                            await webSocket.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, true, CancellationToken.None);
                            await BaseFundRaising.GetDonation();
                        }
                        if (request != "stream_viewers" && request != "minecraft_command" && request != "chin_chin" && request != "chat_connect" && request != "pochta")
                        {
                         // Service.SendMessage($"Server chat: получено сообщение от клиента: {request}");
                        }
                        if (request == "shaihulud_spays_spawn")
                        {
                            ElexirSound elexirSound = new ElexirSound();
                            await elexirSound.RunSound();

                        }
                        if (request.TrimStart().StartsWith("{"))
                        {
                            try
                            {
                                var packet = Newtonsoft.Json.Linq.JObject.Parse(request);

                                if (string.Equals(
                                    (string?)packet["Type"],
                                    "shaihulud_spays_harvested",
                                    StringComparison.OrdinalIgnoreCase))
                                {
                                    string username = (string?)packet["Message"]?["username"] ?? "";
                                    int spayscount = (int?)packet["Message"]?["spayscount"] ?? 0;
                                    string userId = packet["Message"]?["userId"]?.ToString() ?? "";
                                    string platformName = (string?)packet["Message"]?["platformName"] ?? "";

                                    if (!string.IsNullOrWhiteSpace(username) &&
                                        spayscount > 0)
                                    {
                                        var user = await User.GetUserAsync(userId);
                                        if(user == null)
                                        {
                                            Service.SendMessage($"Не смог найти пользователя с ником {username} и id {userId}, чтобы начислить 500 баллов за спайс");
                                        }
                                        else
                                        {
                                            await user.AddUserScoreAsync(500, "spays");
                                            //await Voice.VoiceRunAsync($"{username} успешно собрал спайс!");
                                            Service.SendMessage($"{username}, успешно собрал спайс! Баллов теперь: {user.Score}");
                                            await StreamPlatform.SendMessageHandler($"{username}, успешно собрал спайс! Баллов теперь: {user.Score}",platformName);
                                        }

                                        HarvestSpaysCommand.ResetCooldownByUsername(username);
                                    }
                                }
                            }
                            catch (Newtonsoft.Json.JsonException ex)
                            {
                                Service.SendMessage($"При попытке обработать json с типом shaihulud_spays_harvested произошла ошибка: {ex.Message}");
                                Service.AddCrashlog(ex);
                            }
                        }

                        if (request == "shaihulud_connect")
                        {
                            var state = await ShaihuludStateStore.GetSnapshotAsync();
                            var packet = new { Type = "shaihulud_state", Message = state };
                            var bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(packet));

                            // Твой общий семафор на операции SendAsync для одного и того же сокета.
                            await semaphoreSlim.WaitAsync();
                            try
                            {
                                if (webSocket.State == WebSocketState.Open)
                                {
                                    await webSocket.SendAsync(new ArraySegment<byte>(bytes),
                                        WebSocketMessageType.Text, true, CancellationToken.None);
                                }
                            }
                            finally { semaphoreSlim.Release(); }

                            
                        }

                        Array.Clear(buffer, 0, buffer.Length);
                    }
                }
                catch (Exception ex)
                {
                    // обработка ошибки, например, закрытие соединения
                    await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Connection closed due to error", CancellationToken.None);
                    webSockets.Remove(webSocket);
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"Server chat: socket connection lost: {ex.Message}");

                }
            }

            await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Connection closed by client", CancellationToken.None);
            
        }

        public static async void SendMessageVintageStoryGroupMonster(VintageStoryGroupMonster monster, string type, int timerIndex)
        {
            await semaphoreSlim.WaitAsync();
            try
            {
                if (webSockets.Count == 0)
                    return;

                foreach (var _socket in webSockets)
                {
                    if (_socket == null || _socket.State != WebSocketState.Open)
                        continue;

                    // Создаем объект, который будет содержать и HtmlStreamMessage, и Type
                    var combinedObject = new
                    {
                        Type = type,
                        GroupMonster = monster,
                        Timer = timerIndex

                    };

                    // Сериализуем комбинированный объект в строку
                    string combinedJson = JsonConvert.SerializeObject(combinedObject);
                    var messageBytes = Encoding.UTF8.GetBytes(combinedJson);

                    await _socket.SendAsync(new ArraySegment<byte>(messageBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                }


            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Server chat: ошибка в методе Server.SendMessageVintageStoryGroupMonster {ex.Message}");

            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        public static async void SendMessageMinecraftGroupMonster(MinecraftGroupMonster monster, string type, int timerIndex)
        {
            await semaphoreSlim.WaitAsync();
            try
            {
                if (webSockets.Count == 0)
                    return;

                foreach (var _socket in webSockets)
                {
                    if (_socket == null || _socket.State != WebSocketState.Open)
                        continue;

                    // Создаем объект, который будет содержать и HtmlStreamMessage, и Type
                    var combinedObject = new
                    {
                        Type = type,
                        GroupMonster = monster,
                        Timer = timerIndex

                    };

                    // Сериализуем комбинированный объект в строку
                    string combinedJson = JsonConvert.SerializeObject(combinedObject);
                    var messageBytes = Encoding.UTF8.GetBytes(combinedJson);

                    await _socket.SendAsync(new ArraySegment<byte>(messageBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                }


            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Server chat: ошибка в методе Server.SendMessageMinecraftGroupMonster {ex.Message}");

            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        public static async void SendMessageVintageStoryGroupMonsterList(List<VintageStoryGroupMonster> monsters)
        {
            await semaphoreSlim.WaitAsync();
            try
            {
                if (webSockets.Count == 0)
                    return;

                foreach (var _socket in webSockets)
                {
                    if (_socket == null || _socket.State != WebSocketState.Open)
                        continue;

                    // Создаем объект, который будет содержать и HtmlStreamMessage, и Type
                    var combinedObject = new
                    {
                        Type = "vintagestory_groupmonster_select",
                        GroupMonster = await VintageStoryGroupMonster.GetReadyToSpawnGroupMonster(),
                        Timer = 0

                    };

                    // Сериализуем комбинированный объект в строку
                    string combinedJson = JsonConvert.SerializeObject(combinedObject);
                    var messageBytes = Encoding.UTF8.GetBytes(combinedJson);

                    await _socket.SendAsync(new ArraySegment<byte>(messageBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                }


            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Server chat: ошибка в методе Server.SendMessageVintageStoryGroupMonsterList {ex.Message}");

            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        public static async Task SendMessage(object message, string type)
        {
            await semaphoreSlim.WaitAsync();
            try
            {
                if (webSockets.Count == 0)
                    return;

                foreach (var _socket in webSockets)
                {
                    if (_socket == null || _socket.State != WebSocketState.Open)
                        continue;

                    // Создаем объект, который будет содержать и HtmlStreamMessage, и Type
                    var combinedObject = new
                    {
                        Message = message,
                        Type = type
                    };

                    // Сериализуем комбинированный объект в строку
                    string combinedJson = JsonConvert.SerializeObject(combinedObject);
                    var messageBytes = Encoding.UTF8.GetBytes(combinedJson);

                    await _socket.SendAsync(new ArraySegment<byte>(messageBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                }


            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Server chat: ошибка в методе Server.SendMessage {ex.Message}");

            }
            finally { semaphoreSlim.Release(); }
        }

        public static async Task SendDonationMsg(StreamSupport? donation)
        {
            if (donation == null) return;

            ShaihuludDonationEvent shaiEvent =
                await ShaihuludStateStore.AddDonationAsync(donation);

            if (shaiEvent != null)
                await Server.SendMessage(shaiEvent, "shaihulud_donation");
            await semaphoreSlim.WaitAsync();

            try
            {
                if (webSockets.Count == 0) return;
                    
                if (donation == null) return;

                foreach (var _socket in webSockets)
                {
                    if (_socket == null || _socket.State != WebSocketState.Open)
                        continue;

                    var combinedObject = new
                    {
                        Donation = donation,
                        Type = donation.Type.ToLower()
                    };

                    string combinedJson = JsonConvert.SerializeObject(combinedObject);
                    var messageBytes = Encoding.UTF8.GetBytes(combinedJson);

                    await _socket.SendAsync(new ArraySegment<byte>(messageBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                }


            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Server chat: ошибка в методе Server.SendDonationMsg {ex.Message}");

            }
            finally {
                semaphoreSlim.Release(); 
            }
        }

        public static async Task SendDonateProgressBarMsg(BaseFundRaising progress)
        {
            await semaphoreSlim.WaitAsync();
            try
            {
                if (webSockets.Count == 0) return;

                if (progress == null) return;

                foreach (var _socket in webSockets)
                {
                    if (_socket == null || _socket.State != WebSocketState.Open)
                        continue;

                    var combinedObject = new
                    {
                        ProgressBar = progress,
                        Type = "donationprogressbar"
                    };

                    string combinedJson = JsonConvert.SerializeObject(combinedObject);
                    var messageBytes = Encoding.UTF8.GetBytes(combinedJson);

                    await _socket.SendAsync(new ArraySegment<byte>(messageBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                }


            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Server chat: ошибка в методе Server.SendDonateProgressBarMsg {ex.Message}");

            }
            finally { semaphoreSlim.Release(); }
        }

        public static async Task SendMessageMinecraftCommandList(List<MinecraftCommand> commands, string type, int neededDeadForNewCommand)
        {
            await semaphoreSlim.WaitAsync();
            try
            {
                if (webSockets.Count == 0)
                    return;

                foreach (var _socket in webSockets)
                {
                    if (_socket == null || _socket.State != WebSocketState.Open)
                        continue;

                    // Создаем объект, который будет содержать и HtmlStreamMessage, и Type
                    var combinedObject = new
                    {
                        Commands = commands,
                        Type = type
                    };

                    // Сериализуем комбинированный объект в строку
                    string combinedJson = JsonConvert.SerializeObject(combinedObject);
                    var messageBytes = Encoding.UTF8.GetBytes(combinedJson);

                    await _socket.SendAsync(new ArraySegment<byte>(messageBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                }


            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Server chat: ошибка в методе SendMessageMinecraftCommandList {ex.Message}");

            }
            finally { semaphoreSlim.Release(); }
        }

        public static async Task SendMessageVintageStoryCommandList(List<VintageStoryCommand> commands, string type, int deathCoolDown)
        {
            await semaphoreSlim.WaitAsync();
            try
            {
                if (webSockets.Count == 0)
                    return;

                foreach (var _socket in webSockets)
                {
                    if (_socket == null || _socket.State != WebSocketState.Open)
                        continue;

                    // Создаем объект, который будет содержать и HtmlStreamMessage, и Type
                    var combinedObject = new
                    {
                        Type = type,
                        DeathCoolDown = deathCoolDown,
                        Commands = commands,
                        
                    };

                    // Сериализуем комбинированный объект в строку
                    string combinedJson = JsonConvert.SerializeObject(combinedObject);
                    var messageBytes = Encoding.UTF8.GetBytes(combinedJson);

                    await _socket.SendAsync(new ArraySegment<byte>(messageBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                }


            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Server chat: ошибка в методе SendMessageVintageStoryCommandList {ex.Message}");

            }
            finally
            {
                semaphoreSlim.Release();
            }
        }
    }
}
