using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class WhatIsPlayCommand : BaseCommand
    {
        public WhatIsPlayCommand()
        {
            Name = new string[] { "!чтоиграет", "#чтоиграет", "!whatisplay", "#whatisplay", "!чтоиграет?", "#чтоиграет?", "#что играет", "!что играет", "!что играет?", "#что играет?" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            DonateAllOnline donateAllOnline = new DonateAllOnline();
            string result = await donateAllOnline.GetSongsCurrent();
            if (result == "ошибка")
                return;

            foreach (var item in StreamPlatform.StreamPlatforms)
            {
                if (item == null) continue;
                if (!item.IsOnline && item.PlatformName != message.PlatformName)
                    continue;
                await item.SendMessage($"@{message.DisplayName}, {result}");
            }
        }

        public override void AddCommand()
        {
            foreach (var item in Name)
            {
                Commands.Add(item, new WhatIsPlayCommand());
            }
        }
    }
}
