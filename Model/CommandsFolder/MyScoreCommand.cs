using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class MyScoreCommand : BaseCommand
    {

        public MyScoreCommand()
        {
            Name = new string[] { "!myscore", "#myscore", "!баллы", "#баллы", "!стат", "#стат", "!stat", "#stat", "!баланс", "#баланс", "!balance", "#balance", "!моибаллы", "#моибаллы", "!балл", "#балл" };
            Delay = 0;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            try
            {
                var user = await User.GetUserAsync(message.ChannelId);
                if (user == null)
                    return;

                if(message.MessageText.Contains("stat") || message.MessageText.Contains("стат"))
                {
                    var rang = user.GetRank();

                    await StreamPlatform.SendMessageHandler($"@{user.Name} ваш баланс: {user.Score}, Ваш ранг: {rang}, Бонус к баллам: x{User.GetRankRate(user.GetRank())}, Поддержки за все время: {user.TotalDonateAllTime}руб. Баллы начисляются за отправленные вами сообщения и поддержку.", message.PlatformName);
                }
                else
                {
                    await StreamPlatform.SendMessageHandler($"@{user.Name} ваш баланс: {user.Score}, баллы начисляются за отправленные вами сообщения и поддержку.", message.PlatformName);
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе MyScoreCommand.Execute");
            }
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new MyScoreCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
