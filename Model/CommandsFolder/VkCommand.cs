using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class VkCommand : BaseCommand
    {
        public VkCommand()
        {
            Name = new string[] { "!вк", "#вк", "!vk", "#vk"  };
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

                await item.SendMessage(@"Наша группа вк: https://vk.com/infantryman");
            }

            
        }

        public override void AddCommand()
        {
            foreach (var item in Name)
            {
                Commands.Add(item, new VkCommand());
            }
        }
    }
}
