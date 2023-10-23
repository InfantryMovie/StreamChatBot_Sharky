using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.SoundFolder
{
    public class HeadShotSound : BaseSound
    {
        public HeadShotSound()
        {
            CommandName = new[] { "!headshot", "#headshot", "!hs", "#hs", "!хс", "#хс", "!хеадшот", "#хеадшот" };
            FullName = "HeadShot.mp3";
            FullPath = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\HeadShot.mp3";
            Cost = 20;
            Type = "emotion";

        }

        public override async Task AddSound()
        {
            await Task.Run(() =>
            {
                foreach (var item in CommandName)
                {
                    Commands.Add(item, new HeadShotSound());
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
                    await SoundQueue.Add(new HeadShotSound());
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
