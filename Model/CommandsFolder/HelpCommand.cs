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
            await Task.Run(async () => 
            {
                if(message.PlatformName == "youtube")
                {
                    var youtube = await YouTube.GetYouTube();
                    if (youtube == null)
                        return;

                    await youtube.SendMessage($"Баллы копятся когда пишите сообщения от 10 символов + 100% от доната переходят в баллы если ник в донате указан в точности как на ютубе. Список команд: !команды");
                    
                }
                if (message.PlatformName == "trovo")
                {

                }
            });
        }

        public override async Task AddCommand()
        {
            await Task.Run(() =>
            {
                foreach (var item in Name)
                {
                    Commands.Add(item, new HelpCommand());
                }
            });
        }
    }
}
