using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class TelegramCommand : BaseCommand
    {
        public TelegramCommand()
        {
            Name = new string[] { "!телега", "#телега", "!телеграм", "#телеграм", "!телеграмм", "#телеграмм", "!telega", "#telega", "!telegram", "#telegram" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            await StreamPlatform.SendMessageHandler("Мои тг каналы:\nhttps://t.me/infantrymoviedamir - для InfantryMovie Damir\nhttps://t.me/DamirLive_Boroda - для Damir Live", message.PlatformName);
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new TelegramCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
