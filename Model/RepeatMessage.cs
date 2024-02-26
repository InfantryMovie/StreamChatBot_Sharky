using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.ViewModel;
using SQLitePCL;
using System;
using System.Collections.Generic;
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
            Id = RepeatMessages.Count() + 1;
            MessageCount = messageCount;

        }

        public RepeatMessage() { }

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

        public void RepeatRun()
        {
            Thread thread = new Thread(async () =>
            {
                try
                {
                    IsRun = true;

                    Service.SendMessage($"Запущено повторяющиеся сообщение: \"{Message}\" с задержкой \"{Delay}\" минут");
                    while (IsRun)
                    {
                        await Task.Delay(Delay * 60 * 1000);

                        //если обычных сообщений на стриме меньше 10 с момента последнего сообщения от бота, ждем пока наберутся еще сообщения
                        if (StreamPlatform.MessageCountToRepeat < 10)
                        {

                            while (true)
                            {
                                await Task.Delay(25000);
                                if (StreamPlatform.MessageCountToRepeat >= 10)
                                {
                                    StreamPlatform.MessageCountToRepeat = 0;
                                    break;
                                }
                            }
                        }

                        if (!IsRun)
                            break;

                        await StreamPlatform.SendMessageToAllPlatforms(Message, "all");


                        Service.SendMessage($"Сообщение \"{Message}\" отправлено.");
                        StreamPlatform.MessageCountToRepeat = 0;


                    }

                }
                catch (Exception ex)
                {

                    Service.SendMessage($"Ошибка: {ex.Message} в методе RepeatRun");
                    Service.AddCrashlog(ex);
                }
            });
            thread.Start();
        }

        public void RepeatStop()
        {
            Service.SendMessage($"Повторяющиеся сообщение \"{Message}\" остановлено.");
            IsRun = false;
        }
    }
}
