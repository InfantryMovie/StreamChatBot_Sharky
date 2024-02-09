using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class MyScoreCommand : BaseCommand
    {

        public MyScoreCommand()
        {
            Name = new string[] { "!myscore", "#myscore", "!баллы", "#баллы", "!стат", "#стат", "!stat", "#stat", "!баланс", "#баланс", "!balance", "#balance", "!моибаллы", "#моибаллы", "!балл", "#балл" };
            Delay = 0;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            try
            {
                var user = await User.GetUserAsync(message.ChannelId);
                if (user == null)
                    return;

                foreach (var item in StreamPlatform.StreamPlatforms)
                {
                    if(item == null) continue;

                    if (!item.IsOnline && item.PlatformName != message.PlatformName)
                        continue;

                    await item.SendMessage($"@{user.Name} ваш баланс: {user.Score}");
                }
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе MyScoreCommand.Execute");
            }
        }

        public override void AddCommand()
        {
            foreach (var item in Name)
            {
                Commands.Add(item, new MyScoreCommand());
            }
        }
    }
}
