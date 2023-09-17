using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using static System.Net.Mime.MediaTypeNames;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public abstract class BaseCommand
    {
        protected static Dictionary<string, BaseCommand> Commands = new Dictionary<string, BaseCommand>();
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);

        private int delay;
        private bool isRun;

        protected string[] Name { get; set; }
        protected int Delay { get { return delay; } set { delay = value; } }
        protected bool IsRun { get { return isRun; } set { isRun = value; } }

        public abstract Task Execute(StreamMessage message);
        public abstract Task AddCommand();

        public static async Task HandleMEssage(StreamMessage message)
        {
            await Semaphore.WaitAsync();
            try
            {
                await Task.Run(async () =>
                {
                    string[] firstWord = message.MessageText.ToLower().Split(' ');
                    if (Commands.ContainsKey(firstWord[0]))
                    {
                        var command = Commands[firstWord[0]];
                        await command.Execute(message);
                    }
                    else
                    {
                        // Обработка обычного текстового сообщения
                    }
                });
            }
            finally
            {
                Semaphore.Release();
            }
           
        }

        protected static async Task LoadAllCommands()
        {
            await Task.Run(async () => 
            {
                HelpCommand helpCommand = new HelpCommand();
                await helpCommand.AddCommand();
                //остальные команды
            });
        }
    }
}
