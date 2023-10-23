using ChatBot_Sharky.Model.SoundFolder;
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
        static SemaphoreSlim SemaphoreAmountCommand = new SemaphoreSlim(1, 1);

        protected string[] Name { get; set; }
        protected int Amount { get; set; }
        protected int Delay { get ;  set ; }
        protected bool IsRun { get; set ; }

        public abstract Task Execute(StreamMessage message);
        public virtual async Task AddCommand()
        {
           /* await Task.Run(() =>
            {
                foreach (var item in Name)
                {
                    Commands.Add(item, new HelpCommand());
                }
            });*/
        }

        public static async Task<int> GetAmountCommand(string key)
        {
            await SemaphoreAmountCommand.WaitAsync();
            int result = 0;
            try
            {
                if(Commands.ContainsKey(key))
                {
                    BaseCommand command = Commands[key];
                    result = command.Amount;
                }
                return await Task.FromResult(result);
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе GetAmountCommand");
                return await Task.FromResult(result);
                
            }
            finally { SemaphoreAmountCommand.Release(); }
        }
        public static async Task HandleMEssage(StreamMessage message)
        {
            await Semaphore.WaitAsync();
            try
            {
                string[] messages = message.MessageText.ToLower().Split(' ');
                string key = messages[0];
                if (Commands.ContainsKey(key)) // проверка команд
                {
                    BaseCommand command = Commands[key];
                    await command.Execute(message);
                }
                if(BaseSound.Commands.ContainsKey(key)) // проверка команд на звуки
                {
                    BaseSound command = BaseSound.Commands[key];
                    command.Execute(message);
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе HandleMEssage");
            }
            finally
            {
                Semaphore.Release();
            }
           
        }

        public static async Task LoadAllCommands()
        {
            await Task.Run(async () => 
            {
                var tegs = await MyStream.GetStreamTags();
                if(tegs.Count < 0)
                {
                    Service.SendMessage($"Не удалось найти теги стрима. tegs.Count == 0");
                    return;
                }   

                if(!tegs.Contains("minecraft"))
                {
                    //если стрим не по майнкрафту
                    WarFaceTeammateAddCommand warFaceTeammateAddCommand = new WarFaceTeammateAddCommand();
                    await warFaceTeammateAddCommand.AddCommand();

                    HelpCommand helpCommand = new HelpCommand();
                    await helpCommand.AddCommand();

                    MailCommand mailCommand = new MailCommand();
                    await mailCommand.AddCommand();

                    MyScoreCommand scoreCommand = new MyScoreCommand();
                    await scoreCommand.AddCommand();

                    SoloChallengeCommand soloChallenge = new SoloChallengeCommand();
                    await soloChallenge.AddCommand();

                    DonateCommand donateCommand = new DonateCommand();
                    await donateCommand.AddCommand();

                    TelegramCommand telegramCommand = new TelegramCommand();
                    await telegramCommand.AddCommand();

                    VkCommand vkCommand = new VkCommand();  
                    await vkCommand.AddCommand();

                    BoostyCommand boostyCommand = new BoostyCommand();
                    await boostyCommand.AddCommand();

                    AddScoreCommand addScoreCommand = new AddScoreCommand();
                    await addScoreCommand.AddCommand();

                    RandomScreamerCommand randomScreamerCommand = new RandomScreamerCommand();
                    await randomScreamerCommand.AddCommand();

                    Service.SendMessage("команды загружены");

                }
                else
                {
                    //если стрим по майнкрафту


                }
            });
        }
    }
}
