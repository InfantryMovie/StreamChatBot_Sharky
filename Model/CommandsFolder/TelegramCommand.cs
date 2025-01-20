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
            Name = new string[] { "!тг","#тг","!tg","#tg","!телега", "#телега", "!телеграм", "#телеграм", "!телеграмм", "#телеграмм", "!telega", "#telega", "!telegram", "#telegram" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            string? profileName = await DbSqlite.GetYouTubeProfileName();
            if (string.IsNullOrEmpty(profileName)) return;

            switch (profileName)
            {
                case "Damir Live":

                    await StreamPlatform.SendMessageHandler("Мои тг канал:https://t.me/DamirLive_Boroda", message.PlatformName);
                    break;

                default:
                    await StreamPlatform.SendMessageHandler("Мои тг канал: https://t.me/infantrymoviedamir", message.PlatformName);
                    break;
            }
            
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
