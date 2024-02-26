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
            foreach (var item in StreamPlatform.StreamPlatforms)
            {
                if (item == null) continue;
                if (!item.IsOnline && item.PlatformName != message.PlatformName)
                    continue;

                await item.SendMessage(@"Наш телеграм бункер: https://t.me/InfantryMovieBunker");
            }

           
        }

        public override void AddCommand()
        {
            foreach (var item in Name)
            {
                Commands.Add(item, new TelegramCommand());
            }
        }
    }
}
