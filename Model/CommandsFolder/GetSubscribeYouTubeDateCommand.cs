using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Linq;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class GetSubscribeYouTubeDateCommand : BaseCommand
    {
        public GetSubscribeYouTubeDateCommand()
        {
            Name = new string[] { "!sub", "#sub", "!subscribe", "#subscribe", "!подписка", "#подписка" };
            Delay = 30;
            IsRun = false;
            Amount = 5000;
        }
        public override async Task Execute(StreamMessage message)
        {
            if(message.PlatformName != "youtube")
            { 
                return;
            }

            var user = await User.GetUserAsync(message.ChannelId);
            if(user == null)
            { return; }

            if(user.Score < 5000)
            {
                await StreamPlatform.SendMessageHandler($"@{message.DisplayName} команда !sub стоит 5000 баллов, твой баланс {user.Score}", message.PlatformName);
                return;
            }
            else
            {
                string date = await YouTube.GetDateSubscribe(message.ChannelId);

                if (!string.IsNullOrEmpty(date))
                {
                    await user.SubtractUserScoreAsync(5000);
                    await StreamPlatform.SendMessageHandler($"@{message.DisplayName} ты подписан на канал с {date}", message.PlatformName);
                }
                else
                {
                    await StreamPlatform.SendMessageHandler($"@{message.DisplayName} у тебя скрыт список каналов на которые ты подписан, если хочешь получить дату подписки на канал, измени эту настройку тут: https://www.youtube.com/account_privacy", message.PlatformName);
                }
            }

            
        }


        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new GetSubscribeYouTubeDateCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
