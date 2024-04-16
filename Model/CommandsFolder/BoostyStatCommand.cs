using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class BoostyStatCommand : BaseCommand
    {
        public BoostyStatCommand()
        {
            Name = new string[] { "!бустистат", "#бустистат", "!бусти стат", "#бусти стат", "!boostystat", "#boostystat", "!boosty stat", "#boosty stat" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            try
            {
                var user = await User.GetUserAsync(message.ChannelId);
                if (user == null) { return; }

                if (string.IsNullOrEmpty(user.LinkedAccountsId))
                {
                    await StreamPlatform.SendMessageHandler($"@{user.Name} у вас нет привязанных аккаунтов", message.PlatformName);
                    return;
                }
                var boostyUser = await DbSqlite.GetBoostyUserAsync(user.LinkedAccountsId);
                if(boostyUser == null) 
                {
                    await StreamPlatform.SendMessageHandler($"@{user.Name} у вас нет привязанного бусти аккаунта", message.PlatformName);
                    return; 
                }

                string responseMsg = $"@{message.DisplayName} ваш бусти аккаунт {boostyUser.Name}: ";
                var nextPayTime = boostyUser.NextPayTime;
                if(nextPayTime > 0)
                {
                    var nextPayTimeDate = BoostyUser.ConvertUnixTimeSecondsToDateTime(nextPayTime);
                    if(nextPayTimeDate != null)
                    {
                        var dateNetPay = DateTime.Parse(nextPayTimeDate.ToString());
                        responseMsg += $"дата следующего списания {dateNetPay.ToString("g")} текущая подписка {boostyUser.SubLvl} {boostyUser.Price}RUB | ";
                    }
                }
                var offTime = boostyUser.OffTime;
                if (offTime > 0)
                {
                    var offTimeDate = BoostyUser.ConvertUnixTimeSecondsToDateTime(offTime);
                    if (offTimeDate != null)
                    {
                        var offDateTime = DateTime.Parse(offTimeDate.ToString());
                        responseMsg += $"дата отписки от канала: {offDateTime.ToString("g")}, текущая подписка {boostyUser.SubLvl} {boostyUser.Price}RUB | ";
                    }
                }

                if(responseMsg == $"@{message.DisplayName} ваш бусти аккаунт {boostyUser.Name}: ")
                {
                    //ни одна дата не проставлена, вывести общую инфу
                    await StreamPlatform.SendMessageHandler($"@{responseMsg}Уровень подписки {boostyUser.SubLvl} {boostyUser.Price}RUB, общая сумма поддержки за все время {boostyUser.Payments}RUB", message.PlatformName);
                }
                else
                {
                    //даты проставлены
                    responseMsg += $"Общая сумма поддержки за все время {boostyUser.Payments}RUB";
                    await StreamPlatform.SendMessageHandler(responseMsg, message.PlatformName);
                }

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка {ex.Message} в методе BoostyStatCommand.Execute");

            }

        }


        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new BoostyStatCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
