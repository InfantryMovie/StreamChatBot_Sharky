using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public static class Service
    {
        public static string BotAvatar { get; set; } = @"https://i.ibb.co/Ybb2htf/botIcon.png";
        public static void AddCrashlog(Exception ex)
        {
            // данный метод должен записывать краш логи в txt файл

            Thread thread = new Thread(() =>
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

            thread.Start();

        }

        public static void SendMessage(string msg)
        {
            Thread thread = new Thread(async () =>
            {
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () => 
                {
                    await StreamMessageViewModel.AddStreamMessageViewModelAsync("bot_id", msg, "Bot Sharky", DateTime.Now.ToString("t"), BotAvatar, "", "", "#ffffff", "#ffffff",
                        false, false, false, DateTime.Now.ToString("t"), false, "", "");
                    
                });
            });
            thread.Start();
        }

       
    }
}
