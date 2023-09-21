using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.CommandsFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Globalization;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static ListBox listChat = new ListBox();
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
           

            
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            listMessage.ItemsSource = StreamMessageViewModel.viewMessages;
            listChat = listMessage;
            await DbSqlite.OpenSqlConnectionAsync();
            await DbSqlite.LoadAllUsersAsync("Users");
            await DbSqlite.LoadAllVipUserAsync("Vips");
        }

        private void btn_addVip_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_delVip_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_stat_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_teammate_addGame_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_teammate_gameEnd_Click(object sender, RoutedEventArgs e)
        {

        }

        private async void CheckBox_youtubeConnect_Checked(object sender, RoutedEventArgs e)
        {
            await YouTube.StartYouTube();
        }

        private void CheckBox_youtubeConnect_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_donationAlertsConnect_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_donationAlertsConnect_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_TrovoConnect_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_TrovoConnect_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void btn_Setting_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }
    }

    public class WidthSubtractorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double actualWidth && double.TryParse(parameter as string, out double subtractValue))
            {
                return actualWidth - subtractValue;
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }



    }

    public class WidthConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double width)
                return width * 0.55;

            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
