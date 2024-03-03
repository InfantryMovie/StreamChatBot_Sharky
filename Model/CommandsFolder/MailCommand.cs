using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.UserFolder;
using System.IO;
using ChatBot_Sharky.Model.VoiceFolder;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class MailCommand : BaseCommand
    {
        public MailCommand()
        {
            Name = new string[] { "!почта", "#почта", "!голос", "#голос" };
            Delay = 30;
            IsRun = false;
            Amount = 150;
        }
        public override async Task Execute(StreamMessage message)
        {
            try
            {
                string _msg = message.MessageText.Trim();

                bool isFree = false; //команда бесплатна для вип юзеров, автора канала, модераторов

                if (message.IsVipUser || message.IsChatOwner || message.IsChatModerator)
                    isFree = true;

                if (isFree)
                {
                    if (_msg.StartsWith('#'))
                    {
                        _msg = _msg.Substring(_msg.IndexOf('#') + 6);
                    }
                    if (_msg.StartsWith('!'))
                    {
                        _msg = _msg.Substring(_msg.IndexOf('!') + 6);
                    }

                    string name = "";
                    var user = await User.GetUserAsync(message.ChannelId);

                    if(user == null)
                    {
                        name = message.DisplayName;
                    }
                    else
                    {
                        if (user.AlternativeName != "")
                        {
                            name = user.AlternativeName;
                        }
                        else
                        {
                            name = message.DisplayName;
                        }
                    }


                    _msg = $"{name} говорит " + _msg;
                    await Server.SendMessage(message, "pochta");
                    await Voice.VoiceRunAsync(_msg);
                }
                else
                {


                    var user = await User.GetUserAsync(message.ChannelId);

                    if (user == null)
                        return;

                    if (user.Score < Amount)
                    {
                        await StreamPlatform.SendMessageHandler($"{user.Name} у тебя не достаточно баллов, твой баланс {user.Score}", message.PlatformName);
                        return;
                        
                    }

                    if (_msg.StartsWith('#'))
                    {
                        _msg = _msg.Substring(_msg.IndexOf('#') + 6);
                    }
                    if (_msg.StartsWith('!'))
                    {
                        _msg = _msg.Substring(_msg.IndexOf('!') + 6);
                    }

                    string name = "";
                    if (user.AlternativeName != "")
                    {
                        name = user.AlternativeName;
                    }
                    else
                    {
                        name = message.DisplayName;
                    }


                    await user.SubtractUserScoreAsync(150);
                    await DbSqlite.EditUserScoreAsync(user.UserId, user.Score);

                    await Server.SendMessage(message, "pochta");
                    await Voice.VoiceRunAsync(new string($"{name} говорит " + _msg));

                }
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе MailCommand.Execute");
            }
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new MailCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
