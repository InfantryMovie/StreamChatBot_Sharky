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

                if(await WarFaceUserTeammate.ChekContainTeammateAsync(message.ChannelId))
                {
                    await StreamPlatform.SendMessageHandler($"@{message.DisplayName} ты уже записан на игру, если хочешь записаться еще раз попроси Дамира удалить тебя из списка.", message.PlatformName);
                    return;
                }    

                /*if (DateTime.Parse(DateTime.Now.ToString("t")) >= DateTime.Parse("21:00"))
                {
                    await StreamPlatform.SendMessageHandler($"@{message.DisplayName} Запись на игру доступна с 18:00 до 21:00 по мск, сейчас {DateTime.Now.ToString("t")}", message.PlatformName);
                    return;
                }*/

                if (nick == "" || nick == null)
                {

                    await StreamPlatform.SendMessageHandler($"@{message.DisplayName} ты не правильно написал команду, вот пример: #играть ИнфантриМен__ только вместо моего ника напиши свой", message.PlatformName);
                    return;
                }

                bool isVip = await VipUser.ChekContainsUser(user.UserId);
                if (!isVip)
                {
                    if (user.Score < Amount)
                    {
                        await StreamPlatform.SendMessageHandler($"@{user.Name} у тебя не хватает баллов! Стоимость данной команды 200 баллов, у тебя же {user.Score}, баллы начисляются за отправленные тобой сообщения и поддержку.", message.PlatformName);
                        return;
                    }

                    await user.SubtractUserScoreAsync(Amount);
                    await WarFaceUserTeammate.AddTeammateAsync(user, nick, message.ProfileImageUrl, message.PlatformName);
                }
                else
                {
                    await WarFaceUserTeammate.AddTeammateAsync(user, nick, message.ProfileImageUrl, message.PlatformName);
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе AddTeammateHandler");
            }
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new WarFaceTeammateAddCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}