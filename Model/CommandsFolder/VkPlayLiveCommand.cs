using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class VkPlayLiveCommand : BaseCommand
    {
        public VkPlayLiveCommand()
        {
            Name = new string[] { "!вкплей", "#вкплей", "!вкплейлайв", "#вкплейлайв", "!vkplay", "#vkplay", "!vkplaylive",
                "#vkplaylive", "!вквидео", "#вквидео", "!vkvideo", "#vkvideo"  };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            await StreamPlatform.SendMessageHandler("Наш канал на VkPlayLive: https://live.vkplay.ru/infantrymovie", message.PlatformName);
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new VkPlayLiveCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
