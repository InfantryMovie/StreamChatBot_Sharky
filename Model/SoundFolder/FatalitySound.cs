using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.SoundFolder
{
    public class FatalitySound : BaseSound
    {
        public FatalitySound()
        {
            CommandName = new[] { "!фаталити", "#фаталити", "!fatality", "#fatality",  };
            FullName = "Fataliti.mp3";
            FullPath = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\Fataliti.mp3";
            Cost = 20;
            Type = "emotion";

        }

        public override async Task AddSound()
        {
            await Task.Run(() =>
            {
                foreach (var item in CommandName)
                {
                    Commands.Add(item, new FatalitySound());
                }
            });
        }

        public override async void Execute(StreamMessage streamMessage)
        {
            var user = await User.GetUserAsync(streamMessage.ChannelId);
            if (user == null) return;

            if (streamMessage.PlatformName == "youtube")
            {
                var youtube = await YouTube.GetYouTube();
                if (youtube == null) return;

                if (user.Score >= Cost)
                {
                    await user.SubtractUserScoreAsync(Cost);
                    await SoundQueue.Add(new FatalitySound());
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
