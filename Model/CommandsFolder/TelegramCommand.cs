using ChatBot_Sharky.Model.StreamPlatformFolder;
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
            var youtube = await YouTube.GetYouTube();
            if (youtube == null)
                return;

            await youtube.SendMessage(@"Наш телеграм бункер: https://t.me/InfantryMovieBunker");
        }

        public override async Task AddCommand()
        {
            await Task.Run(() =>
            {
                foreach (var item in Name)
                {
                    Commands.Add(item, new TelegramCommand());
                }
            });
        }
    }
}
