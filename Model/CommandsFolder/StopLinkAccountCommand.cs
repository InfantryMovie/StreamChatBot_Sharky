using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    internal class StopLinkAccountCommand : BaseCommand
    {
        public StopLinkAccountCommand()
        {
            Name = new string[] { "!linkstop", "!линкстоп"};
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
           
            var _user = await UserFolder.User.GetUserAsync(message.ChannelId);
            if (_user != null)  _user.AwaitUserConnection = string.Empty;

            await StreamPlatform.SendMessageHandler($"{message.DisplayName} процесс привязки аккаунта остановлен",message.PlatformName);
        }


        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new StopLinkAccountCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
