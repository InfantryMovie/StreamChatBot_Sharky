using ChatBot_Sharky.Model.ChallengeFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using ChatBot_Sharky.ViewModel;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class SoloChallengeCommand : BaseCommand
    {
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);
        public SoloChallengeCommand()
        {
            Name = new string[] { "!solochallenge", "#solochallenge", "!солочеллендж", "#солочеллендж", "!солочелендж" , "#солочелендж" };
            Delay = 0;
            IsRun = false;
            Amount = 1000;
        }
        public override async Task Execute(StreamMessage message)
        {
            try
            {
                var youtube = await YouTube.GetYouTube();
                var _user = await User.GetUserAsync(message.ChannelId);
                if (_user == null)
                    return;

                if(_user.Score < Amount)
                {
                    await youtube.SendMessage($"@{_user.Name} комманда !солочеллендж стоит {Amount} баллов, у вас же {_user.Score}, чтобы узнать как получить баллы напишите !help");
                }

                int id = await SoloChallenge.GetChallengeCount() + 1;

                await Semaphore.WaitAsync();
                try
                {
                    SoloChallenge.Challenges.Add(new SoloChallenge()
                    {
                        IdChallenge = id,
                        CreaterName = _user.Name,
                        Description = message.MessageText,
                        IsEnd = false
                    });
                }
                finally
                {
                    Semaphore.Release();
                }


                await _user.SubtractUserScoreAsync(1000);

                await DbSqlite.AddChallangeAsync(id, message.MessageText, _user.Name);
                await SoloChallengeViewModel.AddChallenge(id, _user.Name, message.MessageText);

                await youtube.SendMessage($"@{_user.Name} твой челлендж добавлен в очередь.");

                string[] commandName = message.MessageText.Split(' ');
                string msg = message.MessageText.Substring(message.MessageText.IndexOf(commandName[0]), +1); // убираем начало строки, чтоб не было видно команды !солочеллендж
                await Voice.VoiceRunAsync($"{_user.Name} заказал соло челлендж: {msg}");
                Service.SendMessage($"{_user.Name} заказал соло челлендж: {msg}");

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе SoloChallengeCommand.Execute");
            }
        }

        public override async Task AddCommand()
        {
            await Task.Run(() =>
            {
                foreach (var item in Name)
                {
                    Commands.Add(item, new SoloChallengeCommand());
                }
            });
        }
    }
}
