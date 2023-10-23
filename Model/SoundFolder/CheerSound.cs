using ChatBot_Sharky.Model.CommandsFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ChatBot_Sharky.Model.SoundFolder
{
    public class CheerSound : BaseSound
    {
        public CheerSound()
        {
            CommandName = new[] { "!cheer", "#cheer", "!applause", "#applause", "!handclap", "#handclap", "!аплодисменты", "#аплодисменты", "!браво", "#браво", "!bravo", "#bravo", "!wow", "#wow", "!воу", "#воу" };
            FullName = "Aplodismenti.mp3";
            FullPath = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\Aplodismenti.mp3";
            Cost = 20;
            Type = "emotion";
         
        }

        public override async Task AddSound()
        {
            await Task.Run(() =>
            {
                foreach (var item in CommandName)
                {
                    Commands.Add(item, new CheerSound());
                }
            });
        }

        public override async void Execute(StreamMessage streamMessage)
        {
            var user = await User.GetUserAsync(streamMessage.ChannelId);
            if(user == null) return;

            if(streamMessage.PlatformName == "youtube")
            {
                var youtube = await YouTube.GetYouTube();
                if (youtube == null) return;

                if(user.Score >= Cost)
                {
                    await user.SubtractUserScoreAsync(Cost);
                    await SoundQueue.Add(new CheerSound());
                }
                else
                {
                    await youtube.SendMessage($"@{user.Name} команда {streamMessage.MessageText} стоит {Cost}, у вас же {user.Score}, чтобы узнать как получить баллы, напишите !help");
                }
            }
            if (streamMessage.PlatformName == "trovo")
            {

            }
        }

        
    }
}
