using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для HistoryMainFundRaisingWindow.xaml
    /// </summary>
    public partial class HistoryMainFundRaisingWindow : Window
    {
        static ObservableCollection<DonationHistoryViewModel> _donateList { get; set; } = new ObservableCollection<DonationHistoryViewModel>();
        public HistoryMainFundRaisingWindow(ObservableCollection<DonationHistoryViewModel> donateList)
        {
            InitializeComponent();
            _donateList = donateList;
            this.DataContext = donateList;
        }

        private async void btn_deleteDonation_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            DonationHistoryViewModel donation = (DonationHistoryViewModel)button.DataContext;
            await donation.DeleteAsync();
            _donateList.Remove(donation);

        }
    }
}
