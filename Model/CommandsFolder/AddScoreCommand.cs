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
                if (!message.IsChatOwner || !message.IsChatModerator)
                    return;

                string[] messages = message.MessageText.Split(' ');
                string name = messages[1];
                string scoreUpCount = messages[2];
                var user = await User.GetUserAsync(name);
                int scoreUp = 0;

                if (user == null)
                {
                    //await youtube.SendMessage($"@{message.DisplayName} пользователь с ником \"{name}\" не найден.");
                    foreach (var item in StreamPlatform.StreamPlatforms)
                    {
                        if (!item.IsOnline && item.PlatformName != message.PlatformName)
                            continue;

                        await item.SendMessage($"@{message.DisplayName} пользователь с ником \"{name}\" не найден.");
                    }
                    return;
                }
                if (!Int32.TryParse(scoreUpCount, out scoreUp))
                {
                    //await youtube.SendMessage($"@{message.DisplayName} число введено некорретно, пример ввода \"!addscore InfantryMovie 500\"");
                    foreach (var item in StreamPlatform.StreamPlatforms)
                    {
                        if (!item.IsOnline && item.PlatformName != message.PlatformName)
                            continue;

                        await item.SendMessage($"@{message.DisplayName} число введено некорретно, пример ввода \"!addscore InfantryMovie 500\"");
                    }
                    return;
                }
                else
                {
                    scoreUp = Int32.Parse(scoreUpCount);
                    await user.AddUserScoreAsync(scoreUp);
                    //await youtube.SendMessage($"@{name} добрый человек {message.DisplayName} подкинул тебе {scoreUp} баллов, теперь у тебя целых {user.Score} баллов!");
                    foreach (var item in StreamPlatform.StreamPlatforms)
                    {
                        if (item == null) continue;
                        if (!item.IsOnline && item.PlatformName != message.PlatformName)
                            continue;

                        await item.SendMessage($"@{name} добрый человек {message.DisplayName} подкинул тебе {scoreUp} баллов, теперь у тебя целых {user.Score} баллов!");
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе AddScoreCommand.Execute");
            }
        }

        public override void AddCommand()
        {
            foreach (var item in Name)
            {
                Commands.Add(item, new AddScoreCommand());
            }
        }
    }
}