using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.ViewModel;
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
                //Ожидаемый формат команды !играть ник 2 (значит что записывается сразу на 2 игры), цифры может не быть или может быть 1

                string[] words = message.MessageText.Trim().Split(" ");
                if (words.Length < 2) return;

                string command = words[0];
                if (command != "!играть" && command != "#играть")
                {
                    await StreamPlatform.SendMessageHandler($"@{message.DisplayName} ты не правильно написал команду, вот пример: #играть ИнфантриМен только вместо моего ника напиши свой", message.PlatformName);
                    return;
                }

               
                string nick = words[1];

                //получаем число, которое отрожает сколько раз человек хочет с нами поиграть? на сколько игр он записывается?
                int countOfRecords = 1;

                if (words.Length == 3) 
                {
                    if (int.TryParse(words[2], out int count)) 
                    {
                        countOfRecords = count;
                    }
                }

                var user = await User.GetUserAsync(message.ChannelId);
                if (user == null)
                    return;

                if(await WarFaceUserTeammate.ChekContainTeammateAsync(message.ChannelId))
                {
                    //человек уже записан и хочет "продлить"

                    var teammate = await WarFaceUserTeammate.GetTeammate(message.ChannelId);
                    if (teammate == null) return;

                    bool vip = await VipUser.ChekContainsUser(user.UserId);
                    if (!vip)
                    {
                        if (user.Score < Amount * countOfRecords)
                        {
                            await StreamPlatform.SendMessageHandler($"@{user.Name} у тебя не хватает баллов! Стоимость данной команды {200 * countOfRecords} баллов, у тебя же {user.Score}, баллы начисляются за отправленные тобой сообщения и поддержку.", message.PlatformName);
                            return;
                        }

                        await user.SubtractUserScoreAsync(Amount * countOfRecords);
                        teammate.CountOfRecords += countOfRecords;
                        await teammate.UpdateAsync();

                    }
                    else
                    {
                        teammate.CountOfRecords += countOfRecords;
                        await teammate.UpdateAsync();
                    }


                    return;
                }    


                if (nick == "" || nick == null)
                {

                    await StreamPlatform.SendMessageHandler($"@{message.DisplayName} ты не правильно написал команду, вот пример: #играть ИнфантриМен__ только вместо моего ника напиши свой", message.PlatformName);
                    return;
                }

                bool isVip = await VipUser.ChekContainsUser(user.UserId);
                if (!isVip)
                {
                    if (user.Score < Amount * countOfRecords)
                    {
                        await StreamPlatform.SendMessageHandler($"@{user.Name} у тебя не хватает баллов! Стоимость данной команды {200 * countOfRecords} баллов, у тебя же {user.Score}, баллы начисляются за отправленные тобой сообщения и поддержку.", message.PlatformName);
                        return;
                    }

                    await user.SubtractUserScoreAsync(Amount * countOfRecords);
                    await WarFaceUserTeammate.AddTeammateAsync(user, nick, message.ProfileImageUrl, message.PlatformName, countOfRecords);
                }
                else
                {
                    await WarFaceUserTeammate.AddTeammateAsync(user, nick, message.ProfileImageUrl, message.PlatformName, countOfRecords);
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