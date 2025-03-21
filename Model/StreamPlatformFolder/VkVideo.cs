using ChatBot_Sharky.Model.UserFolder;
using Google.Apis.Auth.OAuth2;
using Microsoft.VisualBasic;
using NAudio.SoundFont;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using TwitchLib.Api.Core.Enums;
using TwitchLib.Api.Core.Interfaces;
using TwitchLib.Communication.Interfaces;
using WebSocketSharp;
using JsonSerializer = System.Text.Json.JsonSerializer;
using HtmlAgilityPack;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;
using System.Text.RegularExpressions;
using ChatBot_Sharky.ViewModel;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public class VkVideo : StreamPlatform
    {
        static VkVideo? _VkVideo {  get; set; } 
        string GroupId { get;set; } 
        string AccessToken { get; set; }
        string Version { get; set; }
        long VideoId { get; set; }
        long Owner_id { get; set; }
        public static string VideoUrl { get; set; }
        CancellationTokenSource Cts { get; set; }
        public static string CommunitiesName { get;  set; }
        public VkVideo() 
        {
            PlatformUrl = "https://i.postimg.cc/rsFvFx4F/vkvideologo.png";
            StreamTags = new List<string>();
            PlatformName = "vkvideo";
            Version = "5.199";
            CommunitiesName = string.IsNullOrEmpty(CommunitiesName) ? "sharkytestpub" : CommunitiesName;
            _VkVideo = this;

            if (!StreamPlatform.StreamPlatforms.Contains(this))
            {
                StreamPlatform.StreamPlatforms.Add(this);

            }
        }

        public static VkVideo? GetVkVideo()
        {
            return _VkVideo;
        }

        public async void Run()
        {
            Cts = new CancellationTokenSource();
            try
            {
                Service.SendMessage("VkVideo: Подключаюсь...");
                await Task.Run(async () => 
                {
                    await Task.Run(() => LoadConfig(CommunitiesName));
                    ConnectToLongPoll(Cts.Token);

                }, Cts.Token);

            }
            catch (OperationCanceledException)
            {

                Console.WriteLine("Запуск ConnectToLongPoll был отменён.");
            }
        }

        public void Stop()
        {
            Cts.Cancel();
            IsOnline = false;

            VkVideo vk = new VkVideo();
            vk.Run();
        }

        async void GetViewersCount()
        {
            try
            {
                await Task.Run(async () =>
                {
                    try
                    {
                        while (!Cts.IsCancellationRequested)
                        {

                            //var url = "https://vk.com/video-226967163_456239019";


                            HtmlWeb web = new HtmlWeb();
                            web.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.82 Safari/537.36";
                            HtmlDocument doc = web.Load(VideoUrl);

                            string html = doc.DocumentNode.OuterHtml;
                            string pattern = "onclick=\\\\\"VideoLive.showLiveSpectatorsBox\\(\\)\\\\\">(\\d+) [^<]*<\\\\/span>";

                            MatchCollection matches = Regex.Matches(html, pattern, RegexOptions.Singleline);

                            if (matches.Count > 0)
                            {
                                foreach (Match match in matches)
                                {
                                    string viewersCount = match.Groups[1].Value; // Извлекаем число зрителей
                                    MainContextViewModel.VkVideoStat.Viewers = viewersCount;
                                    await MainContextViewModel.UpdateStreamViewersAsync(PlatformUrl, Convert.ToInt32(viewersCount));
                                    /*await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                                    {
                                        if (MainContextViewModel.StreamStats.Any(y => y.LogoUrl == PlatformUrl))
                                        {
                                            //уже добавлен
                                            var streamStat = MainContextViewModel.StreamStats.FirstOrDefault(y => y.LogoUrl == PlatformUrl);
                                            if (streamStat != null)
                                            {
                                                streamStat.Viewers = viewersCount;
                                            }
                                        }
                                        else
                                        {
                                            //еще не добавлен
                                            MainContextViewModel.StreamStats.Add(new StreamStatViewersVM() { LogoUrl = PlatformUrl, Viewers = viewersCount });
                                        }

                                    });*/

                                }
                            }


                            await Task.Delay(30000);
                        }

                    }
                    catch (OperationCanceledException)
                    {
                        //
                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"Ошибка: {ex.Message} в методе VkVideo.GetViewersCount");
                        Service.AddCrashlog(ex);
                    }
                }, Cts.Token);
            }
            catch (OperationCanceledException)
            {
                //
            }
        }

        async void ConnectToLongPoll(CancellationToken cancellationToken)
        {
            try
            {
                string? key, server, ts;
                int? failed;

                using (var client = new HttpClient()) 
                {
                    string response = await client.GetStringAsync($"https://api.vk.com/method/groups.getLongPollServer?access_token={AccessToken}&group_id={GroupId}&v={Version}");
                    if (response == null) 
                    {
                        Service.SendMessage("VkVideo: При первичном запросе на подключение к Long Poll запрос был null");
                        return; 
                    }

                    JObject jObject = JObject.Parse(response);
                    key = (string)jObject["response"]["key"];
                    server = (string)jObject["response"]["server"];
                    ts = (string)jObject["response"]["ts"];

                    Service.SendMessage("VkVideo: Подключился.");
                    IsOnline = true;
                    GetViewersCount();

                    while (!cancellationToken.IsCancellationRequested)
                    {
                        string longPollResponse = await client.GetStringAsync($"{server}?act=a_check&key={key}&ts={ts}&wait=25");
                        JObject longPollObject = JObject.Parse(longPollResponse);

                        if (longPollObject == null) continue;

                        var vkChat = JsonSerializer.Deserialize<VkVideoChatroot>(longPollObject.ToString());
                        if(vkChat == null) continue;

                        if (vkChat.Ts == null && vkChat.Failed == null)
                        {
                            //на случай если придет пустой объект {}t
                            continue;
                        }

                        ts = vkChat.Ts;
                        failed = vkChat.Failed;

                        if(failed != null)
                        {
                            if(failed == 1)
                            {
                                ts = vkChat.Ts;
                                continue;
                            }
                            else
                            {
                                Stop();
                            }
                        }

                        

                        if(vkChat.Updates == null ||  vkChat.Updates.Count == 0) continue;

                        foreach( var update in vkChat.Updates ) 
                        {
                            if (update.Type == "video_comment_new")
                            {
                                long senderId = update.Object.FromId;
                                string msg = update.Object.Text;
                                msg = ReplaceUserMentions(msg);

                                if (VideoId == 0)
                                {
                                    VideoId = update.Object.VideoId;
                                }

                                // Запрос к API VK для получения информации о пользователе
                                string userInfoResponse = await client.GetStringAsync($"https://api.vk.com/method/users.get?user_ids={senderId}&fields=photo_50,first_name,last_name&access_token={AccessToken}&v={Version}");

                                if (userInfoResponse == null) return; 

                                JObject userInfoObject = JObject.Parse(userInfoResponse);
                                JToken user = userInfoObject["response"]?[0]; // Предполагаем, что ответ содержит данные хотя бы об одном пользователе

                                if (user == null) return; 

                               
                                string firstName = (string)user["first_name"];
                                string lastName = (string)user["last_name"];
                                string photoUrl = (string)user["photo_50"];

                                var dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(update.Object.Date);
                                var messageDateTimeUtc = dateTimeOffset.UtcDateTime;
                                var moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");
                                var messageDateTimeMoscow = TimeZoneInfo.ConvertTimeFromUtc(messageDateTimeUtc, moscowTimeZone);

                                bool isVip = await VipUser.ChekContainsUser(senderId.ToString());
                                string[] dedicatedNames = { "дамир", "борода", "инфантри", "инфантримуви", "инфантримен", "damir", "boroda" };
                                string[] msgs = msg.Split(' ');
                                bool isDedicated = msgs.Any(m => dedicatedNames.Any(d => d.Equals(m, StringComparison.OrdinalIgnoreCase)));

                                string[] badges = { PlatformUrl };


                                await StreamMessage.AddStreamMessageAsync(update.EventId, firstName +" "+ lastName, photoUrl, senderId.ToString(), false, false, msg,
                                    false, messageDateTimeMoscow, isVip, @"https://i.ibb.co/bLMhsXy/32-OAq-R1a-M4-I.jpg", "", isDedicated, PlatformUrl, "vkvideo", badges, false);

                                Service.AddJsonLog(longPollObject, "VkVideo", "");
                            }
                            else
                            {
                                Service.AddJsonLog(longPollObject, "VkVideo", "");
                            }
                        }

                    }

                    Service.SendMessage("VkVideo: Отключился.");
                }

            }
            catch (OperationCanceledException)
            {
                Service.SendMessage("VkVideo: поток с long poll закрыт");
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в VkVideo.ConnectToLongPoll");
                Service.AddCrashlog(ex);
            }
        }

        string ReplaceUserMentions(string input)
        {
            string pattern = @"\[(club|id)\d+\|@?([\w\s]+)\]";
            return Regex.Replace(input, pattern, m => m.Groups[2].Value);
        }


        public void LoadConfig(string communityName)
        {
            try
            {
                string path = "./VkVideoKey.json";
                string jsonString = File.ReadAllText(path);

                
                var configRoot = JsonSerializer.Deserialize<VkConfigRoot>(jsonString);

                if (configRoot != null && configRoot.Communities.ContainsKey(communityName))
                {
                    var communityConfig = configRoot.Communities[communityName];
                    
                    GroupId = communityConfig.GroupId;
                    AccessToken = communityConfig.AccessToken;

                    
                    if (configRoot.LastUsed != communityName)
                    {
                        UpdateLastUsedCommunity(communityName, configRoot, path);
                    }
                }
                else
                {
                   
                    Service.SendMessage($"VkVideo: При попытки получить конфиг от {communityName}, не было найдено сообщество с таким названием.");
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message} в методе VkVideo.LoadConfig");
            }
        }


        void UpdateLastUsedCommunity(string communityName, VkConfigRoot configRoot, string path)
        {
            try
            {
                configRoot.LastUsed = communityName;

                // Сериализация обновлённого объекта обратно в строку JSON
                string updatedJsonString = JsonSerializer.Serialize(configRoot, new JsonSerializerOptions { WriteIndented = true });

                // Запись обновлённой строки JSON обратно в файл
                File.WriteAllText(path, updatedJsonString);
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message} при обновлении lastUsed в VkVideo.UpdateLastUsedCommunity");
            }
        }

        async Task<string> VkApiCallAsync(string method, Dictionary<string, string> paramsDict)
        {
            paramsDict["access_token"] = AccessToken;
            paramsDict["v"] = Version;

            var queryString = HttpUtility.ParseQueryString(string.Empty);
            foreach (var param in paramsDict)
            {
                queryString[param.Key] = param.Value;
            }

            string url = $"https://api.vk.com/method/{method}?{queryString}";

            using (var client = new HttpClient())
            {
                var response = await client.GetStringAsync(url);
                return response;
            }
        }

        public async Task AddVideoComment(string message)
        {
            var paramsDict = new Dictionary<string, string>
            {
                { "video_id", VideoId.ToString() },
                { "owner_id", "-654321" },
                { "message", message }
            };

            await VkApiCallAsync("video.createComment", paramsDict);
        }


        public override async Task SendMessage(string msg)
        {
            var paramsDict = new Dictionary<string, string>
            {
                { "peer_id", VideoId.ToString() },
                { "message", msg },
                { "random_id", Guid.NewGuid().GetHashCode().ToString() } 
            };

            paramsDict.Add("attachment", "");

           // await VkApiCallAsync("messages.send", paramsDict);
 
        }

        public override async Task SendMessageToReapetMessage(string sendMessage)
        {
            //
        }

        public class VkVideoConfig
        {
            [JsonPropertyName("groupId")]
            public string GroupId { get; set; }

            [JsonPropertyName("accessToken")]
            public string AccessToken { get; set; }
        }

        public class VkConfigRoot
        {
            [JsonPropertyName("communities")]
            public Dictionary<string, VkVideoConfig> Communities { get; set; }

            [JsonPropertyName("lastUsed")]
            public string LastUsed { get; set; }
        }

       

        public class VkVideoChatroot
        {
            [JsonPropertyName("ts")]
            public string? Ts { get; set; }

            [JsonPropertyName("failed")]
            public int? Failed { get; set; }

            [JsonPropertyName("updates")]
            public List<Update> Updates { get; set; }
        }

        public class Update
        {
            [JsonPropertyName("group_id")]
            public long GroupId { get; set; }

            [JsonPropertyName("type")]
            public string Type { get; set; }

            [JsonPropertyName("event_id")]
            public string EventId { get; set; }

            [JsonPropertyName("v")]
            public string V { get; set; }

            [JsonPropertyName("object")]
            public VideoComment Object { get; set; }
        }

        public class VideoComment
        {
            [JsonPropertyName("id")]
            public long Id { get; set; }

            [JsonPropertyName("from_id")]
            public long FromId { get; set; }

            [JsonPropertyName("date")]
            public long Date { get; set; }

            [JsonPropertyName("text")]
            public string Text { get; set; }

            [JsonPropertyName("video_owner_id")]
            public long VideoOwnerId { get; set; }

            [JsonPropertyName("can_delete")]
            public int CanDelete { get; set; }

            [JsonPropertyName("video_id")]
            public long VideoId { get; set; }
        }
    }

    


}





