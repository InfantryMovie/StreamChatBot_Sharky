using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class DiscordCommand : BaseCommand
    {
        public DiscordCommand()
        {
            Name = new string[] { "!dc", "#dc", "!дс","#дс","!discord", "#discord", "!дискорд", "#дискорд" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            string? profileName = await DbSqlite.GetYouTubeProfileName();
            if (string.IsNullOrEmpty(profileName)) return;

            switch (profileName)
            {
                case "Damir Live":

                    await StreamPlatform.SendMessageHandler("Наш дискорд: https://discord.gg/8HrPdf6uvB", message.PlatformName);
                    break;

                default:
                    
                    break;
            }

        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new DiscordCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
