using ChatBot_Sharky.Model;
using NAudio.Mixer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TwitchLib.Api.Helix.Models.Soundtrack;
using Xceed.Wpf.Toolkit.Panels;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для WarFaceRouletteWeaponWindow.xaml
    /// </summary>
    public partial class WarFaceRouletteWeaponWindow : Window
    {
        static List<WarFaceWeapon> Groups { get; set; } = new List<WarFaceWeapon>();
        public static WarFaceRouletteWeaponWindow window { get; set; } = null;
        bool IsRun { get; set; }
        public WarFaceRouletteWeaponWindow()
        {
            InitializeComponent();
            window = this;

            if(StreamGame.Name != "vrising")
            {
                img_groupfon.Source = GetBitMap("groupMinecraftFonv2.png");
            }

            if (StreamGame.Name == "vrising")
            {
                img_groupfon.Source = GetBitMap("groupvRisingSkillsV2.png");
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
        public async void AddWeapon(WarFaceWeapon weapon)
        {
            if (!IsRun)
            {
                IsRun = true;
                DoubleAnimation animation = new DoubleAnimation();
                animation.From = 0.0; // Начальное значение прозрачности (непрозрачный)
                animation.To = 1.0; // Конечное значение прозрачности (полностью прозрачный)
                animation.Duration = TimeSpan.FromSeconds(1); // Продолжительность анимации - 1 секунда

                // Добавление плавности изменения прозрачности (необязательно)
                animation.EasingFunction = new QuadraticEase
                {
                    EasingMode = EasingMode.EaseInOut // Плавное начало и завершение анимации
                };

                // Применение анимации к свойству Opacity элемента Grid
                main_grid.BeginAnimation(UIElement.OpacityProperty, animation);

            }

            if (StreamGame.Name != "vrising")
            {
             

                Groups.Add(weapon);
                await Application.Current.Dispatcher.BeginInvoke(async () =>
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = weapon.WeaponUri;
                    bitmap.DecodePixelWidth = 300;
                    bitmap.EndInit();

                    Image image = new Image();
                    image.Source = bitmap;
                    image.VerticalAlignment = VerticalAlignment.Center;
                    image.Width = 120;
                    image.Height = 120;
                    image.SnapsToDevicePixels = true;
                    image.Stretch = Stretch.Uniform;
                    image.Margin = new Thickness(29, 5, 5, 5);

                    main_stackPannel.Children.Add(image);

                    if (Groups.Count == 5)
                    {
                        await Task.Delay(5000);
                        Groups.Clear();
                        DoubleAnimation animation = new DoubleAnimation();
                        animation.From = 1.0; // Начальное значение прозрачности (непрозрачный)
                        animation.To = 0.0; // Конечное значение прозрачности (полностью прозрачный)
                        animation.Duration = TimeSpan.FromSeconds(1); // Продолжительность анимации - 1 секунда

                        // Добавление плавности изменения прозрачности (необязательно)
                        animation.EasingFunction = new QuadraticEase
                        {
                            EasingMode = EasingMode.EaseInOut // Плавное начало и завершение анимации
                        };

                        // Применение анимации к свойству Opacity элемента Grid
                        main_grid.BeginAnimation(UIElement.OpacityProperty, animation);
                        main_grid.Opacity = 0;
                        main_stackPannel.Children.Clear();
                        IsRun = false;

                    }
                });
            }

            if (StreamGame.Name == "vrising")
            {
                if (img_vr_1.Source == null)
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = weapon.WeaponUri;
                    bitmap.DecodePixelWidth = 300;
                    bitmap.EndInit();

                    img_vr_1.Source = bitmap;
                    return;
                }
                if (img_vr_2.Source == null)
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = weapon.WeaponUri;
                    bitmap.DecodePixelWidth = 300;
                    bitmap.EndInit();

                    img_vr_2.Source = bitmap;
                    return;
                }
                if (img_vr_3.Source == null)
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = weapon.WeaponUri;
                    bitmap.DecodePixelWidth = 300;
                    bitmap.EndInit();

                    img_vr_3.Source = bitmap;
                    return;
                }
                if (img_vr_4.Source == null)
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = weapon.WeaponUri;
                    bitmap.DecodePixelWidth = 300;
                    bitmap.EndInit();

                    img_vr_4.Source = bitmap;
                }

                if(img_vr_1.Source != null && img_vr_2.Source != null && img_vr_3.Source != null && img_vr_4.Source != null )
                {
                    await Task.Delay(10000);
                    Groups.Clear();
                    img_vr_1.Source = null;
                    img_vr_2.Source = null;
                    img_vr_3.Source = null;
                    img_vr_4.Source = null;
                    DoubleAnimation animation = new DoubleAnimation();
                    animation.From = 1.0; // Начальное значение прозрачности (непрозрачный)
                    animation.To = 0.0; // Конечное значение прозрачности (полностью прозрачный)
                    animation.Duration = TimeSpan.FromSeconds(1); // Продолжительность анимации - 1 секунда

                    // Добавление плавности изменения прозрачности (необязательно)
                    animation.EasingFunction = new QuadraticEase
                    {
                        EasingMode = EasingMode.EaseInOut // Плавное начало и завершение анимации
                    };

                    // Применение анимации к свойству Opacity элемента Grid
                    main_grid.BeginAnimation(UIElement.OpacityProperty, animation);
                    main_grid.Opacity = 0;
                    main_stackPannel.Children.Clear();
                    IsRun = false;
                }
            }




        }

        public async void ClearGruop()
        {
            await Application.Current.Dispatcher.BeginInvoke(() =>
            {
                main_grid.Opacity = 0;

            });
        }


    

        private void list_weapon_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Проверяем, что событие не было уже обработано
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

        private void Image_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Проверяем, что событие не было уже обработано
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
