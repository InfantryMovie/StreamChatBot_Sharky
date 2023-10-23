using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Media;
using Typography.OpenFont;

namespace ChatBot_Sharky.Model.SoundFolder
{
    public class SoundQueue
    {
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
        static SemaphoreSlim SemaphoreRun = new SemaphoreSlim(1, 1);
        static SemaphoreSlim SemaphoreScreamer = new SemaphoreSlim(1, 1);
        static List<SoundQueue> Queue = new List<SoundQueue>();
        static List<SoundQueue> ScreamerQueue = new List<SoundQueue>();

        public static bool IsWork { get; set; }
        public  bool IsVoised { get; set; }
        public string FullName { get; set; }
        public string  FullPath { get; set; }
        public string[] CommandName { get; set; }
        public string Type { get; set; }

        public static async Task AddScreamerQueue(string fullName, string fullPath)
        {
            await SemaphoreScreamer.WaitAsync();
            try
            {
                SoundQueue queue = new SoundQueue()
                {
                    IsVoised = false,
                    FullName = fullName,
                    FullPath = fullPath,
                };
                ScreamerQueue.Add(queue);

                await RunScreamer(queue);

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе SoundQueue.AddScreamerQueue");

            }
            finally { SemaphoreScreamer.Release(); }
        }

        public static async Task RunScreamer(SoundQueue sound)
        {
            try
            {
                if (!ScreamerQueue.Any(s => s.IsVoised == false))
                {
                    return;
                }

                for (int i = 0; i < ScreamerQueue.Count; i++)
                {
                    if (ScreamerQueue[i].IsVoised)
                    {
                        continue;
                    }

                    MediaPlayer mediaPlayerScreamer = new MediaPlayer();
                    mediaPlayerScreamer.MediaFailed += Player_MediaFailed;
                    mediaPlayerScreamer.Open(new Uri(Path.GetFullPath(sound.FullPath), UriKind.RelativeOrAbsolute));
                    mediaPlayerScreamer.Volume = 1;
                    mediaPlayerScreamer.Play();

                    await Task.Delay(7000);
                    sound.IsVoised = true;
                }
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе SoundQueue.Run");
            }
        }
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

        public static async Task RunBasicSound(string fullPath)
        {
            try
            {
                await Task.Run(() => 
                {
                    MediaPlayer mediaPlayerBasicSound = new MediaPlayer();
                    mediaPlayerBasicSound.MediaFailed += Player_MediaFailed;
                    mediaPlayerBasicSound.Open(new Uri(Path.GetFullPath(fullPath), UriKind.RelativeOrAbsolute));
                    mediaPlayerBasicSound.Volume = 0.5;
                    mediaPlayerBasicSound.Play();
                });

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе SoundQueue.RunBasicSound");
            }
        }

        public static async Task Run(SoundQueue sound)
        {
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
                        if (Queue[i].IsVoised)
                        {
                            continue;
                        }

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
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе SoundQueue.Run");
            }
        }

        private static void Player_MediaFailed(object? sender, ExceptionEventArgs e)
        {
            Service.SendMessage($"ошибка {e.ErrorException.Message} вызвана методом SoundQueue.Player_MediaFailed");
        }
    }
}
