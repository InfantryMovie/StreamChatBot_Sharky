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
            Name = new string[] { "!чтоиграет", "#чтоиграет", "!whatisplay", "#whatisplay", "!чтоиграет?", "#чтоиграет?", "#что играет", "!что играет", "!что играет?", "#что играет?", "!трек", "#трек", "!track", "#track" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            //DonateAllOnline donateAllOnline = new DonateAllOnline();
            string result = "Моя не знать /=";//await donateAllOnline.GetSongsCurrent();
            if (result == "ошибка")
            {
                Service.SendMessage($"Не получилось использовать команду Execute в WhatIsPlayCommand");
                return;

            }

            await StreamPlatform.SendMessageHandler($"@{message.DisplayName}, {result}", message.PlatformName);
               
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new WhatIsPlayCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
