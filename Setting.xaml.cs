using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.FundRaisingFolder;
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
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для Setting.xaml
    /// </summary>
    public partial class Setting : Window
    {
        public Setting()
        {
            InitializeComponent();
        }

        private async void btn_addFundRaising_Click(object sender, RoutedEventArgs e)
        {
            string name = textBox_nameRindRaising.Text;
            int targetAmount;
            if (Int32.TryParse(textBox_targetAmountRindRaising.Text, out targetAmount))
            {
                targetAmount = Convert.ToInt32(textBox_targetAmountRindRaising.Text);
            }
            else
            {
                textBox_targetAmountRindRaising.Text = "некорректный ввод";
                return;
            }
            bool? isBasic = Cb_basic.IsChecked;
            bool? isRoulette = Cb_roulette.IsChecked;

            if(isBasic == true)
            {
                MainFundRaising mainFundRaising = new MainFundRaising();
                await mainFundRaising.AddFundRaising(name, targetAmount, 0);
            }
            else if (isRoulette == true)
            {
                FundRaisingToRandomChallenge fundRaisingToRandomChallenge = new FundRaisingToRandomChallenge();
                await fundRaisingToRandomChallenge.AddFundRaising(name, targetAmount, 0);
            }

            textBox_nameRindRaising.Text = "";
            textBox_targetAmountRindRaising.Text = "";
            Cb_basic.IsChecked = false;
            Cb_roulette.IsChecked = false;
        }

        private void Cb_DonationEnable_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                CheckBox checkBox = sender as CheckBox;
                FundRaisingViewModel fundRaising = (FundRaisingViewModel)checkBox.DataContext;
                fundRaising.EnableDonation();
                //checkBox.Content = "Активный";

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе Setting.Cb_DonationEnable_Checked");
            }

        }

        private void Cb_DonationEnable_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                CheckBox checkBox = sender as CheckBox;
                FundRaisingViewModel fundRaising = (FundRaisingViewModel)checkBox.DataContext;
                fundRaising.DisableDonation();
                //checkBox.Content = "Не Активный";

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе Setting.Cb_DonationEnable_Checked");
            }
        }

        private void btn_deleteFundRaising_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_settingExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btn_OpenWindow_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            FundRaisingViewModel fundRaising = (FundRaisingViewModel)button.DataContext;
            FundRaisingWindow window = new FundRaisingWindow(fundRaising);
            window.Title = fundRaising.Name + "_" + fundRaising.Id.ToString();
            window.Show();

            
        }
    }
}
