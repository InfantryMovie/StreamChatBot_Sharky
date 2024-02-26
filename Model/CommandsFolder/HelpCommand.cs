using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class HelpCommand : BaseCommand
    {
        public HelpCommand()
        {
            Name = new string[] {"!help", "#help", "!помощь", "#помощь" }; 
            Delay = 60;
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
                await item.SendMessage($"Баллы копятся когда пишите сообщения от 10 символов + 100% от доната переходят в баллы если ник в донате указан в точности как на ютубе. Список команд: !команды");
            }
        }

        public override void AddCommand()
        {
            foreach (var item in Name)
            {
                Commands.Add(item, new HelpCommand());
            }
        }
    }
}
