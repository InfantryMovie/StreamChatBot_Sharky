using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.SoundFolder
{
    public class ManaSound : BaseSound
    {
        public ManaSound()
        {
            FullName = "TrovoMana.mp3";
            FullPath = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\TrovoMana.mp3";
            Type = "basic";

        }

        public async Task RunSound()
        {
            await SoundQueue.RunBasicSound(FullPath);
        }

        public override async Task AddSound()
        {
            await SemaphoreBaseSound.WaitAsync();

            foreach (var item in CommandName)
            {
                Commands.Add(item, new ManaSound());
            }

            SemaphoreBaseSound.Release();

        }

        public override async void Execute(StreamMessage streamMessage)
        {

            await SoundQueue.RunBasicSound(FullPath);

        }
    }
}
