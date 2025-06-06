using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.ViewModel;
using MaterialDesignThemes.Wpf;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public class RepeatMessage
    {
        public string Message { get; set; }
        public int Delay { get; set; } //минуты
        public bool IsRun { get; set; }
        public int Id { get; set; }
        public int MessageCount { get; set; } //число обычных сообщений которое должно набраться перед тем как повторить повторяемое сообщение

        public static List<RepeatMessage> RepeatMessages { get; set; } = new List<RepeatMessage>();
        static List<int> RepeatedQueue { get; set; } = new List<int>();
        static SemaphoreSlim Semaphore { get; set; } = new SemaphoreSlim(1, 1);

        public RepeatMessage(string message, int delay, int messageCount)
        {
            Message = message;
            Delay = delay;
            IsRun = false;
            Id = GenerateUniqueId();
            MessageCount = messageCount;

        }

        public RepeatMessage() { }

        int GenerateUniqueId()
        {
           
            int uniqueId;

            do
            {
                uniqueId = Random.Shared.Next(1, 1001); // Генерация числа от 1 до 1000
            }
            while (RepeatMessages.Any(msg => msg.Id == uniqueId)); // Проверка на уникальность

            return uniqueId;
        }

        public static async void AddToRepeatMessages(RepeatMessage repeatMessage)
        {
            RepeatMessages.Add(repeatMessage);
            await DbSqlite.AddRepeatMessage(repeatMessage.Id, repeatMessage.Message, repeatMessage.Delay, false, repeatMessage.MessageCount);
            await SettingMainContext.AddRepeatMessageViewModel(repeatMessage);

        }

        public static async void AddToRepeatMessagesInDb(RepeatMessage repeatMessage)
        {
            RepeatMessages.Add(repeatMessage);
            await SettingMainContext.AddRepeatMessageViewModel(repeatMessage);

        }

        public static async void ChangeRepeatMessage(int id, string newMessage, int delay, bool isRun, int messageCount)
        {
            bool exist = RepeatMessages.Any(m => m.Id == id);

            if (!exist)
            {
                Service.SendMessage($"Отсутствует повторяемое сообщение с id \"{id}\"");
                return;
            }

            var message = RepeatMessages.FirstOrDefault(m => m.Id == id);
            if (message != null)
            {
                message.Message = newMessage;
                message.Delay = delay;
                message.IsRun = isRun;
                await DbSqlite.EditRepeatMessage(id, newMessage, delay, isRun, messageCount);
                //Добавить изменение в view model
            }
        }

        public static async void DeleteRepeatMessage(int id)
        {
            try
            {
                if (!RepeatMessages.Any(m => m.Id == id)) return;

                var message = RepeatMessages.FirstOrDefault(m => m.Id == id);
                if(message == null) return;

                await DbSqlite.DeleteRepeatMessageAsync(id);
                RepeatMessages.Remove(message);

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в RepeatMessage.DeleteRepeatMessage");
                Service.AddCrashlog(ex);
            }
        }


       
        async Task YouTubeRepeatRunAsync()
        {
            bool isFirstMsg = false;
            await Task.Delay(60000);
            while (IsRun)
            {
                var youTube = YouTube.GetYouTube();
                if(youTube == null || !youTube.IsOnline)
                {
                    await Task.Delay(Delay * 60 * 1000);
                    continue;
                }
                else
                {
                    if (!isFirstMsg)
                    {
                        await StreamPlatform.SendMessageToAllPlatforms(Message, "youtube");
                        string pathToFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo", "sharkyBotLogoBig.png");
                        SettingMainContext.AddNotification(new NotificationViewModel()
                        {
                            TitleMsg = "Важно!",
                            MainMsg = Message
                        }, pathToFile);
                        isFirstMsg = true;
                        await Task.Delay(Delay * 60 * 1000);
                        continue;
                    }
                    //если обычных сообщений на стриме меньше 10 с момента последнего сообщения от бота, ждем пока наберутся еще сообщения
                    if (YouTube.MessageCountToRepeat < 5)
                    {

                        while (true)
                        {
                            await Task.Delay(25000);
                            if (YouTube.MessageCountToRepeat >= 5)
                            {
                                YouTube.MessageCountToRepeat = 0;
                                break;
                            }
                        }
                    }

                    if (!IsRun)
                        break;

                    await StreamPlatform.SendMessageToAllPlatforms(Message, "youtube");

                    string pathToFile2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo", "sharkyBotLogoBig.png");
                     SettingMainContext.AddNotification(new NotificationViewModel()
                    {
                        TitleMsg = "Важно!",
                        MainMsg = Message
                    }, pathToFile2);
                    //Service.SendMessage($"Сообщение \"{Message}\" отправлено.");
                    YouTube.MessageCountToRepeat = 0;


                    await Task.Delay(Delay * 60 * 1000);

                }

            }
        }

        async Task GoodGameRepeatRunAsync()
        {
            bool isFirstMsg = false;
            await Task.Delay(60000);
            while (IsRun)
            {
                var gg = GoodGame.GetGoodGame();
                if (gg == null || !gg.IsOnline)
                {
                    await Task.Delay(Delay * 60 * 1000);
                    continue;
                }
                else
                {
                    if(!isFirstMsg)
                    {
                        await StreamPlatform.SendMessageToAllPlatforms(Message, "goodgame");
                        string pathToFile1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo", "sharkyBotLogoBig.png");
                        SettingMainContext.AddNotification(new NotificationViewModel()
                        {
                            TitleMsg = "Важно!",
                            MainMsg = Message
                        }, pathToFile1);
                        isFirstMsg = true;
                        await Task.Delay(Delay * 60 * 1000);
                        continue;
                    }

                    //если обычных сообщений на стриме меньше 10 с момента последнего сообщения от бота, ждем пока наберутся еще сообщения
                    if (GoodGame.MessageCountToRepeat < 5)
                    {

                        while (true)
                        {
                            await Task.Delay(25000);
                            if (GoodGame.MessageCountToRepeat >= 5)
                            {
                                GoodGame.MessageCountToRepeat = 0;
                                break;
                            }
                        }
                    }

                    if (!IsRun)
                        break;

                    await StreamPlatform.SendMessageToAllPlatforms(Message, "goodgame");
                    string pathToFile2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo", "sharkyBotLogoBig.png");
                    SettingMainContext.AddNotification(new NotificationViewModel()
                    {
                        TitleMsg = "Важно!",
                        MainMsg = Message
                    }, pathToFile2);


                    //Service.SendMessage($"Сообщение \"{Message}\" отправлено.");
                    GoodGame.MessageCountToRepeat = 0;


                    await Task.Delay(Delay * 60 * 1000);

                }

            }
        }

        async Task TwitchRepeatRunAsync()
        {
            bool isFirstMsg = false;
            await Task.Delay(60000);
            while (IsRun)
            {
                var tw = Twitch.GetTwitch();
                if (tw == null || !tw.IsOnline)
                {
                    await Task.Delay(Delay * 60 * 1000);
                    continue;
                }
                else
                {
                    if (!isFirstMsg)
                    {
                        await StreamPlatform.SendMessageToAllPlatforms(Message, "twitch");
                        isFirstMsg = true;
                        await Task.Delay(Delay * 60 * 1000);
                        continue;
                    }

                    //если обычных сообщений на стриме меньше 10 с момента последнего сообщения от бота, ждем пока наберутся еще сообщения
                    if (Twitch.MessageCountToRepeat < 5)
                    {

                        while (true)
                        {
                            await Task.Delay(25000);
                            if (Twitch.MessageCountToRepeat >= 5)
                            {
                                Twitch.MessageCountToRepeat = 0;
                                break;
                            }
                        }
                    }

                    if (!IsRun)
                        break;

                    await StreamPlatform.SendMessageToAllPlatforms(Message, "twitch");

                    Twitch.MessageCountToRepeat = 0;


                    await Task.Delay(Delay * 60 * 1000);

                }

            }
        }
        async Task VkPlayLiveRepeatRunAsync()
        {
            bool isFirstMsg = false;
            await Task.Delay(60000);
            while (IsRun)
            {
                var vkplay = VkPlayLive.GetVkPlayLive();

                if (vkplay == null || !vkplay.IsOnline)
                {
                    await Task.Delay(Delay * 60 * 1000);
                    continue;
                }
                else
                {
                    if (!isFirstMsg)
                    {
                        await StreamPlatform.SendMessageToAllPlatforms(Message, "vkplaylive");
                        isFirstMsg = true;
                        await Task.Delay(Delay * 60 * 1000);
                        continue;
                    }
                    //если обычных сообщений на стриме меньше 10 с момента последнего сообщения от бота, ждем пока наберутся еще сообщения
                    if (VkPlayLive.MessageCountToRepeat < 5)
                    {

                        while (true)
                        {
                            await Task.Delay(25000);
                            if (VkPlayLive.MessageCountToRepeat >= 5)
                            {
                                VkPlayLive.MessageCountToRepeat = 0;
                                break;
                            }
                        }
                    }

                    if (!IsRun)
                        break;

                    await StreamPlatform.SendMessageToAllPlatforms(Message, "vkplaylive");


                    //Service.SendMessage($"Сообщение \"{Message}\" отправлено.");
                    VkPlayLive.MessageCountToRepeat = 0;

                    await Task.Delay(Delay * 60 * 1000);

                }


            }
            Service.SendMessage($"Повторяемые сообщения для VkPlayLive выключены");
        }
        async Task TrovoRepeatRunAsync()
        {
            bool isFirstMsg = false;
            await Task.Delay(60000);
            while (IsRun)
            {
                var trovo = Trovo.GetTrovo();
                if (trovo == null || !trovo.IsOnline)
                {
                    await Task.Delay(Delay * 60 * 1000);
                    continue;
                }
                else
                {
                    if (!isFirstMsg)
                    {
                        await StreamPlatform.SendMessageToAllPlatforms(Message, "trovo");
                        isFirstMsg = true;
                        await Task.Delay(Delay * 60 * 1000);
                        continue;
                    }
                    //если обычных сообщений на стриме меньше 10 с момента последнего сообщения от бота, ждем пока наберутся еще сообщения
                    if (Trovo.MessageCountToRepeat < 5)
                    {

                        while (true)
                        {
                            await Task.Delay(25000);
                            if (Trovo.MessageCountToRepeat >= 5)
                            {
                                Trovo.MessageCountToRepeat = 0;
                                break;
                            }
                        }
                    }

                    if (!IsRun)
                        break;

                    await StreamPlatform.SendMessageToAllPlatforms(Message, "trovo");


                    //Service.SendMessage($"Сообщение \"{Message}\" отправлено.");
                    Trovo.MessageCountToRepeat = 0;

                    await Task.Delay(Delay * 60 * 1000);

                }


            }
        }
        public async void RepeatRun()
        {
            try
            {
                await Task.Run(async () =>
                {
                    IsRun = true;
                    var youtubeTask = YouTubeRepeatRunAsync();
                    var trovoTask = TrovoRepeatRunAsync();
                    var vkTask = VkPlayLiveRepeatRunAsync();
                    var ggTask = GoodGameRepeatRunAsync();
                    var twTask = TwitchRepeatRunAsync();

                    await Task.WhenAll(youtubeTask, trovoTask, vkTask, ggTask, twTask);
                });
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в методе RepeatRun");
                Service.AddCrashlog(ex);
            }
        }

        public void RepeatStop()
        {
            Service.SendMessage($"Повторяющиеся сообщение \"{Message}\" остановлено.");
            IsRun = false;
        }
    }
}
