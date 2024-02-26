using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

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
            foreach (var item in StreamPlatform.StreamPlatforms)
            {
                if (item == null) continue;
                if (!item.IsOnline && item.PlatformName != message.PlatformName)
                    continue;
                await item.SendMessage(@"На бусти уже больше 300 роликов из закадрии, присоединяйся к банде: https://boosty.to/infantrymovie");
            }

        }


        public override void AddCommand()
        {
            foreach (var item in Name)
            {
                Commands.Add(item, new BoostyCommand());
            }
        }
    }
}
