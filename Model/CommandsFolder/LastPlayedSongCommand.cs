using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class LastPlayedSongCommand : BaseCommand
    {
        public LastPlayedSongCommand()
        {
            Name = new string[] { "!чтоиграло", "#чтоиграло", "!чтоиграло?", "#чтоиграло?", "!что играло?", "#что играло?", "!что играло", "#что играло" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            if (DonateAllOnline.LastPlayedSong == null)
            {
                if(DonateAllOnline.NowPlayedSong == null)
                {
                    await StreamPlatform.SendMessageHandler($"@{message.DisplayName}, видимо музыку еще не заказывали, нет данных о предыдущей музыки, заказать музыку можно по команде !музыка", message.PlatformName);
                }
                else
                {
                    await StreamPlatform.SendMessageHandler($"@{message.DisplayName}, сегодня был только 1 заказ музыки, и она сейчас играет! {DonateAllOnline.NowPlayedSong} - {DonateAllOnline.NowPlayedSongUrl}", message.PlatformName);
                }
                return;
            }
            
            await StreamPlatform.SendMessageHandler($"@{message.DisplayName}, ранее играла компазиция {DonateAllOnline.LastPlayedSong} - {DonateAllOnline.LastPlayedSongUrl}", message.PlatformName);

        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new LastPlayedSongCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
