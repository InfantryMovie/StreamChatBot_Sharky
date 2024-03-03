using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class AddScoreCommand : BaseCommand
    {
        public AddScoreCommand()
        {
            Name = new string[] { "!addscore", "#addscore", };
            Delay = 0;
            IsRun = false;
            Amount = 0;
        }

        public override async Task Execute(StreamMessage message)
        {
            try
            {
                if (message.IsChatOwner || message.IsChatModerator)
                {
                    string[] messages = message.MessageText.Split(' ');
                    string name = messages[1];
                    string scoreUpCount = messages[2];
                    var user = await User.GetUserInNameAsync(name);
                    int scoreUp = 0;

                    if (user == null)
                    {
                        await StreamPlatform.SendMessageHandler($"@{message.DisplayName} пользователю с ником {name} не получается начислить баллы, пусть стример сделает это вручную через карточку пользователя", message.PlatformName);
                        
                        return;
                    }
                    if (!Int32.TryParse(scoreUpCount, out scoreUp))
                    {
                        await StreamPlatform.SendMessageHandler($"@{message.DisplayName} число введено некорретно, пример ввода \"!addscore {name} 500\" вы же ввели: \"{message.MessageText}\"", message.PlatformName);
                        return;
                    }
                    else
                    {
                        scoreUp = Int32.Parse(scoreUpCount);
                        await user.AddUserScoreAsync(scoreUp,"system");
                        await StreamPlatform.SendMessageHandler($"@{name} добрый человек {message.DisplayName} подкинул тебе {scoreUp} баллов, теперь у тебя целых {user.Score} баллов!", message.PlatformName);
                        return;
                    }
                }
                    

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
                Commands.Add(item, new AddScoreCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}