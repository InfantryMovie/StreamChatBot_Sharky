using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.SoundFolder
{
    internal class Donation5000Sound : BaseSound
    {
        public Donation5000Sound()
        {
            FullName = "5000.mp3";
            FullPath = "./DonationAlertsMusic/5000.mp3";
            Type = "donation";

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
                Commands.Add(item, new Donation5000Sound());
            }

            SemaphoreBaseSound.Release();

        }

        public override async void Execute(StreamMessage streamMessage)
        {

            await SoundQueue.RunBasicSound(FullPath);

        }
    }
}
