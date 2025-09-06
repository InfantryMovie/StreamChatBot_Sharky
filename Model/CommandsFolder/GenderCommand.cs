using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class GenderCommand : BaseCommand
    {

        public GenderCommand()
        {
            Name = new string[] { "!gender", "!гендер", "!пол" };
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

                
                if (message.MessageText.Trim().Length <= 7 )
                {
                    await StreamPlatform.SendMessageHandler($"@{user.Name} ваш гендер: {user.Gender},  если вы хотели изменить свой гендер, нужно ввести команду: !гендер М, или !гендер Ж", message.PlatformName);
                    return;
                }

                string[] msgs = message.MessageText.Trim().Split(" ");
                if(msgs.Length > 2 ) 
                {
                    await StreamPlatform.SendMessageHandler($"@{user.Name} если вы хотели изменить свой гендер, нужно ввести команду: !гендер М, или !гендер Ж", message.PlatformName);
                    return;
                }

                string gender = msgs[1].ToUpper();

                if (gender == "M") gender = "М";
                if(gender != "М" && gender != "Ж")
                {
                    await StreamPlatform.SendMessageHandler($"@{user.Name} если вы хотели изменить свой гендер, нужно ввести команду: !гендер М, или !гендер Ж", message.PlatformName);
                    return;
                }

                await user.EditGenderAsync(gender.Trim());

                await StreamPlatform.SendMessageHandler($"@{user.Name} Вы успешно изменили свой гендер на: {gender}.", message.PlatformName);

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка {ex.Message} в методе GenderCommand.Execute");
            }
        }

        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new GenderCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
