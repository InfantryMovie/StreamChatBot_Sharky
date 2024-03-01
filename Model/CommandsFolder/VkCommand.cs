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
            await StreamPlatform.SendMessageHandler("Мои группы вк:\nhttps://vk.com/infantryman - для InfantryMan Damir\nhttps://vk.com/club131955596 - для Damir Live", message.PlatformName);  
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new VkCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
