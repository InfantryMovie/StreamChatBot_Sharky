using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class TodoCommand : BaseCommand
    {
        public TodoCommand()
        {
            Name = new string[] { "!todo", "#todo", "!туду", "#туду"  };
            Delay = 30;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            string[] msgs = message.MessageText.Trim().Split(' ');
            if (msgs.Length <= 1)
            {
                Service.SendMessage($"Команда Todo с ошибкой, написали: {message.MessageText}");
                return;
            }

            string todo = string.Empty;

            if (message.MessageText.StartsWith("!todo"))
            {
                todo = message.MessageText.Trim().Replace("!todo","");
            }
            else
            {
                todo = message.MessageText.Trim().Replace("#todo", "");
            }


            await DbSqlite.AddTodoAsync(message.ChannelId, todo);
            await SettingMainContext.AddTodoViewModelAsyns(message.ChannelId, todo, false);

            Service.SendMessage($"{message.DisplayName} добавил новую тудушку: {todo}");
            await StreamPlatform.SendMessageHandler($"{message.DisplayName} добавил новую тудушку.", message.PlatformName);
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new TodoCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
