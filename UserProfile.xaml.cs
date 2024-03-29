using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.ViewModel;
using SQLitePCL;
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
using System.Xml.Linq;
using static Google.Apis.Requests.BatchRequest;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для UserProfile.xaml
    /// </summary>
    public partial class UserProfile : Window
    {
        public UserProfile(User user)
        {
            InitializeComponent();
            this.DataContext = new UserViewModel(user);
        }


        private async void сB_addVip_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            UserViewModel userView = (UserViewModel)checkBox.DataContext;

            if (userView == null)
                return;

            var user = await User.GetUserAsync(userView.UserId);
            if (user == null) return;

            userView.IsVip = true;
            user.IsVip = true;
            bool exist = await VipUser.ChekContainsUser(user.UserId);
            if (!exist)
            {
                var vipUser = new VipUser(userView.Name, userView.UserId);
                vipUser.SubLvl = 1;
                await VipUser.AddUserList(vipUser);
                Service.SendMessage($"Пользователю {user.Name} присвоен VIP статус!");
            }
        }

        private async void сB_addVip_Indeterminate(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            UserViewModel userView = (UserViewModel)checkBox.DataContext;

            if (userView == null)
                return;

            var user = await User.GetUserAsync(userView.UserId);
            if (user == null) return;

            user.IsVip = false;
            userView.IsVip = false;

            bool exist = await VipUser.ChekContainsUser(userView.UserId);
            if (exist)
            {
                var vipUser = new VipUser(userView.Name, userView.UserId);
                await vipUser.DeleteVipUser();

            }
        }



        private void сB_addVip_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void сB_addModerator_Checked(object sender, RoutedEventArgs e)
        {

        }



        private void сB_addModerator_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void btn_close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        


        private async void tb_changeAlternativeName_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {
               
                    TextBox textBox = sender as TextBox;
                    UserViewModel userView = (UserViewModel)textBox.DataContext;

                    if (userView == null)
                        return;

                    userView.AlternativeName = textBox.Text;
                    var user = await User.GetUserAsync(userView.UserId);
                    if (user == null) return;
                    await user.EditAlternativeNameAsync(textBox.Text);
                    textBox.Focus();
                    Keyboard.ClearFocus();
                    Service.SendMessage($"Пользователю {user.Name} установлено новое имя для озвучки: {textBox.Text}");

                }
                if(e.Key == Key.Escape)
                {
                    TextBox textBox = sender as TextBox;
                    textBox.Focus();
                    Keyboard.ClearFocus();
                }

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} В методе UserProfile.tb_changeAlternativeName_KeyDown");
            }
        }





        private async void tb_changeScore_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {

                    TextBox textBox = sender as TextBox;
                    UserViewModel userView = (UserViewModel)textBox.DataContext;

                    if (userView == null)
                        return;

                    int newScore = Convert.ToInt32(textBox.Text);
                    userView.Score = newScore;

                    var user = await User.GetUserAsync(userView.UserId);
                    if (user == null) return;
                    await user.EditScoreAsync(newScore);
                    textBox.Focus();
                    Keyboard.ClearFocus();
                    Service.SendMessage($"Пользователю {user.Name} установлено новое значение баллов: {textBox.Text}");

                }
                if (e.Key == Key.Escape)
                {
                    TextBox textBox = sender as TextBox;
                    textBox.Focus();
                    Keyboard.ClearFocus();
                }

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} В методе UserProfile.tb_changeScore_KeyDown");
            }
        }

        private async void tb_addScoreForDonate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {
                    TextBox textBox = sender as TextBox;
                    UserViewModel userView = (UserViewModel)textBox.DataContext;
                    if (tb_addScoreForDonate.Text == "")
                        return;

                    if (userView == null)
                        return;

                    int score = Convert.ToInt32(tb_addScoreForDonate.Text);
                    userView.Score += score;


                    var localTime = DateTime.Now;

                    string id = Guid.NewGuid().ToString();

                    string userName = userView.Name;
                    string message = "ручной ввод доната";
                    double amountInUserCurrency = score;
                    double amount = score;
                    string currency = "RUB";

                    var newDonation = new StreamSupport()
                    {
                        Id = id,
                        Name = userName,
                        Message = message,
                        Amount = amount,
                        Currency = currency,
                        Create_At = localTime,
                        Amount_in_user_currency = amountInUserCurrency
                    };

                    await StreamSupport.AddSupport(newDonation.Id, newDonation.Name, userView.UserId, "donation", newDonation.Message, newDonation.Amount, newDonation.Amount_in_user_currency, newDonation.Currency, newDonation.Create_At);
                    textBox.Focus();
                    Keyboard.ClearFocus();
                }
                if (e.Key == Key.Escape)
                {
                    TextBox textBox = sender as TextBox;
                    textBox.Focus();
                    Keyboard.ClearFocus();
                }


            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} В методе UserProfile.сB_addScore_Checked");
            }
        }


        private void tb_linkedAccaunt_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterUsers(tb_linkedAccaunt.Text);
        }

        void FilterUsers(string filter)
        {
            //filter = filter.ToLower();
            var filtered = MainContextViewModel.Users.Where(user => user.Name == filter).ToList();

            MainContextViewModel.FiltredUser.FilteredUsers.Clear();
            foreach (var user in filtered)
            {
                MainContextViewModel.FiltredUser.FilteredUsers.Add(user);
            }
        }

        private void btn_linked_Click(object sender, RoutedEventArgs e)
        {

        }

        async void btn_openLinkedProfile_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            var userView = (UserViewModel)button.DataContext;
            if (userView == null)
                return;

            var user = await Model.UserFolder.User.GetUserAsync(userView.UserId);
            if (user == null) return;

            button.Focus();
            Keyboard.ClearFocus();

            UserProfile window = new UserProfile(user);
            window.Title = $"Профиль: {user.Name}";
            window.Owner = this;
            window.Show();
        }
    }

}
