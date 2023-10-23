using ChatBot_Sharky.Model.CommandsFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.SoundFolder
{
    public abstract class BaseSound
    {
        public static Dictionary<string, BaseSound> Commands = new Dictionary<string, BaseSound>();
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);

        public static bool IsRun { get; set; }
        public string FullName { get; set; }
        public string FullPath { get; set; }
        public string[] CommandName { get; set; }
        public string Type { get; set; } // basic/emotion/screamer
        public int Cost { get; set; }

        public abstract void Execute(StreamMessage message);
        public abstract Task AddSound();
        public static async Task LoadAllCommands()
        {
            await Task.Run(async () =>
            {
                CheerSound cheerSound = new CheerSound();
                await cheerSound.AddSound();

                FatalitySound fatality = new FatalitySound();
                await fatality.AddSound();

                HeadShotSound headShotSound = new HeadShotSound();
                await headShotSound.AddSound();

                LoLSound loLSound = new LoLSound();
                await loLSound.AddSound();
            });
        }
    }
}
