using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class VintageStoryMonsterNameForTitleCommand : BaseCommand
    {
        List<string> MonstersName = new List<string>() 
        {
            "ampel", "bear", "bell", "bullshark", "chiken", "drifterdeep", "drifterdobulehead", "drifternightmare", "drifternormal", "driftertainted", "hhshark",
            "hyena", "locust", "locustcorrupt", "locustsaw", "pig", "shark", "sheep", "shintorika", "tick", "wolf"
        };
        public VintageStoryMonsterNameForTitleCommand()
        {
            Name = new string[] { "!monsters", "#monsters", "!монстры", "#монстры" };
            Delay = 0;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            try
            {
                var user = await Model.UserFolder.User.GetUserAsync(message.ChannelId);
                if (user == null)
                {
                    return;
                }


                string asnwerMsg = "Список монстров рулетки: " + String.Join(", ", MonstersName);

                await StreamPlatform.SendMessageHandler(asnwerMsg, message.PlatformName);


            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе VintageStoryMonsterNameForTitleCommand.Execute");
            }
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new VintageStoryMonsterNameForTitleCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
