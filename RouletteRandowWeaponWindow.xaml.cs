using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.CommandsFolder;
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

        public static bool IsOpen { get; set; }
        static SemaphoreSlim Semaphore { get; set; } = new SemaphoreSlim(1,1);
        public static RouletteRandowWeaponWindow _rouletteWindow { get; set; } = null;
        private double currentPosition { get; set; } = 0;
        static bool IsRun { get; set; }

        static List<GroupCommand>? GroupCommands { get; set; } = null;
        public RouletteRandowWeaponWindow()
        {
            InitializeComponent();
            IsOpen = true;
            InitializeRouletteToProfile();
            grid_roulette.Opacity = 0;
            _rouletteWindow = this;
            
        }

        public void InitializeRouletteToProfile()
        {
            try
            {
                if(StreamGame.Name.ToLower() == "minecraft")
                {

                    img_main_roulette_texture.Source = GetBitMap("minecraftRouletteTextureV3.png");
                    img_roulette_arrow.Source = GetBitMap("arrowToSword.png");
                    img_roulette_horizontal_pillar.Source = GetBitMap("minecraftRoulettehorizontalPillar.png");
                    img_roulette_vertical_pillar.Source = GetBitMap("minecraftRouletteVerticalPillar.png");
                    img_roulette_personajeLeft.Source = GetBitMap("Скелет_прицеливается.png");
                    img_roulette_personajeRight.Source = GetBitMap("borodamine.png");

                }
                if (StreamGame.Name.ToLower() == "vintagestory")
                {

                    img_main_roulette_texture.Source = GetBitMap("vintagestoryRouletteTextureV5.png");
                    img_roulette_arrow.Source = GetBitMap("arrowtovintage.png");
                    img_roulette_horizontal_pillar.Source = GetBitMap("vintagestoryRoulettehorizontalPillar.png");
                    img_roulette_vertical_pillar.Source = GetBitMap("vintagestoryV2RouletteVerticalPillar.png");
                    //img_roulette_personajeLeft.Source = GetBitMap("d_leftv4.png");
                    //img_roulette_personajeRight.Source = GetBitMap("borodavintagev5.png");

                }
                if (StreamGame.Name.ToLower() == "warface")
                {
                    img_main_roulette_texture.Source = GetBitMap("wfRouletteTextureV2.png");   
                    img_roulette_arrow.Source = GetBitMap("arrowWf.png");
                    img_roulette_horizontal_pillar.Source = GetBitMap("wfRoulettehorizontalPillar.png");
                    img_roulette_vertical_pillar.Source = GetBitMap("wfRouletteVerticalPillar.png");
                    img_roulette_personajeLeft.Source = GetBitMap("p_left.png");
                    img_roulette_personajeRight.Source = GetBitMap("p_right.png");

                }

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message}. В InitializeRouletteToProfile");
                
            }
                
        }

        BitmapImage GetBitMap(string imgFullName)
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string relativePath = System.IO.Path.Combine(basePath, $"MinecraftImages/{imgFullName}");

            if (!System.IO.File.Exists(relativePath))
            {
                throw new FileNotFoundException("Файл изображения не найден.", relativePath);
            }

            BitmapImage bitmap = new BitmapImage();
            using (var stream = new System.IO.FileStream(relativePath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
            {
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad; // Загрузка изображения в кэш, что может улучшить качество
                bitmap.StreamSource = stream;
                bitmap.EndInit();
            }

            bitmap.Freeze(); // Заморозка изображения для улучшения производительности
           
            return bitmap;
        }

        

        public static async void Start(string userName, int ratelevel, int donationAmount, int rollRate) 
        {
            //rollRate это сколько мы крутим рулетку, за 333р 1 раз, за 1499 5 раз
            //если 5 раз то, нужно собрать это  в "отряд" и отправить на спавн в майнкрафте/винтажке одновременно
            //так же нужно отображать процесс заполнения отряда в UI

            //ratelevel это иксы рулетки, для майна

            await Semaphore.WaitAsync();
            try
            {
                if (IsRun)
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
                    await _rouletteWindow.RunRoulette(_rouletteWindow.InitializeRoulette(ratelevel, donationAmount, rollRate), userName, ratelevel, rollRate);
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
        public async Task RunRoulette(WarFaceWeapon selectedWeapon, string userName, int rateLevel, int rollRate)
        {
            
            try
            {
                if(StreamGame.Name.ToLower() == "vintagestory")
                {
                    await LconIntegration.SendSystemMessageForRouletteAsync(userName, "roulette");
                }

                rouletteCanvas.Opacity = 1;
                double desiredPosition = GetDesiredPosition(selectedWeapon.WeaponName);

                DoubleAnimation animation = new DoubleAnimation();
                animation.From = 300;
                animation.To = -desiredPosition;
                animation.Duration = TimeSpan.FromSeconds(5);

                // Задаем квадратичную функцию времени (EaseOut)
                QuadraticEase easingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut };
                animation.EasingFunction = easingFunction;
                animation.Completed += async (s, args) => {
                    StopAtDesiredItem(selectedWeapon.WeaponName);
                    await Voice.VoiceRunAsync($"выпала {selectedWeapon.WeaponName}");
                    

                    if(StreamGame.Name.ToLower() == "minecraft")
                    {
                        //если профиль майнкрафта, отрпавить на выполнение команды на вызов пакости

                        if(rollRate == 1)
                        {
                            await MinecraftCommand.RouletteMinecraftCommandRunAsync(selectedWeapon.WeaponName, userName, rateLevel);
                        }

                        if(rollRate == 5)
                        {
                            if (GroupCommands == null)
                            {
                                Service.SendMessage($"Формируется Отряд");
                                WarFaceRouletteWeaponWindow.window.AddWeapon(selectedWeapon);
                                GroupCommands = new List<GroupCommand>() { new GroupCommand() 
                                { WeaponName = selectedWeapon.WeaponName, UserName = userName, RateLevel = rateLevel } };
                               // Service.SendMessage($"{selectedWeapon.WeaponName} добавлен в отряд");
                            }
                            else
                            {
                                GroupCommands.Add(new GroupCommand()
                                { WeaponName = selectedWeapon.WeaponName, UserName = userName, RateLevel = rateLevel });
                                WarFaceRouletteWeaponWindow.window.AddWeapon(selectedWeapon);
                                //Service.SendMessage($"{selectedWeapon.WeaponName} добавлен в отряд");

                                if (GroupCommands.Count == 5)
                                {
                                    Service.SendMessage($"Отряд Собран, начинаю вызов.");
                                    await Task.Delay(3000);
                                    foreach (var item in GroupCommands)
                                    {
                                        await MinecraftCommand.RouletteMinecraftCommandRunAsync(item.WeaponName, item.UserName, item.RateLevel);
                                    }


                                    GroupCommands.Clear();
                                    GroupCommands = null;

                                    SettingMainContext.DelWarFaceWeapon();

                                    //Service.SendMessage($"Отряд вызван, список очищен.");
                                }
                            }
                        }  
                    }
                    if (StreamGame.Name.ToLower() == "vintagestory")
                    {
                        

                        if (rollRate == 1)
                        {
                            await VintageStoryCommand.RouletteVintageStoryCommandRunAsync(selectedWeapon.WeaponName, userName, rateLevel);
                        }

                        if (rollRate == 5)
                        {
                            if (GroupCommands == null)
                            {
                                Service.SendMessage($"Формируется Отряд");
                                WarFaceRouletteWeaponWindow.window.AddWeapon(selectedWeapon);
                                GroupCommands = new List<GroupCommand>() { new GroupCommand()
                                { WeaponName = selectedWeapon.WeaponName, UserName = userName, RateLevel = rateLevel } };
                                // Service.SendMessage($"{selectedWeapon.WeaponName} добавлен в отряд");
                            }
                            else
                            {
                                GroupCommands.Add(new GroupCommand()
                                { WeaponName = selectedWeapon.WeaponName, UserName = userName, RateLevel = rateLevel });
                                WarFaceRouletteWeaponWindow.window.AddWeapon(selectedWeapon);
                                //Service.SendMessage($"{selectedWeapon.WeaponName} добавлен в отряд");

                                if (GroupCommands.Count == 5)
                                {
                                    Service.SendMessage($"Отряд Собран, начинаю вызов.");
                                    await Task.Delay(3000);
                                    foreach (var item in GroupCommands)
                                    {
                                        await VintageStoryCommand.RouletteVintageStoryCommandRunAsync(item.WeaponName, item.UserName, item.RateLevel);
                                    }


                                    GroupCommands.Clear();
                                    GroupCommands = null;

                                    SettingMainContext.DelWarFaceWeapon();

                                    //Service.SendMessage($"Отряд вызван, список очищен.");
                                }
                            }
                        }
                    }

                    //время которое рулетка ждет после анимации 
                    //изменил с 6000 на 3000
                    await Task.Delay(3000);


                    //убираем рулетку
                    rouletteCanvas.Opacity = 0;
                    if (StreamGame.Name.ToLower() == "warface")
                    {
                        //дублируем инфу о том что выпало в рулетке в чатик
                        await StreamPlatform.SendMessageToAllPlatforms($"[Рулетка]: {selectedWeapon.WeaponName}", "all");

                       // WarFaceRouletteWeaponWindow.window.ShowWeapon(selectedWeapon);
                    }
                    ClearRoulette(); 

                };

                TranslateTransform tt = new TranslateTransform();
                rouletteCanvas.RenderTransform = tt;


                tt.BeginAnimation(TranslateTransform.XProperty, animation);

                await SoundQueue.RunBasicSound(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\rouletteSound.wav");

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе RouletteRandowWeaponWindow.RunRoulette.");
            }
           
        }
        public  WarFaceWeapon InitializeRoulette(int rateLevel, int donationAmount, int rollRate)
        {
            currentPosition = 0;
            DoubleAnimation animation = new DoubleAnimation
            {
                From = 0.0,
                To = 1.0,
                Duration = new Duration(TimeSpan.FromSeconds(0.5))
            };
            grid_roulette.BeginAnimation(Grid.OpacityProperty, animation);
            WarFaceWeapon selectedWeapon = null;
            if(RouletteRandomWeapon.Profile == "main" || RouletteRandomWeapon.Profile == "fish")
            {
                selectedWeapon = RouletteRandomWeapon.GetRandomChallange(donationAmount);
                if (selectedWeapon == null)
                    return selectedWeapon;

                List<WarFaceWeapon> weaponList = RouletteRandomWeapon.GetRandomListWeapon(selectedWeapon.WeaponName, donationAmount);

                foreach (var item in weaponList)
                {
                    Border border = new Border();
                    border.Background = Brushes.Transparent;
                    border.BorderBrush = Brushes.Black;
                    //border.CornerRadius = new CornerRadius(20);
                    border.Width = 160;
                    border.Height = 160;
                    border.VerticalAlignment = VerticalAlignment.Top;

                    Image imagewfRamka = new Image();
                    imagewfRamka.Source = GetBitMap("wfRouletteRamkaTexture120x120.png");
                    imagewfRamka.VerticalAlignment = VerticalAlignment.Center;
                    imagewfRamka.Width = 160;
                    imagewfRamka.Height = 160;
                    imagewfRamka.SnapsToDevicePixels = true;
                    imagewfRamka.Stretch = Stretch.Uniform;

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
                    image.Width = 120;
                    image.Height = 120;
                    image.SnapsToDevicePixels = true;
                    image.Stretch = Stretch.Uniform;

                    Grid gridImage = new Grid();
                    gridImage.Children.Add(imagewfRamka);
                    gridImage.Children.Add(image);


                    stackPanel.Children.Add(gridImage);
                    stackPanel.Children.Add(textBlock);
                    border.Child = stackPanel;

                    rouletteCanvas.Children.Add(border);

                    Canvas.SetZIndex(border, 1);
                    Canvas.SetTop(border, -80);
                    Canvas.SetLeft(border, currentPosition);
                    currentPosition += 200; // добавляем нужно расстояние для след. элемента, чтобы было не в упор ставим чуть больше ширины объекта


                }
            }
            if (RouletteRandomWeapon.Profile == "minecraft")
            {
                selectedWeapon = RouletteRandomWeapon.GetRandomChallange(donationAmount);
                if (selectedWeapon == null)
                    return selectedWeapon;

                List<WarFaceWeapon> weaponList = RouletteRandomWeapon.GetRandomListWeapon(selectedWeapon.WeaponName, donationAmount);

                foreach (var item in weaponList)
                {
                    Border border = new Border();
                    border.Background = Brushes.Transparent;
                    border.BorderBrush = Brushes.Black;
                    border.Width = 160;
                    border.Height = 160;
                    border.VerticalAlignment = VerticalAlignment.Top;

                    BitmapImage bitmapMinecraftRamka = new BitmapImage();
                    bitmapMinecraftRamka.BeginInit();
                    string basePath = AppDomain.CurrentDomain.BaseDirectory;
                    string relativePath = System.IO.Path.Combine(basePath, "MinecraftImages/minecraftRouletteRamkaTexture120x120.png");
                    bitmapMinecraftRamka.UriSource = new Uri(relativePath, UriKind.Absolute);
                    bitmapMinecraftRamka.DecodePixelWidth = 300;
                    bitmapMinecraftRamka.EndInit();
                    RenderOptions.SetBitmapScalingMode(bitmapMinecraftRamka, BitmapScalingMode.HighQuality);

                    Image imageMinecraftRamka = new Image();
                    imageMinecraftRamka.Source = bitmapMinecraftRamka;
                    imageMinecraftRamka.VerticalAlignment = VerticalAlignment.Center;
                    imageMinecraftRamka.Width = 160;
                    imageMinecraftRamka.Height = 160;
                    imageMinecraftRamka.SnapsToDevicePixels = true;
                    imageMinecraftRamka.Stretch = Stretch.Uniform;


                    TextBlock textBlock = new TextBlock();
                    textBlock.TextAlignment = TextAlignment.Center;
                    textBlock.Foreground = Brushes.Black;
                    textBlock.FontWeight = FontWeights.Bold;
                    textBlock.FontSize = 10;
                    textBlock.Text = item.WeaponName;

                    BitmapImage bitmapSummon = new BitmapImage();
                    bitmapSummon.BeginInit();
                    bitmapSummon.UriSource = item.WeaponUri;
                    bitmapSummon.DecodePixelWidth = 300;
                    bitmapSummon.EndInit();

                    Image imageSummon = new Image();
                    imageSummon.Source = bitmapSummon;
                    imageSummon.VerticalAlignment = VerticalAlignment.Center;
                    imageSummon.Width = 120;
                    imageSummon.Height = 120;
                    imageSummon.SnapsToDevicePixels = true;
                    imageSummon.Stretch = Stretch.Uniform;

                    Grid gridImage = new Grid();
                    gridImage.Children.Add(imageMinecraftRamka);
                    gridImage.Children.Add(imageSummon);

                    switch (rateLevel)
                    {
                        case 1:
                            break;


                        case 2:
                            BitmapImage bitmapSummonx2 = new BitmapImage();
                            bitmapSummonx2.BeginInit();
                            string basePath2 = AppDomain.CurrentDomain.BaseDirectory;
                            string relativePath2 = System.IO.Path.Combine(basePath2, "MinecraftImages/x2.png");
                            bitmapSummonx2.UriSource = new Uri(relativePath2, UriKind.Absolute);
                            bitmapSummonx2.DecodePixelWidth = 300;
                            bitmapSummonx2.EndInit();

                            Image imageSummonx2 = new Image();
                            imageSummonx2.Source = bitmapSummonx2;
                            imageSummonx2.VerticalAlignment = VerticalAlignment.Bottom;
                            imageSummonx2.HorizontalAlignment = HorizontalAlignment.Right;
                            imageSummonx2.Width = 100;
                            imageSummonx2.Height = 100;
                            imageSummonx2.Margin = new Thickness(0,0,-15,0);
                            imageSummonx2.SnapsToDevicePixels = true;
                            imageSummonx2.Stretch = Stretch.Uniform;
                            gridImage.Children.Add(imageSummonx2);

                            break;


                        case 4:
                            BitmapImage bitmapSummonx4 = new BitmapImage();
                            bitmapSummonx4.BeginInit();
                            string basePath4 = AppDomain.CurrentDomain.BaseDirectory;
                            string relativePath4 = System.IO.Path.Combine(basePath4, "MinecraftImages/x4.png");
                            bitmapSummonx4.UriSource = new Uri(relativePath4, UriKind.Absolute);
                            bitmapSummonx4.DecodePixelWidth = 300;
                            bitmapSummonx4.EndInit();

                            Image imageSummonx4 = new Image();
                            imageSummonx4.Source = bitmapSummonx4;
                            imageSummonx4.VerticalAlignment = VerticalAlignment.Bottom;
                            imageSummonx4.HorizontalAlignment = HorizontalAlignment.Right;
                            imageSummonx4.Width = 100;
                            imageSummonx4.Height = 100;
                            imageSummonx4.Margin = new Thickness(0, 0, -15, 0);
                            imageSummonx4.SnapsToDevicePixels = true;
                            imageSummonx4.Stretch = Stretch.Uniform;
                            gridImage.Children.Add(imageSummonx4);
                            break;

                        case 8:
                            BitmapImage bitmapSummonx8 = new BitmapImage();
                            bitmapSummonx8.BeginInit();
                            string basePath8 = AppDomain.CurrentDomain.BaseDirectory;
                            string relativePath8 = System.IO.Path.Combine(basePath8, "MinecraftImages/x8.png");
                            bitmapSummonx8.UriSource = new Uri(relativePath8, UriKind.Absolute);
                            bitmapSummonx8.DecodePixelWidth = 300;
                            bitmapSummonx8.EndInit();

                            Image imageSummonx8 = new Image();
                            imageSummonx8.Source = bitmapSummonx8;
                            imageSummonx8.VerticalAlignment = VerticalAlignment.Bottom;
                            imageSummonx8.HorizontalAlignment = HorizontalAlignment.Right;
                            imageSummonx8.Width = 100;
                            imageSummonx8.Height = 100;
                            imageSummonx8.Margin = new Thickness(0, 0, -15, 0);
                            imageSummonx8.SnapsToDevicePixels = true;
                            imageSummonx8.Stretch = Stretch.Uniform;
                            gridImage.Children.Add(imageSummonx8);
                            break;




                        default:
                            break;
                    }

                   

                    StackPanel stackPanel = new StackPanel();
                    stackPanel.Orientation = Orientation.Vertical;
                    stackPanel.HorizontalAlignment = HorizontalAlignment.Center;

                    stackPanel.Children.Add(gridImage);
                    stackPanel.Children.Add(textBlock);
                    border.Child = stackPanel;

                    rouletteCanvas.Children.Add(border);

                    Canvas.SetZIndex(border, 1);
                    Canvas.SetTop(border, -80);
                    Canvas.SetLeft(border, currentPosition);
                    currentPosition += 200; // добавляем нужно расстояние для след. элемента, чтобы было не в упор ставим чуть больше ширины объекта
                }
            }
            if (RouletteRandomWeapon.Profile == "vintagestory")
            {
                selectedWeapon = RouletteRandomWeapon.GetRandomChallange(donationAmount);
                if (selectedWeapon == null)
                    return selectedWeapon;

                List<WarFaceWeapon> weaponList = RouletteRandomWeapon.GetRandomListWeapon(selectedWeapon.WeaponName, donationAmount);

                foreach (var item in weaponList)
                {
                    Border border = new Border();
                    border.Background = Brushes.Transparent;
                    border.BorderBrush = Brushes.Black;
                    border.Width = 160;
                    border.Height = 160;
                    border.VerticalAlignment = VerticalAlignment.Top;

                    BitmapImage bitmapMinecraftRamka = new BitmapImage();
                    bitmapMinecraftRamka.BeginInit();
                    string basePath = AppDomain.CurrentDomain.BaseDirectory;
                    string relativePath = System.IO.Path.Combine(basePath, "MinecraftImages/vintagestoryRouletteRamkaTexture120x120.png");
                    bitmapMinecraftRamka.UriSource = new Uri(relativePath, UriKind.Absolute);
                    bitmapMinecraftRamka.DecodePixelWidth = 300;
                    bitmapMinecraftRamka.EndInit();
                    RenderOptions.SetBitmapScalingMode(bitmapMinecraftRamka, BitmapScalingMode.HighQuality);

                    Image imageMinecraftRamka = new Image();
                    imageMinecraftRamka.Source = bitmapMinecraftRamka;
                    imageMinecraftRamka.VerticalAlignment = VerticalAlignment.Center;
                    imageMinecraftRamka.Width = 160;
                    imageMinecraftRamka.Height = 160;
                    imageMinecraftRamka.SnapsToDevicePixels = true;
                    imageMinecraftRamka.Stretch = Stretch.Uniform;


                    TextBlock textBlock = new TextBlock();
                    textBlock.TextAlignment = TextAlignment.Center;
                    textBlock.Foreground = Brushes.Black;
                    textBlock.FontWeight = FontWeights.Bold;
                    textBlock.FontSize = 10;
                    textBlock.Text = item.WeaponName;

                    BitmapImage bitmapSummon = new BitmapImage();
                    bitmapSummon.BeginInit();
                    bitmapSummon.UriSource = item.WeaponUri;
                    bitmapSummon.DecodePixelWidth = 300;
                    bitmapSummon.EndInit();

                    Image imageSummon = new Image();
                    imageSummon.Source = bitmapSummon;
                    imageSummon.VerticalAlignment = VerticalAlignment.Center;
                    imageSummon.Width = 120;
                    imageSummon.Height = 120;
                    imageSummon.SnapsToDevicePixels = true;
                    imageSummon.Stretch = Stretch.Uniform;

                    Grid gridImage = new Grid();
                    gridImage.Children.Add(imageMinecraftRamka);
                    gridImage.Children.Add(imageSummon);

                    switch (rateLevel)
                    {
                        case 1:
                            break;


                        case 2:
                            BitmapImage bitmapSummonx2 = new BitmapImage();
                            bitmapSummonx2.BeginInit();
                            string basePath2 = AppDomain.CurrentDomain.BaseDirectory;
                            string relativePath2 = System.IO.Path.Combine(basePath2, "MinecraftImages/x2.png");
                            bitmapSummonx2.UriSource = new Uri(relativePath2, UriKind.Absolute);
                            bitmapSummonx2.DecodePixelWidth = 300;
                            bitmapSummonx2.EndInit();

                            Image imageSummonx2 = new Image();
                            imageSummonx2.Source = bitmapSummonx2;
                            imageSummonx2.VerticalAlignment = VerticalAlignment.Bottom;
                            imageSummonx2.HorizontalAlignment = HorizontalAlignment.Right;
                            imageSummonx2.Width = 100;
                            imageSummonx2.Height = 100;
                            imageSummonx2.Margin = new Thickness(0, 0, -15, 0);
                            imageSummonx2.SnapsToDevicePixels = true;
                            imageSummonx2.Stretch = Stretch.Uniform;
                            gridImage.Children.Add(imageSummonx2);

                            break;


                        case 4:
                            BitmapImage bitmapSummonx4 = new BitmapImage();
                            bitmapSummonx4.BeginInit();
                            string basePath4 = AppDomain.CurrentDomain.BaseDirectory;
                            string relativePath4 = System.IO.Path.Combine(basePath4, "MinecraftImages/x4.png");
                            bitmapSummonx4.UriSource = new Uri(relativePath4, UriKind.Absolute);
                            bitmapSummonx4.DecodePixelWidth = 300;
                            bitmapSummonx4.EndInit();

                            Image imageSummonx4 = new Image();
                            imageSummonx4.Source = bitmapSummonx4;
                            imageSummonx4.VerticalAlignment = VerticalAlignment.Bottom;
                            imageSummonx4.HorizontalAlignment = HorizontalAlignment.Right;
                            imageSummonx4.Width = 100;
                            imageSummonx4.Height = 100;
                            imageSummonx4.Margin = new Thickness(0, 0, -15, 0);
                            imageSummonx4.SnapsToDevicePixels = true;
                            imageSummonx4.Stretch = Stretch.Uniform;
                            gridImage.Children.Add(imageSummonx4);
                            break;

                        case 8:
                            BitmapImage bitmapSummonx8 = new BitmapImage();
                            bitmapSummonx8.BeginInit();
                            string basePath8 = AppDomain.CurrentDomain.BaseDirectory;
                            string relativePath8 = System.IO.Path.Combine(basePath8, "MinecraftImages/x8.png");
                            bitmapSummonx8.UriSource = new Uri(relativePath8, UriKind.Absolute);
                            bitmapSummonx8.DecodePixelWidth = 300;
                            bitmapSummonx8.EndInit();

                            Image imageSummonx8 = new Image();
                            imageSummonx8.Source = bitmapSummonx8;
                            imageSummonx8.VerticalAlignment = VerticalAlignment.Bottom;
                            imageSummonx8.HorizontalAlignment = HorizontalAlignment.Right;
                            imageSummonx8.Width = 100;
                            imageSummonx8.Height = 100;
                            imageSummonx8.Margin = new Thickness(0, 0, -15, 0);
                            imageSummonx8.SnapsToDevicePixels = true;
                            imageSummonx8.Stretch = Stretch.Uniform;
                            gridImage.Children.Add(imageSummonx8);
                            break;




                        default:
                            break;
                    }



                    StackPanel stackPanel = new StackPanel();
                    stackPanel.Orientation = Orientation.Vertical;
                    stackPanel.HorizontalAlignment = HorizontalAlignment.Center;

                    stackPanel.Children.Add(gridImage);
                    stackPanel.Children.Add(textBlock);
                    border.Child = stackPanel;

                    rouletteCanvas.Children.Add(border);

                    Canvas.SetZIndex(border, 1);
                    Canvas.SetTop(border, -80);
                    Canvas.SetLeft(border, currentPosition);
                    currentPosition += 200; // добавляем нужно расстояние для след. элемента, чтобы было не в упор ставим чуть больше ширины объекта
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

    public class GroupCommand
    {
        public string WeaponName { get; set; }
        public string UserName { get; set; }
        public int RateLevel { get; set; }
    }
}
