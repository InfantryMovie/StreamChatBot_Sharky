using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class WarFaceTeammateAddCommand : BaseCommand
    {
        public WarFaceTeammateAddCommand()
        {
            Name = new string[] { "!играть", "#играть" };
            Delay = 0;
            IsRun = false;
            Amount = 200;
        }

        public override async Task Execute(StreamMessage message)
        {
            try
            {
                string nick = message.MessageText.Trim();

                if (nick.StartsWith('#'))
                {
                    nick = nick.Substring(nick.IndexOf('#') + 7);
                }
                if (nick.StartsWith('!'))
                {
                    nick = nick.Substring(nick.IndexOf('!') + 7);
                }


                var user = await User.GetUserAsync(message.ChannelId);
                if (user == null)
                    return;

                if (nick == "" || nick == null)
                {
                   
                    foreach (var item in StreamPlatform.StreamPlatforms)
                    {
                        if (item == null) continue;
                        if (!item.IsOnline && item.PlatformName != message.PlatformName)
                            continue;

                        await item.SendMessage($"@{message.DisplayName} ты не правильно написал команду, вот пример: !играть ИнфантриМен__");
                    }
                    return;
                }

                bool isVip = await VipUser.ChekContainsUser(user.UserId);
                if (!isVip)
                {
                    int amountCommand = await GetAmountCommand("!играть");
                    if (user.Score < amountCommand)
                    {
                        foreach (var item in StreamPlatform.StreamPlatforms)
                        {
                            if (item == null) continue;
                            if (!item.IsOnline && item.PlatformName != message.PlatformName)
                                continue;

                            await item.SendMessage($"@{user.Name} у тебя не хватает баллов! Стоимость данной команды 200 баллов, у тебя же {user.Score}, подробней про баллы в !help");
                        }
                        return;
                    }

                    await user.SubtractUserScoreAsync(amountCommand);
                    await WarFaceUserTeammate.AddTeammateAsync(user, nick);
                }
                else
                {
                    await WarFaceUserTeammate.AddTeammateAsync(user, nick);
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе AddTeammateHandler");
            }
        }

        public override void AddCommand()
        {
            foreach (var item in Name)
            {
                Commands.Add(item, new WarFaceTeammateAddCommand());
            }
        }
    }
}