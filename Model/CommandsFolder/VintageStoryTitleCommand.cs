using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Interop;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class VintageStoryTitleCommand : BaseCommand
    {

        public VintageStoryTitleCommand()
        {
            Name = new string[] { "!титул", "#титул", "!title", "#title"  };
            Delay = 0;
            IsRun = false;
            Amount = 0;
        }
        public override async Task Execute(StreamMessage message)
        {
            try
            {
                var user = await Model.UserFolder.User.GetUserAsync(message.ChannelId);
                if (user == null)
                {
                    return;
                }    

                if (message.MessageText.Trim().Length == 6)
                {
                    var titleResult = await user.GetUserTitlesInVintageStory();

                    if(!String.IsNullOrEmpty(titleResult.msg))
                    {
                        await StreamPlatform.SendMessageHandler($"@{user.Name} {titleResult.msg}", message.PlatformName);
                        return;
                    }

                    if (titleResult.vintageStoryTitle == null) return;


                    var lastTitle = titleResult.vintageStoryTitle.MaxBy(t => t.TitleLevel);
                    if(lastTitle != null)
                    {
                        await StreamPlatform.SendMessageHandler($"@{user.Name} Ваш Титул: {lastTitle.TitleName}, ваш бонус к спавну {lastTitle.MonsterName}: x{lastTitle.BonusSpawn}", message.PlatformName);
                    }

                }

                if (message.MessageText.Trim().Length > 6)
                {
                    //запрос титула конкретного монстра!
                    //например !title wolf или !титул hyena

                    //проверяем корректность имени монстра, есть ли у нас такой?
                    string[] words = message.MessageText.Split(" ");
                    string monsterName = words[words.Length - 1];
                    string monsterTitle = VintageStoryTitle.GetTitleWhisName(monsterName);
                    if(string.IsNullOrEmpty(monsterTitle))
                    {
                        await StreamPlatform.SendMessageHandler($"@{user.Name} Если вы хотели посмотреть титул для конкретного монстра," +
                            $" нужно вводить имя монстра как в рулетке, например !title wolf, вы ввели {message.MessageText.Trim()}", message.PlatformName);
                        return;
                    }

                    //далее нужно проверить есть ли у данного пользователя в истории спинок такой монстр, если есть проверить есть ли титул, и/или сколько нужно до ближайшего титула!

                    var titleResult = await user.GetUserTitlesInVintageStoryWhisMonsterName(monsterName);

                    await StreamPlatform.SendMessageHandler($"{titleResult.msg}", message.PlatformName);

                }



            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе VintageStoryTitleCommand.Execute");
            }
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new VintageStoryTitleCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
