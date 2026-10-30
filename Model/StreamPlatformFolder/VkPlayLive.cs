using ChatBot_Sharky.Model.DonationPlatformFolder;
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
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using TwitchLib.Api.Helix.Models.Extensions.ReleasedExtensions;
using TwitchLib.PubSub.Models.Responses.Messages.AutomodCaughtMessage;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public class VkPlayLive : StreamPlatform
    {
        static VkPlayLive _vkPlayLive { get; set; }
        public static bool IsLive { get; set; }
         static string Access_Token { get; set; }
         static string Refresh_Token { get; set; }
         static long Expires_in { get; set; }

         static string Code { get; set; }
         static string Access_TokenSharky { get; set; }
         static string Refresh_TokenSharky { get; set; }
         static long Expires_inSharky { get; set; }
         static string CodeSharky { get; set; }
         static string Client_Id { get; set; } = "je279xrropqhfgxw";
         static string Secret { get; set; } = "nqWcSzxPToDDg5yulDLW4defawQog9JWo8v3aGDvx9Hn8wKQQ2DGzyNcgAUpOJT5";
         static string Redirect_Uri { get; set; } = @"http://127.0.0.1:8095/login";
        public int MessageToRepeatCount { get; set; }
        public static string _vkPlayLiveIcon { get; set; } = @"https://i.postimg.cc/GhwBVHxT/vklogo.png";
        private static HttpListener listener { get; set; }
        public static Dictionary<string, string> Emotes { get; set; } = new Dictionary<string, string>();
        public static int MessageCountToRepeat { get; set; }
        public VkPlayLive() : base()
        {
            PlatformUrl = "https://i.postimg.cc/GhwBVHxT/vklogo.png";
            StreamTags = new List<string>();
            PlatformName = "VkPlayLive";
        }

        public static VkPlayLive GetVkPlayLive()
        {
            return _vkPlayLive;
        }

        public static async Task LoadKey()
        {
            try
            {
                string filepath = @"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayLive.json";
                string jsonString = File.ReadAllText(filepath);

                JObject jsonObject = JObject.Parse(jsonString);
                Client_Id = (string)jsonObject["clientId"];
                Secret = (string)jsonObject["clientSecret"];
                Redirect_Uri = (string)jsonObject["oauthUrl"];
                Access_Token = await File.ReadAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayAccessToken.TXT");
                Expires_in = Convert.ToInt64(await File.ReadAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayExpires_in_Token.TXT"));
                Access_TokenSharky = await File.ReadAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayAccessTokenSharky.TXT");
                Expires_inSharky = Convert.ToInt64(await File.ReadAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayExpires_in_TokenSharky.TXT"));
                ChekValidToken();
            }
            catch (Exception ex)
            {
                Service.SendMessage($"ошибка {ex.Message} в методе VkPlayProvider.LoadKey");
                Service.AddCrashlog(ex);
            }
        }

        public static void VkPlayLiveStart()
        {
            Thread thread = new Thread(() =>
            {
                VkPlayLive vkPlayLive = new VkPlayLive();
                _vkPlayLive = vkPlayLive;
                StreamPlatforms.Add(_vkPlayLive);
                GetChat();
                GetStreamStat();
            });
            thread.Start();
        }

        public static async void GetStreamStat()
        {
            await Task.Run(async () => 
            {
                while (true)
                {
                    try
                    {
                        using (var client = new HttpClient())
                        {
                            string url = "https://apidev.live.vkplay.ru/v1/channel?channel_url=infantrymovie";
                            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Client_Id}:{Secret}"));
                            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
                            var content = new StringContent($"code={Code}&grant_type=authorization_code&redirect_uri={Redirect_Uri}", Encoding.UTF8, "application/json");
                            var response = await client.GetAsync(url);

                            if (!response.StatusCode.HasFlag(HttpStatusCode.OK))
                            {
                                string responseContentError = await response.Content.ReadAsStringAsync();
                                dynamic responseJson = JObject.Parse(responseContentError);
                                Service.SendMessage($"{responseJson.error}: {responseJson.error_description}");
                                continue;
                            }


                            // Получаем данные из ответа
                            string responseContent = await response.Content.ReadAsStringAsync();
                            JObject jsonObject = JObject.Parse(responseContent);
                            var streamStatus = (string)jsonObject["data"]["channel"]["status"];

                            var streamData = jsonObject["data"]["stream"];
                            string viwers = (string)streamData["counters"]["viewers"];
                            string streamCategoryName = (string)streamData["category"]["title"];

                            if (!StreamTags.Contains(streamCategoryName))
                                StreamTags.Add(streamCategoryName);

                            MainContextViewModel.VkPlayLiveStat.Viewers = viwers;
                            await MainContextViewModel.UpdateStreamViewersAsync(_vkPlayLiveIcon, Convert.ToInt32(viwers));
                            /*await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                            {
                                if (MainContextViewModel.StreamStats.Any(y => y.LogoUrl == _vkPlayLiveIcon))
                                {
                                    //уже добавлен
                                    var streamStat = MainContextViewModel.StreamStats.FirstOrDefault(y => y.LogoUrl == _vkPlayLiveIcon);
                                    if (streamStat != null)
                                    {
                                        streamStat.Viewers = viwers;
                                    }
                                }
                                else
                                {
                                    //еще не добавлен
                                    MainContextViewModel.StreamStats.Add(new StreamStatViewersVM() { LogoUrl = _vkPlayLiveIcon, Viewers = viwers });
                                }

                            });*/

                            await Server.SendMessage(viwers, "vkplay_viewers");
                        }
                    }
                    catch (HttpRequestException)
                    {
                        //
                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"Ошибка {ex.Message} в методе VkPlay.GetStreamStat");
                        Service.AddCrashlog(ex);
                    }


                    await Task.Delay(60000);
                }
            });
            

        }

        public static async void GetChat()
        {
            Service.SendMessage($"VKPLAY: Авторизован");
            await SendMessageHandler("Шарки подключился и готов к работе!", "VkPlayLive");
            try
            {
                while (true)
                {
                    try
                    {
                        
                        HttpResponseMessage? response;
                        using (var client = new HttpClient())
                        {
                            string url = "https://apidev.live.vkplay.ru/v1/chat/messages?channel_url=infantrymovie&limit=10";
                            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Client_Id}:{Secret}"));
                            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
                            var content = new StringContent($"channel_url=infantrymovie&limit=50", Encoding.UTF8, "application/json");
                            response = await client.GetAsync(url);
                        }

                        if (!response.StatusCode.HasFlag(HttpStatusCode.OK))
                        {
                            string responseContentError = await response.Content.ReadAsStringAsync();
                            dynamic responseJson = JObject.Parse(responseContentError);
                            Service.SendMessage($"{responseJson.error}: {responseJson.error_description}");
                            continue;
                        }

                        IsLive = true;
                        _vkPlayLive.IsOnline = true;
                        
                        string responseContent = await response.Content.ReadAsStringAsync();
                        JObject jsonObject = JObject.Parse(responseContent);
                        foreach (var item in jsonObject["data"]["chat_messages"])
                        {
                            try
                            {
                                int messageId = (int)item["id"];
                                var data = item["chat_messages"];

                                //проверка новое ли это сообщение
                                if (await StreamMessage.ChekNewMessageAsync(messageId.ToString()))
                                    break;


                                string nick = (string)item["author"]["nick"];
                                string userId = (string)item["author"]["id"];
                                DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds((int)item["created_at"]);
                                DateTime dateTimeMoscow = TimeZoneInfo.ConvertTimeFromUtc(dateTime, TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time"));
                                var dateTimeNow = DateTime.Now;
                                bool isModer = (bool)item["author"]["is_moderator"];
                                bool isOwner = (bool)item["author"]["is_owner"];
                                var message = GetSmileysFromStringV2(item);
                                bool isVkPlaySub = false;
                                string vkplaySubAvatar = "";
                                string subLvlName = "";
                                string ownerUrl = "";
                                string vipImg = "";
                                bool vipUser = false;
                                var avatar_url = item["author"]["avatar_url"];
                                avatar_url += "&croped=1&mh=200&mw=200";
                                List<string> _badges = new List<string>();
                                _badges.Add(_vkPlayLiveIcon);
                                try
                                {
                                    var badges = item["author"]["badges"];
                                    if (badges != null)
                                    {
                                        foreach (var badge in badges)
                                        {
                                            if(badge == null) continue;

                                            _badges.Add((string)badge["large_url"]);
                                           
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Service.SendMessage($"ошибка {ex.Message} в vkplay.GetChat при попытке получить данные из массива badges");
                                    Service.AddCrashlog(ex);
                                }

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
                                    moderatorImg = "Images/moderator.png";

                                StreamMessage newMessage = new StreamMessage();
                                newMessage.Id = messageId.ToString();
                                newMessage.DisplayName = nick;
                                newMessage.MessageText = message;
                                newMessage.PublishedAt = dateTimeMoscow.ToString("t");
                                newMessage.IsChatOwner = isOwner;
                                newMessage.IsChatModerator = isModer;
                                newMessage.IsVipUser = vipUser;
                                newMessage.Dedicated = dedicated;
                                newMessage.ImageModerator = moderatorImg;
                                newMessage.ImageVip = vipImg;
                                newMessage.ChannelId = userId;
                                newMessage.PlatformName = "VkPlayLive";
                                newMessage.VkPlaySubAvatar = vkplaySubAvatar;
                                newMessage.IsVkPlaySUb = isVkPlaySub;
                                if (avatar_url != null)
                                {
                                    newMessage.ProfileImageUrl = avatar_url.ToString();
                                    newMessage.ProfileImageUrl += "&croped=1&mh=200&mw=200";

                                }

                                if (dateTimeMoscow < StreamPlatform.StreamUpTime) { continue; }

                                if (newMessage != null && nick != "")
                                {
                                    await StreamMessage.AddStreamMessageAsync(messageId.ToString(), nick, newMessage.ProfileImageUrl, userId, isModer, isOwner, message,
                                        false, dateTimeMoscow, vipUser, moderatorImg, vipImg, dedicated, _vkPlayLiveIcon, "VkPlayLive", _badges.ToArray(), isVkPlaySub);

                                }


                                // if (newMessage.MessageText.Contains("получает награду: !upscore за 1000") && newMessage.DisplayName == "ChatBot")
                                if (newMessage.MessageText.Contains("получает награду: !upscore за 1000") && newMessage.DisplayName == "ChatBot")
                                {
                                    string[] msg = newMessage.MessageText.Split(' ');

                                    string userName = "";
                                    foreach (var word in msg)
                                    {
                                        if (word == "получает")
                                            break;

                                        userName += word + " ";

                                    }

                                    var user = await User.GetUserInNameAsync(userName.Trim());
                                    if (user != null)
                                    {
                                        await user.AddUserScoreAsync(250,"vk_trade");
                                        await _vkPlayLive.SendMessage($"@{userName.Trim()} получил 250 баллов канала.");
                                    }
                                    else
                                    {
                                        StreamMessage streamMessage = new StreamMessage(messageId.ToString(), nick, newMessage.ProfileImageUrl, userId, isModer, isOwner, message, false, dateTimeMoscow.ToString(),
                                        vipUser, moderatorImg, vipImg, dedicated, _vkPlayLiveIcon, "VkPlayLive", isVkPlaySub);
                                        await User.ChekNewUserAsync(streamMessage);

                                        var userNew = await User.GetUserInNameAsync(userName.Trim());
                                        if (userNew != null)
                                        {
                                            await userNew.AddUserScoreAsync(1000, "vk_trade");
                                            await _vkPlayLive.SendMessage($"@{userName.Trim()} получил 1000 баллов канала.");
                                        }
                                    }
                                }

                                if (newMessage.MessageText.Contains("оформил подписку") && newMessage.DisplayName == "ChatBot")
                                {
                                    string[] msg = newMessage.MessageText.Split(' ');

                                    string userName = "";
                                    foreach (var word in msg)
                                    {
                                        if (word == "оформил")
                                            break;

                                        userName += word + " ";
                                    }

                                    string subLvl = msg[msg.Length - 1];
                                    Service.SendMessage($"VkPlayLive: {userName} оформил подписку {subLvl}");
                                }    

                                if (newMessage.MessageText.Contains("начинает на вас рейд") && newMessage.DisplayName == "ChatBot")
                                {
                                    string[] msg = newMessage.MessageText.Split(' ');
                                    if (msg.Length != 8)
                                    {
                                        Service.SendMessage($"VkPlayLive: начинается рейд, но строка от бота платформы была изменена, не могу получить данные.");
                                        return;
                                    }


                                    string raiderName = msg[1];
                                    string raidCount = msg[7];
                                    if(double.TryParse(raidCount, out double result))
                                    {
                                        raidCount = result.ToString();
                                    }
                                    else
                                    {
                                        raidCount = "0";
                                    }
                                    await Voice.VoiceRunAsync($"{raiderName} начинает рейд с {raidCount} зрителей!");
                                    await StreamSupport.AddSupport(messageId.ToString(), raiderName, "VkPlayLiveRaid", $"{raiderName} приводит {raidCount} рейдеров", Convert.ToDouble(raidCount), Convert.ToDouble(raidCount), "Рейдеры", DateTime.Now, "VkPlayLive", _vkPlayLiveIcon);
                                    
                                }


                                    MessageCountToRepeat++;
                                _vkPlayLive.MessageToRepeatCount++;
                            }
                            catch (HttpRequestException)
                            {
                                //
                            }
                            catch (Exception ex)
                            {
                                Service.SendMessage($"Ошибка: {ex.Message}. В методе VkPlayLive.GetChat");
                                Service.AddCrashlog(ex);
                            }
                        }


                    } //System.Net.Http.HttpRequestException: "The SSL connection could not be established, see inner exception."
                    catch(HttpRequestException)
                    {
                        //
                    }
                    catch (Exception ex)
                    {
                        Service.SendMessage($"Ошибка {ex.Message} в методе VkPlay.GetChat");
                        Service.AddCrashlog(ex);
                        await Task.Delay(5000);
                    }

                    await Task.Delay(5000);
                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message} В методе VkPlayLive.GetChat");
                Service.AddCrashlog(ex);
            }
            

        }

        public static string GetSmileysFromStringV2(JToken? token)
        {
            string result = "";

            try
            {
                dynamic jsonData = JsonConvert.DeserializeObject(token.ToString());
                StringBuilder builder = new StringBuilder();
                foreach (var part in jsonData.parts)
                {

                    var partObject = part as JObject;

                    if (partObject != null)
                    {

                        try
                        {
                            var objectType = partObject.Properties().First().Name.ToLower();

                            switch (objectType)
                            {
                                case "mention":
                                    var mentionObj = partObject[objectType];
                                    var displayName = (string)mentionObj["nick"];
                                    builder.Append(displayName + " ");

                                    break;
                                case "text":
                                    var textObj = partObject[objectType];
                                    var content = (string)textObj["content"];
                                    content = content.Replace("\n", " ");


                                    builder.Append(content);

                                    break;
                                case "smile":
                                    var smileObj = partObject[objectType];
                                    var smileName = ":" + (string)smileObj["name"];
                                    var smileId = (string)smileObj["id"];
                                    var largeUrl = (string)smileObj["large_url"];

                                    if (!Emotes.ContainsKey(smileName))
                                    {
                                        Emotes.Add(smileName, largeUrl);
                                    }
                                    builder.Append(" " + smileName + " ");

                                    break;
                                case "link":
                                    var linkObj = partObject[objectType];
                                    string linkContent = (string)linkObj["content"];

                                    builder.Append(linkContent);
                                    break;
                                default:
                                    Console.WriteLine("Неизвестный объект");
                                    break;
                            }
                        }
                        catch (Exception)
                        {

                            continue;
                        }
                        
                    }
                }

                result = builder.ToString();
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе VkPlayProvider.GetSmileysFromStringV2");
                Service.AddCrashlog(ex);
                Service.AddJsonLog(token);
            }


            return result;
        }

        public override async Task SendMessageToReapetMessage(string message)
        {
            try
            {
                if (!IsOnline) return;

                string[] messages = message.Split(' ');
                VkPlayLiveMessage msgText = new VkPlayLiveMessage();
                VkPlayLiveMessage msgLink = new VkPlayLiveMessage();
                foreach (var item in messages)
                {
                    if (StreamPlatform.HasLink(item))
                    {
                        msgLink.Type = "link";
                        msgLink.Url += item + " ";
                    }
                    else
                    {
                        msgText.Type = "text";
                        msgText.Content += item + " ";
                    }
                }
                var url = "https://apidev.live.vkplay.ru/v1/chat/message/send?channel_url=infantrymovie";

                var parts = new List<object>();

                if (msgText.Type != null)
                {
                    var textObject = new
                    {
                        text = new
                        {
                            content = msgText.Content
                        }
                    };

                    parts.Add(textObject);
                }

                if (msgLink.Type != null)
                {
                    var linkObject = new
                    {
                        link = new
                        {
                            url = msgLink.Url,
                            content = msgLink.Url,
                        }
                    };
                    parts.Add(linkObject);
                }


                var requestData = new
                {
                    parts = parts
                };

                var json = JsonConvert.SerializeObject(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {Access_TokenSharky}");

                    var response = await client.PostAsync(url, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        Service.SendMessage("Произошла ошибка при отправке запроса.");
                    }

                }

                MessageToRepeatCount = 0;
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в методе vkplay.SendMessage");
                Service.AddCrashlog(ex);
            }
        }
        public override async Task SendMessage(string message)
        {
            try
            {
                if (!IsOnline) return;

                string[] messages = message.Split(' ');
                VkPlayLiveMessage msgText = new VkPlayLiveMessage();
                VkPlayLiveMessage msgLink = new VkPlayLiveMessage();
                foreach (var item in messages)
                {
                    if (StreamPlatform.HasLink(item))
                    {
                        msgLink.Type = "link";
                        msgLink.Url += item + " ";
                    }
                    else
                    {
                        msgText.Type = "text";
                        msgText.Content += item + " ";
                    }
                }
                var url = "https://apidev.live.vkplay.ru/v1/chat/message/send?channel_url=infantrymovie";

                var parts = new List<object>();

                if (msgText.Type != null)
                {
                    var textObject = new
                    {
                        text = new
                        {
                            content = msgText.Content
                        }
                    };

                    parts.Add(textObject);
                }

                if (msgLink.Type != null)
                {
                    var linkObject = new
                    {
                        link = new
                        {
                            url = msgLink.Url,
                            content = msgLink.Url,
                        }
                    };
                    parts.Add(linkObject);
                }


                var requestData = new
                {
                    parts = parts
                };

                var json = JsonConvert.SerializeObject(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {Access_TokenSharky}");

                    var response = await client.PostAsync(url, content);


                    if (!response.IsSuccessStatusCode)
                    {
                        Service.SendMessage($"VKPlayLive: Произошла ошибка при отправке сообщения ботом: {response.StatusCode}");
                    }

                }

                await Task.Delay(1000);
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в методе vkplay.SendMessage");
                Service.AddCrashlog(ex);
            }
        }

        public static async void GetAccess_Token()
        {
            listener = new HttpListener();
            listener.Prefixes.Add(Redirect_Uri + "/");
            listener.Start();
            string url = @$"https://auth.live.vkvideo.ru/app/oauth2/authorize?client_id={Client_Id}&redirect_uri={Redirect_Uri}&response_type=code&scope=chat:message:send&state=sharky1155";
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });

            Service.SendMessage("VkPlay: Ожидание ответа от VkPlay...");
            // Ожидание запроса от Trovo
            var context = await listener.GetContextAsync();

            // Получение параметров из строки запроса
            var query = context.Request.Url.Query.TrimStart('?');
            var parameters = System.Web.HttpUtility.ParseQueryString(query);

            // Проверка наличия code в параметрах
            if (parameters["code"] != null)
            {
                Code = parameters["code"];
                Service.SendMessage("VkPlay: Получен code");
                listener.Close();
                await ChangeCodeToAccess_Token();
            }
        }
        public static async Task ChangeCodeToAccess_Token()
        {
            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Client_Id}:{Secret}"));

            // Создание HttpClient
            using (HttpClient httpClient = new HttpClient())
            {
                // Установка заголовков
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);

                // Создание параметров для отправки в теле запроса
                var content = new StringContent($"code={Code}&grant_type=authorization_code&redirect_uri={Redirect_Uri}", Encoding.UTF8, "application/x-www-form-urlencoded");

                // Выполнение POST-запроса
                var response = await httpClient.PostAsync("https://api.live.vkplay.ru/oauth/server/token", content);
                if (response.StatusCode.HasFlag(HttpStatusCode.OK))
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    Token tok = JsonConvert.DeserializeObject<Token>(jsonContent);
                    Access_Token = tok.AccessToken;
                    Expires_in = tok.ExpiresIn;
                    Refresh_Token = tok.RefreshToken;

                    Service.SendMessage("VkPlay: Main авторизован");
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayAccessTokenMain.TXT", Access_Token);
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayRefresh_TokenMain.TXT", Refresh_Token);
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayExpires_in_TokenMain.TXT", Expires_in.ToString());
                }
                else
                {
                    Service.SendMessage("VkPlay: Main не авторизован");
                    string responseContent = await response.Content.ReadAsStringAsync();
                    dynamic responseJson = JObject.Parse(responseContent);
                    Service.SendMessage($"{responseJson.error}: {responseJson.error_description}");
                }
            }
        }
        public static async void GetAccess_TokenSharky()
        {
            listener = new HttpListener();
            listener.Prefixes.Add(Redirect_Uri + "/");
            listener.Start();
            
            string url = @$"https://auth.live.vkvideo.ru/app/oauth2/authorize?client_id={Client_Id}&redirect_uri={Redirect_Uri}&response_type=code&scope=chat:message:send&state=sharky1155";
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });

            Service.SendMessage("VkPlay: Ожидание ответа от VkPlay...");
            // Ожидание запроса от Trovo
            var context = await listener.GetContextAsync();

            // Получение параметров из строки запроса
            var query = context.Request.Url.Query.TrimStart('?');
            var parameters = System.Web.HttpUtility.ParseQueryString(query);

            // Проверка наличия code в параметрах
            if (parameters["code"] != null)
            {
                CodeSharky = parameters["code"];
                Service.SendMessage("VkPlay: Получен code");
                listener.Close();
                await ChangeCodeToAccess_TokenShakry();
            }
        }

        public static async Task RefreshAccessToken()
        {
            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Client_Id}:{Secret}"));

            // Создание HttpClient
            using (HttpClient httpClient = new HttpClient())
            {
                // Установка заголовков
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);

                // Создание параметров для отправки в теле запроса
                var content = new StringContent($"grant_type=refresh_token&refresh_toke={Access_Token}", Encoding.UTF8, "application/x-www-form-urlencoded");

                // Выполнение POST-запроса
                var response = await httpClient.PostAsync("https://api.live.vkplay.ru/oauth/server/token", content);
                if (response.StatusCode.HasFlag(HttpStatusCode.OK))
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    Token tok = JsonConvert.DeserializeObject<Token>(jsonContent);
                    Access_Token = tok.AccessToken;
                    Expires_in = tok.ExpiresIn;
                    Refresh_Token = tok.RefreshToken;

                    Service.SendMessage("VkPlay: Access_Token обновлен! для Main");
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayAccessToken.TXT", Access_Token);
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayRefresh_Token.TXT", Refresh_Token);
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayExpires_in_Token.TXT", Expires_in.ToString());
                }
                else
                {
                    Service.SendMessage("VkPlay: не получилось обновить Access_Token для Main");
                    string responseContent = await response.Content.ReadAsStringAsync();
                    dynamic responseJson = JObject.Parse(responseContent);
                    Service.SendMessage($"{responseJson.error}: {responseJson.error_description}");
                }
            }
        }

        public static async Task RefreshAccessTokenSharky()
        {
            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Client_Id}:{Secret}"));

            // Создание HttpClient
            using (HttpClient httpClient = new HttpClient())
            {
                // Установка заголовков
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);

                // Создание параметров для отправки в теле запроса
                var content = new StringContent($"grant_type=refresh_token&refresh_toke={Access_TokenSharky}", Encoding.UTF8, "application/x-www-form-urlencoded");

                // Выполнение POST-запроса
                var response = await httpClient.PostAsync("https://api.live.vkplay.ru/oauth/server/token", content);
                if (response.StatusCode.HasFlag(HttpStatusCode.OK))
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    Token tok = JsonConvert.DeserializeObject<Token>(jsonContent);
                    Access_TokenSharky = tok.AccessToken;
                    Expires_inSharky = tok.ExpiresIn;
                    Refresh_TokenSharky = tok.RefreshToken;

                    Service.SendMessage("VkPlay: Access_Token обновлен! для Sharky");
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayAccessTokenSharky.TXT", Access_TokenSharky);
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayRefresh_TokenSharky.TXT", Refresh_TokenSharky);
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayExpires_in_TokenSharky.TXT", Expires_inSharky.ToString());
                }
                else
                {
                    Service.SendMessage("VkPlay: не получилось обновить Access_Token для Sharky");
                    string responseContent = await response.Content.ReadAsStringAsync();
                    dynamic responseJson = JObject.Parse(responseContent);
                    Service.SendMessage($"{responseJson.error}: {responseJson.error_description}");
                }
            }
        }

        public static void ChekValidToken()
        {
            // Создание объекта TimeSpan на основе значения Expires_in
            TimeSpan expireTimeMain = TimeSpan.FromSeconds(Expires_in);
            TimeSpan expireTimeSharky = TimeSpan.FromSeconds(Expires_inSharky);

            // Получение текущей даты и времени
            DateTime currentTime = DateTime.Now;

            // Вычисление времени истечения токена
            DateTime expireDateTimeSharky = currentTime.Add(expireTimeSharky);

            if (DateTime.Now < expireDateTimeSharky)
            {
                //Service.SendMessage($"VkPlayLive: Токен Sharky годен до {expireDateTimeSharky}");
            }
            else
            {
                //Service.SendMessage($"VkPlayLive: Токен Sharky просрочен, нужно обновить!");
            }

            DateTime currentTime2 = DateTime.Now;
            DateTime expireDateTimeMain = currentTime2.Add(expireTimeMain);

            if (DateTime.Now < expireDateTimeMain)
            {
                //Service.SendMessage($"VkPlayLive: Токен Main годен до {expireDateTimeMain}");
            }
            else
            {
                //Service.SendMessage($"VkPlayLive: Токен Main просрочен, нужно обновить!");
            }

        }

        public static async Task ChangeCodeToAccess_TokenShakry()
        {
            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Client_Id}:{Secret}"));

            // Создание HttpClient
            using (HttpClient httpClient = new HttpClient())
            {
                // Установка заголовков
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);

                // Создание параметров для отправки в теле запроса
                var content = new StringContent($"code={CodeSharky}&grant_type=authorization_code&redirect_uri={Redirect_Uri}", Encoding.UTF8, "application/x-www-form-urlencoded");

                // Выполнение POST-запроса
                var response = await httpClient.PostAsync("https://api.live.vkplay.ru/oauth/server/token", content);
                if (response.StatusCode.HasFlag(HttpStatusCode.OK))
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    Token tok = JsonConvert.DeserializeObject<Token>(jsonContent);
                    Access_TokenSharky = tok.AccessToken;
                    Expires_inSharky = tok.ExpiresIn;
                    Refresh_TokenSharky = tok.RefreshToken;

                    Service.SendMessage("VkPlay: Sharky авторизован");
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayAccessTokenSharky.TXT", Access_TokenSharky);
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayRefresh_TokenSharky.TXT", Refresh_TokenSharky);
                    await File.WriteAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\VkPlayExpires_in_TokenSharky.TXT", Expires_inSharky.ToString());
                }
                else
                {
                    Service.SendMessage("VkPlay: Sharky не авторизован");
                    string responseContent = await response.Content.ReadAsStringAsync();
                    dynamic responseJson = JObject.Parse(responseContent);
                    Service.SendMessage($"{responseJson.error}: {responseJson.error_description}");
                }
            }
        }
        public class VkPlayLiveMessage
        {
            public string Type { get; set; }
            public string Content { get; set; }
            public int Id { get; set; }
            public string Url { get; set; }
        }
    }
}
