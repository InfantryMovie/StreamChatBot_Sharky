using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class AhShitCommand : BaseCommand
    {
        public AhShitCommand()
        {
            Name = new string[] { "!ahshit", "#ahshit", "!ahshitherewegoagain", "#ahshitherewegoagain" };
            Delay = 0;
            IsRun = false;
            Amount = 200;
        }
        public override async Task Execute(StreamMessage message)
        {
            try
            {

                var user = await User.GetUserAsync(message.ChannelId);

                var youtube = YouTube.GetYouTube();
                if (user == null)
                {
                    Service.SendMessage($"пользователь с ником \"{message.DisplayName}\" не найден.");
                    return;
                }

                if (user.Score < Amount)
                {
                    await StreamPlatform.SendMessageHandler($"@{user.Name} ваш баланс: {user.Score}, стоимость команды: {Amount}", message.PlatformName);
                    return;
                }

                await SoundQueue.RunBasicSound(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\gtaAhShit.mp3");

                await user.SubtractUserScoreAsync(Amount);
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе AhShitCommand.Execute");
            }
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new AhShitCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
