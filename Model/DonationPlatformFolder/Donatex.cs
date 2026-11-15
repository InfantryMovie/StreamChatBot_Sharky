using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Net;
using Newtonsoft.Json;
using static ChatBot_Sharky.Model.StreamPlatformFolder.GoodGame;
using ChatBot_Sharky.ViewModel;
using ChatBot_Sharky.Model.SoundFolder;
using TwitchLib.Api.Helix.Models.Charity.GetCharityCampaign;

namespace ChatBot_Sharky.Model.DonationPlatformFolder
{
    public class DonatexDonateRoot
    {

        public  string Id { get; set; }
        public string UserName { get; set; }
        public string Message { get; set; }
        public string MusicLink { get; set; }
        public string Currency { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountInRub { get; set; }
        public string Timestamp { get; set; }
        public bool IsTest { get; set; }
        public string VoiceFilePath { get; set; }

    }
    public class Donatex : BaseDonationPlatform
    {
        string ExternalToken {  get; set; }
        public static bool IsStoped { get; set; }
        public static string PlatformUrl { get; set; }
        public Donatex() : base()
        {
            Name = "Donatex";
            PlatformLogoUrl = @"https://images.live.vkvideo.ru/image/9947fa20-6765-45f4-a1a4-02671655977c?change_time=1789990512&mw=640";
            PlatformUrl = PlatformLogoUrl;
            ExternalToken = File.ReadAllText("C:/Users/Damir/Documents/Project/в разработке/Keys/donatex.txt");
            IsStoped = false;
        }

        public async void Connect()
        {
            await Task.Run(async () =>
            {
                try
                {
                    Service.SendMessage($"Donatex: Подключается.");
                    string baseAddress = @$"https://donatex.gg/api/v1/donations?skip=0&take=20&token={ExternalToken}";
                    while (!IsStoped)
                    {

                        await Task.Delay(5000);
                        using (var httpClient = new HttpClient())
                        {
                            string jsonContent = string.Empty;
                            try
                            {
                                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {ExternalToken} ");

                                HttpResponseMessage donationResponse = await httpClient.GetAsync(baseAddress);
                                if (!donationResponse.StatusCode.HasFlag(HttpStatusCode.OK))
                                {
                                    Service.SendMessage($"Donatex responce status code: {donationResponse.StatusCode}");
                                    continue;
                                }

                                jsonContent = await donationResponse.Content.ReadAsStringAsync();

                            }
                            catch (Exception ex)
                            {
                                if (ex.Message.Contains("Error while copying content to a stream")) continue;

                                Service.AddCrashlog(ex);
                                continue;
                            }

                            if (string.IsNullOrEmpty(jsonContent)) continue;

                            

                            var donationsList = JsonConvert.DeserializeObject<List<DonatexDonateRoot>>(jsonContent);
                            string pathToFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo", "donatex.png");

                            foreach (var donations in donationsList)
                            {
                                DateTime utcDonationTime = DateTime.SpecifyKind(DateTime.Parse(donations.Timestamp), DateTimeKind.Utc);
                                var localTime = TimeZoneInfo.ConvertTimeFromUtc(utcDonationTime, TimeZoneInfo.Local);

                                if (await DbSqlite.ChekDonationFromIdAsnyc(donations.Id)) continue;


                                if (!string.IsNullOrEmpty(donations.MusicLink))
                                {
                                    //музыкальный донат
                                    var donate = new StreamSupport();
                                    donate.Id = donations.Id;
                                    donate.Type = "Donatex";
                                    donate.Message = donations.Message;
                                    donate.Amount = Convert.ToDouble((decimal)donations.Amount);
                                    donate.Currency = donations.Currency;
                                    donate.Create_At = localTime;
                                    donate.Name = donations.UserName;
                                    //await Service.AddJsonLog(JObject.Parse(jsonContent), "Donatex", donate.Id + donate.Name);
                                    donate.Amount_in_user_currency = Convert.ToDouble((decimal)donations.AmountInRub);
                                    donate.Type = "donation";
                                    donate.PlatformUrl = Donatex.PlatformUrl;
                                    await StreamSupport.CheckNewSupportAsync(donate, "basic", "Donatex");

                                    SettingMainContext.AddNotification(new NotificationViewModel()
                                    {
                                        TitleMsg = "Музыка",
                                        MainMsg = donations.Message + " " + donations.MusicLink,
                                    }, pathToFile);

                                }
                                else
                                {
                                    //обычный донат?
                                    var donate = new StreamSupport();
                                    donate.Id = donations.Id;
                                    donate.Type = "Donatex";
                                    donate.Message = donations.Message;
                                    donate.Amount = Convert.ToDouble((decimal)donations.Amount);
                                    donate.Currency = donations.Currency;
                                    donate.Create_At = localTime;
                                    donate.Name = donations.UserName;
                                    //await Service.AddJsonLog(JObject.Parse(jsonContent), "Donatex", donate.Id + donate.Name);
                                    donate.Amount_in_user_currency = Convert.ToDouble((decimal)donations.AmountInRub);
                                    donate.Type = "donation";
                                    donate.PlatformUrl = Donatex.PlatformUrl;
                                    await StreamSupport.CheckNewSupportAsync(donate, "basic", "Donatex");

                                    
                                    SettingMainContext.AddNotification(new NotificationViewModel()
                                    {
                                        TitleMsg = "Донат",
                                        MainMsg = donations.Message,
                                    }, pathToFile);
                                }


                                bool isScreamer = false;

                                if (donations.Amount == 666 || donations.Amount == 999) isScreamer = true;

                                if (!isScreamer)
                                {
                                    if (donations.Amount < 300)
                                    {
                                        KassaSound kassaSound = new KassaSound();
                                        await kassaSound.RunSound();
                                    }
                                    if (donations.Amount >= 300 && donations.Amount < 2500)
                                    {
                                        Donation300Sound sound300 = new Donation300Sound();
                                        await sound300.RunSound();
                                    }
                                    if (donations.Amount >= 2500 && donations.Amount < 5000)
                                    {
                                        Donation2500Sound sound2500 = new Donation2500Sound();
                                        await sound2500.RunSound();
                                    }
                                    if (donations.Amount >= 5000)
                                    {
                                        Donation5000Sound sound5000 = new Donation5000Sound();
                                        await sound5000.RunSound();
                                    }

                                    await Task.Delay(5000);



                                }
                                else
                                {
                                    /*if (donations.Amount == 666)
                                    {
                                        string folderPath = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\screamers";
                                        var mp3Files = Directory.GetFiles(folderPath, "GromkiyKrik.mp3");
                                        var randomFilePath = mp3Files[0];
                                        var fullPath = Path.GetFullPath(randomFilePath);
                                        var name = Path.GetFileName(randomFilePath);
                                        await SoundQueue.AddScreamerQueue(name, fullPath);
                                    }
                                    if (donations.Amount == 999)
                                    {
                                        string folderPath = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\screamers";
                                        var mp3Files = Directory.GetFiles(folderPath, "DemonHourse.mp3");
                                        var randomFilePath = mp3Files[0];
                                        var fullPath = Path.GetFullPath(randomFilePath);
                                        var name = Path.GetFileName(randomFilePath);
                                        await SoundQueue.AddScreamerQueue(name, fullPath);
                                    }*/
                                }


                            }

                            
                        }

                    }
                }
                catch (Exception ex)
                {
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"ошибка: {ex.Message} в методе Donatex.Connect");
                    Service.SendMessage($"Donatex: Отключен");

                }

                Service.SendMessage($"Donatex: Отключен");

            });
        }




    }
}
