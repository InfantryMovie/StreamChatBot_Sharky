using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.UserFolder;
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
using System.Xml.Linq;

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


        private async void сB_addScore_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                CheckBox cb = sender as CheckBox;
                UserViewModel userView = (UserViewModel)cb.DataContext;
                if (tb_addScore.Text == "")
                    return;

                if (userView == null)
                    return;

                int score = Convert.ToInt32(tb_addScore.Text);
                userView.Score += score;
                

                var user = await User.GetUserAsync(userView.UserId);
                if (user == null) return;
                await user.AddUserScoreAsync(score,"system");
                Service.SendMessage($"Пользователю {user.Name} начислено: {score} баллов");

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} В методе UserProfile.сB_addScore_Checked");
            }
        }

        private void сB_addScore_Indeterminate(object sender, RoutedEventArgs e)
        {

        }

        private void сB_addScore_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void сB_addVip_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void сB_addVip_Indeterminate(object sender, RoutedEventArgs e)
        {

        }

        private void сB_addVip_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void сB_addModerator_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void сB_addModerator_Indeterminate(object sender, RoutedEventArgs e)
        {

        }

        private void сB_addModerator_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void btn_close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private async void сB_addAlternaviteName_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                CheckBox cb = sender as CheckBox;
                UserViewModel userView = (UserViewModel)cb.DataContext;
                if (tb_alternativeName.Text == "")
                    return;

                if (userView == null)
                    return;

                string name = tb_alternativeName.Text;
                userView.AlternativeName = name;

                var user = await User.GetUserAsync(userView.UserId);
                if (user == null) return;
                await user.EditAlternativeNameAsync(name);
                Service.SendMessage($"Пользователю {user.Name} установлено новое имя для озвучки: {name}");
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} В методе UserProfile.сB_addAlternaviteName_Checked");
            }
        }

        private void сB_addAlternaviteName_Indeterminate(object sender, RoutedEventArgs e)
        {

        }

        private void сB_addAlternaviteName_Unchecked(object sender, RoutedEventArgs e)
        {

        }
    }

}
