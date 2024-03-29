using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class TrovoCommand : BaseCommand
    {
        public TrovoCommand()
        {
            Name = new string[] { "!трово", "#трово", "!trovo", "#trovo" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            await StreamPlatform.SendMessageHandler("Наш канал на Trovo: https://trovo.live/s/InfantryMovie", message.PlatformName);
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new TrovoCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
