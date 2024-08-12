using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class TwitchCommand : BaseCommand
    {
        public TwitchCommand()
        {
            Name = new string[] { "!твич", "#твич", "!twitch", "#twitch" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }

        public override async Task Execute(StreamMessage message)
        {
            await StreamPlatform.SendMessageHandler("Мой канал на Твич: https://www.twitch.tv/infantrymovie", message.PlatformName);
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new TwitchCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
