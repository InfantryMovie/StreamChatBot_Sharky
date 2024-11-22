using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Media.Imaging;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using Emoji.Wpf;
using TextBlock = Emoji.Wpf.TextBlock;
using Image = System.Windows.Controls.Image;
using System.IO;
using System.Net.Http;
using System.Threading;
using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ImageMagick;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ChatBot_Sharky
{
    public class CustomTextBlock : TextBlock
    {
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(CustomTextBlock),
                new PropertyMetadata(string.Empty, OnTextChanged));

        public new string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        private static async void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var block = (CustomTextBlock)d;
            block.Inlines.Clear();

            if (e.NewValue == null)
            {
                return;
            }
            var text = (string)e.NewValue;
            var emojiRegex = new Regex("(?<=:)(\\w+)");
            var matches = emojiRegex.Matches(text);

            if (matches.Count > 0)
            {
                string chatString = text.Trim();
                string sPattern = @"(:[A-z\-_0-9]+)|([http\:\/\/|https\:\/\/][\w\.\-=\?\&_А-я]+[^ \n\r]*)";
                //string[] result = Regex.Split(chatString, sPattern);
                string[] result = Regex.Split(text, @"(\s+)");
                try
                {
                    foreach (string item in result)
                    {
                        if (item.StartsWith(":"))
                        {
                            // Image
                            if (StreamMessage.Emotes.TryGetValue(item.Substring(1), out string emoteUri))
                            {
                                if(emoteUri.Contains(".png") || emoteUri.Contains(".jpg"))
                                {
                                    var emojiImage = new Image
                                    {
                                        Source = new BitmapImage(new Uri(emoteUri)),
                                        Width = 36,
                                        Height = 36,
                                        VerticalAlignment = VerticalAlignment.Bottom
                                    };
                                    block.Inlines.Add(new InlineUIContainer(emojiImage));

                                }
                                else if(!emoteUri.Contains(".png") || !emoteUri.Contains(".jpg"))
                                {
                                    // Загрузка кадров GIF
                                    var gifFrames = LoadGifFrames(emoteUri);

                                    // Создание анимации
                                    if (gifFrames.Count > 0)
                                    {
                                        var animation = new ObjectAnimationUsingKeyFrames();
                                        var totalDuration = TimeSpan.Zero;
                                        foreach (var frame in gifFrames)
                                        {
                                            var keyFrame = new DiscreteObjectKeyFrame(frame, totalDuration);
                                            animation.KeyFrames.Add(keyFrame);
                                            // Задержка между кадрами, можно настроить
                                            totalDuration += TimeSpan.FromMilliseconds(50);
                                        }

                                        var image = new Image { Width = 36, Height = 36 };
                                        Storyboard.SetTarget(animation, image);
                                        Storyboard.SetTargetProperty(animation, new PropertyPath("Source"));

                                        var storyboard = new Storyboard();
                                        storyboard.Children.Add(animation);
                                        storyboard.RepeatBehavior = RepeatBehavior.Forever;
                                        storyboard.Begin();

                                        block.Inlines.Add(new InlineUIContainer(image));
                                    }
                                    else
                                    {
                                        var emojiImage = new Image
                                        {
                                            Source = new BitmapImage(new System.Uri(emoteUri)),
                                            Width = 36,
                                            Height = 36,
                                            VerticalAlignment = VerticalAlignment.Bottom
                                        };
                                        block.Inlines.Add(new InlineUIContainer(emojiImage));
                                    }
                                }

                            }
                            else if (YouTube.youtubeEmojis.TryGetValue(item, out string emotePathYouTube))
                            {
                                var emojiImage = new Image
                                {
                                    Source = new BitmapImage(new System.Uri(emotePathYouTube)),
                                    Width = 36,
                                    Height = 36,
                                    VerticalAlignment = VerticalAlignment.Bottom
                                };
                                block.Inlines.Add(new InlineUIContainer(emojiImage));

                            }
                            else if (VkPlayLive.Emotes.TryGetValue(item, out string emotePathVkPlayLive))
                            {
                                var emojiImage = new Image
                                {
                                    Source = new BitmapImage(new System.Uri(emotePathVkPlayLive)),
                                    Width = 36,
                                    Height = 36,
                                    VerticalAlignment = VerticalAlignment.Bottom
                                };
                                block.Inlines.Add(new InlineUIContainer(emojiImage));
                            }
                            else if (Twitch.Emotes.TryGetValue(item, out string emotePathTwitch))
                            {
                                var emojiImage = new Image
                                {
                                    Source = new BitmapImage(new System.Uri(emotePathTwitch)),
                                    Width = 36,
                                    Height = 36,
                                    VerticalAlignment = VerticalAlignment.Bottom
                                };
                                block.Inlines.Add(new InlineUIContainer(emojiImage));
                            }
                            else if (GoodGame.Emotes.TryGetValue(item, out string emotePathGoodgame))
                            {
                                if (emotePathGoodgame.Contains(".png") || emotePathGoodgame.Contains(".jpg"))
                                {
                                    var emojiImage = new Image
                                    {
                                        Source = new BitmapImage(new System.Uri(emotePathGoodgame)),
                                        MaxWidth = 57,
                                        MaxHeight = 36,
                                        VerticalAlignment = VerticalAlignment.Bottom
                                    };
                                    block.Inlines.Add(new InlineUIContainer(emojiImage));

                                }
                                else if (!emotePathGoodgame.Contains(".png") || !emotePathGoodgame.Contains(".jpg"))
                                {
                                    // Загрузка кадров GIF
                                    var gifFrames = LoadGifFrames(emotePathGoodgame);

                                    // Создание анимации
                                    if (gifFrames.Count > 0)
                                    {
                                        var animation = new ObjectAnimationUsingKeyFrames();
                                        var totalDuration = TimeSpan.Zero;
                                        foreach (var frame in gifFrames)
                                        {
                                            var keyFrame = new DiscreteObjectKeyFrame(frame, totalDuration);
                                            animation.KeyFrames.Add(keyFrame);
                                            // Задержка между кадрами, можно настроить
                                            totalDuration += TimeSpan.FromMilliseconds(50);
                                        }

                                        var image = new Image { Width = 36, Height = 36 };
                                        Storyboard.SetTarget(animation, image);
                                        Storyboard.SetTargetProperty(animation, new PropertyPath("Source"));

                                        var storyboard = new Storyboard();
                                        storyboard.Children.Add(animation);
                                        storyboard.RepeatBehavior = RepeatBehavior.Forever;
                                        storyboard.Begin();

                                        block.Inlines.Add(new InlineUIContainer(image));
                                    }
                                    else
                                    {
                                        var emojiImage = new Image
                                        {
                                            Source = new BitmapImage(new System.Uri(emotePathGoodgame)),
                                            Width = 57,
                                            Height = 36,
                                            VerticalAlignment = VerticalAlignment.Bottom
                                        };
                                        block.Inlines.Add(new InlineUIContainer(emojiImage));
                                    }
                                }
                            }
                            else
                            {
                                block.Inlines.Add(new Run(item));
                            }
                        }
                        else
                        {
                            block.Inlines.Add(new Run($" {item}"));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"ошибка {ex.Message} в CustomTextBlock");
                    throw;
                }

            }
            else
            {
                block.Inlines.Add(new Run(text));
            }


        }

        private static BitmapSource MagickImageToBitmapSource(MagickImage magickImage)
        {
            BitmapSource bitmapSource = null;

            // Создаем bitmap из потока памяти, сохраняя изображение в формате Bmp
            using (var memoryStream = new MemoryStream())
            {
                // Сохраняем magickImage как BMP, потому что для него не нужно указывать PixelFormat при создании BitmapSource
                magickImage.Format = MagickFormat.Bmp;
                magickImage.Write(memoryStream);
                memoryStream.Position = 0;

                bitmapSource = BitmapFrame.Create(memoryStream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                bitmapSource.Freeze(); // Делаем изображение "замороженным", чтобы его можно было использовать в UI потоке
            }

            return bitmapSource;
        }


        private static BitmapSource BitmapToBitmapSource(System.Drawing.Bitmap bitmap)
        {
            var bitmapData = bitmap.LockBits(
                new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                ImageLockMode.ReadOnly, bitmap.PixelFormat);

            var bitmapSource = BitmapSource.Create(
                bitmapData.Width, bitmapData.Height,
                bitmap.HorizontalResolution, bitmap.VerticalResolution,
                PixelFormats.Bgra32, null,
                bitmapData.Scan0, bitmapData.Stride * bitmapData.Height, bitmapData.Stride);

            bitmap.UnlockBits(bitmapData);
            bitmapSource.Freeze(); // Делаем изображение "замороженным", чтобы его можно было использовать в UI потоке

            return bitmapSource;
        }

        private static List<BitmapSource> LoadGifFrames(string gifPath)
        {
            var frames = new List<BitmapSource>();
            try
            {
                using (var collection = new MagickImageCollection(gifPath))
                {
                    foreach (MagickImage frame in collection)
                    {
                        frame.Resize(57, 36); // Адаптируйте размер при необходимости
                        var bitmapSource = MagickImageToBitmapSource(frame);
                        frames.Add(bitmapSource);
                    }
                }
            }
            catch (Exception ex)
            {
                // Обработка ошибок загрузки файла
                Console.WriteLine($"Ошибка при загрузке GIF: {ex.Message}");
            }
            return frames;
        }



        private static void OnTextChangedOld(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var block = (CustomTextBlock)d;
            block.Inlines.Clear();

            var text = (string)e.NewValue;
            var emojiRegex = new Regex("(?<=:)(\\w+)");
            var matches = emojiRegex.Matches(text);

            if (matches.Count == 0)
            {
                block.Inlines.Add(new Run(text));
                return;
            }
            text = text.Replace(":", " :");
            var parts = text.Split();

            foreach (var item in parts)
            {
                if (item.StartsWith(":"))
                {
                    var emojiId = item.Substring(1);
                    if (emojiId.StartsWith("sub"))
                    {
                        /*var emojiPath = $"https://custom-file.trovo.live/file/custom_emote/{emojiId}.png";

                        var emojiImage = new Image
                        {
                            Source = new BitmapImage(new Uri(emojiPath)),
                            Width = 26,
                            Height = 26
                        };*/ 

                        block.Inlines.Add(new Run(item));
                    }
                    else
                    {
                        var emojiPath = $"https://img.trovo.live/emotes/{emojiId}.png";

                        var emojiImage = new Image
                        {
                            Source = new BitmapImage(new Uri(emojiPath)),
                            MaxWidth = 57,
                            MaxHeight = 36
                        };

                        block.Inlines.Add(new InlineUIContainer(emojiImage));
                    }

                }
                else
                {
                    block.Inlines.Add(new Run($" {item}"));
                }
            }


        }
    }
}
