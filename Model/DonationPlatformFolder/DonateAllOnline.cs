using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ChatBot_Sharky.Model.UserFolder;
using SQLitePCL;
using ChatBot_Sharky.Model.StreamPlatformFolder;

namespace ChatBot_Sharky.Model.DonationPlatformFolder
{
    public class DonateAllOnline
    {
        string Login { get; set; } = "infantrymovie";
        string Password { get; set; }
        static string AccessToken { get; set; }
        static string RefreshToken { get; set; }
        static DateTime LocalTime { get; set; }
        public static async Task LoadKey()
        {
            AccessToken = await File.ReadAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/donateAllOnlineAccessToken.TXT");
            RefreshToken = await File.ReadAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/donateAllOnlineRefreshToken.TXT");
        }
        public async Task RefreshAccessToken()
        {
            try
            {
                RefreshToken = await File.ReadAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/donateAllOnlineRefreshToken.TXT");
                string url = "https://www.donateall.online/public/api/v1/refresh";
                var jsonBodyObject = new
                {
                    refresh_token = RefreshToken
                };
                string jsonBody = JsonConvert.SerializeObject(jsonBodyObject);

                // Создание объекта запроса
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";

                // Запись данных в тело запроса
                using (Stream streamWriter = await request.GetRequestStreamAsync())
                {
                    byte[] requestBody = Encoding.UTF8.GetBytes(jsonBody);
                    streamWriter.Write(requestBody, 0, requestBody.Length);
                }

                // Отправка запроса и получение ответа
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    using (Stream streamReader = response.GetResponseStream())
                    {
                        StreamReader reader = new StreamReader(streamReader);
                        string responseJson = reader.ReadToEnd();

                        // Парсинг JSON ответа
                        JObject jsonResponse = JObject.Parse(responseJson);

                        AccessToken = (string)jsonResponse["access_token"];

                        await File.WriteAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/donateAllOnlineAccessToken.TXT", AccessToken);

                        Service.SendMessage($"DonationAllOnline: AccessToken обновлен.");

                    }
                }


            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе DonateAllOnline.RefreshAccessToken");
                Service.AddCrashlog(ex);
            }
        }

        public async Task Auth()
        {
            try
            {
                Password = await File.ReadAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/donateallonlinePassword.TXT");
                string url = "https://www.donateall.online/public/api/v1/authenticate";
                var jsonBodyObject = new
                {
                    username = Login,
                    password = Password
                };

                string jsonBody = JsonConvert.SerializeObject(jsonBodyObject);

                // Создание объекта запроса
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";

                // Запись данных в тело запроса
                using (Stream streamWriter = await request.GetRequestStreamAsync())
                {
                    byte[] requestBody = Encoding.UTF8.GetBytes(jsonBody);
                    streamWriter.Write(requestBody, 0, requestBody.Length);
                }

                // Отправка запроса и получение ответа
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    using (Stream streamReader = response.GetResponseStream())
                    {
                        StreamReader reader = new StreamReader(streamReader);
                        string responseJson = reader.ReadToEnd();

                        // Парсинг JSON ответа
                        JObject jsonResponse = JObject.Parse(responseJson);

                        RefreshToken = (string)jsonResponse["refresh_token"];
                        AccessToken = (string)jsonResponse["access_token"];

                        await File.WriteAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/donateAllOnlineRefreshToken.TXT", RefreshToken);
                        await File.WriteAllTextAsync("C:/Users/Дамир/Documents/Project/в разработке/Keys/donateAllOnlineAccessToken.TXT", AccessToken);

                        Service.SendMessage($"DonationAllOnline: AccessToken и RefreshToken обновлены.");

                    }
                }

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе DonateAllOnline.Auth");
                Service.AddCrashlog(ex);
            }
        }

        public void GetSongQueue()
        {
            Thread thread = new Thread(async () =>
            {
                DonateAllOnlineSong nowPlaying = new DonateAllOnlineSong();
                while (true)
                {

                    try
                    {
                        await Task.Delay(5000);

                        using (HttpClient client = new HttpClient())
                        {
                            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://www.donateall.online/public/api/v1/songs/queue");
                            request.Headers.Add("api_token", AccessToken);
                            HttpResponseMessage response = await client.SendAsync(request);
                            if (response.StatusCode == HttpStatusCode.NoContent)
                            {
                                //нет очереди
                            }
                            if (!response.IsSuccessStatusCode)
                            {
                                return;
                            }

                            string responseBody = await response.Content.ReadAsStringAsync();

                            DonateAllOnline donateAllOnline = new DonateAllOnline();
                            var firstSong = await donateAllOnline.GetSongNowPlaying();
                            List<DonateAllOnlineSong> songs = Newtonsoft.Json.JsonConvert.DeserializeObject<List<DonateAllOnlineSong>>(responseBody);
                            var youTube = YouTube.GetYouTube();
                            var trovo = Trovo.GetTrovo();
                            if (firstSong.id != 0)
                            {
                                if (nowPlaying.id != firstSong.id)
                                {

                                    if (firstSong.isPromo)
                                    {
                                        foreach (var item in StreamPlatform.StreamPlatforms)
                                        {
                                            if (!item.IsOnline)
                                                continue;

                                            await item.SendMessage($"@{firstSong.author} заказал песню {firstSong.songName} по промокоду");
                                        }

                                        

                                        Random random = new Random();
                                        int randomNumber = random.Next(1000000, 9999999);

                                        await StreamSupport.AddSupport(randomNumber.ToString(), firstSong.author, "DonateAllOnline",
                                            $"заказал песню {firstSong.songName}, в очереди {songs.Count} песен.", Convert.ToDouble(firstSong.ammountPayed), Convert.ToDouble(firstSong.ammountPayed), "RUB", DateTime.Now);

                                        /*var newDonation = new StreamDonations()
                                        {
                                            Id = randomNumber,
                                            Username = firstSong.author,
                                            Amount = Convert.ToDouble(firstSong.ammountPayed),
                                            Created_at = DateTime.Now,
                                            Currency = "PROMO",
                                            Message = $"заказал песню {firstSong.songName}, в очереди {songs.Count} песен.",
                                            Amount_in_user_currency = Convert.ToDouble(0),
                                            BorderColor = "#0090e6"
                                        };*/

  

                                        nowPlaying = firstSong;
                                    }
                                    else
                                    {

                                        foreach (var item in StreamPlatform.StreamPlatforms)
                                        {
                                            if (!item.IsOnline)
                                                continue;

                                            await item.SendMessage($"@{firstSong.author} заказал песню {firstSong.songName} за {firstSong.ammountPayed}руб");
                                        }

                                        

                                        Random random = new Random();
                                        int randomNumber = random.Next(1000000, 9999999);

                                        await StreamSupport.AddSupport(randomNumber.ToString(), firstSong.author, "DonateAllOnline",
                                            $"заказал песню {firstSong.songName}, в очереди {songs.Count} песен.", Convert.ToDouble(firstSong.ammountPayed), Convert.ToDouble(firstSong.ammountPayed), "RUB", DateTime.Now);

                                        /*var newDonation = new StreamDonations()
                                        {
                                            Id = randomNumber,
                                            Username = firstSong.author,
                                            Amount = Convert.ToDouble(firstSong.ammountPayed),
                                            Created_at = DateTime.Now,
                                            Currency = "RUB",
                                            Message = $"заказал песню {firstSong.songName}, в очереди {songs.Count} песен.",
                                            Amount_in_user_currency = Convert.ToDouble(firstSong.ammountPayed),
                                            BorderColor = "#0090e6"
                                        };*/

                                        //await FundRaising.AddAmount(Convert.ToInt32(firstSong.ammountPayed));

                                        nowPlaying = firstSong;
                                    }

                                }

                                bool exist = await DonateAllOnlineSong.ChekNewSong(firstSong);
                                //если вернулось true значит это новая песня, добавляем в список.
                                if (exist)
                                {
                                    await DonateAllOnlineSong.AddSongToList(firstSong);


                                    if (LocalTime > MainWindow.StreamUpTime && !firstSong.isPromo)
                                    {
                                        var user = await User.GetUserInNameAsync(firstSong.author);
                                        if (user == null)
                                            return;

                                        await user.AddUserScoreAsync(Convert.ToInt32(firstSong.ammountPayed));
                                        
                                    }

                                }

                            }

                            if (songs.Count == 0)
                            {
                                continue;
                            }

                            foreach (var item in songs)
                            {
                                var song = new DonateAllOnlineSong()
                                {
                                    id = item.id,
                                    songName = item.songName,
                                    songUrl = item.songUrl,
                                    songId = item.songId,
                                    ammountPayed = item.ammountPayed,
                                    author = item.author,
                                    songStatus = item.songStatus,
                                    date = item.date,
                                    rating_minus = item.rating_minus,
                                    rating_plus = item.rating_plus,
                                    authorized = item.authorized,
                                    additionalParams = item.additionalParams,
                                    isPromo = item.isPromo,
                                };

                                bool exist = await DonateAllOnlineSong.ChekNewSong(song);

                                if (!exist)
                                    continue;



                                if (LocalTime > MainWindow.StreamUpTime)
                                {
                                    var user = await User.GetUserInNameAsync(firstSong.author);
                                    if (user == null)
                                        return;

                                    await user.AddUserScoreAsync(Convert.ToInt32(song.ammountPayed));

   
                                }

                            }
                        }

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"Ошибка: {ex.Message}. В методе DonateAllOnline.GetSongsCurrent");
                        Service.AddCrashlog(ex);
                    }


                    
                }
               
            });
            thread.Start();
            Service.SendMessage("DonateAllOnline: Запущено отслеживание новых заказов.");
        }

        public async Task<DonateAllOnlineSong> GetSongNowPlaying()
        {
            DonateAllOnlineSong song = new DonateAllOnlineSong();
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://www.donateall.online/public/api/v1/songs/current");
                    request.Headers.Add("api_token", AccessToken);
                    HttpResponseMessage response = await client.SendAsync(request);
                    if (response.StatusCode == HttpStatusCode.NoContent)
                    {

                        return song;
                    }
                    if (response.IsSuccessStatusCode)
                    {

                        string responseBody = await response.Content.ReadAsStringAsync();
                        Console.WriteLine(responseBody);

                        var responseObject = Newtonsoft.Json.JsonConvert.DeserializeObject<DonateAllOnlineSong>(responseBody);

                        if (responseObject == null)
                            return song;

                        bool isPromo = false;
                        if (responseObject.additionalParams.Contains("\"isPromo\":true"))
                            isPromo = true;

                        song = new DonateAllOnlineSong()
                        {
                            id = responseObject.id,
                            songName = responseObject.songName,
                            songUrl = responseObject.songUrl,
                            songId = responseObject.songId,
                            ammountPayed = responseObject.ammountPayed,
                            author = responseObject.author,
                            songStatus = responseObject.songStatus,
                            date = responseObject.date,
                            rating_minus = responseObject.rating_minus,
                            rating_plus = responseObject.rating_plus,
                            authorized = responseObject.authorized,
                            additionalParams = responseObject.additionalParams,
                            isPromo = isPromo,
                        };

                        LocalTime = DateTime.Now;
                        return song;

                    }
                    else
                    {

                        return song;
                    }
                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе DonateAllOnline.GetSongsCurrent");
                Service.AddCrashlog(ex);
                return song;
            }
        }
        public async Task<string> GetSongsCurrent()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://www.donateall.online/public/api/v1/songs/current");
                    request.Headers.Add("api_token", AccessToken);
                    HttpResponseMessage response = await client.SendAsync(request);
                    if (response.StatusCode == HttpStatusCode.NoContent)
                    {
                        Service.SendMessage("Сейчас не играет песня");
                        return await Task.FromResult(@"Сейчас не играет музыка с сервиса https://donateall.online/s/infantrymovie");
                    }
                    if (response.IsSuccessStatusCode)
                    {

                        string responseBody = await response.Content.ReadAsStringAsync();
                        Console.WriteLine(responseBody);

                        //var responseObject = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(responseBody);
                        var responseObject = Newtonsoft.Json.JsonConvert.DeserializeObject<DonateAllOnlineSong>(responseBody);

                        if (responseObject == null)
                            return await Task.FromResult(@"сейчас не играет музыка с сервиса https://donateall.online/s/infantrymovie");

                        bool isPromo = false;
                        if (responseObject.additionalParams.Contains("\"isPromo\":true"))
                            isPromo = true;

                        var song = new DonateAllOnlineSong()
                        {
                            id = responseObject.id,
                            songName = responseObject.songName,
                            songUrl = responseObject.songUrl,
                            songId = responseObject.songId,
                            isPromo = isPromo,
                            ammountPayed = responseObject.ammountPayed,
                            author = responseObject.author,
                            songStatus = responseObject.songStatus,
                            date = responseObject.date,
                            rating_minus = responseObject.rating_minus,
                            rating_plus = responseObject.rating_plus,
                            authorized = responseObject.authorized,
                        };

                        return await Task.FromResult($"сейчас играет {song.songName}. Ссылка: {song.songUrl}");

                    }
                    else
                    {
                        Service.SendMessage("Request failed with status code: " + response.StatusCode);
                        return await Task.FromResult(@"сейчас не играет музыка с сервиса https://donateall.online/s/infantrymovie");
                    }
                }
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В методе DonateAllOnline.GetSongsCurrent");
                Service.AddCrashlog(ex);

                return await Task.FromResult("ошибка");
            }
        }
    }
}
