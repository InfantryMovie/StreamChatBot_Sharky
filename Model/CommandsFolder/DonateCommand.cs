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
            var youtube = await YouTube.GetYouTube();
            if (youtube == null)
                return;

            await youtube.SendMessage(@"Поддержать стримера можно донатом, перейдя по ссылке: https://www.donationalerts.com/r/infantrymovie");
        }

        public override async Task AddCommand()
        {
            await Task.Run(() =>
            {
                foreach (var item in Name)
                {
                    Commands.Add(item, new DonateCommand());
                }
            });
        }
    }
}
