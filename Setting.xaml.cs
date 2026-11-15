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
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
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
using System.Xml.Linq;
using Microsoft.Win32;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для Setting.xaml
    /// </summary>
    public partial class Setting : Window
    {
        public static Setting _setting { get; set; } = null;
        static int _rateLevel = 1;
        static int _donateAmount = 333;
        public Setting()
        {
            InitializeComponent();
            tb_boostyChangeAccessToken.Text = Boosty.AccessToken == null ? string.Empty : Boosty.AccessToken;
            InitializeYouTubeProfileCheked();
            InitializeMinecraftCommands();
            InitializeVintageStoryCommands();
            var ctx = (SettingMainContext)DataContext;
            foreach (var n in DonationNotification.Notifications)
                ctx.DonationNotifications.Add(new DonationNotificationViewModel(n));

        }

        async void InitializeMinecraftCommands()
        {
            await SettingMainContext.AddMinecraftCommandsViewModelAsync();
           
        }
        async void InitializeVintageStoryCommands()
        {
            await SettingMainContext.AddVintageStoryCommandsViewModelAsync();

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
                Service.SendMessage($"Ошибка: {ex.Message} в методе Setting.Cb_DonationEnable_Unchecked");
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
            MainContextViewModel.FundRaising = fundRaising;

            //FundRaisingWindow window = new FundRaisingWindow(fundRaising);
            //window.Title = fundRaising.Name + "_" + fundRaising.Id.ToString();
            //window.Show();

            StreamInterfaceWindow streamInterfaceWindow = new StreamInterfaceWindow(fundRaising);
            streamInterfaceWindow.Show();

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
            RouletteRandowWeaponWindow.Start("lnfantrymanTest",_rateLevel, _donateAmount,1,1);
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
            cb_vintageStorySummon.IsChecked = false;
        }



        private void cb_fishWeapon_Checked(object sender, RoutedEventArgs e)
        {
            RandomChallenge.LoadFishWeapon();
            RouletteRandomWeapon.Profile = "fish";
            cb_mainWeapon.IsChecked = false;
            cb_minecraftSummon.IsChecked = false;
            cb_vintageStorySummon.IsChecked = false;
        }



        private void btn_donationListUpdate_Click(object sender, RoutedEventArgs e)
        {
            DonationAlerts.ChekNewDonation();
            /*if(DonationAlerts.IsRun)
            {
                DonationAlerts.ChekNewDonation();
            }
            else
            {
                Service.SendMessage("Модуль с DonationAlerts еще не запущен, не могу обновить список донатов.");
            }*/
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
            if(MinecraftCommand.minecraftCommands.Count == 0 || MinecraftCommand.minecraftCommands == null)
            {
                await MinecraftCommand.LoadCommands();
            }
            LconIntegration lcon = new LconIntegration();
            lcon.Run();
            if(RouletteRandowWeaponWindow.IsOpen)
            {
                RouletteRandowWeaponWindow._rouletteWindow.InitializeRouletteToProfile();
            }
        }

        private async void btn_twitchTest_Click(object sender, RoutedEventArgs e)
        {
            var twitch = Twitch.GetTwitch();
            if(twitch == null)
            {
                Twitch tw = new Twitch();
                await tw.Run();
            }
            else
            {
                twitch.TaskCansel();

                Twitch tw = new Twitch();
                await tw.Run();
            }
        }

        private void cb_minecraftSummon_Checked(object sender, RoutedEventArgs e)
        {
            RandomChallenge.LoadMinecraftSummon();
            RouletteRandomWeapon.Profile = "minecraft";
            cb_mainWeapon.IsChecked = false;
            cb_fishWeapon.IsChecked = false;
            cb_vintageStorySummon.IsChecked = false;
            cb_vRisingWeapon.IsChecked = false;
        }


        private async void btn_add_minecraftCommand_Click(object sender, RoutedEventArgs e)
        {
            string name = tb_mineAddName.Text;
            bool negative = true;

            int amount = 0;
            if(string.IsNullOrEmpty(tb_mineAddAmount.Text))
            {
                MessageBox.Show("Поле Amount не может быть пустым.");
                return;
            }
            else
            {
                if(int.TryParse(tb_mineAddAmount.Text, out int result))
                {
                    amount = result;
                }
                else
                {
                    MessageBox.Show("Поле Amount должно быть заполнено цифрами.");
                    return;
                }
            }

            int donationCost = 0;
            if (string.IsNullOrEmpty(tb_mineAddDonationcost.Text))
            {
                MessageBox.Show("Поле DonationCost не может быть пустым.");
                return;
            }
            else
            {
                if (int.TryParse(tb_mineAddDonationcost.Text, out int result))
                {
                    donationCost = result;
                }
                else
                {
                    MessageBox.Show("Поле DonationCost должно быть заполнено цифрами.");
                    return;
                }
            }

            int coolDownTime = 0;
            if (string.IsNullOrEmpty(tb_mineAddCooldowntime.Text))
            {
                MessageBox.Show("Поле CooldownTime не может быть пустым.");
                return;
            }
            else
            {
                if (int.TryParse(tb_mineAddCooldowntime.Text, out int result))
                {
                    coolDownTime = result;
                }
                else
                {
                    MessageBox.Show("Поле CooldownTime должно быть заполнено цифрами.");
                    return;
                }
            }

            string type; 
            if (string.IsNullOrEmpty(tb_mineAddType.Text))
            {
                MessageBox.Show("Поле Type не может быть пустым.");
                return;
            }
            else if (tb_mineAddType.Text.Contains("all") || tb_mineAddType.Text.Contains("donate") || tb_mineAddType.Text.Contains("roulette"))
            {
                type = tb_mineAddType.Text;
            }
            else
            {
                MessageBox.Show("Поле Type не может быть заполнено только следующими типами: \"donate, roulette, al\".");
                return;

            }

            string? command = string.Empty;
            if (!string.IsNullOrEmpty(tb_mineAddCommand.Text))
            {
                command = tb_mineAddCommand.Text;
            }

            
            int commandCount = 0;
            if (string.IsNullOrEmpty(tb_mineAddCommandCount.Text))
            {
                MessageBox.Show("Поле CommandCount не может быть пустым.");
                return;
            }
            else
            {
                if (int.TryParse(tb_mineAddCommandCount.Text, out int result))
                {
                    commandCount = result;
                }
                else
                {
                    MessageBox.Show("Поле CommandCount должно быть заполнено цифрами.");
                    return;
                }
            }

            string[]? groupCommand = tb_mineAddGroupCommand.Text == "" ? null : tb_mineAddGroupCommand.Text.Split(',');

            var newCommand = new MinecraftCommand()
            {
                Name = name,
                Amount = amount,
                DonationCost = donationCost,
                CoolDownTime = coolDownTime,
                CoolDown = 0,
                IsCoolDown = false,
                Negative = negative,
                Type = type,
                CommandCount = commandCount,
                Command = command,
                GroupCommand = groupCommand,
            };

            MinecraftCommand.minecraftCommands.Add(newCommand);
            await SettingMainContext.AddMinecraftCommandsViewModelAsync(newCommand);

            await DbSqlite.AddMinecraftCommandAsync(newCommand);





        }

        private void cb_minecraftx1_Checked(object sender, RoutedEventArgs e)
        {
            _rateLevel = 1;
            cb_minecraftx1.IsChecked = true;


        }
        private void cb_minecraftx1_Unchecked(object sender, RoutedEventArgs e)
        {
            cb_minecraftx1.IsChecked = false;
        }

        private void cb_minecraftx2_Checked(object sender, RoutedEventArgs e)
        {
            _rateLevel = 2;
            cb_minecraftx2.IsChecked = true;

        }
        private void cb_minecraftx2_Unchecked(object sender, RoutedEventArgs e)
        {
            cb_minecraftx2.IsChecked = false;
        }

        private void cb_minecraftx4_Checked(object sender, RoutedEventArgs e)
        {
            _rateLevel = 4;
            cb_minecraftx4.IsChecked = true;
        }
        private void cb_minecraftx4_Unchecked(object sender, RoutedEventArgs e)
        {
            cb_minecraftx4.IsChecked = false;
        }

        private void cb_minecraftx8_Checked(object sender, RoutedEventArgs e)
        {
            _rateLevel = 8;
            cb_minecraftx8.IsChecked = true;
        }




        private void cb_minecraftx8_Unchecked(object sender, RoutedEventArgs e)
        {
            cb_minecraftx8.IsChecked = false;
        }



        private async void textBox_mine_command_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tCommand)
                {
                    try
                    {
                        WrapPanel wrapPanel = tCommand.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_mine_name") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_mine_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_mine_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_mine_donationcost") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_mine_cooldowntime") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_mine_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_mine_groupCommand") as TextBox;

                        var comand = new MinecraftCommand()
                        {
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = string.IsNullOrEmpty(tGroupCommand.Text) ? null : tGroupCommand.Text.Split(',')
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_mine_command_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_mine_commandCount_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tCommandCount)
                {
                    try
                    {
                        WrapPanel wrapPanel = tCommandCount.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_mine_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_mine_command") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_mine_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_mine_donationcost") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_mine_cooldowntime") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_mine_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_mine_groupCommand") as TextBox;

                        var comand = new MinecraftCommand()
                        {
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = string.IsNullOrEmpty(tGroupCommand.Text) ? null : tGroupCommand.Text.Split(',')
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_mine_commandCount_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_mine_amount_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tAmount)
                {
                    try
                    {
                        WrapPanel wrapPanel = tAmount.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_mine_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_mine_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_mine_commandCount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_mine_donationcost") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_mine_cooldowntime") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_mine_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_mine_groupCommand") as TextBox;

                        var comand = new MinecraftCommand()
                        {
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = string.IsNullOrEmpty(tGroupCommand.Text) ? null : tGroupCommand.Text.Split(',')
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_mine_amount_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_mine_donationcost_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tDonationCost)
                {
                    try
                    {
                        WrapPanel wrapPanel = tDonationCost.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_mine_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_mine_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_mine_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_mine_amount") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_mine_cooldowntime") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_mine_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_mine_groupCommand") as TextBox;

                        var comand = new MinecraftCommand()
                        {
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = string.IsNullOrEmpty(tGroupCommand.Text) ? null : tGroupCommand.Text.Split(',')
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_mine_donationcost_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_mine_cooldowntime_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tCooldowntime)
                {
                    try
                    {
                        WrapPanel wrapPanel = tCooldowntime.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_mine_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_mine_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_mine_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_mine_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_mine_donationcost") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_mine_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_mine_groupCommand") as TextBox;

                        var comand = new MinecraftCommand()
                        {
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = string.IsNullOrEmpty(tGroupCommand.Text) ? null : tGroupCommand.Text.Split(',')
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_mine_cooldowntime_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_mine_type_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tType)
                {
                    try
                    {
                        WrapPanel wrapPanel = tType.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_mine_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_mine_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_mine_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_mine_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_mine_donationcost") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_mine_cooldowntime") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_mine_groupCommand") as TextBox;

                        var comand = new MinecraftCommand()
                        {
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = string.IsNullOrEmpty(tGroupCommand.Text) ? null : tGroupCommand.Text.Split(',')
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_mine_type_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_mine_groupCommand_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tGroupCommand)
                {
                    try
                    {
                        WrapPanel wrapPanel = tGroupCommand.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_mine_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_mine_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_mine_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_mine_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_mine_donationcost") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_mine_cooldowntime") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_mine_type") as TextBox;

                        var comand = new MinecraftCommand()
                        {
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = string.IsNullOrEmpty(tGroupCommand.Text) ? null : tGroupCommand.Text.Split(',')
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_mine_groupCommand_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private void btn_open_chat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OnScreenChatWindow onScreenChatWindow = new OnScreenChatWindow();
                onScreenChatWindow.Show();

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка {ex.Message} в Setting.btn_open_chat_Click");
                Service.AddCrashlog(ex);
            }
        }

        private void textBox_vkvideo_communitiName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {

                TextBox textBox = sender as TextBox;
                VkVideo.CommunitiesName = string.IsNullOrEmpty(textBox.Text) ? string.Empty : textBox.Text;
                var vk = VkVideo.GetVkVideo();
                if(vk == null)
                {
                    VkVideo vkVideo = new VkVideo();
                    vkVideo.LoadConfig(VkVideo.CommunitiesName);
                }
                else
                {
                    vk.LoadConfig(VkVideo.CommunitiesName);
                }
            }
        }

        static string ExtractVideoLink(string input)
        {
            // Регулярное выражение для поиска нужной части
            string pattern = @"video-\d+_\d+";

            // Используем Regex для поиска соответствия
            Match match = Regex.Match(input, pattern);

            if (match.Success)
            {
                // Если нашли соответствие, конструируем итоговую ссылку
                return "https://vk.com/" + match.Value;
            }
            else
            {
                // Если соответствие не найдено, возвращаем пустую строку или сообщение об ошибке
                return "Ссылка на видео не найдена";
            }
        }

        private void textBox_vkvideo_streamLink_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {

                TextBox textBox = sender as TextBox;
                string url = ExtractVideoLink(textBox.Text);
                VkVideo.VideoUrl = url;
               
            }
        }

        private void cb_twitch_infantrymovie_Checked(object sender, RoutedEventArgs e)
        {
            var jsonPath = "./twitchAccountConfig.json"; 
            var json = System.IO.File.ReadAllText(jsonPath);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, WriteIndented = true };
            var channels = JsonSerializer.Deserialize<Channels>(json, options);
            channels.Checked = "InfantryMovie";
            var updatedJson = JsonSerializer.Serialize(channels, options);
            System.IO.File.WriteAllText(jsonPath, updatedJson);

            Twitch.OwnerChannelId = "44502525";
            Twitch.OwnerChannelName = "InfantryMovie";
            Service.SendMessage($"Профиль твич канала изменен на InfantryMovie");
            cb_twitch_infantryblock.IsChecked = false;
        }

        private void cb_twitch_infantryblock_Checked(object sender, RoutedEventArgs e)
        {
            var jsonPath = "./twitchAccountConfig.json"; 
            var json = System.IO.File.ReadAllText(jsonPath);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, WriteIndented = true };
            var channels = JsonSerializer.Deserialize<Channels>(json, options);
            channels.Checked = "infantryblock";
            var updatedJson = JsonSerializer.Serialize(channels, options);
            System.IO.File.WriteAllText(jsonPath, updatedJson);
            Twitch.OwnerChannelId = "1125633710";
            Twitch.OwnerChannelName = "infantryblock";
            Service.SendMessage($"Профиль твич канала изменен на InfantryBlock");
            cb_twitch_infantrymovie.IsChecked = false;
        }

        private void tb_rouletteTestDonationAmount_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                _donateAmount = Convert.ToInt32(tb_rouletteTestDonationAmount.Text);
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}.\nВ методе Setting.tb_rouletteTestDonationAmount_KeyDown");
            }
            
        }

        private async void btn_test_donate_Click(object sender, RoutedEventArgs e)
        {
            double amount = Convert.ToDouble(tb_test_donate.Text);
            //AddSupport(string id, string name, string type, string message, double amount, double amount_in_user_currency, string currency, DateTime create_At)
            await StreamSupport.AddSupport(Random.Shared.Next(1,2567).ToString(), "проверка", "donation", "тестовый донат", amount, amount, "RUB", DateTime.Now, "Test","");
        }

        private void btn_webcam_generateHtmlCode_Click(object sender, RoutedEventArgs e)
        {
            var model = new WebcamFrameModel();
            model.Width = tb_webcam_width.Text;
            model.Height = tb_webcam_height.Text;
            model.Round = tb_webcam_round.Text;
            model.BorderWidth = tb_webcam_border_width.Text;
            model.Color = tb_webcam_color_base.Text;

            model.GenerateHtml();
        }

        private void btn_editFundRaising_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                FundRaisingViewModel fundRaising = (FundRaisingViewModel)button.DataContext;
                FundRaisingEditWindow window = new FundRaisingEditWindow(fundRaising);
                window.Show();

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message} в методе Setting.btn_editFundRaising_Click");
                Service.AddCrashlog(ex);
            }
        }

        private void cb_vintageStorySummon_Checked(object sender, RoutedEventArgs e)
        {
            RandomChallenge.LoadMinecraftSummon();
            RouletteRandomWeapon.Profile = "vintagestory";
            cb_mainWeapon.IsChecked = false;
            cb_fishWeapon.IsChecked = false;
            cb_minecraftSummon.IsChecked = false;
            cb_vRisingWeapon.IsChecked = false;
        }

        private async void btn_add_vintageStoryCommand_Click(object sender, RoutedEventArgs e)
        {
            string name = tb_vintageAddName.Text;
            bool negative = true;

            int amount = 0;
            if (string.IsNullOrEmpty(tb_vintageAddAmount.Text))
            {
                MessageBox.Show("Поле Amount не может быть пустым.");
                return;
            }
            else
            {
                if (int.TryParse(tb_vintageAddAmount.Text, out int result))
                {
                    amount = result;
                }
                else
                {
                    MessageBox.Show("Поле Amount должно быть заполнено цифрами.");
                    return;
                }
            }

            int donationCost = 0;
            if (string.IsNullOrEmpty(tb_vintageAddDonationcost.Text))
            {
                MessageBox.Show("Поле DonationCost не может быть пустым.");
                return;
            }
            else
            {
                if (int.TryParse(tb_vintageAddDonationcost.Text, out int result))
                {
                    donationCost = result;
                }
                else
                {
                    MessageBox.Show("Поле DonationCost должно быть заполнено цифрами.");
                    return;
                }
            }

            int coolDownTime = 0;
            if (string.IsNullOrEmpty(tb_vintageAddCooldowntime.Text))
            {
                MessageBox.Show("Поле CooldownTime не может быть пустым.");
                return;
            }
            else
            {
                if (int.TryParse(tb_vintageAddCooldowntime.Text, out int result))
                {
                    coolDownTime = result;
                }
                else
                {
                    MessageBox.Show("Поле CooldownTime должно быть заполнено цифрами.");
                    return;
                }
            }

            string type;
            if (string.IsNullOrEmpty(tb_vintageAddType.Text))
            {
                MessageBox.Show("Поле Type не может быть пустым.");
                return;
            }
            else if (tb_vintageAddType.Text.Contains("all") || tb_vintageAddType.Text.Contains("donate") || tb_vintageAddType.Text.Contains("roulette"))
            {
                type = tb_vintageAddType.Text;
            }
            else
            {
                MessageBox.Show("Поле Type не может быть заполнено только следующими типами: \"donate, roulette, al\".");
                return;

            }

            string? command = string.Empty;
            if (!string.IsNullOrEmpty(tb_vintageAddCommand.Text))
            {
                command = tb_vintageAddCommand.Text;
            }


            int commandCount = 0;
            if (string.IsNullOrEmpty(tb_vintageAddCommandCount.Text))
            {
                MessageBox.Show("Поле CommandCount не может быть пустым.");
                return;
            }
            else
            {
                if (int.TryParse(tb_vintageAddCommandCount.Text, out int result))
                {
                    commandCount = result;
                }
                else
                {
                    MessageBox.Show("Поле CommandCount должно быть заполнено цифрами.");
                    return;
                }
            }

            string[]? groupCommand = string.IsNullOrEmpty(tb_vintageAddGroupCommand.Text) ? null : tb_vintageAddGroupCommand.Text.Split(',');

            var newCommand = new VintageStoryCommand()
            {
                Name = name,
                Amount = amount,
                DonationCost = donationCost,
                CoolDownTime = coolDownTime,
                CoolDown = 0,
                IsCoolDown = false,
                Negative = negative,
                Type = type,
                CommandCount = commandCount,
                Command = command,
                GroupCommand = groupCommand
            };

            VintageStoryCommand.VintageStoryCommands.Add(newCommand);
            await SettingMainContext.AddVintageStoryCommandsViewModelAsync(newCommand);

            await DbSqlite.AddVintageStoryCommandAsync(newCommand);
        }

        private async void textBox_vintage_command_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tCommand)
                {
                    try
                    {
                        WrapPanel wrapPanel = tCommand.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_vintage_name") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_vintage_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_vintage_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_vintage_donationcost") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_vintage_cooldowntime") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_vintage_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_vintage_groupCommand") as TextBox;
                        TextBox tIsNegative = wrapPanel.FindName("textBox_vintage_isnegative") as TextBox;
                        TextBlock tId = wrapPanel.FindName("textBlock_vintage_id") as TextBlock;

                        var comand = new VintageStoryCommand()
                        {
                            Id = Convert.ToInt32(tId.Text),
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = tGroupCommand.Text.Split(',') == null ? null : tGroupCommand.Text.Split(','),
                            Negative = tIsNegative.Text.ToLower() == "true" ? true : false
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_vintage_command_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_vintage_commandCount_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tCommandCount)
                {
                    try
                    {
                        WrapPanel wrapPanel = tCommandCount.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_vintage_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_vintage_command") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_vintage_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_vintage_donationcost") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_vintage_cooldowntime") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_vintage_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_vintage_groupCommand") as TextBox;
                        TextBox tIsNegative = wrapPanel.FindName("textBox_vintage_isnegative") as TextBox;
                        TextBlock tId = wrapPanel.FindName("textBlock_vintage_id") as TextBlock;

                        var comand = new VintageStoryCommand()
                        {
                            Id = Convert.ToInt32(tId.Text),
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = tGroupCommand.Text.Split(',') == null ? null : tGroupCommand.Text.Split(','),
                            Negative = tIsNegative.Text.ToLower() == "true" ? true : false
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_vintage_commandCount_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_vintage_amount_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tAmount)
                {
                    try
                    {
                        WrapPanel wrapPanel = tAmount.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_vintage_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_vintage_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_vintage_commandCount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_vintage_donationcost") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_vintage_cooldowntime") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_vintage_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_vintage_groupCommand") as TextBox;
                        TextBox tIsNegative = wrapPanel.FindName("textBox_vintage_isnegative") as TextBox;
                        TextBlock tId = wrapPanel.FindName("textBlock_vintage_id") as TextBlock;

                        var comand = new VintageStoryCommand()
                        {
                            Id = Convert.ToInt32(tId.Text),
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = tGroupCommand.Text.Split(',') == null ? null : tGroupCommand.Text.Split(','),
                            Negative = tIsNegative.Text.ToLower() == "true" ? true : false
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_vintage_amount_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_vintage_donationcost_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tDonationCost)
                {
                    try
                    {
                        WrapPanel wrapPanel = tDonationCost.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_vintage_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_vintage_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_vintage_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_vintage_amount") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_vintage_cooldowntime") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_vintage_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_vintage_groupCommand") as TextBox;
                        TextBox tIsNegative = wrapPanel.FindName("textBox_vintage_isnegative") as TextBox;
                        TextBlock tId = wrapPanel.FindName("textBlock_vintage_id") as TextBlock;

                        var comand = new VintageStoryCommand()
                        {
                            Id = Convert.ToInt32(tId.Text),
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = tGroupCommand.Text.Split(',') == null ? null : tGroupCommand.Text.Split(','),
                            Negative = tIsNegative.Text.ToLower() == "true" ? true : false
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_vintage_donationcost_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_vintage_cooldowntime_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tCooldowntime)
                {
                    try
                    {
                        WrapPanel wrapPanel = tCooldowntime.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_vintage_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_vintage_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_vintage_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_vintage_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_vintage_donationcost") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_vintage_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_vintage_groupCommand") as TextBox;
                        TextBox tIsNegative = wrapPanel.FindName("textBox_vintage_isnegative") as TextBox;
                        TextBlock tId = wrapPanel.FindName("textBlock_vintage_id") as TextBlock;

                        var comand = new VintageStoryCommand()
                        {
                            Id = Convert.ToInt32(tId.Text),
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = tGroupCommand.Text.Split(',') == null ? null : tGroupCommand.Text.Split(','),
                            Negative = tIsNegative.Text.ToLower() == "true" ? true : false
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_vintage_cooldowntime_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_vintage_type_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tType)
                {
                    try
                    {
                        WrapPanel wrapPanel = tType.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_vintage_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_vintage_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_vintage_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_vintage_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_vintage_donationcost") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_vintage_cooldowntime") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_vintage_groupCommand") as TextBox;
                        TextBox tIsNegative = wrapPanel.FindName("textBox_vintage_isnegative") as TextBox;
                        TextBlock tId = wrapPanel.FindName("textBlock_vintage_id") as TextBlock;

                        var comand = new VintageStoryCommand()
                        {
                            Id = Convert.ToInt32(tId.Text),
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = tGroupCommand.Text.Split(',') == null ? null : tGroupCommand.Text.Split(','),
                            Negative = tIsNegative.Text.ToLower() == "true" ? true : false
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_vintage_type_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_vintage_groupCommand_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tGroupCommand)
                {
                    try
                    {
                        WrapPanel wrapPanel = tGroupCommand.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_vintage_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_vintage_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_vintage_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_vintage_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_vintage_donationcost") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_vintage_cooldowntime") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_vintage_type") as TextBox;
                        TextBox tIsNegative = wrapPanel.FindName("textBox_vintage_isnegative") as TextBox;
                        TextBlock tId = wrapPanel.FindName("textBlock_vintage_id") as TextBlock;

                        var comand = new VintageStoryCommand()
                        {
                            Id = Convert.ToInt32(tId.Text),
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = tGroupCommand.Text.Split(',') == null ? null : tGroupCommand.Text.Split(','),
                            Negative = tIsNegative.Text.ToLower() == "true" ? true : false
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_vintage_groupCommand_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_vintage_isnegative_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tIsNegative)
                {
                    try
                    {
                        
                        WrapPanel wrapPanel = tIsNegative.Parent as WrapPanel;
                        TextBox tName = wrapPanel.FindName("textBox_vintage_name") as TextBox;
                        TextBox tCommand = wrapPanel.FindName("textBox_vintage_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_vintage_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_vintage_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_vintage_donationcost") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_vintage_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_vintage_groupCommand") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_vintage_cooldowntime") as TextBox;
                        TextBlock tId = wrapPanel.FindName("textBlock_vintage_id") as TextBlock;

                        var comand = new VintageStoryCommand()
                        {
                            Id = Convert.ToInt32(tId.Text),
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = tGroupCommand.Text.Split(',') == null ? null : tGroupCommand.Text.Split(','),
                            Negative = tIsNegative.Text.ToLower() == "true" ? true : false
                        };

                        await comand.UpdateAsync();

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_vintage_isnegative_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void textBox_vintage_name_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tName)
                {
                    try
                    {
                        

                        WrapPanel wrapPanel = tName.Parent as WrapPanel;
                        TextBox tCommand = wrapPanel.FindName("textBox_vintage_command") as TextBox;
                        TextBox tCommandCount = wrapPanel.FindName("textBox_vintage_commandCount") as TextBox;
                        TextBox tAmount = wrapPanel.FindName("textBox_vintage_amount") as TextBox;
                        TextBox tDonationCost = wrapPanel.FindName("textBox_vintage_donationcost") as TextBox;
                        TextBox tType = wrapPanel.FindName("textBox_vintage_type") as TextBox;
                        TextBox tGroupCommand = wrapPanel.FindName("textBox_vintage_groupCommand") as TextBox;
                        TextBox tCooldowntime = wrapPanel.FindName("textBox_vintage_cooldowntime") as TextBox;
                        TextBox tIsNegative = wrapPanel.FindName("textBox_vintage_isnegative") as TextBox;
                        TextBlock tId = wrapPanel.FindName("textBlock_vintage_id") as TextBlock;

                        var comand = new VintageStoryCommand()
                        {
                            Id = Convert.ToInt32(tId.Text),
                            Name = tName.Text,
                            CommandCount = Convert.ToInt32(tCommandCount.Text),
                            Amount = Convert.ToInt32(tAmount.Text),
                            DonationCost = Convert.ToInt32(tDonationCost.Text),
                            CoolDownTime = Convert.ToInt32(tCooldowntime.Text),
                            Type = tType.Text,
                            Command = string.IsNullOrEmpty(tCommand.Text) ? string.Empty : tCommand.Text,
                            GroupCommand = tGroupCommand.Text.Split(',') == null ? null : tGroupCommand.Text.Split(','),
                            Negative = tIsNegative.Text.ToLower() == "true" ? true : false
                        };

                        await comand.UpdateAsync();

                        

                    }
                    catch (Exception ex)
                    {

                        Service.SendMessage($"ошибка {ex.Message} в методе textBox_vintage_isnegative_PreviewKeyDown");
                        Service.AddCrashlog(ex);
                    }
                }
            }
        }

        private async void btn_testRun_vintageStoryCommand_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            VintageStoryCommandViewModel vc = (VintageStoryCommandViewModel)btn.DataContext;
            await VintageStoryCommand.RouletteVintageStoryCommandRunAsync(vc.Name,"Test", 1,0,1);
        }

        private void tb_streamgamename_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TextBox tb = sender as TextBox;
                StreamGame.SetName(tb.Text.Trim());
                
            }

        }

        private async void tb_da_chekMaxDonationNick_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TextBox tb = sender as TextBox;
                //await Model.UserFolder.User.ChekActualAllDonateFromAllUser();
                try
                {
                    //var filteredDonations = DonationAlerts.FilterByUsername(tb.Text);
                    //decimal totalAmount = DonationAlerts.CalculateTotalAmount(filteredDonations);

                    //Service.SendMessage($"Общая сумма донатов для пользователя \"{tb.Text}\" составляет: {totalAmount}");
                }
                catch (JsonException ex)
                {
                    Service.SendMessage($"Ошибка парсинга JSON: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"Произошла ошибка: {ex.Message}");
                }

               
            }
        }

        private void cb_minecraftx16_Checked(object sender, RoutedEventArgs e)
        {
            _rateLevel = 16;
            cb_minecraftx16.IsChecked = true;
        }

        private void cb_minecraftx16_Unchecked(object sender, RoutedEventArgs e)
        {
            cb_minecraftx16.IsChecked = false;
        }

        private async void btn_del_repeatMessage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                WrapPanel wrapPanel = button.Parent as WrapPanel;

                RepeatMessageViewModel repeatMessage = (RepeatMessageViewModel)button.DataContext;

                if (repeatMessage == null)
                    return;


                repeatMessage.Delete();
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в методе btn_del_repeatMessage_Click");
            }
        }

        private void cb_vRisingWeapon_Checked(object sender, RoutedEventArgs e)
        {
            RandomChallenge.LoadMinecraftSummon();
            RouletteRandomWeapon.Profile = "vrisingweapon";
            cb_mainWeapon.IsChecked = false;
            cb_fishWeapon.IsChecked = false;
            cb_minecraftSummon.IsChecked = false;
            cb_vintageStorySummon.IsChecked= false;
        }


        private async void cb_vrisingSkills_selected_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            var rw = (RouletteWeaponViewModel)cb.DataContext;

            rw.IsSelected = true;
            await DbSqlite.UpdateSelectRouletteWeapon(new RouletteWeapons() { Id = rw.Id, IsSelected = rw.IsSelected });
            RouletteRandomWeapon.AddSelectedSkillsInRouletteList(RouletteRandomWeapon._vRisingSkills, rw.WeaponName);

        }

        private async void cb_vrisingSkills_selected_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            var rw = (RouletteWeaponViewModel)cb.DataContext;

            rw.IsSelected = false;
            await DbSqlite.UpdateSelectRouletteWeapon(new RouletteWeapons() { Id = rw.Id, IsSelected = rw.IsSelected });
            RouletteRandomWeapon.RemoveWeaponInRouletteList(RouletteRandomWeapon._vRisingSkills, rw.WeaponName);
        }

        private async void cb_vrisingWeapon_selected_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            var rw = (RouletteWeaponViewModel)cb.DataContext;

            rw.IsSelected = true;
            await DbSqlite.UpdateSelectRouletteWeapon(new RouletteWeapons() { Id = rw.Id, IsSelected = rw.IsSelected });

            RouletteRandomWeapon.AddSelectedWeaponInRouletteList(RouletteRandomWeapon._vRisingWeapons, rw.WeaponName);
        }

        private async void cb_vrisingWeapon_selected_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            var rw = (RouletteWeaponViewModel)cb.DataContext;

            rw.IsSelected = false;
            await DbSqlite.UpdateSelectRouletteWeapon(new RouletteWeapons() { Id = rw.Id, IsSelected = rw.IsSelected});
            RouletteRandomWeapon.RemoveWeaponInRouletteList(RouletteRandomWeapon._vRisingWeapons, rw.WeaponName);
        }

        private void tb_add_message_KeyDown(object sender, KeyEventArgs e)
        {
            tb_msgCount.Text = (tb_add_message.Text.Length + 1).ToString();
        }

        private async void cb_eldenRingWeapon_selected_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            var rw = (RouletteWeaponViewModel)cb.DataContext;

            rw.IsSelected = true;
            await DbSqlite.UpdateSelectRouletteWeapon(new RouletteWeapons() { Id = rw.Id, IsSelected = rw.IsSelected });

            RouletteRandomWeapon.AddSelectedEldenRingWeaponInRouletteList(RouletteRandomWeapon._eldenRingWeapons, rw.WeaponName);

            // Получаем отсортированный список
            var sortedWeapons = SettingMainContext.EldenRingWeapons
                .OrderByDescending(w => w.IsSelected == true)
                .ToList();

            // Удаляем существующие элементы из коллекции
            SettingMainContext.EldenRingWeapons.Clear();

            // Заполняем коллекцию снова отсортированными объектами
            foreach (var weapon in sortedWeapons)
            {
                SettingMainContext.EldenRingWeapons.Add(weapon);
            }
        }

        private async void cb_eldenRingWeapon_selected_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            var rw = (RouletteWeaponViewModel)cb.DataContext;

            rw.IsSelected = false;
            await DbSqlite.UpdateSelectRouletteWeapon(new RouletteWeapons() { Id = rw.Id, IsSelected = rw.IsSelected });
            RouletteRandomWeapon.RemoveWeaponInRouletteList(RouletteRandomWeapon._eldenRingWeapons, rw.WeaponName);

            // Получаем отсортированный список
            var sortedWeapons = SettingMainContext.EldenRingWeapons
                .OrderByDescending(w => w.IsSelected == true)
                .ToList();

            // Удаляем существующие элементы из коллекции
            SettingMainContext.EldenRingWeapons.Clear();

            // Заполняем коллекцию снова отсортированными объектами
            foreach (var weapon in sortedWeapons)
            {
                SettingMainContext.EldenRingWeapons.Add(weapon);
            }
        }

        private void tb_eldenRing_search_weapon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tb)
                {
                    string searchTerm = tb.Text.Trim().ToLower();

                    // Получаем отсортированный список
                    var sortedWeapons = SettingMainContext.EldenRingWeapons
                        .OrderByDescending(w => w.WeaponName.ToLower().Contains(searchTerm))
                        .ThenBy(w => w.WeaponName)
                        .ToList();

                    // Удаляем существующие элементы из коллекции
                    SettingMainContext.EldenRingWeapons.Clear();

                    // Заполняем коллекцию снова отсортированными объектами
                    foreach (var weapon in sortedWeapons)
                    {
                        SettingMainContext.EldenRingWeapons.Add(weapon);
                    }
                }
            }
        }

        private async void tb_mine_hp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            string hp = string.Empty;
            string maxhp = string.Empty;
            string attackSpeed = string.Empty;
            string armor = string.Empty;
            string attackPower = string.Empty;
            string speed = string.Empty;

            hp = tb_mine_hp.Text.Trim();
            maxhp = tb_mine_maxhp.Text.Trim();
            attackSpeed = tb_mine_attackSpeed.Text.Trim();
            armor = tb_mine_armor.Text.Trim();
            attackPower = tb_mine_attackPower.Text.Trim();
            speed = tb_mine_speed.Text.Trim();

            MinecraftCommand.BuffCommand = $" \"tough2\" \"{hp},{maxhp},{attackSpeed},{armor},{attackPower},{speed}\""; ;

            await DbSqlite.UpdateMinecraftBuffRateAsync(hp, maxhp, attackSpeed, armor, attackPower, speed);
        }



        private async void btn_add_minecraftMercenaries_Click(object sender, RoutedEventArgs e)
        {
            var name = string.IsNullOrEmpty(tb_mineMercenariesAddName.Text.Trim()) ? null : tb_mineMercenariesAddName.Text.Trim();
            var command = string.IsNullOrEmpty(tb_mineMercenariesAddCommand.Text.Trim()) ? null : tb_mineMercenariesAddCommand.Text.Trim();
            var strDonationCost = string.IsNullOrEmpty(tb_mineMercenariesAddDonationcost.Text.Trim()) ? null : tb_mineMercenariesAddDonationcost.Text.Trim();
            var logoUrl = string.IsNullOrEmpty(tb_mineMercenariesAddImgUrl.Text.Trim()) ? null : tb_mineMercenariesAddImgUrl.Text.Trim();

            if (name == null ||
                command == null ||
                strDonationCost == null ||
                logoUrl == null)
            {
                MessageBox.Show("Что то пошло не так, проверь данные во всех полях, все поля должны быть заполнены!");
                return;
            }

            int donationCost = 0;

            if (!string.IsNullOrWhiteSpace(strDonationCost))
                if (int.TryParse(strDonationCost, out int result))
                    donationCost = result;





            string[] cmds = command.Split(",");
            if (cmds[cmds.Length - 1].EndsWith(","))
                cmds[cmds.Length - 1] = cmds[cmds.Length - 1].Replace(",", ""); //у последнего элемента убираем запятую

            List<string> resultCmds = new List<string>();

            foreach (var item in cmds)
            {
                var Mercenaries = GetMercenariesCount(item.Trim());
                for (int i = 0; i < Mercenaries.count; i++)
                {
                    resultCmds.Add(Mercenaries.comand);
                }
            }

            MinecraftGroupMonster.CreateGroupMonsterAsync(name, resultCmds.ToArray(), logoUrl, donationCost);

        }

        private (int count, string comand) GetMercenariesCount(string item)
        {
            int count = 0;
            string comand = string.Empty;
            if (item.EndsWith(","))
            {
                string[] parts = item.Split(",");
                if (int.TryParse(parts[0], out int reuslt))
                {
                    count = reuslt;
                }

                comand = string.Join(" ",parts[0]).Replace($"{count}", "").Trim();

            }
            else
            {
                string[] parts = item.Split(" ");
                if(int.TryParse(parts[parts.Length - 1], out int reuslt))
                {
                    count = reuslt;
                }

                comand = string.Join(" ",parts).Replace($"{count}", "").Trim();
            }

            //MessageBox.Show($"Число спавна: {count}");

            return (count, comand);

        }

        private void tb_mineAddName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender is TextBox tb)
                {
                    string searchTerm = tb.Text.Trim().ToLower();

                    var sortedCommands = SettingMainContext.MineCraftCommands
                        .OrderByDescending(w => w.Name.ToLower().Contains(searchTerm))
                        .ThenBy(w => w.Name)
                        .ToList();

                    SettingMainContext.MineCraftCommands.Clear();

                   
                    foreach (var cmd in sortedCommands)
                    {
                        SettingMainContext.MineCraftCommands.Add(cmd);
                    }
                }
            }
        }

        private void Image_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            // Определяем, на каком объекте был клик
            if (sender is System.Windows.Controls.Image image && image.DataContext is MinecraftCommandViewModel vm)
            {
                // Открываем диалог выбора файла
                var openFileDialog = new OpenFileDialog
                {
                    Title = "Выберите изображение",
                    Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.gif",
                    Multiselect = false
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    try
                    {
                        string newName = string.Empty;
                        string cmdName = string.Empty;
                        if (sender is Image img)
                        {
                            MinecraftCommandViewModel cmd = (MinecraftCommandViewModel)img.DataContext;
                            newName = cmd.Name.Trim('#') + ".png";
                            cmdName = cmd.Name;
                        }

                        // Путь к исходному файлу
                        string sourcePath = openFileDialog.FileName;

                        // Папка, куда копируем
                        string destinationFolder = @"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\MinecraftSummon";

                        // Проверяем, существует ли папка
                        if (!Directory.Exists(destinationFolder))
                            Directory.CreateDirectory(destinationFolder);

                       

                        // Путь, куда будет скопировано
                        string destinationPath = System.IO.Path.Combine(destinationFolder, newName);

                        // Копируем файл (если уже существует — заменяем)
                        System.IO.File.Copy(sourcePath, destinationPath, overwrite: true);

                        // Обновляем путь в модели
                        vm.ImgPath = new Uri(destinationPath);

                        // (опционально) можно сразу обновить отображение
                        image.Source = new BitmapImage(vm.ImgPath);

                        // TODO: при необходимости — обновить в базе данных
                        DbSqlite.UpdateMinecraftCommandImgPathAsync(cmdName, new Uri(destinationPath).ToString());
                        // UpdateImagePathInDatabase(vm.Name, vm.ImgPath.ToString());
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при выборе или копировании файла: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private async void tb_mine_hpchat_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            string hp = string.Empty;
            string maxhp = string.Empty;
            string attackSpeed = string.Empty;
            string armor = string.Empty;
            string attackPower = string.Empty;
            string speed = string.Empty;

            hp = tb_mine_hpchat.Text.Trim();
            maxhp = tb_mine_maxhpchat.Text.Trim();
            attackSpeed = tb_mine_attackSpeedchat.Text.Trim();
            armor = tb_mine_armorchat.Text.Trim();
            attackPower = tb_mine_attackPowerchat.Text.Trim();
            speed = tb_mine_speedchat.Text.Trim();

            MinecraftCommand.BuffCommandChat = $" \"tough2\" \"{hp},{maxhp},{attackSpeed},{armor},{attackPower},{speed}\""; ;

            await DbSqlite.UpdateMinecraftBuffRateChatAsync(hp, maxhp, attackSpeed, armor, attackPower, speed);
        }

        private async void tb_mine_hpgroup_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            string hp = string.Empty;
            string maxhp = string.Empty;
            string attackSpeed = string.Empty;
            string armor = string.Empty;
            string attackPower = string.Empty;
            string speed = string.Empty;

            hp = tb_mine_hpgroup.Text.Trim();
            maxhp = tb_mine_maxhpgroup.Text.Trim();
            attackSpeed = tb_mine_attackSpeedgroup.Text.Trim();
            armor = tb_mine_armorgroup.Text.Trim();
            attackPower = tb_mine_attackPowergroup.Text.Trim();
            speed = tb_mine_speedgroup.Text.Trim();

            MinecraftCommand.BuffCommandGroup = $" \"tough2\" \"{hp},{maxhp},{attackSpeed},{armor},{attackPower},{speed}\""; ;

            await DbSqlite.UpdateMinecraftBuffRateGroupAsync(hp, maxhp, attackSpeed, armor, attackPower, speed);
        }

        private void img_mineGroupMonster_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {

        }

        private void cb_enshraudedWeapon_Checked(object sender, RoutedEventArgs e)
        {
            RandomChallenge.LoadMinecraftSummon();
            RouletteRandomWeapon.Profile = "enshrauded";
            cb_mainWeapon.IsChecked = false;
            cb_fishWeapon.IsChecked = false;
            cb_minecraftSummon.IsChecked = false;
            cb_vintageStorySummon.IsChecked = false;
            cb_vRisingWeapon.IsChecked = false;
        }

        private async void btn_testRun_minecraftCommand_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            MinecraftCommandViewModel vc = (MinecraftCommandViewModel)btn.DataContext;
            await MinecraftCommand.RouletteMinecraftCommandRunAsync(vc.Name.Replace('#',' ').Trim(), "Test", 1);
        }

        private async void btn_updateAccesToken_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await DonationAlerts.GetAccessTokenAsync();
                Service.SendMessage("DA: Token получен.");

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В Setting.btn_updateAccesToken_Click");
            }
            
        }



        private async void cb_todo_status_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox tb = sender as CheckBox;
            TodoViewModel todo = (TodoViewModel)tb.DataContext;
            todo.IsClosed = true;

            await DbSqlite.UpdateTodoAsync(todo);

            var todos = SettingMainContext.Todos.FirstOrDefault(x => x.Todo == todo.Todo);
            SettingMainContext.Todos.Remove(todos);
        }

        private async void cb_todo_status_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox tb = sender as CheckBox;
            TodoViewModel todo = (TodoViewModel)tb.DataContext;
            todo.IsClosed = false;

            await DbSqlite.UpdateTodoAsync(todo);
        }

        private string _pendingNotificationMusicPath = null;

        // Переключение режима
        private void rb_notificationExact_Checked(object sender, RoutedEventArgs e)
        {
            if (tb_notificationExactAmount == null) return; // на случай вызова до InitializeComponent
            tb_notificationExactAmount.IsEnabled = true;
            tb_notificationMinAmount.IsEnabled = false;
            tb_notificationMaxAmount.IsEnabled = false;
        }

        private void rb_notificationRange_Checked(object sender, RoutedEventArgs e)
        {
            if (tb_notificationExactAmount == null) return;
            tb_notificationExactAmount.IsEnabled = false;
            tb_notificationMinAmount.IsEnabled = true;
            tb_notificationMaxAmount.IsEnabled = true;
        }

        // Выбор файла
        private void btn_selectNotificationMusic_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dlg = new OpenFileDialog
                {
                    Title = "Выберите звук для оповещения",
                    Filter = "Аудио (*.mp3;*.wav;*.ogg)|*.mp3;*.wav;*.ogg|Все файлы (*.*)|*.*",
                    InitialDirectory = System.IO.Path.Combine(
                        AppContext.BaseDirectory, "Model", "SoundFolder", "SoundFile")
                };

                if (dlg.ShowDialog() == true)
                {
                    _pendingNotificationMusicPath = dlg.FileName;
                    tb_notificationMusicName.Text = System.IO.Path.GetFileName(dlg.FileName);
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"[Setting] Ошибка выбора файла: {ex.Message}");
                Service.AddCrashlog(ex);
            }
        }

        // Создать
        private void btn_addDonationNotification_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_pendingNotificationMusicPath))
                {
                    Service.SendMessage("[Setting] Не выбран файл для оповещения.");
                    return;
                }

                if (!System.IO.File.Exists(_pendingNotificationMusicPath))
                {
                    Service.SendMessage($"[Setting] Файл не найден: {_pendingNotificationMusicPath}");
                    return;
                }

                var model = new DonationNotification
                {
                    MusicPath = _pendingNotificationMusicPath,
                    MusicName = System.IO.Path.GetFileName(_pendingNotificationMusicPath)
                };

                if (rb_notificationExact.IsChecked == true)
                {
                    if (!double.TryParse(tb_notificationExactAmount.Text, out double exact))
                    {
                        Service.SendMessage("[Setting] Некорректная сумма.");
                        return;
                    }

                    model.Mode = AmountMode.Exact;
                    model.ExactAmount = exact;
                }
                else // Range
                {
                    double? min = null;
                    double? max = null;

                    if (!string.IsNullOrWhiteSpace(tb_notificationMinAmount.Text))
                    {
                        if (!double.TryParse(tb_notificationMinAmount.Text, out double m))
                        {
                            Service.SendMessage("[Setting] Некорректный минимум.");
                            return;
                        }
                        min = m;
                    }

                    if (!string.IsNullOrWhiteSpace(tb_notificationMaxAmount.Text))
                    {
                        if (!double.TryParse(tb_notificationMaxAmount.Text, out double m))
                        {
                            Service.SendMessage("[Setting] Некорректный максимум.");
                            return;
                        }
                        max = m;
                    }

                    if (min is null && max is null)
                    {
                        Service.SendMessage("[Setting] Укажите хотя бы одну границу диапазона.");
                        return;
                    }

                    if (min.HasValue && max.HasValue && min > max)
                    {
                        Service.SendMessage("[Setting] Минимум больше максимума.");
                        return;
                    }

                    model.Mode = AmountMode.Range;
                    model.MinAmount = min;
                    model.MaxAmount = max;
                }

                // В глобальную модель
                DonationNotification.Notifications.Add(model);

                // В UI-список
                var ctx = (SettingMainContext)DataContext;
                ctx.DonationNotifications.Add(new DonationNotificationViewModel(model));

                // Сохранение в JSON — актуальное состояние
                DonationNotificationStorage.Save(DonationNotification.Notifications);

                // Сброс формы
                tb_notificationExactAmount.Text = "";
                tb_notificationMinAmount.Text = "";
                tb_notificationMaxAmount.Text = "";
                tb_notificationMusicName.Text = "";
                _pendingNotificationMusicPath = null;
                rb_notificationExact.IsChecked = true;
            }
            catch (Exception ex)
            {
                Service.SendMessage($"[Setting] Ошибка создания оповещения: {ex.Message}");
                Service.AddCrashlog(ex);
            }
        }

        // Тест
        private async void btn_testPlayNotification_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var vm = button?.DataContext as DonationNotificationViewModel;
                if (vm is null) return;

                if (string.IsNullOrWhiteSpace(vm.MusicPath) || !System.IO.File.Exists(vm.MusicPath))
                {
                    Service.SendMessage($"[Setting] Файл не найден: {vm.MusicPath}");
                    return;
                }

                await SoundQueue.RunBasicSound(vm.MusicPath);
            }
            catch (Exception ex)
            {
                Service.SendMessage($"[Setting] Ошибка теста оповещения: {ex.Message}");
                Service.AddCrashlog(ex);
            }
        }

        // Изменить (удаляем из списков и заполняем форму — после «Создать» добавится заново)
        // Изменить (удаляем из списков и заполняем форму — после «Создать» добавится заново)
        private void btn_editNotification_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var vm = button?.DataContext as DonationNotificationViewModel;
                if (vm is null) return;

                // Заполняем форму
                _pendingNotificationMusicPath = vm.MusicPath;
                tb_notificationMusicName.Text = vm.MusicName;

                if (vm.Mode == AmountMode.Exact)
                {
                    rb_notificationExact.IsChecked = true;
                    tb_notificationExactAmount.Text = vm.ExactAmount?.ToString("0.##") ?? "";
                }
                else
                {
                    rb_notificationRange.IsChecked = true;
                    tb_notificationMinAmount.Text = vm.MinAmount?.ToString("0.##") ?? "";
                    tb_notificationMaxAmount.Text = vm.MaxAmount?.ToString("0.##") ?? "";
                }

                // Удаляем из глобальной модели и из UI (в JSON НЕ пишем — ждём «Создать»)
                DonationNotification.Notifications.Remove(vm.Model);
                var ctx = (SettingMainContext)DataContext;
                ctx.DonationNotifications.Remove(vm);
            }
            catch (Exception ex)
            {
                Service.SendMessage($"[Setting] Ошибка редактирования оповещения: {ex.Message}");
                Service.AddCrashlog(ex);
            }
        }
    }
}
