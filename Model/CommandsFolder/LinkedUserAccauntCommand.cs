using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class LinkedUserAccauntCommand : BaseCommand
    {
        public LinkedUserAccauntCommand()
        {
            Name = new string[] {"+youtube", "+twitch", "+goodgame", "+vkplaylive", "+trovo" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            string[] msgs = message.MessageText.Split(" ");
            if (msgs.Length != 2)
            {   
                return;
            }

            var _user = await UserFolder.User.GetUserAsync(message.ChannelId);
            if (_user != null) await _user.ChekUserLinked(message.MessageText.Trim(), message);
        }


        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new LinkedUserAccauntCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
