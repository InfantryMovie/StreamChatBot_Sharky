using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.ViewModel;
using Google.Apis.Http;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using TwitchLib.Api.Helix;
using TwitchLib.PubSub.Models.Responses.Messages.AutomodCaughtMessage;
using Typography.OpenFont;
using Xceed.Wpf.Toolkit.Chart;
using Google.Apis.Http;  
using System.Net;        



namespace ChatBot_Sharky.Model
{
    public static class Service
    {
        public static string BotAvatar { get; set; } = @"https://i.postimg.cc/5tNQgTqP/botIcon.png";
        public static double CurseDollarToRuble { get; set; }
        static SemaphoreSlim SemaphoreSlim { get; set; } = new SemaphoreSlim(1,1);

        public static void RunSound(string path)
        {
            try
            {
                MediaPlayer mediaPlayer = new MediaPlayer();
                mediaPlayer.MediaFailed += Player_MediaFailed;
                mediaPlayer.Open(new Uri(path, UriKind.RelativeOrAbsolute));
                mediaPlayer.Volume = 0.5;
                mediaPlayer.Play();

            }
            catch (Exception ex)
            {
                SendMessage($"ошибка {ex.Message} в методе RunSound");
                AddCrashlog(ex);
            }
        }
        private static void Player_MediaFailed(object? sender, ExceptionEventArgs e)
        {
            SendMessage($"ошибка {e.ErrorException.Message} вызвана методом Player_MediaFailed");
        }
        public static void AddJsonLog(JToken chat)
        {
            try
            {
                Thread thread = new Thread(() =>
                {
                    string logText = chat.ToString();
                    string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "JsonLog");
                    string date = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
                    string validDate = string.Concat(date.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
                    string filePath = Path.Combine(basePath, validDate + ".txt");
                    Directory.CreateDirectory(basePath);

                    // Запись лога в файл
                    using (StreamWriter writer = new StreamWriter(filePath, true))
                    {
                        writer.WriteLine(logText);
                    }
                });

                thread.Start();
            }
            catch (Exception ex)
            {
                SendMessage($"ошибка {ex.Message} в методе AddJsonLog");
                AddCrashlog(ex);

            }

        }

        public static async Task AddStringLog(string log, string platformName)
        {
            await SemaphoreSlim.WaitAsync();
            try
            {
                await Task.Run(() =>
                {
                    string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, platformName + "StringLog");
                    string date = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
                    string validDate = string.Concat(date.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
                    string filePath = Path.Combine(basePath, validDate + "-" + ".txt");

                    if (!Directory.Exists(basePath))
                    {
                        Directory.CreateDirectory(basePath);
                    }

                    using (StreamWriter writer = new StreamWriter(filePath, true))
                    {
                        writer.WriteLine(log);
                    }
                });


            }
            catch (Exception ex)
            {
                SendMessage($"ошибка {ex.Message} в методе AddStringLog");
                AddCrashlog(ex);

            }
            finally
            {
                SemaphoreSlim.Release();
            }
        }
        public static async Task AddJsonLog(JToken chat, string platformName, string content)
        {
            await SemaphoreSlim.WaitAsync();
            try
            {
                await Task.Run(() =>
                {
                    
                    string fileName = "";
                    if (chat["type"] != null)
                    {
                        if (platformName == "GoodGame")
                        {
                            string messageType = (string)chat["type"];

                            fileName += messageType;

                            if(messageType == "message")
                            {
                                platformName += "Message";
                            }
                        }

                    }

                    string logText = chat.ToString();
                    string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, platformName + "JsonLog");
                    string date = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
                    string validDate = fileName + "-" + string.Concat(date.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

                    string filePath = Path.Combine(basePath, validDate + "-" + content + ".txt");

                    if(content.Contains("Donations"))
                    {
                        filePath = Path.Combine(basePath, content + ".txt");
                    }

                    if(platformName.ToLower() == "donationalerts")
                    {
                        if(DonationAlertFileExist(basePath, filePath)) return;
                    }



                    if (!Directory.Exists(basePath))
                    {
                        Directory.CreateDirectory(basePath);
                    }

                    using (StreamWriter writer = new StreamWriter(filePath, true))
                    {
                        writer.WriteLine(logText);
                    }
                });

               
            }
            catch (Exception ex)
            {
                SendMessage($"ошибка {ex.Message} в методе AddJsonLog");
                AddCrashlog(ex);

            }
            finally 
            {
                SemaphoreSlim.Release();
            }

        }

        static bool DonationAlertFileExist(string basePath, string fullFileName)
        {
            // Извлекаем уникальную часть имени файла
            int lastIndexOfDash = fullFileName.LastIndexOf('-');
            string uniquePart = fullFileName.Substring(lastIndexOfDash + 1); // пример "157528068Роман ВДВ.txt"

            // Регулярное выражение для поиска файлов, оканчивающихся на заданную уникальную часть
            string pattern = $@".*-{Regex.Escape(uniquePart)}";

            // Получаем список всех файлов в указанной директории
            string[] files = Directory.GetFiles(basePath);

            bool found = false;

            foreach (var file in files)
            {
                if (Regex.IsMatch(Path.GetFileName(file), pattern))
                {
                    Console.WriteLine($"Файл найден: {file}");
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Файл не найден.");
            }

            return found;
            
        }

        public static void AddJsonLog(JToken chat, string contentName)
        {
            try
            {
                Thread thread = new Thread(() =>
                {
                    if(chat["type"] != null)
                    {
                        if(contentName == "GoodGame")
                        {
                            string messageType = (string)chat["type"];

                            contentName += "-" + messageType;
                        }
                        
                    }
                    

                    string logText = chat.ToString();
                    string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "JsonLog");
                    string date = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
                    string validDate = string.Concat(date.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
                    string validContentName = string.Concat(contentName.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
                    string filePath = Path.Combine(basePath, validContentName + "-" + validDate + ".txt");

                    Directory.CreateDirectory(basePath);

                    // Запись лога в файл
                    using (StreamWriter writer = new StreamWriter(filePath, true))
                    {
                        writer.WriteLine(logText);
                    }
                });

                thread.Start();
            }
            catch (Exception ex)
            {
                SendMessage($"ошибка {ex.Message} в методе AddJsonLog");
                AddCrashlog(ex);

            }

        }
        public static async Task ChekCourseRubleToDollar()
        {
            await Task.Run(async () =>
            {
                try
                {
                    using (var httpClient = new HttpClient())
                    {
                        try
                        {
                            httpClient.Timeout = TimeSpan.FromSeconds(1);
                            string apiKey = "d6f399e5f1a150012e69c937";
                            string url = $"https://v6.exchangerate-api.com/v6/{apiKey}/latest/USD";
                            HttpResponseMessage response = await httpClient.GetAsync(url);
                            if (response.IsSuccessStatusCode)
                            {
                                var jsonContent = await response.Content.ReadAsStringAsync();
                                JObject obj = JObject.Parse(jsonContent);
                                if (obj != null)
                                {
                                    CurseDollarToRuble = Math.Round((double)obj["conversion_rates"]["RUB"]);
                                    SendMessage($"курс USD/RUB {CurseDollarToRuble}");
                                }
                            }
                        }
                        catch (HttpRequestException ex)
                        {
                            SendMessage($"Error while retrieving exchange rate: {ex.Message}");
                            AddCrashlog(ex);
                        }
                    }

                }
                catch (Exception ex)
                {

                    SendMessage($"ошибка {ex.Message} в методе ChekCourseRubleToDollar");
                    AddCrashlog(ex);
                }
            });
        }
        public static async void AddCrashlog(Exception ex)
        {
            // данный метод должен записывать краш логи в txt файл
            try
            {
                await Task.Run(() => 
                {
                    string logText = ex.ToString();
                    string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "crashlog");
                    string date = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
                    string validDate = string.Concat(date.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
                    string filePath = Path.Combine(basePath, validDate + ".txt");
                    Directory.CreateDirectory(basePath);

                    // Запись лога в файл
                    using (StreamWriter writer = new StreamWriter(filePath, true))
                    {
                        writer.WriteLine(logText);
                    }
                });

            }
            catch (Exception ex2)
            {
                Service.SendMessage($"Ошибка: {ex2.Message} в методе AddCrashlog");
                
            }


        }

        public static void AddCrashlog(Exception ex, string platformName)
        {

            try
            {
                Thread thread = new Thread(() =>
                {

                    string fileName = string.Empty;

                    string logText = ex.ToString();
                    string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, platformName + " Crashlog");
                    string date = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
                    string validDate = string.Concat(date.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
                    string filePath = Path.Combine(basePath, validDate + "-" + ".txt");


                    if (!Directory.Exists(basePath))
                    {
                        Directory.CreateDirectory(basePath);
                    }

                    using (StreamWriter writer = new StreamWriter(filePath, true))
                    {
                        writer.WriteLine(logText);
                    }


                });

                thread.Start();

            }
            catch (Exception ex2)
            {
                Service.SendMessage($"Ошибка: {ex2.Message} в методе AddCrashlog");

            }
        }

        public static void AddCrashlog(Exception ex, string platformName, JToken token, string descrip)
        {
            
            try
            {
                Thread thread = new Thread(() =>
                {

                    string fileName = string.Empty;
                   
                    string logText = ex.ToString() + "\n\n JSON:\n" + token.ToString();
                    string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, platformName + " Crashlog");
                    string date = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
                    string validDate = string.Concat(date.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
                    string filePath = Path.Combine(basePath, validDate + "-" + descrip + ".txt");

                    if (platformName.ToLower() == "donationalerts")
                    {
                        if (DonationAlertFileExist(basePath, filePath)) return;
                    }



                    if (!Directory.Exists(basePath))
                    {
                        Directory.CreateDirectory(basePath);
                    }

                    using (StreamWriter writer = new StreamWriter(filePath, true))
                    {
                        writer.WriteLine(logText);
                    }


                });

                thread.Start();

            }
            catch (Exception ex2)
            {
                Service.SendMessage($"Ошибка: {ex2.Message} в методе AddCrashlog");

            }
        }

        public static async void SendMessage(string msg)
        {
            var messages = new StreamMessage();
            messages.Id = "bot_id" + " " + Random.Shared.Next(1,100000).ToString();
            messages.MessageText = msg;
            messages.DisplayName = "Bot Sharky";
            messages.PlatformUrl = "";
            messages.PublishedAt = DateTime.Now.ToString("t");
            messages.ProfileImageUrl = BotAvatar;
            messages.IsChatModerator = false;
            messages.IsVipUser = false;
            messages.IsChatOwner = false;

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                MainContextViewModel.AddStreamMessageViewModelAsync(messages, "#999999", "#999999", false, new string[0]);

            });
        }

        public static HttpClient CreateHttpClientWithProxy()
        {
            var proxy = new WebProxy("http://163.5.189.18:3922", false)
            {
                Credentials = new NetworkCredential("user173254", "afcvj4") 
            };

            var httpClientHandler = new HttpClientHandler
            {
                Proxy = proxy,
                PreAuthenticate = true,
                UseDefaultCredentials = false,
            };

            return new HttpClient(handler: httpClientHandler, disposeHandler: true);
        }


    }

    
}
