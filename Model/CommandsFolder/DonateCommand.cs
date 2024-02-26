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
            Name = new string[] { "!донат", "#донат", "!donat", "#donat", "!donate", "#donate" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }

        public override async Task Execute(StreamMessage message)
        {
            foreach (var item in StreamPlatform.StreamPlatforms)
            {
                if (item == null) continue;
                if (!item.IsOnline && item.PlatformName != message.PlatformName)
                    continue;
                await item.SendMessage(@"Поддержать стримера можно донатом, перейдя по ссылке: https://www.donationalerts.com/r/infantrymovie");
            }
        }

        public override void AddCommand()
        {
            foreach (var item in Name)
            {
                Commands.Add(item, new DonateCommand());
            }
        }
    }
}
