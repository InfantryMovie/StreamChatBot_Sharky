using ChatBot_Sharky.Model;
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
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для WarFaceRouletteWeaponWindow.xaml
    /// </summary>
    public partial class WarFaceRouletteWeaponWindow : Window
    {
        public static WarFaceRouletteWeaponWindow window = null;
        public WarFaceRouletteWeaponWindow()
        {
            InitializeComponent();
            window = this;
        }

        public async void ShowWeapon(WarFaceWeapon weapon)
        {
            await Application.Current.Dispatcher.BeginInvoke(() =>
            {
                main_grid.Opacity = 1;
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = weapon.WeaponUri;
                bitmap.DecodePixelWidth = 300;
                bitmap.EndInit();
                img_wf.Source = bitmap;

            });
        }

        public async void HideWeapon()
        {
            await Application.Current.Dispatcher.BeginInvoke(() =>
            {
                main_grid.Opacity = 0;

            });
        }


        private void img_wf_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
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
