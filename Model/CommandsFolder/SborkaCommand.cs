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
    public class SborkaCommand : BaseCommand
    {
        public SborkaCommand()
        {
            Name = new string[] { "!сборка", "#сборка", "!sborka", "#sborka" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            await StreamPlatform.SendMessageHandler(@$"@{message.DisplayName}, сборка: https://www.curseforge.com/minecraft/modpacks/treehouse-in-a-concrete-jungle", message.PlatformName);
        }


        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new SborkaCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
