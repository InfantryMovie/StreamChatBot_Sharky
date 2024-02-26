using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class MusicCommand : BaseCommand
    {
        public MusicCommand()
        {
            Name = new string[] { "!музыка", "#музыка", "!music", "#music" };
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
                await item.SendMessage(@"Наш телеграм бункер: https://donateall.online/s/infantrymovie");
            }
        }

        public override void AddCommand()
        {
            foreach (var item in Name)
            {
                Commands.Add(item, new MusicCommand());
            }
        }
    }
}
