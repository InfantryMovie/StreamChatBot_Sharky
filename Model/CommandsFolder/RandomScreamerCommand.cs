using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class RandomScreamerCommand : BaseCommand
    {
        //тут нужно добавить возможность вызывать разные скримеры исходя из игры
        //оставить текущий список скримеров, но добавить еще к ним страшные звуки из игры в которую мы стримим
        //например звук гранаты для шутеров, или стрельбы с зади, звуки рычания/нападения монстров с других игры аля винтажка


        public RandomScreamerCommand()
        {
            Name = new string[] { "!скример", "#скример", "!screamer", "#screamer", "!скриммер", "#скриммер", "!scr", "#scr" };
            Delay = 0;
            IsRun = false;
            Amount = 1000;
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

                if(user.Score < Amount)
                {
                    await StreamPlatform.SendMessageHandler($"@{user.Name} ваш баланс: {user.Score}, стоимость рандомного скримера: {Amount}", message.PlatformName);
                    return;
                }
                //в переменную mp3Files записываем список всех скримеров в папке screamers, выбираем рандомный файл из списк
                //получаем полное название и путь, отправляем на озвучку, отнимаем стоимость команды у пользователя.

                string folderPath = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\screamers";
                var mp3Files = Directory.GetFiles(folderPath, "*.mp3");
                var randomIndex = Random.Shared.Next(mp3Files.Length);
                var randomFilePath = mp3Files[randomIndex];
                var fullPath = Path.GetFullPath(randomFilePath);
                var name = Path.GetFileName(randomFilePath);

                await SoundQueue.AddScreamerQueue(name, fullPath);

                await user.SubtractUserScoreAsync(Amount);
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе AddScoreCommand.Execute");
            }
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new RandomScreamerCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
