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
            await Task.Run(async () =>
            {
                string _msg = message.MessageText.Trim();

                if (message.PlatformName == "youtube")
                {

                    bool isFree = false;
                    if(message.IsVipUser || message.IsChatOwner || message.IsChatModerator)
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
                        
                        string _userName = message.DisplayName.ToLower().Replace('ё', 'е').Trim();
                        string name = await Voice.RemoveSpecialCharacters(_userName);
                        _msg = $"{name} говорит " + _msg;

                        //WebSocketServerStreamChat.SendMessage(message, "pochta");


                        await Voice.VoiceRunAsync(_msg); 
                    }
                    else
                    {
                        try
                        {
                            bool valid = false;
                            var user = await User.GetUserAsync(message.ChannelId);

                            if (user == null)
                                return;

                            if (user.Score >= 150)
                            {
                                if (_msg.StartsWith('#'))
                                {
                                    _msg = _msg.Substring(_msg.IndexOf('#') + 6);
                                }
                                if (_msg.StartsWith('!'))
                                {
                                    _msg = _msg.Substring(_msg.IndexOf('!') + 6);
                                }

                                await Voice.VoiceRunAsync(new string($"{user.Name} говорит " + _msg));
                                await user.SubtractUserScoreAsync(150);

                                valid = true;
                                await DbSqlite.EditUserScoreAsync(user.UserId, user.Score);
                            }
                            else
                            {
                                valid = false;
                                var youtube = await YouTube.GetYouTube();
                                if (youtube == null)
                                    return;

                                await youtube.SendMessage($"{user.Name} у тебя не достаточно баллов, твой баланс {user.Score}");

                            }

                            if (valid)
                            {
                                //WebSocketServerStreamChat.SendMessage(message, "pochta");
                            }
                        }
                        catch (Exception ex)
                        {
                            Service.AddCrashlog(ex);
                            Service.SendMessage($"ошибка {ex.Message} в методе ChekScoreForVoice");
                        }
                    }
                    
                }
                if (message.PlatformName == "trovo")
                {

                }
            });
        }

        public override async Task AddCommand()
        {
            await Task.Run(() =>
            {
                foreach (var item in Name)
                {
                    Commands.Add(item, new MailCommand());
                }
            });
        }
    }
}
