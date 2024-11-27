using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Interop;
using System.Xml.Linq;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class GameRequestCommand : BaseCommand
    {
        public GameRequestCommand()
        {
            Name = new string[] { "!сыграй", "#сыграй",  };
            Delay = 30;
            IsRun = false;
            Amount = 5000;
        }

        public override async Task Execute(StreamMessage message)
        {
            var index = message.MessageText.Trim().Length;

            if(index < 8)
            {
                await StreamPlatform.SendMessageHandler($"@{message.DisplayName} ты не  правильно использовал команду, пример: !сыграй с ак103 на рм.", message.PlatformName);
                return;
            }
            var msg = message.MessageText.Trim().Substring(8);
            if(string.IsNullOrEmpty(msg))
            {
                await StreamPlatform.SendMessageHandler($"@{message.DisplayName} ты не  правильно использовал команду, пример: !сыграй с ак103 на рм.", message.PlatformName);
                return;
            }

            var user = await User.GetUserAsync(message.ChannelId);
            if (user == null) return;

            if (user.Score < Amount)
            {
                await StreamPlatform.SendMessageHandler($"@{message.DisplayName} команда !сыграй стоит {Amount} баллов канала, у тебя же {user.Score}, подробнее про балыы канала можно узнать через !help", message.PlatformName);
                return;
            }
            string type = message.PlatformName.ToLower();
            await GameRequest.AddGameRequestAsync(new GameRequest(msg, user.UserId, user.Name, user.Avatar, type));

            await user.SubtractUserScoreAsync(Amount);

            await StreamPlatform.SendMessageHandler($"@{message.DisplayName} твоя просьба сыграть с особыми извращениями записана!", message.PlatformName);

            await Voice.VoiceRunAsync(new string($"{message.DisplayName} оставил задание на игру: {msg} "));


        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new GameRequestCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
