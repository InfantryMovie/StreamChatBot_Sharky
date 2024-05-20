using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace ChatBot_Sharky.Model.VoiceFolder
{
    public class MediaPlayerQueue
    {
        MediaPlayer mediaPlayer;
        Queue<string> tracks = new Queue<string>();
        bool IsWork = false;
        SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);
        private void MediaPlayer_MediaOpened(object? sender, EventArgs e)
        {
            //Service.SendMessage("Медиа файл начал воспроизведение");
        }

        private void MediaPlayer_MediaEnded(object sender, EventArgs e)
        {
            //Service.SendMessage("Медиа файл закончил воспроизведение");
            PlayNextTrack();
        }

        public async void AddTrack(string path)
        {
            await Semaphore.WaitAsync();
            try
            {
                await Task.Run(async () =>
                {
                    tracks.Enqueue(path);
                    if(IsWork)
                    {
               
                        while(IsWork)
                        {
                            await Task.Delay(1000);
                        }
                    }

                    if(!IsWork)
                    {
                        IsWork = true;
                        PlayNextTrack();
                    }

                });

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка в методе MediaPlayerQueue.AddTrack: {ex.Message}");
                
            }
            finally { Semaphore.Release(); }
           


        }

        private async void PlayNextTrack()
        {
            if (tracks.Count > 0)
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    //Service.SendMessage("Запускаю воспроизведение звука");
                    string path = tracks.Dequeue();
                    mediaPlayer = new MediaPlayer();
                    mediaPlayer.MediaEnded += (sender, e) => {
                        //Service.SendMessage("Медиа файл закончил воспроизведение");
                        MediaPlayer player = (MediaPlayer)sender;
                        player.Close();
                        IsWork = false;
                    };
                    mediaPlayer.MediaFailed += MediaPlayer_MediaFailed;
                    mediaPlayer.MediaOpened += MediaPlayer_MediaOpened;
                    mediaPlayer.Open(new Uri(path, UriKind.RelativeOrAbsolute));
                    mediaPlayer.Volume = 1;
                    mediaPlayer.Play();

                });
            }


        }

        private void MediaPlayer_MediaFailed(object? sender, ExceptionEventArgs e)
        {
            Service.SendMessage($"ошибка {e.ErrorException.Message} вызвана методом MediaPlayerQueue.MediaPlayer_MediaFailed");
        }
    }
}
