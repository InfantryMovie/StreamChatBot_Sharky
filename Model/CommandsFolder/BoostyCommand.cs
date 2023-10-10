using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class BoostyCommand : BaseCommand
    {
        public BoostyCommand()
        {
            Name = new string[] { "!бусти", "#бусти", "!boosty", "#boosty" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            var youtube = await YouTube.GetYouTube();
            if (youtube == null)
                return;

            await youtube.SendMessage(@"На бусти уже больше 300 роликов из закадрии, присоединяйся к банде: https://boosty.to/infantrymovie");
        }


        public override async Task AddCommand()
        {
            await Task.Run(() =>
            {
                foreach (var item in Name)
                {
                    Commands.Add(item, new BoostyCommand());
                }
            });
        }
    }
}
