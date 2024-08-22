using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class ServerCommand : BaseCommand
    {
        public ServerCommand()
        {
            Name = new string[] { "!сервер", "#сервер", "!server", "#server" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            await StreamPlatform.SendMessageHandler(@$"@{message.DisplayName}, Наш сервер: https://cwelth.com/l2/", message.PlatformName);
        }


        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new ServerCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
