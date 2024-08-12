using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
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

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для StreamInterfaceWindow.xaml
    /// </summary>
    public partial class StreamInterfaceWindow : Window
    {
        public StreamInterfaceWindow(FundRaisingViewModel fundRaising)
        {
            InitializeComponent();
            this.DataContext = new FundRaisingWindowViewModel(fundRaising);

            this.Loaded += (s, e) => TopStreamInitialize();
            this.Loaded += (s, e) => TopStreamMonthInitialize();

        }


        private void TopStreamInitialize()
        {
            // Установка начальной и конечной точек анимации
            double start = 700;
            double end = -tb_topStream.ActualWidth - tb_topStream.ActualWidth; 

            // Создание анимации
            DoubleAnimation animation = new DoubleAnimation
            {
                From = start,
                To = end,
                RepeatBehavior = RepeatBehavior.Forever, // Бесконечное повторение
                Duration = new Duration(TimeSpan.FromSeconds(30)) // Продолжительность анимации
            };

            // Применение анимации к TranslateTransform
            TextBlockTranslateTransformTopStream.BeginAnimation(TranslateTransform.XProperty, animation);
        }
        private void TopStreamMonthInitialize()
        {
            // Установка начальной и конечной точек анимации
            double start = 700; 
            double end = -tb_topMonth.ActualWidth - tb_topMonth.ActualWidth;

            
            // Создание анимации
            DoubleAnimation animation = new DoubleAnimation
            {
                From = start,
                To = end,
                RepeatBehavior = RepeatBehavior.Forever, // Бесконечное повторение
                Duration = new Duration(TimeSpan.FromSeconds(90)) // Продолжительность анимации
            };

            // Применение анимации к TranslateTransform
            TextBlockTranslateTransformTopMonth.BeginAnimation(TranslateTransform.XProperty, animation);
        }
    }
}
