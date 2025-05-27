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
using WpfAnimatedGif;
using System.Net;
using TextBox = Emoji.Wpf.TextBox;
using ChatBot_Sharky.ViewModel;
using System.Diagnostics;
using Brushes = System.Windows.Media.Brushes;
using TwitchLib.Communication.Interfaces;


namespace ChatBot_Sharky
{
    public class CustomTextBlock : TextBlock
    {

        public static readonly DependencyProperty ViewModelProperty =
            DependencyProperty.Register(nameof(ViewModel), typeof(StreamMessageViewModel), typeof(CustomTextBlock));

        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(CustomTextBlock),
                new PropertyMetadata(string.Empty, OnTextChanged));

        public StreamMessageViewModel ViewModel
        {
            get => (StreamMessageViewModel)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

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
                                        Width = 40,
                                        Height = 40,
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

                                        foreach (var (frame, delay) in gifFrames)
                                        {
                                            var keyFrame = new DiscreteObjectKeyFrame(frame, totalDuration);
                                            animation.KeyFrames.Add(keyFrame);

                                            // Учитываем задержку между кадрами из GIF
                                            totalDuration += delay;
                                        }

                                        // Автоматически устанавливаем размеры изображения под оригинал GIF
                                        var image = new Image
                                        {
                                            Width = 40,
                                            Height = 40,
                                        };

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
                                            Width = 40,
                                            Height = 40,
                                            VerticalAlignment = VerticalAlignment.Bottom
                                        };
                                        block.Inlines.Add(new InlineUIContainer(emojiImage));
                                    }
                                }

                            }
                            else if (YouTube.youtubeEmojis.TryGetValue(item, out string emotePathYouTube))
                            {
                                if(emotePathYouTube.Contains(".png") || emotePathYouTube.Contains(".jpg"))
                                {
                                    var emojiImage = new Image
                                    {
                                        Source = new BitmapImage(new Uri(emotePathYouTube)),
                                        Width = 40,
                                        Height = 40,
                                        VerticalAlignment = VerticalAlignment.Bottom
                                    };
                                    block.Inlines.Add(new InlineUIContainer(emojiImage));

                                }
                                else if (!emotePathYouTube.Contains(".png") || !emotePathYouTube.Contains(".jpg"))
                                {
                                    // Загрузка кадров GIF
                                    var gifFrames = LoadGifFrames(emotePathYouTube);

                                    // Создание анимации
                                    if (gifFrames.Count > 0)
                                    {
                                        var animation = new ObjectAnimationUsingKeyFrames();
                                        var totalDuration = TimeSpan.Zero;

                                        foreach (var (frame, delay) in gifFrames)
                                        {
                                            var keyFrame = new DiscreteObjectKeyFrame(frame, totalDuration);
                                            animation.KeyFrames.Add(keyFrame);

                                            // Учитываем задержку между кадрами из GIF
                                            totalDuration += delay;
                                        }

                                        // Автоматически устанавливаем размеры изображения под оригинал GIF
                                        var image = new Image
                                        {
                                            Width = 40,
                                            Height = 40,
                                        };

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
                                            Source = new BitmapImage(new System.Uri(emotePathYouTube)),
                                            Width = 40,
                                            Height = 40,
                                            VerticalAlignment = VerticalAlignment.Bottom
                                        };
                                        block.Inlines.Add(new InlineUIContainer(emojiImage));
                                    }
                                }    

                                   

                            }
                            else if (VkPlayLive.Emotes.TryGetValue(item, out string emotePathVkPlayLive))
                            {
                                if (emotePathVkPlayLive.Contains(".png") || emotePathVkPlayLive.Contains(".jpg"))
                                {
                                    var emojiImage = new Image
                                    {
                                        Source = new BitmapImage(new Uri(emotePathVkPlayLive)),
                                        Width = 40,
                                        Height = 40,
                                        VerticalAlignment = VerticalAlignment.Bottom
                                    };
                                    block.Inlines.Add(new InlineUIContainer(emojiImage));

                                }
                                else if (!emotePathVkPlayLive.Contains(".png") || !emotePathVkPlayLive.Contains(".jpg"))
                                {
                                    // Загрузка кадров GIF
                                    var gifFrames = LoadGifFrames(emotePathVkPlayLive);

                                    // Создание анимации
                                    if (gifFrames.Count > 0)
                                    {
                                        var animation = new ObjectAnimationUsingKeyFrames();
                                        var totalDuration = TimeSpan.Zero;

                                        foreach (var (frame, delay) in gifFrames)
                                        {
                                            var keyFrame = new DiscreteObjectKeyFrame(frame, totalDuration);
                                            animation.KeyFrames.Add(keyFrame);

                                            // Учитываем задержку между кадрами из GIF
                                            totalDuration += delay;
                                        }

                                        // Автоматически устанавливаем размеры изображения под оригинал GIF
                                        var image = new Image
                                        {
                                            Width = 40,
                                            Height = 40,
                                        };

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
                                            Source = new BitmapImage(new System.Uri(emotePathVkPlayLive)),
                                            Width = 40,
                                            Height = 40,
                                            VerticalAlignment = VerticalAlignment.Bottom
                                        };
                                        block.Inlines.Add(new InlineUIContainer(emojiImage));
                                    }
                                }
                            }
                            else if (Twitch.Emotes.TryGetValue(item, out string emotePathTwitch))
                            {
                                if (emotePathTwitch.Contains(".png") || emotePathTwitch.Contains(".jpg"))
                                {
                                    var emojiImage = new Image
                                    {
                                        Source = new BitmapImage(new Uri(emotePathTwitch)),
                                        Width = 40,
                                        Height = 40,
                                        VerticalAlignment = VerticalAlignment.Bottom
                                    };
                                    block.Inlines.Add(new InlineUIContainer(emojiImage));

                                }
                                else if (!emotePathTwitch.Contains(".png") || !emotePathTwitch.Contains(".jpg"))
                                {
                                    // Загрузка кадров GIF
                                    var gifFrames = LoadGifFrames(emotePathTwitch);

                                    // Создание анимации
                                    if (gifFrames.Count > 0)
                                    {
                                        var animation = new ObjectAnimationUsingKeyFrames();
                                        var totalDuration = TimeSpan.Zero;

                                        foreach (var (frame, delay) in gifFrames)
                                        {
                                            var keyFrame = new DiscreteObjectKeyFrame(frame, totalDuration);
                                            animation.KeyFrames.Add(keyFrame);

                                            // Учитываем задержку между кадрами из GIF
                                            totalDuration += delay;
                                        }

                                        // Автоматически устанавливаем размеры изображения под оригинал GIF
                                        var image = new Image
                                        {
                                            Width = 40,
                                            Height = 40,
                                        };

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
                                            Source = new BitmapImage(new System.Uri(emotePathTwitch)),
                                            Width = 40,
                                            Height = 40,
                                            VerticalAlignment = VerticalAlignment.Bottom
                                        };
                                        block.Inlines.Add(new InlineUIContainer(emojiImage));
                                    }
                                }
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
                                   
                                    var gifFrames = LoadGifFrames(emotePathGoodgame);

                                    // Создание анимации
                                    if (gifFrames.Count > 0)
                                    {
                                        var animation = new ObjectAnimationUsingKeyFrames();
                                        var totalDuration = TimeSpan.Zero;

                                        // Устанавливаем размеры изображения по первому кадру
                                        int width = gifFrames[0].Frame.PixelWidth;
                                        int height = gifFrames[0].Frame.PixelHeight;

                                        foreach (var (frame, delay) in gifFrames)
                                        {
                                            var keyFrame = new DiscreteObjectKeyFrame(frame, totalDuration);
                                            animation.KeyFrames.Add(keyFrame);

                                            // Учитываем задержку между кадрами из GIF
                                            totalDuration += delay;
                                        }

                                        // Создаем Image для отображения GIF
                                        var image = new Image
                                        {
                                            Width = width, // Устанавливаем ширину из первого кадра
                                            Height = height // Устанавливаем высоту из первого кадра
                                        };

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
                                        // Если анимации нет, показываем статичное изображение
                                        var emojiImage = new Image
                                        {
                                            Source = new BitmapImage(new Uri(emotePathGoodgame)),
                                            Width = 36,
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
               
                string[] allWords = text.Split(" ");

                foreach (string word in allWords)
                {
                    if (word.StartsWith("https"))
                    {
                        if(!await IsImageOrGifAsync(word))
                        {
                            
                            Hyperlink hyperLink = new Hyperlink();
                            hyperLink.NavigateUri = new Uri(word);
                            hyperLink.Inlines.Add("Ссылка "); 
                            hyperLink.ToolTip = word;
                            

                            // Можно задать внешний вид ссылки, например, подчеркивание и синий цвет
                            hyperLink.RequestNavigate += (sender, e) =>
                            {
                                try
                                {
                                    Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri)
                                    {
                                        UseShellExecute = true // обязательно установить true, чтобы вызвать оболочку системы
                                    });
                                }
                                catch (Exception ex)
                                {
                                    Service.SendMessage($"Ошибка открытия ссылки: {ex.Message}");
                                }
                            };

                            // Добавляем гиперссылку в блок
                            TextBlock textBlock = new TextBlock();
                            textBlock.Inlines.Add(hyperLink);

                            block.HorizontalAlignment = HorizontalAlignment.Left;
                            block.Inlines.Add(new InlineUIContainer(textBlock));
                            continue;
                        }
                        if (block.ViewModel != null)
                        {
                            if (block.ViewModel.IsVipUser || block.ViewModel.UserIsAdmin || block.ViewModel.UserIsModerator || block.ViewModel.IsSub)
                            {
                                // Загрузка кадров GIF
                                var gifFrames = LoadGifFrames(word);

                                // Создание анимации
                                var animation = new ObjectAnimationUsingKeyFrames();
                                var totalDuration = TimeSpan.Zero;

                                foreach (var (frame, delay) in gifFrames)
                                {
                                    var keyFrame = new DiscreteObjectKeyFrame(frame, totalDuration);
                                    animation.KeyFrames.Add(keyFrame);

                                    // Учитываем задержку между кадрами из GIF
                                    totalDuration += delay;
                                }

                                // Автоматически устанавливаем размеры изображения под оригинал GIF
                                var image = new Image
                                {
                                    Width = 600,
                                    Height = 400,
                                    Margin = new Thickness(5),
                                    VerticalAlignment = VerticalAlignment.Bottom
                                };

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
                                block.Inlines.Add(new Run(word + " "));
                            }

                            /*if (word.EndsWith(".jpg") || word.EndsWith(".png") || word.EndsWith(".gif") || word.EndsWith(".jpeg") || word.EndsWith(".bmp") || word.EndsWith(".svg") || word.EndsWith(".webp"))
                            {
                                if (block.ViewModel.IsVipUser || block.ViewModel.UserIsAdmin || block.ViewModel.UserIsModerator || block.ViewModel.IsSub)
                                {
                                    if (word.EndsWith(".gif"))
                                    {
                                        // Загрузка кадров GIF
                                        var gifFrames = LoadGifFrames(word);

                                        // Создание анимации
                                        if (gifFrames.Count > 0)
                                        {
                                            var animation = new ObjectAnimationUsingKeyFrames();
                                            var totalDuration = TimeSpan.Zero;

                                            foreach (var (frame, delay) in gifFrames)
                                            {
                                                var keyFrame = new DiscreteObjectKeyFrame(frame, totalDuration);
                                                animation.KeyFrames.Add(keyFrame);

                                                // Учитываем задержку между кадрами из GIF
                                                totalDuration += delay;
                                            }

                                            // Автоматически устанавливаем размеры изображения под оригинал GIF
                                            var image = new Image
                                            {
                                                Width = 600,
                                                Height = 400,
                                            };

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
                                                Source = new BitmapImage(new System.Uri(word)),
                                                Width = 600,
                                                Height = 400,
                                                VerticalAlignment = VerticalAlignment.Bottom
                                            };
                                            block.Inlines.Add(new InlineUIContainer(emojiImage));
                                        }
                                    }
                                    else
                                    {
                                        var emojiImage = new Image
                                        {
                                            Source = new BitmapImage(new System.Uri(word)),
                                            Width = 600,
                                            Height = 400,
                                            VerticalAlignment = VerticalAlignment.Top
                                        };
                                        block.Inlines.Add(new InlineUIContainer(emojiImage));

                                    }
                                }
                                else
                                {
                                    block.Inlines.Add(new Run(word + " "));
                                }

                            }
                            else
                            {
                                TextBox textBox = new TextBox
                                {
                                    Width = double.NaN,
                                    Height = double.NaN,
                                    Margin = new Thickness(0),
                                    VerticalContentAlignment = VerticalAlignment.Center,
                                    Background = new SolidColorBrush(Colors.Transparent),
                                    BorderBrush = Brushes.Transparent,
                                    BorderThickness = new Thickness(0),
                                    FontSize = 16,
                                    FontWeight = FontWeights.Bold,
                                    Foreground = Brushes.Black,
                                    HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
                                    IsReadOnly = true,
                                    SelectionBrush = Brushes.Orange,
                                    SelectionOpacity = 0.3,
                                    TextWrapping = TextWrapping.Wrap,
                                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                                    Text = word + " ",
                                    HorizontalAlignment = HorizontalAlignment.Left,
                                    VerticalAlignment = VerticalAlignment.Center,
                                };




                                block.Background = Brushes.Transparent;
                                block.Foreground = Brushes.Transparent;

                                block.HorizontalAlignment = HorizontalAlignment.Left;
                                block.Inlines.Add(new InlineUIContainer(textBox));
                            }*/


                        }
                    }
                    else
                    {
                        block.Inlines.Add(new Run(word + " "));
                    }
                }
            }
        }

        public static async Task<bool> IsImageOrGifAsync(string url)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(2);
                    var response = await client.SendAsync(new HttpRequestMessage(HttpMethod.Head, url));
                    string contentType = response.Content.Headers.ContentType?.MediaType.ToLower() ?? "";
                    return contentType.StartsWith("image/");
                } 
            }
            catch
            {
                return false;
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
                magickImage.AutoLevel();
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

        private static List<(BitmapSource Frame, TimeSpan Delay)> LoadGifFrames(string gifPath)
        {
            var frames = new List<(BitmapSource, TimeSpan)>();
            
            try
            {
                MagickReadSettings settings = new MagickReadSettings();
                settings.BackgroundColor = MagickColors.Transparent;
                using (var collection = new MagickImageCollection(gifPath, settings))
                {
                    // Определяем размеры исходного изображения из первого кадра
                    int originalWidth = collection[0].Width;
                    int originalHeight = collection[0].Height;
                    collection.Coalesce();

                    foreach (MagickImage frame in collection)
                    {
                        
                           
                         // Получаем задержку для текущего кадра
                         var delay = TimeSpan.FromMilliseconds(frame.AnimationDelay * 10); // Перевод из 1/100s в ms
                        
                        // Преобразуем кадр в BitmapSource
                        var bitmapSource = MagickImageToBitmapSource(frame);

                        // Проверяем, что кадр имеет правильные размеры
                        if (frame.Width != originalWidth || frame.Height != originalHeight)
                        {
                            frame.Resize(originalWidth, originalHeight); // Устанавливаем размеры кадра, чтобы избежать деформации
                           
                        }

                        frames.Add((bitmapSource, delay));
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
