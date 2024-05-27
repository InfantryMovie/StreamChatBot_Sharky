using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.CommandsFolder;
using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.FundRaisingFolder;
using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.ViewModel;
using Google.Apis.Auth.OAuth2;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using static System.Net.WebRequestMethods;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для Setting.xaml
    /// </summary>
    public partial class Setting : Window
    {
        public static Setting _setting { get; set; } = new Setting();
        public Setting()
        {
            InitializeComponent();
            tb_boostyChangeAccessToken.Text = Boosty.AccessToken == null ? string.Empty : Boosty.AccessToken;
            InitializeYouTubeProfileCheked();

        }

        void InitializeYouTubeProfileCheked()
        {
            switch (YouTube.ProfileName)
            {
                case "InfantryMovie Damir":
                    border_ProfileInfantryMovieDamir.Background = new SolidColorBrush(Colors.Green);
                    border_ProfileDamirLive.Background = new SolidColorBrush(Colors.Gray);
                    border_ProfileInfantryMovieStream.Background = new SolidColorBrush(Colors.Gray);
                    break;

                case "InfantryMovie Stream":
                    border_ProfileInfantryMovieStream.Background = new SolidColorBrush(Colors.Green);
                    border_ProfileInfantryMovieDamir.Background = new SolidColorBrush(Colors.Gray);
                    border_ProfileDamirLive.Background = new SolidColorBrush(Colors.Gray);
                    break;

                case "Damir Live":
                    border_ProfileDamirLive.Background = new SolidColorBrush(Colors.Green);
                    border_ProfileInfantryMovieDamir.Background = new SolidColorBrush(Colors.Gray);
                    border_ProfileInfantryMovieStream.Background = new SolidColorBrush(Colors.Gray);
                    break;

                default:
                    break;
            }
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
            try
            {
                Button button = sender as Button;
                FundRaisingViewModel fundRaising = (FundRaisingViewModel)button.DataContext;
                fundRaising.Delete();
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message} в методе Setting.btn_deleteFundRaising_Click");
                Service.AddCrashlog(ex);
            }
        }



        private async void btn_OpenWindow_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            FundRaisingViewModel fundRaising = (FundRaisingViewModel)button.DataContext;
            FundRaisingWindow window = new FundRaisingWindow(fundRaising);
            window.Title = fundRaising.Name + "_" + fundRaising.Id.ToString();
            window.Show();

        }

        private void btn_Add_repeatMessage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (tb_add_message.Text == "")
                {
                    Service.SendMessage("tb_add_message.Text == \"\"");
                    return;
                }

                if (tb_add_delay.Text == "")
                {
                    Service.SendMessage("tb_add_delay.Text == \"\"");
                    return;
                }


                if (int.TryParse(tb_add_delay.Text, out int result))
                {
                    string msg = tb_add_message.Text;
                    int delay = result;

                    RepeatMessage repeatMessage = new RepeatMessage(msg, delay, 0);
                    RepeatMessage.AddToRepeatMessages(repeatMessage);
                }
                else
                {
                    Service.SendMessage($"tb_add_delay.Text не возможно преобразовать в число, \"{tb_add_delay.Text}\"");
                }

                tb_add_message.Text = "";
                tb_add_delay.Text = "";

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в методе btn_Add_repeatMessage_Click");
                Service.AddCrashlog(ex);
            }
        }

        private void cb_edit_isRun_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            RepeatMessageViewModel repeatMessage = (RepeatMessageViewModel)checkBox.DataContext;

            bool exist = RepeatMessage.RepeatMessages.Any(r => r.Id == repeatMessage.Id);
            if (!exist)
            {
                return;
            }

            var rM = RepeatMessage.RepeatMessages.FirstOrDefault(r => r.Id == repeatMessage.Id);
            rM.RepeatRun();
        }

        private void cb_edit_isRun_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            RepeatMessageViewModel repeatMessage = (RepeatMessageViewModel)checkBox.DataContext;
            repeatMessage.isRun = false;
            bool exist = RepeatMessage.RepeatMessages.Any(r => r.Id == repeatMessage.Id);
            if (!exist)
            {
                return;
            }

            var rM = RepeatMessage.RepeatMessages.FirstOrDefault(r => r.Id == repeatMessage.Id);
            rM.RepeatStop();
        }

        private void btn_edit_repeatMessage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                WrapPanel wrapPanel = button.Parent as WrapPanel;
                TextBox tb_edit_message = wrapPanel.FindName("tb_edit_message") as TextBox;
                TextBox tb_edit_delay = wrapPanel.FindName("tb_edit_delay") as TextBox;
                CheckBox cb_edit_isRun = wrapPanel.FindName("cb_edit_isRun") as CheckBox;

                RepeatMessageViewModel repeatMessage = (RepeatMessageViewModel)button.DataContext;

                if (repeatMessage == null)
                    return;

                string message = tb_edit_message.Text;
                string delay = tb_edit_delay.Text;
                if (!int.TryParse(delay, out int result))
                {
                    return;
                }

                bool isRun = (bool)cb_edit_isRun.IsChecked;

                RepeatMessage.ChangeRepeatMessage(repeatMessage.Id, message, Convert.ToInt32(delay), isRun, 0);
                repeatMessage.Message = message;
                repeatMessage.delay = Convert.ToInt32(delay);
                repeatMessage.isRun = isRun;

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в методе btn_edit_repeatMessage_Click");
            }
        }

        private async void btn_MainYouTubeAuth_Click(object sender, RoutedEventArgs e)
        {
            await YouTube.RefreshMainAuthAndTokenAsync();
        }

        private async void btn_BotYouTubeAuth_Click(object sender, RoutedEventArgs e)
        {
            await YouTube.RefreshBotAuthAndTokenAsync();
        }

        private void btn_VkPlayAuth_Click(object sender, RoutedEventArgs e)
        {
            VkPlayLive.GetAccess_Token();
        }

        private async void btn_VkPlayRefreshToken_Click(object sender, RoutedEventArgs e)
        {
            await VkPlayLive.RefreshAccessToken();
        }

        private void btn_VkPlayAuthSharky_Click(object sender, RoutedEventArgs e)
        {
            VkPlayLive.GetAccess_TokenSharky();
        }

        private async void btn_VkPlayRefreshTokenSharky_Click(object sender, RoutedEventArgs e)
        {
            await VkPlayLive.RefreshAccessTokenSharky();

        }

        private void btn_updateTrovoToken_Click(object sender, RoutedEventArgs e)
        {
            Trovo.GetAccessToken();
        }

        private void btn_updateTrovoToken_Sharky_Click(object sender, RoutedEventArgs e)
        {
            Trovo.GetAccessTokenForSharky();
        }

        private void btn_connectDonateAllOnline_Click(object sender, RoutedEventArgs e)
        {
            DonateAllOnline donateAllOnline = new DonateAllOnline();
            donateAllOnline.GetSongQueue();
        }

        private async void btn_updateDonateAllOnlineToken_Click(object sender, RoutedEventArgs e)
        {
            DonateAllOnline donateAllOnline = new DonateAllOnline();
            await Task.Run(async () => { await donateAllOnline.Auth(); });
        }

        private async void btn_updateAccessToken_Click(object sender, RoutedEventArgs e)
        {
            DonateAllOnline donateAllOnline = new DonateAllOnline();
            await Task.Run(async () => { await donateAllOnline.RefreshAccessToken(); });
        }

        
        private void btn_wfMainClass_Click(object sender, RoutedEventArgs e)
        {
            RandomChallenge.LoadMainWeapon();
            RouletteRandomWeapon.Profile = "main";
        }

        private void btn_wfFishClass_Click(object sender, RoutedEventArgs e)
        {
            //рыба
            RandomChallenge.LoadFishWeapon();
            RouletteRandomWeapon.Profile = "fish";
        }

        private async void btn_runTempRoulette_Click(object sender, RoutedEventArgs e)
        {
            RandomChallenge.IsGet = true;
            //собрали сумму
            string challenge = RandomChallenge.GetRandomChallange();

            var Object = new
            {
                Challenges = RandomChallenge.RandomChallenges,
                SelectChallenges = challenge
            };


            SettingMainContext.FundRaisingViewModel.SelectedChallenge = challenge;

            await Server.SendMessage(Object, "roulette");
        }

        private void btn_roulette_window_open_Click(object sender, RoutedEventArgs e)
        {
            RouletteRandowWeaponWindow window = new RouletteRandowWeaponWindow();
            window.Show();
        }

        private void test_start_roulette_window_Click(object sender, RoutedEventArgs e)
        {
            RouletteRandowWeaponWindow.Start("[Test]");
        }

        private void btn_del_weapon_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            WarFaceWeaponViewModel weapon = (WarFaceWeaponViewModel)button.DataContext;
            SettingMainContext.DelWarFaceWeapon(weapon);
        }

        private async void btn_OpenfundRisingHistory_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            FundRaisingViewModel fundRaising = (FundRaisingViewModel)button.DataContext;
            ObservableCollection<DonationHistoryViewModel> donateList = await DbSqlite.GetHistoryDonationListAsync(fundRaising.Id);
            if(donateList.Count == 0 || donateList == null)
            {
                Service.SendMessage($"У сбора средств с названием {fundRaising.Name} нет истории пополнений.");
                return;
            }
            HistoryMainFundRaisingWindow window = new HistoryMainFundRaisingWindow(donateList);
            window.Show();

        }

        private void cb_mainWeapon_Checked(object sender, RoutedEventArgs e)
        {
            RandomChallenge.LoadMainWeapon();
            RouletteRandomWeapon.Profile = "main";
            cb_fishWeapon.IsChecked = false;
            cb_minecraftSummon.IsChecked = false;
        }

        private void cb_mainWeapon_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void cb_fishWeapon_Checked(object sender, RoutedEventArgs e)
        {
            RandomChallenge.LoadFishWeapon();
            RouletteRandomWeapon.Profile = "fish";
            cb_mainWeapon.IsChecked = false;
            cb_minecraftSummon.IsChecked = false;
        }

        private void cb_fishWeapon_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void btn_donationListUpdate_Click(object sender, RoutedEventArgs e)
        {
            if(DonationAlerts.IsRun)
            {
                DonationAlerts.ChekNewDonation();
            }
            else
            {
                Service.SendMessage("Модуль с DonationAlerts еще не запущен, не могу обновить список донатов.");
            }
        }

        private void FilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox == null) return;


            string filterText = textBox.Text;
            string columnName = textBox.Tag.ToString();


            var collectionView = CollectionViewSource.GetDefaultView(dataGrid_donationHistory.ItemsSource);
            collectionView.Filter = (item) =>
            {
                var donation = item as StreamSupportViewModel;
                if (donation == null) return false;

                switch (columnName)
                {
                    case "Type":
                        return donation.Type.Contains(filterText, StringComparison.OrdinalIgnoreCase);
                    case "Name":
                        return donation.Name.Contains(filterText, StringComparison.OrdinalIgnoreCase);
                    case "Amount":
                        
                        if(int.TryParse(filterText, out int value))
                        {
                            return donation.Amount == value;

                        }
                        return true;

                    case "Created_at":
                        
                        return true; 

                    default:
                        return false;
                }
            };
        }


        private async void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TabItem selectedTab = (TabItem)(sender as TabControl).SelectedValue;
            if (selectedTab.Header.ToString() == "Донаты")
            {
                List<StreamSupportViewModel> localStreamSupports = new List<StreamSupportViewModel>(MainContextViewModel.StreamSupports);
                if(dataGrid_donationHistory.Items.Count > 0) { dataGrid_donationHistory.Items.Clear(); }

                dataGrid_donationHistory.ItemsSource = localStreamSupports;
                /*foreach (var item in localStreamSupports)
                {
                    dataGrid_donationHistory.Items.Add(item);
                }*/
            }
        }

        private void btn_openTopStreamWindow_Click(object sender, RoutedEventArgs e)
        {
            TopStreamWindow window = new TopStreamWindow();
            window.Show();
        }
        private void btn_openTopStreamMonthWindow_Click(object sender, RoutedEventArgs e)
        {
            TopStreamMonthWindow window = new TopStreamMonthWindow();
            window.Show();
        }

        private void tb_boostyChangeAccessToken_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var textBox = sender as TextBox;
                if (textBox == null)
                {
                    Keyboard.ClearFocus();
                    return;
                }

                Boosty.AccessToken = textBox.Text.Trim();
                string filePath = @"C:\Users\Дамир\Documents\Project\в разработке\Keys\boostyAccessToken.TXT";

                try
                {
                    // Перезаписываем содержимое файла с новым токеном
                    System.IO.File.WriteAllText(filePath, Boosty.AccessToken);
                    tb_boostyChangeAccessToken.Text = Boosty.AccessToken;
                    Service.SendMessage("Boosty: Токен успешно обновлен.");

                    textBox.Focus();
                    Keyboard.ClearFocus();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка при обновлении Boosty токена: {ex.Message}");
                }
            }

        }

        private void btn_boostyRun_Click(object sender, RoutedEventArgs e)
        {
            Boosty.Start();
        }

        private void btn_openTopBoostyFoundWindow_Click(object sender, RoutedEventArgs e)
        {
            BoostySubFundWindow window = new BoostySubFundWindow();
            window.Show();


        }

        private async void btn_ProfileInfantryMovieDamir_Click(object sender, RoutedEventArgs e)
        {
            YouTube.ProfileName = "InfantryMovie Damir";
            border_ProfileInfantryMovieDamir.Background = new SolidColorBrush(Colors.Green);

            border_ProfileInfantryMovieStream.Background = new SolidColorBrush(Colors.Gray);
            border_ProfileDamirLive.Background = new SolidColorBrush(Colors.Gray);
            await DbSqlite.UpdateCheckedYouTubeProfile("InfantryMovie Damir");
            BaseCommand.LoadWarFaceCommand();
            if (RouletteRandowWeaponWindow.IsOpen)
            {
                RouletteRandowWeaponWindow._rouletteWindow.InitializeRouletteToProfile();
            }
        }

        private async void btn_ProfileInfantryMovieStream_Click(object sender, RoutedEventArgs e)
        {
            YouTube.ProfileName = "InfantryMovie Stream";
            border_ProfileInfantryMovieStream.Background = new SolidColorBrush(Colors.Green);

            border_ProfileInfantryMovieDamir.Background = new SolidColorBrush(Colors.Gray);
            border_ProfileDamirLive.Background = new SolidColorBrush(Colors.Gray);
            await DbSqlite.UpdateCheckedYouTubeProfile("InfantryMovie Stream");
            BaseCommand.LoadWarFaceCommand();
            if (RouletteRandowWeaponWindow.IsOpen)
            {
                RouletteRandowWeaponWindow._rouletteWindow.InitializeRouletteToProfile();
            }
        }

        private async void btn_ProfileDamirLive_Click(object sender, RoutedEventArgs e)
        {
            YouTube.ProfileName = "Damir Live";
            border_ProfileDamirLive.Background = new SolidColorBrush(Colors.Green);

            border_ProfileInfantryMovieDamir.Background = new SolidColorBrush(Colors.Gray);
            border_ProfileInfantryMovieStream.Background = new SolidColorBrush(Colors.Gray);
            await DbSqlite.UpdateCheckedYouTubeProfile("Damir Live");
            BaseCommand.LoadMinecraftCommand();
            if(RouletteRandowWeaponWindow.IsOpen)
            {
                RouletteRandowWeaponWindow._rouletteWindow.InitializeRouletteToProfile();
            }
        }

        private async void btn_twitchTest_Click(object sender, RoutedEventArgs e)
        {
            Twitch twitch = new Twitch();
            await twitch.Run();
        }

        private void cb_minecraftSummon_Checked(object sender, RoutedEventArgs e)
        {
            RandomChallenge.LoadMinecraftSummon();
            RouletteRandomWeapon.Profile = "minecraft";
            cb_mainWeapon.IsChecked = false;
            cb_fishWeapon.IsChecked = false;
        }

        private void cb_minecraftSummon_Unchecked(object sender, RoutedEventArgs e)
        {

        }
    }
}
