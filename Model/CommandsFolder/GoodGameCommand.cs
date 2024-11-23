using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using TwitchLib.Api.Helix.Models.Charity.GetCharityCampaign;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class GoodGameCommand : BaseCommand
    {
        public GoodGameCommand()
        {
            Name = new string[] { "!goodgame", "!гудгейм", "!gg", };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            await StreamPlatform.SendMessageHandler("Наш канал на GoodGame: https://goodgame.ru/InfantryMovie", message.PlatformName);
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new GoodGameCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
