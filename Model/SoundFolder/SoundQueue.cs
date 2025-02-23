using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Media;
using Typography.OpenFont;
using System.Windows;
using ChatBot_Sharky.Model.VoiceFolder;

namespace ChatBot_Sharky.Model.SoundFolder
{
    public class SoundQueue
    {
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
        static SemaphoreSlim SemaphoreRun = new SemaphoreSlim(1, 1);
        static SemaphoreSlim SemaphoreScreamer = new SemaphoreSlim(1, 1);
        static List<SoundQueue> Queue = new List<SoundQueue>();
        static List<SoundQueue> ScreamerQueue = new List<SoundQueue>();
        static MediaPlayer mediaPlayerBasicSound { get; set; } 
        static MediaPlayer mediaPlayerScreamerSound { get; set; } 
        static MediaPlayer mediaPlayerCommandSound { get; set; }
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
                await Semaphore.WaitAsync();
                Queue.Add(queue);
                await Run(queue);
                Semaphore.Release();


            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе SoundQueue.Add");

            }
           
        }

        public static async Task RunBasicSound(string fullPath)
        {
            try
            {
                // Настройка MediaPlayer
               // Service.SendMessage("Вошли в метод RunBasicSound");
                await Application.Current.Dispatcher.InvokeAsync(() => 
                {
                    mediaPlayerBasicSound = new MediaPlayer();
                    mediaPlayerBasicSound.MediaFailed += Player_MediaFailed;
                    mediaPlayerBasicSound.MediaEnded += (sender, e) => {
                        MediaPlayer player = (MediaPlayer)sender;
                        player.Close();
                        Voice.WorkStatus = false;
                       // Service.SendMessage("Плеер в RunBasicSound закончил проигрывание, WorkStatus переводим в false");

                    };
                    mediaPlayerBasicSound.Open(new Uri(Path.GetFullPath(fullPath), UriKind.RelativeOrAbsolute));
                    mediaPlayerBasicSound.Volume = 0.5;
                    mediaPlayerBasicSound.Play();

                });
               // Service.SendMessage("Вышли из метода RunBasicSound");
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
                             Application.Current.Dispatcher.Invoke(() =>
                            {
                                mediaPlayerCommandSound = new MediaPlayer();
                                mediaPlayerCommandSound.MediaFailed += Player_MediaFailed;
                                mediaPlayerCommandSound.MediaEnded += (sender, e) => {
                                    MediaPlayer player = (MediaPlayer)sender;
                                    player.Close();
                                    sound.IsVoised = true;
                                    IsWork = false;
                                };
                                mediaPlayerCommandSound.Open(new Uri(Path.GetFullPath(sound.FullPath), UriKind.RelativeOrAbsolute));
                                mediaPlayerCommandSound.Volume = 0.5;
                                mediaPlayerCommandSound.Play();

                            });

                            
                            
                        }

                        if (sound.Type == "screamer")
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                mediaPlayerScreamerSound = new MediaPlayer();
                                mediaPlayerScreamerSound.MediaFailed += Player_MediaFailed;
                                mediaPlayerScreamerSound.MediaEnded += (sender, e) => {
                                    MediaPlayer player = (MediaPlayer)sender;
                                    player.Close();
                                    sound.IsVoised = true;
                                    IsWork = false;
                                };
                                mediaPlayerScreamerSound.Open(new Uri(Path.GetFullPath(sound.FullPath), UriKind.RelativeOrAbsolute));
                                mediaPlayerScreamerSound.Volume = 2;
                                mediaPlayerScreamerSound.Play();

                            });

                            
                            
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

        private static void MediaPlayerScreamerSound_MediaEnded(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private static void Player_MediaFailed(object? sender, ExceptionEventArgs e)
        {
            Service.SendMessage($"ошибка {e.ErrorException.Message} вызвана методом SoundQueue.Player_MediaFailed");
        }

        private static void Player_MediaEnded(object? sender, EventArgs e)
        {
            MediaPlayer player = (MediaPlayer)sender;
            player.Close(); // Освобождение ресурсов MediaPlayer
        }
    }
}
