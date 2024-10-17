using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.SoundFolder
{
    public class TrevogaSound : BaseSound
    {
        public TrevogaSound()
        {
            FullName = "trevoga.mp3";
            FullPath = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\Model\SoundFolder\SoundFile\trevoga.mp3";
            Type = "basic";

        }

        public async Task RunSound()
        {
            await SoundQueue.RunBasicSound(FullPath);
        }

        public override async Task AddSound()
        {
            /*await SemaphoreBaseSound.WaitAsync();

            foreach (var item in CommandName)
            {
                Commands.Add(item, new TrevogaSound());
            }

            SemaphoreBaseSound.Release();*/

        }

        public override async void Execute(StreamMessage streamMessage)
        {

            await SoundQueue.RunBasicSound(FullPath);

        }
    }
}
