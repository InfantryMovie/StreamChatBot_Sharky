using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Linq;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class CommandListCommand : BaseCommand
    {
        static bool IsDelay = false;
        public CommandListCommand() : base() 
        {
            Name = new string[] { "!команды", "!command" };
            Delay = 10;
            Amount = 0;
        }

        public override async Task Execute(StreamMessage message)
        {
            // создаем 2 стринг билдера, 1 основной, второй для проверки кол-во символов которые нужно добавить в основной билдер на новой итерации
            // эта проверка нужна т.к. на ютубе ограничение в 200 символов для отправки сообщений, в итоге если мы видим что текущая длина символов и
            // длина символов в проверочном билдере больше 200, мы  отрпавляем сообщение без текущей итерации, и дальше собираем новую строку для отправки
            // в итоге сообщение нужное для отправки мы отправим в любом случае, но если нужно разобьем его на несколько сообщений.

            await SemaphoreBaseCommand.WaitAsync();
            try
            {

                if (IsDelay) return;

                IsDelay = true;
                StartDelay();

                StringBuilder sb = new StringBuilder(); 
                StringBuilder sbChek = new StringBuilder(); 
                if (Commands.Count == 0)
                    return;

                BaseCommand command = null;

                foreach (var item in Commands)
                {
                    if (item.Value.Equals(command))
                    {
                        continue;
                    }

                    if (item.Value is AddScoreCommand)
                        continue;

                    command = item.Value;

                    if(item.Value.Amount == 0)
                    {
                        sbChek.Append($"{item.Key} | ");
                        if (sb.Length + sbChek.Length < 200)
                        {
                            sb.Append($"{item.Key} | ");
                        }
                        else
                        {
                            await StreamPlatform.SendMessageHandler(sb.ToString(), message.PlatformName);
                            sb.Clear();
                            sb.Append($"{item.Key} |\n ");
                        }
                    }
                    else
                    {
                        sbChek.Append($"{item.Key} стоимость: {item.Value.Amount} баллов | "); 
                        if(sb.Length + sbChek.Length < 200) 
                        {
                            sb.Append($"{item.Key} стоимость: {item.Value.Amount} баллов | ");
                        }
                        else
                        {
                            string msg = sb.ToString().Trim();
                            msg = msg.Substring(0, msg.Length - 1); // убираем последний символ в строке
                            await StreamPlatform.SendMessageHandler(msg, message.PlatformName);
                            sb.Clear();
                            sb.Append($"{item.Key} стоимость: {item.Value.Amount} баллов | ");
                        }
                        
                    }

                    sbChek.Clear();

                }

                BaseSound soundCommand = null;

                foreach (var item in BaseSound.Commands)
                {
                    if (item.Value.Equals(soundCommand))
                    {
                        continue;
                    }

                    if (item.Value is CheerSound || item.Value is ElexirSound || item.Value is ManaSound)
                        continue;

                    soundCommand = item.Value;

                    if (item.Value.Cost == 0)
                    {
                        sbChek.Append($"{item.Key} | ");
                        if (sb.Length + sbChek.Length < 200)
                        {
                            sb.Append($"{item.Key} | ");
                        }
                        else
                        {
                            await StreamPlatform.SendMessageHandler(sb.ToString(), message.PlatformName);
                            sb.Clear();
                            sb.Append($"{item.Key} |\n ");
                        }
                    }
                    else
                    {
                        sbChek.Append($"{item.Key} стоимость: {item.Value.Cost} баллов | ");
                        if (sb.Length + sbChek.Length < 200)
                        {
                            sb.Append($"{item.Key} стоимость: {item.Value.Cost} баллов | ");
                        }
                        else
                        {
                            string msg = sb.ToString().Trim();
                            msg = msg.Substring(0, msg.Length - 1); // убираем последний символ в строке
                            await StreamPlatform.SendMessageHandler(msg, message.PlatformName);
                            sb.Clear();
                            sb.Append($"{item.Key} стоимость: {item.Value.Cost} баллов | ");
                        }

                    }

                    sbChek.Clear();

                }

                if (sb.Length > 0)
                {
                    string msg = sb.ToString().Trim();
                    msg = msg.Substring(0, msg.Length - 1);  // убираем последний символ в строке
                    await StreamPlatform.SendMessageHandler(msg, message.PlatformName);
                }

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе CommandListCommand.Execute");
            }
            finally { SemaphoreBaseCommand.Release(); }
        }

        private async void StartDelay()
        {
            await Task.Run(async () => 
            {
                await Task.Delay(Delay+000);
                IsDelay = false;
            });
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new CommandListCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
