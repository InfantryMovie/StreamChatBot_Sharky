using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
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
    /// Логика взаимодействия для StreamNotificationWindow.xaml
    /// </summary>
    public partial class StreamNotificationWindow : Window
    {
        static StreamNotificationWindow window;
        public StreamNotificationWindow()
        {
            InitializeComponent();
            window = this;
        }

        public static async void FadeOutListBox()
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
            {
                double index = 1;
                while (index > 0 )
                {
                    await Task.Delay(50);
                    index -= 0.1;
                    window.listbox_notifications.Opacity = index;
                }
            });
        }

        public static async void ListBoxOpacitiOn()
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                window.listbox_notifications.Opacity = 1;
            });
        }


    }

    public class SizeToSizeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double size && !double.IsNaN(size))
                return size;
            else
                return Binding.DoNothing;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

}
