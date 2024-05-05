using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Linq;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class DonateCommand : BaseCommand
    {
        public DonateCommand()
        {
            Name = new string[] { "!донат", "#донат", "!donat", "#donat", "!donate", "#donate", "!пакости", "#пакости" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }

        public override async Task Execute(StreamMessage message)
        {
            await StreamPlatform.SendMessageHandler(@"Поддержать стримера можно перейдя по ссылке: https://www.donationalerts.com/r/infantrymovie", message.PlatformName);               
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new DonateCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
