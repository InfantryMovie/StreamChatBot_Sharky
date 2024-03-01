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
            await StreamPlatform.SendMessageHandler("Заказать музыку можно по ссылке: https://donateall.online/s/infantrymovie | Узнать какая песня сейчас играет можно с командой !чтоиграет", message.PlatformName);
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new MusicCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
