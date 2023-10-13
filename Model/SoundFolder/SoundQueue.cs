using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Media;

namespace ChatBot_Sharky.Model.SoundFolder
{
    public class SoundQueue
    {
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
        static SemaphoreSlim SemaphoreRun = new SemaphoreSlim(1, 1);
        static List<SoundQueue> Queue = new List<SoundQueue>();

        public static bool IsWork { get; set; }
        public  bool IsVoised { get; set; }
        public string FullName { get; set; }
        public string  FullPath { get; set; }
        public string[] CommandName { get; set; }
        public string Type { get; set; }

        public static async Task Add(BaseSound sound)
        {
            await Semaphore.WaitAsync();
            try
            {
                SoundQueue queue = new SoundQueue()
                {
                    IsVoised = false,
                    FullName = sound.FullName,
                    FullPath = sound.FullPath,
                    CommandName = sound.CommandName,
                    Type = sound.Type
                };
                Queue.Add(queue);

                await Run(queue);

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе SoundQueue.Add");

            }
            finally { Semaphore.Release(); }
        }

        public static async Task Run(SoundQueue sound)
        {
            await SemaphoreRun.WaitAsync();
            try
            {
                if (!Queue.Any(s => s.IsVoised == false))
                {
                    return;
                }

                for (int i = 0; i < Queue.Count; i++)
                {
                    if (IsWork)
                    {
                        while (IsWork)
                        {
                            await Task.Delay(1000);
                        }
                    }
                    else
                    {
                        if (Queue[i].IsVoised == false)
                        {
                            IsWork = true;

                            if (sound.Type != "screamer")
                            {
                                MediaPlayer mediaPlayer = new MediaPlayer();
                                mediaPlayer.MediaFailed += Player_MediaFailed;
                                mediaPlayer.Open(new Uri(Path.GetFullPath(sound.FullPath), UriKind.RelativeOrAbsolute));
                                mediaPlayer.Volume = 0.3;
                                mediaPlayer.Play();

                                await Task.Delay(7000);
                                sound.IsVoised = true;
                                IsWork = false;
                                //mediaPlayer.Pause();
                            }

                            if (sound.Type == "screamer")
                            {
                                MediaPlayer mediaPlayer = new MediaPlayer();
                                mediaPlayer.MediaFailed += Player_MediaFailed;
                                mediaPlayer.Open(new Uri(Path.GetFullPath(sound.FullPath), UriKind.RelativeOrAbsolute));
                                mediaPlayer.Volume = 1;
                                mediaPlayer.Play();

                                await Task.Delay(7000);
                                sound.IsVoised = true;
                                IsWork = false;
                                //mediaPlayer.Pause();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе SoundQueue.Run");
            }
            finally { SemaphoreRun.Release(); }
        }

        private static void Player_MediaFailed(object? sender, ExceptionEventArgs e)
        {
            Service.SendMessage($"ошибка {e.ErrorException.Message} вызвана методом SoundQueue.Player_MediaFailed");
        }
    }
}
