using ChatBot_Sharky.Model.StreamPlatformFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class MyLinkedAccauntCommand : BaseCommand
    {
        public MyLinkedAccauntCommand()
        {
            Name = new string[] { "!myaccs", "#myaccs", "!моиаккаунты", "#моиаккаунты" };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            var user = await UserFolder.User.GetUserAsync(message.ChannelId);
            if (user != null)
            {
                if(!string.IsNullOrEmpty(user.LinkedAccountsId))
                {
                    var linkedAccs = await DbSqlite.GetUserLinkedAccountAsync(user.LinkedAccountsId);
                    if(linkedAccs != null)
                    {
                        StringBuilder stringBuilder = new StringBuilder();
                        foreach (var id in linkedAccs.LinkedUsersId) 
                        {
                            var u = await UserFolder.User.GetUserAsync(id);
                            if (u != null)
                            {
                                stringBuilder.Append($"[{u.PlatformName}]"+u.Name + " ");
                            }
                        }
                        await StreamPlatform.SendMessageHandler($"{message.DisplayName} твои аккаунты: {stringBuilder.ToString()}", message.PlatformName);
                    }  
                    else
                    {
                        await StreamPlatform.SendMessageHandler($"{message.DisplayName} у тебя нет привязанных аккаунтов", message.PlatformName);
                    }
                }  
                else
                {
                    await StreamPlatform.SendMessageHandler($"{message.DisplayName} у тебя нет привязанных аккаунтов", message.PlatformName);
                }
            }
        }


        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new MyLinkedAccauntCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
