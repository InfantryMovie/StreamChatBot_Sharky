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
        public RandomScreamerCommand()
        {
            Name = new string[] { "!screamer", "#screamer", "!скример", "#скример" };
            Delay = 0;
            IsRun = false;
            Amount = 500;
        }
        public override async Task Execute(StreamMessage message)
        {
            await Task.Run(async () =>
            {
                try
                {
                    
                    var user = await User.GetUserAsync(message.DisplayName);

                    if (message.PlatformName == "youtube")
                    {
                        var youtube = await YouTube.GetYouTube();
                        if (user == null)
                        {
                            Service.SendMessage($"пользователь с ником \"{message.DisplayName}\" не найден.");
                            return;
                        }


                        //в переменную mp3Files записываем список всех скримеров в папке screamers, выбираем рандомный файл из списк
                        //получаем полное название и путь, отправляем на озвучку, отнимаем стоимость команды у пользователя.

                        string folderPath = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\screamers";
                        var mp3Files = Directory.GetFiles(folderPath, "*.mp3");
                        var randomIndex = Random.Shared.Next(mp3Files.Length);
                        var randomFilePath = mp3Files[randomIndex];
                        var fullPath = Path.GetFullPath(randomFilePath);
                        var name = Path.GetFileName(randomFilePath);

                        await SoundQueue.AddScreamerQueue(name,fullPath);

                        await user.SubtractUserScoreAsync(Amount);
                    }
                    if (message.PlatformName == "trovo")
                    {
                        if (user == null)
                        {

                        }
                    }
                }
                catch (Exception ex)
                {

                    Service.AddCrashlog(ex);
                    Service.SendMessage($"ошибка {ex.Message} в методе AddScoreCommand.Execute");
                }

            });
        }

        public override async Task AddCommand()
        {
            await Task.Run(() =>
            {
                foreach (var item in Name)
                {
                    Commands.Add(item, new RandomScreamerCommand());
                }
            });
        }
    }
}
