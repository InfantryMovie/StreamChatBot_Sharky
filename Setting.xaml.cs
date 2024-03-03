using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.FundRaisingFolder;
using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.ViewModel;
using Google.Apis.Auth.OAuth2;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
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

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для Setting.xaml
    /// </summary>
    public partial class Setting : Window
    {
        private double currentPosition = 0;
        private DispatcherTimer timer;
        public Setting()
        {
            InitializeComponent();
            InitializeRoulette();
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

        private void btn_settingExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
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
            //Основа
            RandomChallenge.RandomChallenges.Clear();
            string[] weaponName =
            {
                "АК-103 Штык + Подствол + 3х", "каждый рауд новый класс", "АС-ВАЛ", "Только Топор", "AA-12", "Макмиллан",
                "MP5", "ACR", "JackHammer", "HUD off", "Жнец", "Cobray Striker", "Usas", "Daewoo k3 Штурм",
                "FN F2000", "FN SCAR-L PDW", "UMP CUSTOM", "FN P90", "JS 9mm", "Мосина", "Наган",
                "ПКМ Зенит от бедра", "SMG-45", "Thompson", "Stealth Pistol", "Vigilance", "ППШ-41 Победа",
                "АКС-74у", "Uzi Pro", "Gilboa Snake DBR", "Золотой AM-17", "Tavor TS12 Custom", "Fostech Origin-12",
                "Remington Model 870 Special", "Winchester 1887", "Sentry 12", "Золотой Mossberg 590 Custom", "Cobray Striker Special",
                "Derya MK-10 VR 102", "Kel-Tec KS7", "SPAS-12 Special", "Калашников MP-155 Ultima", "MAG-7",
                "Chiappa", "Utas UTS-15", "Uzkon", "Enfield", "F90", "Harms CQR",
                "AK-47", "G36 Assault", "Grot", "IWI Galil ACE Gen II", "IMBEL IA2", "ОЦ-14",
                "KAC PDW", "M4A1 Custom", "AK-15 Custom", "Абакан", "Radon Киберпанк", "Золотой Sten MkIIS",
                "Ак-12", "VHS-2", "Grot", "HCAR", "M16A3 Custom", "FN FAL",
                "Золотая Beretta ARX160", "Grot", "AWP ЭЛИТА", "G28", "Kel-Tec RDB-C", "Золотой Kar98k"
            };

            foreach (var item in weaponName)
            {
                RandomChallenge.RandomChallenges.Add(item);
            }
            Service.SendMessage($"Список оружия для рулетки с аккаунта Инфантримен__ загружен");
        }

        private void btn_wfFishClass_Click(object sender, RoutedEventArgs e)
        {
            //рыба

            RandomChallenge.RandomChallenges.Clear();
            string[] weaponName =
            {
                "F90", "AK-47", "АК АЛЬФА", "VHS-2", "SAI GRY AR-15", "AK-103",
                "Calico M995a", "G36K", "Tavor TAR-12", "Cobalt Kinetics EDGE Rifle", "IMBEL IA2",
                "РПД Custom", "АС-ВАЛ", "Galil AR", "Tavor TS12 Custom", "Typhoon F12",
                "SAP6", "Сайга H.G.C. Custom", "Sidewinder Venom", "Benelli M4 Classic", "Benelli Nova Tactical",
                "Remington 870 CB", "Сайга", "MC 255 12", "Hawk Pump", "Сайга Spike",
                "Derya MK-10 VR 102", "Stealth Pistol", "ACR CQB Custom", "Gilboa Snake DBR", "M4 SMG Custom",
                "LWRC SMG-45", "Kriss Super V Custom", "Uzi Pro", "MP5A5 Custom", "Kriss Super V",
                "Daewoo K1", "AK-9", "ПП-2000", "Twenty-Seven", "G28", "Двл"
            };

            foreach (var item in weaponName)
            {
                RandomChallenge.RandomChallenges.Add(item);
            }

            Service.SendMessage($"Список оружия для рулетки с аккаунта Рыба загружен");
        }

        private void InitializeRoulette()
        {
            string directoryPath = @"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\WarFaceWeaponImg\Fish";

            foreach (string filePath in Directory.GetFiles(directoryPath, "*.png"))
            {
                string weaponName = System.IO.Path.GetFileNameWithoutExtension(filePath);
                Border border = new Border();
                border.Background = Brushes.White;
                border.BorderBrush = Brushes.Black; 
                border.CornerRadius = new CornerRadius(20);
                border.Width = 120;
                border.Height = 120;

                StackPanel stackPanel = new StackPanel();
                stackPanel.Orientation = Orientation.Vertical;
                stackPanel.HorizontalAlignment = HorizontalAlignment.Center;

                TextBlock textBlock = new TextBlock();
                textBlock.TextAlignment = TextAlignment.Center;
                textBlock.Foreground = Brushes.Black;
                textBlock.FontWeight = FontWeights.Bold;
                textBlock.FontSize = 10;
                textBlock.Text = weaponName;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(filePath);
                bitmap.DecodePixelWidth = 300; 
                bitmap.EndInit();

                Image image = new Image();
                image.Source = bitmap;
                image.VerticalAlignment = VerticalAlignment.Center;
                image.Width = 100;
                image.Height = 100;
                image.SnapsToDevicePixels = true;
                image.Stretch = Stretch.Uniform;

               

                stackPanel.Children.Add(image); 
                stackPanel.Children.Add(textBlock); 
                border.Child = stackPanel;

                rouletteCanvas.Children.Add(border);

                Canvas.SetTop(border, -60);
                Canvas.SetLeft(border, currentPosition);
                currentPosition += 140; // добавляем нужно расстояние для след. элемента, чтобы было не в упор ставим чуть больше ширины объекта
            }
            rouletteCanvas.Opacity = 0;

        }
        private async void testRoulette_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                rouletteCanvas.Opacity = 1;
                string desiredItem = "Tavor TS12 Custom";
                double desiredPosition = GetDesiredPosition(desiredItem);
               
                DoubleAnimation animation = new DoubleAnimation();
                animation.From = 300;
                animation.To = -desiredPosition;
                animation.Duration = TimeSpan.FromSeconds(5);

                // Задаем квадратичную функцию времени (EaseOut)
                QuadraticEase easingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut };
                animation.EasingFunction = easingFunction;
                animation.Completed += (s, args) => StopAtDesiredItem(desiredItem);

                TranslateTransform tt = new TranslateTransform();
                rouletteCanvas.RenderTransform = tt;


                tt.BeginAnimation(TranslateTransform.XProperty, animation);

                await SoundQueue.RunBasicSound(@"C:\Users\Дамир\Documents\Project\в разработке\ChatBot_Sharky\rouletteSound.wav");

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе Setting.testRoulette_Click.");
            }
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
    }
}
