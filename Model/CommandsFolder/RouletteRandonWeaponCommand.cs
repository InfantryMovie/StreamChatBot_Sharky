using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.CommandsFolder
{
    public class RouletteRandonWeaponCommand : BaseCommand
    {
        public RouletteRandonWeaponCommand()
        {
            Name = new string[] { "!рулетка", "#рулетка", "!roulette", "#roulette", "!roulete", "#roulete" };
            Delay = 30;
            IsRun = false;
            Amount = 10000;
        }
        public override async Task Execute(StreamMessage message)
        {
            var user = await User.GetUserAsync(message.ChannelId);
            if (user == null) { return; }

            if(user.Score < Amount)
            {
                await StreamPlatform.SendMessageHandler($"@{user.Name} команда !рулетка стоит {Amount}, у тебя же {user.Score}", message.PlatformName);
                return;
            }

            await user.SubtractUserScoreAsync(Amount);
            await StreamPlatform.SendMessageHandler($"@{user.Name} крутим рулетку для тебя! Осталось баллов: {user.Score}", message.PlatformName);
            await Voice.VoiceRunAsync($"Шельмец с ником {user.Name} хочет извращений! Крутим рулетку, Дамир - извини!");
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { RouletteRandowWeaponWindow.Start(user.Name, 1, 333,1,1); });
        }


        public async override Task AddCommandAsync()
        {
            await SemaphoreBaseCommand.WaitAsync();

            foreach (var item in Name)
            {
                Commands.Add(item, new RouletteRandonWeaponCommand());
            }

            SemaphoreBaseCommand.Release();
        }
    }
}
