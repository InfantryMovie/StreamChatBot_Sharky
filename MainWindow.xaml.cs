using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.CommandsFolder;
using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.ViewModel;
using MaterialDesignThemes.Wpf;
using Microsoft.VisualBasic.ApplicationServices;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Diagnostics;
using System.Security.Cryptography;
using TwitchLib.Api.Helix.Models.Charity.GetCharityCampaign;
using System.IO;
using System.Net;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Setting SettingsWindow { get; set; } = null;
        public static CancellationTokenSource CancellationTokenSource { get; set; } = new CancellationTokenSource();
        public static DateTime StreamUpTime = DateTime.Now;
        MainContextViewModel mainContext;
        public static ListBox listChat { get; set; } = new ListBox();
        public static ListBox listOnStream { get; set; } = new ListBox();

        //public static List<Thread> Threads = new List<Thread>();
        public MainWindow()
        {

            InitializeComponent();
            Loaded += MainWindow_Loaded;

        }

        async Task DonationSoundTest()
        {
            Donation300Sound sound300 = new Donation300Sound();
            await sound300.RunSound();
            
            await Task.Delay(10000);

            Donation2500Sound sound2500 = new Donation2500Sound();
            await sound2500.RunSound();
            await Task.Delay(10000);
            Donation5000Sound sound5000 = new Donation5000Sound();
            await sound5000.RunSound();
           
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            mainContext = new MainContextViewModel();
            listChat = listMessage;
            listChat.ItemsSource = MainContextViewModel.Messages;

            listOnStream = listBoxOnStream;
            listOnStream.ItemsSource = MainContextViewModel.ListUsersThisStream;

            MainContextViewModel.GetRealTimeToView();

            

            Server server = new Server();
            server.Start();

            DateTime now = DateTime.Now;
            StreamPlatform.StreamUpTime = now;


            await Task.Run(async () =>
            {
                await StreamSupport.UpdateTopStreamAsync();
                await StreamSupport.UpdateTopStreamersAsync();
                await Service.ChekCourseRubleToDollar();

                await DbSqlite.LoadAllUsersAsync("Users");
                await DbSqlite.LoadAllVipUserAsync("Vips");
                await DbSqlite.LoadAllUsersMessagesAsync();
                await DbSqlite.LoadBoostyUserAsync();
                await DbSqlite.LoadRepeatMessages();
                await DbSqlite.LoadGameRequestsAsync();
                await BaseSound.LoadAllCommands();
                await VkPlayLive.LoadKey();
                await Trovo.LoadTrovoKey();
                await Boosty.LoadKey();
                await DbSqlite.LoadAllTeammatesAsync();
                await DonateAllOnline.LoadKey();
                await RouletteRandomWeapon.LoadAllWeapon();
                await YouTube.LoadYouTubeEmojiAsync();
                await DbSqlite.LoadMainFundRaisingAsync();
                await DbSqlite.LoadFundRaisingToRandomChallengeAsync();
                await Model.UserFolder.User.ChekBoostySubAsync();
                YouTube.ProfileName = await DbSqlite.GetCheckedYouTubeProfileName();
                await Twitch.LoadTwitchAccountConfig();
                await StreamMessage.LoadRussianDictionaryAsync("russian.txt");

                await DbSqlite.LoadAllDonationThisMounthAsync();
                //await DbSqlite.LoadAllDonationAsync();
                await StreamSupport.UpdateTopStreamAsync();
                await StreamSupport.UpdateTopStreamersAsync();

                await StreamGame.GetName();

                await DbSqlite.LoadMinecraftBuffRateAsync();
                await DbSqlite.LoadMinecraftBuffRateChatAsync();
                await DbSqlite.LoadMinecraftBuffRateGroupAsync();
                SettingMainContext.MinecraftBuffRate.LoadRateToViewModel(MinecraftCommand.BuffCommand);
                SettingMainContext.MinecraftBuffRateChat.LoadRateToViewModel(MinecraftCommand.BuffCommandChat);
                SettingMainContext.MinecraftBuffRateGroup.LoadRateToViewModel(MinecraftCommand.BuffCommandGroup);

                await DbSqlite.LoadTodosAsync();


                /*string[] commandsLesnayaBanda = new string[] { "[server]/entity spawn bear-female-brown 9", "[server]/entity spawn wolf-male 18", "[server]/entity spawn hyena-male 18" };
                  string[] commandsRoy = new string[] { "[server]/entity spawn locust-corrupt-sawblade 18", "[server]/entity spawn bell-normal 9", "[server]/entity spawn locust-bronze 18", "[server]/entity spawn locust-corrupt 18" };
                  string[] commandsSosedi = new string[] { "[server]/entity spawn theneighbours:tickling 18", "[server]/entity spawn theneighbours:shintorickae 18", "[server]/entity spawn theneighbours:ampel-female 18" };
                  await VintageStoryGroupMonster.CreateGroupMonsterAsync("Лесная Банда", commandsLesnayaBanda, "/VintageStorySummon/GroupMonsters/Лесная Банда.png", 2121);
                  await VintageStoryGroupMonster.CreateGroupMonsterAsync("Рой", commandsRoy, "/VintageStorySummon/GroupMonsters/Рой.png", 2121);
                  await VintageStoryGroupMonster.CreateGroupMonsterAsync("Соседи", commandsSosedi, "/VintageStorySummon/GroupMonsters/Соседи.png", 2121); */

                // await DbSqlite.AddVintageStoryTitles();

                /*await MinecraftGroupMonster.CreateGroupMonsterAsync("Рейдеры", 
                    GetCommandGroupMonsters( 
                    new string[] { "[server]/xc summonnamed minecraft:ravager Рейдер",
                    "[server]/xc summonnamed minecraft:vindicator Рейдер",
                    "[server]/xc summonnamed minecraft:pillager Рейдер",
                    "[server]/xc summonnamed minecraft:evoker Рейдер",},
                    18), "/MinecraftGroupMonster/Рейдеры.png", 2121);
                await MinecraftGroupMonster.CreateGroupMonsterAsync("Стая Пумбы",
                    GetCommandGroupMonsters(
                    new string[] { "[server]/xc summonnamed minecraft:hoglin Пумба" },
                    36), "/MinecraftGroupMonster/Стая Пумбы.png", 2122);
                await MinecraftGroupMonster.CreateGroupMonsterAsync("Нежить",
                    GetCommandGroupMonsters(
                    new string[] { "[server]/xc summonnamed minecraft:wither_skeleton Нежить",
                    "[server]/xc summonnamed minecraft:skeleton Нежить",
                    "[server]/xc summonnamed minecraft:Zombie Нежить",},
                    18), "/MinecraftGroupMonster/Нежить.png", 1717);*/

                /* await MinecraftGroupMonster.CreateGroupMonsterAsync("Големы",
                     GetCommandGroupMonsters(
                     new string[] { "[server]/xc summonnamed twilightforest:carminite_golem Golem",
                     "[server]/xc summonnamed grimoireofgaia:cobblestone_golem Golem"},
                     18), "https://i.postimg.cc/v8C7KDfK/Golems.png", 2123);

                 await MinecraftGroupMonster.CreateGroupMonsterAsync("Гиганты",
                     GetCommandGroupMonsters(
                     new string[] { "[server]/xc summonnamed twilightforest:armored_giant Giant"},
                     18), "https://i.postimg.cc/3WMwFsyL/Giant.png", 2124);

                 await MinecraftGroupMonster.CreateGroupMonsterAsync("Йети",
                     GetCommandGroupMonsters(
                     new string[] { "[server]/xc summonnamed twilightforest:yeti Yeti"},
                     36), "https://i.postimg.cc/59Xqp8Yv/Yeti.png", 2125);

                 await MinecraftGroupMonster.CreateGroupMonsterAsync("Покинутые",
                     GetCommandGroupMonsters(
                     new string[] { "[server]/xc summonnamed alexscaves:forsaken Forsaken"},
                     18), "https://i.postimg.cc/Hn8x5YLc/Forsakens.png", 2126);

                 await MinecraftGroupMonster.CreateGroupMonsterAsync("Дум",
                     GetCommandGroupMonsters(
                     new string[] { "[server]/xc summonnamed doom:chaingunner ChainGunner"},
                     36), "https://i.postimg.cc/63mqy2Bx/Chain-Gunner.png", 2127);*/

            });

            WarFaceRouletteWeaponWindow warfaceWeaponWindow = new WarFaceRouletteWeaponWindow();
            warfaceWeaponWindow.Show();

            StreamNotificationWindow streamNotificationWindow = new StreamNotificationWindow();
            streamNotificationWindow.Show();

            //CustomTimer customTimer = new CustomTimer();
            //customTimer.Show();

            // await DbSqlite.AddRouletteWeaponAsync("space_VeilOfStorm", new Uri(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\VRisingSkills\space_VeilOfStorm.png"), "vrisingskill");
            //await DbSqlite.AddRouletteWeaponAsync("space_VeilOfStorm", new Uri(@"C:\Users\Damir\Documents\Project\в разработке\ChatBot_Sharky\bin\Debug\net6.0-windows\VRisingSkills\space_VeilOfStorm.png"), "eldenringweapon");

            Service.SendMessage($"Готов к работе!");


        }

        string[] GetCommandGroupMonsters(string[] commands, int count)
        {
            List<string> resultCommands = new List<string>();

            foreach (string command in commands)
            {
                for (int i = 0; i < count; i++)
                {
                    resultCommands.Add(command);
                }
            }

            return resultCommands.ToArray();

        }

        private string generateCodeVerifier(int length)
        {
            string symbolsList = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            string toRet = "";
            Random rnd = new Random();
            for (int i = 0; i < length; i++)
            {
                int nextInt = rnd.Next(symbolsList.Length);
                toRet += symbolsList[nextInt];
            }
            return toRet;
        }

        private string getCodeChallenge(string codeVerify)
        {
            SHA256 sha256 = SHA256.Create();
            return Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(codeVerify))).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        private async void btn_teammate_gameEnd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                {

                    WarFaceUserTeammateViewModel user = (WarFaceUserTeammateViewModel)button.DataContext;
                    if (user == null)
                    {
                        return;
                    }

                    user.Delete();
                });

            }
            catch (Exception ex)
            {

                Service.SendMessage($"ошибка {ex.Message} в методе btn_gameEnd_Click");
                Service.AddCrashlog(ex);
            }
        }

        private void CheckBox_youtubeConnect_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                YouTube.StartYouTube();
                CheckBox_youtubeConnect.IsChecked = true;
            }
            catch (Exception ex)
            {

                Service.SendMessage($"При попытки подключиться к YouTube произошла ошибка: {ex.Message} в  CheckBox_youtubeConnect_Checked");
            }
            

        }


        private void CheckBox_donationAlertsConnect_Checked(object sender, RoutedEventArgs e)
        {
            DonationAlerts.Connect();
            CheckBox_donationAlertsConnect.IsChecked = true;
        }



        private void CheckBox_TrovoConnect_Checked(object sender, RoutedEventArgs e)
        {
            Trovo.Start();
            CheckBox_TrovoConnect.IsChecked = true;
        }



        private void btn_Setting_Click(object sender, RoutedEventArgs e)
        {
            if (SettingsWindow == null || !SettingsWindow.IsLoaded)
            {
                SettingsWindow = new Setting();
                SettingsWindow.Closed += (s, args) => SettingsWindow = null; // Обнуляем ссылку, когда окно закрывается
                SettingsWindow.Show();
            }
            else
            {
                SettingsWindow.Focus(); // Делаем окно настроек активным
                SettingsWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen; // Перемещаем в центр экрана
            }

        }

        private void btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
            
        }

        private void CheckBox_VkPlayConnect_Checked(object sender, RoutedEventArgs e)
        {
            VkPlayLive.VkPlayLiveStart();
        }

        private void CheckBox_VkPlayConnect_Unchecked(object sender, RoutedEventArgs e)
        {


        }

        private void CheckBox_youtubeConnect_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_donationAlertsConnect_Unchecked(object sender, RoutedEventArgs e)
        {
            DonationAlerts.IsSocketWorck = true;
        }

        private void CheckBox_TrovoConnect_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_VkPlayConnect_Unchecked_1(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_youtubeConnect_Indeterminate(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_donationAlertsConnect_Indeterminate(object sender, RoutedEventArgs e)
        {
            if (DonationAlerts.Sokect != null)
            {
                DonationAlerts.Sokect.Close();
                Service.SendMessage($"DA сокеты выключены");
            }
        }

        private void CheckBox_TrovoConnect_Indeterminate(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_VkPlayConnect_Indeterminate(object sender, RoutedEventArgs e)
        {

        }

        private async void btn_userProfile_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            var message = (StreamMessageViewModel)button.DataContext;
            if (message == null)
                return;

            var user = await Model.UserFolder.User.GetUserAsync(message.UserId);
            if (user == null) return;

            button.Focus();
            Keyboard.ClearFocus();

            UserProfile window = new UserProfile(user);
            window.Title = $"Профиль: {user.Name}";
            window.Owner = this;
            window.Show(); 
        }
    

        private Menu FindParentMenu(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);

            while (parent != null && !(parent is Menu))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }

            return parent as Menu;
        }

        private void CheckBox_donationPayConnect_Indeterminate(object sender, RoutedEventArgs e)
        {
            DonatePay.IsCanseled = true;
            DonatePay.Stop();
        }

        private void CheckBox_donationPayConnect_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_donationPayConnect_Checked(object sender, RoutedEventArgs e)
        {
            DonatePay.Connect();
        }

        private async void btn_request_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                var request = (GameRequestViewModel)button.DataContext;
                if (request == null)
                    return;

                if (request.Type.ToLower() == "goodgame")
                {
                    //задание с гудгейма
                    var gg = GoodGame.GetGoodGame();
                    if (gg != null)
                    {
                        await gg.CloseRequest(request.Id);
                        
                    }
                }

                await request.Delete();
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка при попытке закрыть задание: {ex.Message}. ");
            }

            
        }

        private async void CheckBox_TwitchConnect_Checked(object sender, RoutedEventArgs e)
        {
            var twitch = Twitch.GetTwitch();
            if (twitch == null)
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

        private async void CheckBox_TwitchConnect_Indeterminate(object sender, RoutedEventArgs e)
        {

        }

        private async void CheckBox_TwitchConnect_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_VkVideoConnect_Checked(object sender, RoutedEventArgs e)
        {
            var vkVideo = VkVideo.GetVkVideo();
            if(vkVideo == null)
            {
                VkVideo vk = new VkVideo();
                vk.Run();
            }   
            else
            {
                if(vkVideo.IsOnline)
                {
                    vkVideo.Stop();
                    VkVideo vk = new VkVideo();
                    vk.Run();
                }
                else
                {
                    vkVideo.Run();
                }    

                
            }
        }

        private void CheckBox_VkVideoConnect_Indeterminate(object sender, RoutedEventArgs e)
        {

        }

        private void CheckBox_VkVideoConnect_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private async void CheckBox_GoodGameConnect_Checked(object sender, RoutedEventArgs e)
        {
            GoodGame goodGame = new GoodGame();
            goodGame.Run();

        }

        private void CheckBox_GoodGameConnect_Indeterminate(object sender, RoutedEventArgs e)
        {
            GoodGame goodGame = new GoodGame();
            goodGame.Stop();
        }

        private void CheckBox_GoodGameConnect_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private async void tb_wft_countOfRecords_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {

                TextBox tb = sender as TextBox;
                WarFaceUserTeammateViewModel tm = (WarFaceUserTeammateViewModel)tb.DataContext;
                tm.CountOfRecords = Convert.ToInt32(tb.Text);
                await tm.UpdateAsync();
            }
        }

        private void CheckBox_donatexConnect_Unchecked(object sender, RoutedEventArgs e)
        {
            Donatex.IsStoped = true;
            CheckBox_donatexConnect.IsChecked = false;
        }

        private  void CheckBox_donatexConnect_Checked(object sender, RoutedEventArgs e)
        {
            Donatex donatex = new Donatex();
            donatex.Connect();
            CheckBox_donatexConnect.IsChecked = true;
        }

        private void CheckBox_donatexConnect_Indeterminate(object sender, RoutedEventArgs e)
        {
            Donatex.IsStoped = true;
            CheckBox_donatexConnect.IsChecked = false;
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
