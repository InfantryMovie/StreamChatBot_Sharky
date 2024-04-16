using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using ChatBot_Sharky.ViewModel;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для RouletteRandowWeaponWindow.xaml
    /// </summary>
    public partial class RouletteRandowWeaponWindow : Window
    {
        static SemaphoreSlim Semaphore { get; set; } = new SemaphoreSlim(1,1);
        static RouletteRandowWeaponWindow _rouletteWindow { get; set; } = null;
        private double currentPosition { get; set; } = 0;
        static bool IsRun { get; set; }
        public RouletteRandowWeaponWindow()
        {
            InitializeComponent();
            grid_roulette.Opacity = 0;
            _rouletteWindow = this;
        }
        public static async void Start()
        {
            await Semaphore.WaitAsync();
            try
            {
                if(IsRun)
                {
                    await Task.Run(async () => 
                    {
                        while (IsRun)
                        {
                            await Task.Delay(1000);
                        }

                    });
                }

                if (_rouletteWindow != null) 
                {
                    IsRun = true;
                    await _rouletteWindow.RunRoulette(_rouletteWindow.InitializeRoulette());
                }

                

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе RouletteRandowWeaponWindow.Start");
            }
            finally { Semaphore.Release(); }

        }

        void  ClearRoulette()
        {
            currentPosition = 0;
            DoubleAnimation animation = new DoubleAnimation
            {
                From = 1.0,
                To = 0.0,
                Duration = new Duration(TimeSpan.FromSeconds(1))
            };
            grid_roulette.BeginAnimation(Grid.OpacityProperty, animation); 
            rouletteCanvas.Children.Clear();
            IsRun = false;

        }
        public async Task RunRoulette(string selectedWeapon)
        {
            
            try
            {
                rouletteCanvas.Opacity = 1;
                double desiredPosition = GetDesiredPosition(selectedWeapon);

                DoubleAnimation animation = new DoubleAnimation();
                animation.From = 300;
                animation.To = -desiredPosition;
                animation.Duration = TimeSpan.FromSeconds(5);

                // Задаем квадратичную функцию времени (EaseOut)
                QuadraticEase easingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut };
                animation.EasingFunction = easingFunction;
                animation.Completed += async (s, args) => {
                    StopAtDesiredItem(selectedWeapon);
                    await Voice.VoiceRunAsync($"выпала {selectedWeapon}");
                    await StreamPlatform.SendMessageToAllPlatforms($"[Рулетка]: {selectedWeapon}", "all");
                    await Task.Delay(6000);
                    rouletteCanvas.Opacity = 0;
                    ClearRoulette(); 

                };

                TranslateTransform tt = new TranslateTransform();
                rouletteCanvas.RenderTransform = tt;


                tt.BeginAnimation(TranslateTransform.XProperty, animation);

                await SoundQueue.RunBasicSound(@"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\rouletteSound.wav");

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе RouletteRandowWeaponWindow.RunRoulette.");
            }
           
        }
        public  string InitializeRoulette()
        {
            currentPosition = 0;
            DoubleAnimation animation = new DoubleAnimation
            {
                From = 0.0,
                To = 1.0,
                Duration = new Duration(TimeSpan.FromSeconds(0.5))
            };
            grid_roulette.BeginAnimation(Grid.OpacityProperty, animation);
            string selectedWeapon = "";
            if (RouletteRandomWeapon.Profile == "main")
            {
                selectedWeapon = RouletteRandomWeapon.GetRandomChallange().ToString();
                if (selectedWeapon == null)
                    return selectedWeapon;

                List<WarFaceWeapon> weaponList = RouletteRandomWeapon.GetRandomListWeapon(selectedWeapon);

                foreach (var item in weaponList)
                {
                    Grid grid = new Grid();
                    DropShadowEffect dropShadowEffect = new DropShadowEffect();
                    dropShadowEffect.BlurRadius = 5;
                    dropShadowEffect.Direction = 320;
                    dropShadowEffect.ShadowDepth = 1;
                    dropShadowEffect.Color = Colors.Black;
                    grid.Effect = dropShadowEffect;

                    Border border = new Border();
                    border.Background = Brushes.White;
                    border.BorderBrush = Brushes.Black;
                    border.CornerRadius = new CornerRadius(20);
                    border.Width = 120;
                    border.Height = 120;

                    StackPanel stackPanel = new StackPanel();
                    stackPanel.Orientation = Orientation.Vertical;
                    stackPanel.HorizontalAlignment = HorizontalAlignment.Center;

                    TextBlock textBlock = new TextBlock();
                    textBlock.TextAlignment = TextAlignment.Center;
                    textBlock.Foreground = Brushes.Black;
                    textBlock.FontWeight = FontWeights.Bold;
                    textBlock.FontSize = 12;
                    textBlock.TextWrapping = TextWrapping.Wrap;
                    textBlock.Text = item.WeaponName;


                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = item.WeaponUri;
                    bitmap.DecodePixelWidth = 300;
                    bitmap.EndInit();
                    RenderOptions.SetBitmapScalingMode(bitmap, BitmapScalingMode.HighQuality);

                    Image image = new Image();
                    image.Source = bitmap;
                    image.VerticalAlignment = VerticalAlignment.Center;
                    image.Width = 100;
                    image.Height = 100;
                    image.SnapsToDevicePixels = true;
                    image.Stretch = Stretch.Uniform;
                    



                    grid.Children.Add(image);
                    stackPanel.Children.Add(grid);
                    stackPanel.Children.Add(textBlock);
                    border.Child = stackPanel;

                    rouletteCanvas.Children.Add(border);

                    Canvas.SetTop(border, -60);
                    Canvas.SetLeft(border, currentPosition);
                    currentPosition += 140; // добавляем нужно расстояние для след. элемента, чтобы было не в упор ставим чуть больше ширины объекта
                }

                
            }
            else
            {
                selectedWeapon = RouletteRandomWeapon.GetRandomChallange();
                if (selectedWeapon == null)
                    return selectedWeapon;

                List<WarFaceWeapon> weaponList = RouletteRandomWeapon.GetRandomListWeapon(selectedWeapon);

                foreach (var item in weaponList)
                {
                    Border border = new Border();
                    border.Background = Brushes.White;
                    border.BorderBrush = Brushes.Black;
                    border.CornerRadius = new CornerRadius(20);
                    border.Width = 120;
                    border.Height = 120;

                    StackPanel stackPanel = new StackPanel();
                    stackPanel.Orientation = Orientation.Vertical;
                    stackPanel.HorizontalAlignment = HorizontalAlignment.Center;

                    TextBlock textBlock = new TextBlock();
                    textBlock.TextAlignment = TextAlignment.Center;
                    textBlock.Foreground = Brushes.Black;
                    textBlock.FontWeight = FontWeights.Bold;
                    textBlock.FontSize = 10;
                    textBlock.Text = item.WeaponName;

                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = item.WeaponUri;
                    bitmap.DecodePixelWidth = 300;
                    bitmap.EndInit();

                    Image image = new Image();
                    image.Source = bitmap;
                    image.VerticalAlignment = VerticalAlignment.Center;
                    image.Width = 100;
                    image.Height = 100;
                    image.SnapsToDevicePixels = true;
                    image.Stretch = Stretch.Uniform;



                    stackPanel.Children.Add(image);
                    stackPanel.Children.Add(textBlock);
                    border.Child = stackPanel;

                    rouletteCanvas.Children.Add(border);

                    Canvas.SetTop(border, -60);
                    Canvas.SetLeft(border, currentPosition);
                    currentPosition += 140; // добавляем нужно расстояние для след. элемента, чтобы было не в упор ставим чуть больше ширины объекта
                }
            }

            return selectedWeapon;
        }

        private double GetDesiredPosition(string desiredItem)
        {
            double position = 0;
            try
            {
                foreach (var element in rouletteCanvas.Children)
                {
                    if (element is Border border)
                    {
                        StackPanel stackPanel = border.Child as StackPanel;
                        if (stackPanel != null)
                        {
                            foreach (var child in stackPanel.Children)
                            {
                                if (child is TextBlock textBlock && textBlock.Text == desiredItem)
                                {
                                    position = Canvas.GetLeft(border) + 60; // Может потребоваться находить смещение относительно StackPanel, если содержимое в нем не выровнено по левому краю
                                    break;
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе GetDesiredPosition");
            }

            return position;

        }

        private void StopAtDesiredItem(string desiredItem)
        {
            try
            {
                double offset = GetDesiredPosition(desiredItem); // Добавление смещения
                TranslateTransform tt = (rouletteCanvas.RenderTransform as TranslateTransform);
                tt.X = -offset;
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе StopAtDesiredItem");
            }
        }

        private void grid_roulette_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!e.Handled)
            {
                // Пытаемся переместить окно
                try
                {
                    this.DragMove();
                }
                catch (InvalidOperationException)
                {
                    // Обработка возможного исключения, если DragMove не может быть выполнен
                }
            }
        }
    }
}
