using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.ViewModel;
using Microsoft.VisualBasic.ApplicationServices;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using User = ChatBot_Sharky.Model.UserFolder.User;

namespace ChatBot_Sharky
{
    /// <summary>
    /// Логика взаимодействия для UserProfile.xaml
    /// </summary>
    public partial class UserProfile : Window
    {
        User _originalUser; // основная модель оригинального Юзера чей профиль открываем
        UserViewModel _originalUserViewModel; // его же viewModel


        BoostyUser _originalBoostyUser;
        BoostyUserViewModel _originalBoostyUserViewModel;

        public UserProfile(BaseUser user)
        {
            InitializeComponent();
            Closing += ClosingWindow;
            if(user is User)
            {
                _originalUserViewModel = new UserViewModel((User)user);

                this.DataContext = _originalUserViewModel;
                _originalUser = (User)user;
                InitializeOtherPlatform();

            }
            if(user is BoostyUser)
            {
                _originalBoostyUserViewModel = new BoostyUserViewModel((BoostyUser)user);

                this.DataContext = _originalBoostyUserViewModel;
                _originalBoostyUser = (BoostyUser)user;
                InitializeOtherPlatform();
            }

            MainContextViewModel.FiltredUser.FilteredUsers.Clear();
        }

        async void InitializeOtherPlatform()
        {
            try
            {
                //данный метод проверяет есть ли залинкованные аккаунты, если есть отобразить их в UI
                if(_originalUser != null)
                {
                    if(string.IsNullOrEmpty(_originalUser.LinkedAccountsId))
                    {
                        //залинкованных аккаунтов нет
                        return;
                    }

                    var linkedAccaunts = await DbSqlite.GetUserLinkedAccountAsync(_originalUser.LinkedAccountsId);
                    if(linkedAccaunts == null)
                    {
                        return;
                    }

                    foreach (var item in linkedAccaunts.LinkedUsersId)
                    {
                        if(item == _originalUser.UserId)
                        {
                            //пропускаем Id юзера на котором открыли профиль
                            continue;
                        }

                        var user = await User.GetUserAsync(item);
                        if(user == null)
                        {
                            if(int.TryParse(item, out int result))
                            {
                                var boostyUser = await BoostyUser.GetBoostyUserAsync(result);
                                if (boostyUser == null)
                                    continue;

                                AddImageToStackPanel(boostyUser.PlatformUrl, boostyUser.UserId);
                            }

                            continue;
                        }

                        //нашли юзера который залинкован к нашему аккаунту

                        AddImageToStackPanel(user.PlatformUrl, user.UserId);


                    }

                }

                if(_originalBoostyUser !=  null)
                {
                    if (string.IsNullOrEmpty(_originalBoostyUser.LinkedAccountsId))
                    {
                        //залинкованных аккаунтов нет
                        return;
                    }

                    var linkedAccaunts = await DbSqlite.GetUserLinkedAccountAsync(_originalBoostyUser.LinkedAccountsId);
                    if (linkedAccaunts == null)
                    {
                        return;
                    }

                    foreach (var item in linkedAccaunts.LinkedUsersId)
                    {
                        if (item == _originalBoostyUser.UserId)
                        {
                            //пропускаем Id юзера на котором открыли профиль
                            continue;
                        }

                        var user = await User.GetUserAsync(item);
                        if (user == null)
                        {
                            if (int.TryParse(item, out int result))
                            {
                                var boostyUser = await BoostyUser.GetBoostyUserAsync(result);
                                if (boostyUser == null)
                                    continue;

                                AddImageToStackPanel(boostyUser.PlatformUrl, boostyUser.UserId);
                            }

                            continue;
                        }

                        //нашли юзера который залинкован к нашему аккаунту

                        AddImageToStackPanel(user.PlatformUrl, user.UserId);


                    }
                }

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе  UserProfile.InitializeOtherPlatform");
            }
        }

        private void AddImageToStackPanel(string platformUrl, string userId)
        {
            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(platformUrl, UriKind.RelativeOrAbsolute);
            bitmap.DecodePixelWidth = 150; // Установка желаемой ширины изображения
            bitmap.EndInit();

            // Создание нового экземпляра Image
            Image platformImage = new Image
            {
                Name = $"img_{userId}",
                Width = 16,
                Height = 16,
                VerticalAlignment = VerticalAlignment.Top,
                Opacity = 0.3,
                Source = bitmap // Установка источника изображения
            };

            // Установка BitmapScalingMode для элемента Image
            RenderOptions.SetBitmapScalingMode(platformImage, BitmapScalingMode.HighQuality);

            // Установка обработчика для события MouseLeftButtonDown
            platformImage.MouseLeftButtonDown += platformImage_MouseLeftButtonDown;

            // Создание EllipseGeometry для использования в качестве Clip
            /*EllipseGeometry clipGeometry = new EllipseGeometry
            {
                Center = new Point(15, 15),
                RadiusX = 15,
                RadiusY = 15
            };

            // Применение Clip к изображению
            platformImage.Clip = clipGeometry;*/

            // Добавление созданного изображения в StackPanel
            sp_platforms.Children.Add(platformImage);
        }

        private async void platformImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Image img = sender as Image;
            if (img == null)
                return;
            string userId = img.Name.Replace("img_", "");
            //if (userId == _originalUser.UserId) return;

            var user = await User.GetUserAsync(userId);
            if (user == null) 
            {
                if(int.TryParse(userId, out int result))
                {
                    var boostyUser = await BoostyUser.GetBoostyUserAsync(result);
                    if (boostyUser == null) { return; }
                    UserProfile windowBoosty = new UserProfile(boostyUser);
                    windowBoosty.Title = $"Профиль: {boostyUser.Name}";
                    windowBoosty.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    windowBoosty.Show();
                    this.Close();

                }

                return;
            }

            UserProfile window = new UserProfile(user);
            window.Title = $"Профиль: {user.Name}";
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            window.Show();
            this.Close();


        }


        void ClosingWindow(object sender, System.ComponentModel.CancelEventArgs e)
        {
            tb_linkedAccaunt.Text = string.Empty;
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
                    userView.TotalDonateAllTime += score;
                    userView.TotalDonateThisStream += score;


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
                    tb_addScoreForDonate.Text = "";
                    await StreamSupport.AddSupport(newDonation.Id, newDonation.Name, userView.UserId, "donation", newDonation.Message, newDonation.Amount, newDonation.Amount_in_user_currency, newDonation.Currency, newDonation.Create_At, "");
                    Service.SendMessage($"Ручной ввод доната от {userView.Name} на сумму {score}руб успешно завершен.");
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


        

        void FilterUsers(string filter)
        {
            //filter = filter.ToLower();
            var filtered = MainContextViewModel.Users.Where(user => user.Name.ToLower().Contains(filter.ToLower())).ToList();
            var boostyUserFiltered = MainContextViewModel.BoostyUsers.Where(user => user.Name.ToLower().Contains(filter.ToLower())).ToList();
            MainContextViewModel.FiltredUser.FilteredUsers.Clear();
            if (filtered.Count > 0)
            {
                //MainContextViewModel.FiltredUser.FilteredUsers.Clear();
                foreach (var user in filtered)
                {
                    MainContextViewModel.FiltredUser.FilteredUsers.Add(user);
                }

            }
            if(boostyUserFiltered.Count > 0)
            {
                //MainContextViewModel.FiltredUser.FilteredUsers.Clear();
                foreach (var user in boostyUserFiltered)
                {
                    user.PlatformName = "boosty";
                    user.PlatformUrl = "https://i.ibb.co/kJQpvHM/Color.png";
                    MainContextViewModel.FiltredUser.FilteredUsers.Add(user);
                }
            }
            if(filtered.Count == 0 && boostyUserFiltered.Count == 0)
            {
               // MainContextViewModel.FiltredUser.FilteredUsers.Clear();
                
            }
        }

        async void btn_linked_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //пытаемся связать аккаунт с тем на который кликнули
                Button button = sender as Button;

                //baseUserView это юзер (профиль платформы) на которого мы кликнули и хотим с ним связать юзера на котором открыли профиль

                var baseUserView = (BaseUserViewModel)button.DataContext; //если не будет работать, изменить BaseUserViewModel на UserViewModel
                if (baseUserView == null)
                    return;


                //если кликнули и хотим связать со стрим платформой
                UserViewModel userView = baseUserView as UserViewModel;
                if (userView != null)
                {
                    //сюда перекидываем весь код от userView (нужно изменить userViewModel на userView)
                    if (!string.IsNullOrEmpty(_originalUser.LinkedAccountsId) && !string.IsNullOrEmpty(userView.LinkedAccountsId))
                    {
                        //у обоих аккаунтов есть привязка

                        if (_originalUser.LinkedAccountsId == userView.LinkedAccountsId)
                        {
                            //оба аккаунта уже связаны друг с другом
                            Service.SendMessage($"Оба аккаунта уже связаны друг с другом");
                            return;
                        }

                        Service.SendMessage($"Оба аккаунта уже связаны с другими аккаунтами");
                        return;
                    }


                    if (string.IsNullOrEmpty(_originalUser.LinkedAccountsId))
                    {
                        //у нашего основного юзера (чей профиль) нет привязки

                        if (string.IsNullOrEmpty(userView.LinkedAccountsId))
                        {
                            //второй аккаунт на который кликнули в списке так же без привязки
                            //создаем первичную привязку аккаунта для пользователя и объединяем его баланс


                            string id = _originalUser.UserId + "-" + userView.UserId + Guid.NewGuid().ToString();

                            var linkedUsersId = new List<string>() { _originalUser.UserId, userView.UserId };

                            userView.LinkedAccountsId = id;
                            _originalUser.LinkedAccountsId = id;
                            _originalUserViewModel.LinkedAccountsId = id;


                            int score = _originalUser.Score + userView.Score;
                            _originalUserViewModel.Score = score;
                            userView.Score = score;

                            var originalUserView = await User.GetUserAsync(userView.UserId);
                            if (originalUserView != null)
                            {
                                originalUserView.LinkedAccountsId = id;

                            }

                            var userLinkedAccaount = new UserLinkedAccount(id, score, linkedUsersId);

                            //создаем залинкованный аккаунт для юзера
                            await DbSqlite.AddUserLinkedAccountAsync(userLinkedAccaount);

                            //у обоих юзеров проставляем залинкованный id 
                            await DbSqlite.EditUserLinkedAccountsIdAsync(_originalUser.UserId, _originalUser.LinkedAccountsId);
                            await DbSqlite.EditUserLinkedAccountsIdAsync(userView.UserId, userView.LinkedAccountsId);

                            //обновляем баланс  юзеров
                            await _originalUser.EditScoreAsync(score);




                            Service.SendMessage($"Аккаунт {_originalUser.Name} с платформы {_originalUser.PlatformName} связан с аккаунтом {userView.Name} с платформы {userView.PlatformName}");
                        }
                        else
                        {
                            //второй аккаунт на который кликнули в списке с привязкой
                            //Добавляем к уже существующей привязки новый аккаунт (тот что выбрали из списка в "связать")

                            var userLinedAccaount = await DbSqlite.GetUserLinkedAccountAsync(userView.LinkedAccountsId);
                            if (userLinedAccaount == null)
                            {
                                Service.SendMessage($"При попытке получить данные связанного аккаунта с базы данных вернулся null, но у юзера проставлен LinkedAccountsId");
                                return;
                            }

                            _originalUserViewModel.LinkedAccountsId = userLinedAccaount.LinkedAccountsId;
                            _originalUserViewModel.Score += userLinedAccaount.Score;
                            await userLinedAccaount.AddUserLinkedAccountAsync(userView, _originalUser);


                        }
                    }
                    else
                    {
                        //у нашего юзера есть привязка

                        if (string.IsNullOrEmpty(userView.LinkedAccountsId))
                        {
                            //второй аккаунт на который кликнули в списке без привязки
                            //Добавляем к уже существующей привязки новый аккаунт (тот что выбрали из списка в "связать")

                            var userLinedAccaount = await DbSqlite.GetUserLinkedAccountAsync(_originalUser.LinkedAccountsId);
                            if (userLinedAccaount == null)
                            {
                                Service.SendMessage($"При попытке получить данные связанного аккаунта с базы данных вернулся null, но у юзера проставлен LinkedAccountsId");
                                return;
                            }

                            _originalUserViewModel.Score += userView.Score;
                            await userLinedAccaount.AddUserLinkedAccountAsync(_originalUser, userView);

                        }
                        else
                        {
                            Service.SendMessage($"У обоих аккаунтов уже есть разная привязка! у того чей профиль {_originalUser.LinkedAccountsId}, у того что выбрали в списке {userView.LinkedAccountsId} ");
                        }

                    }

                }


                //если кликнули и хотим связать с бусти аккаунтов
                BoostyUserViewModel boostyUserViewModel = baseUserView as BoostyUserViewModel;
                if (boostyUserViewModel != null)
                {
                    //сюда дуюлируем код выше с учетом того что это уже бусти, некоторые поля могут быть не актуальны, поле Score например
                    //по сути нам нужно просто проставить LinkedAccountsId для бусти и в сам userLinkedAccaount добавить еще 1 id от бустиЮ 

                    if (!string.IsNullOrEmpty(_originalUser.LinkedAccountsId) && !string.IsNullOrEmpty(boostyUserViewModel.LinkedAccountsId))
                    {
                        //у обоих аккаунтов есть привязка

                        if (_originalUser.LinkedAccountsId == boostyUserViewModel.LinkedAccountsId)
                        {
                            //оба аккаунта уже связаны друг с другом
                            Service.SendMessage($"Оба аккаунта уже связаны друг с другом");
                            return;
                        }

                        Service.SendMessage($"Оба аккаунта уже связаны с другими аккаунтами");
                        return;
                    }


                    if (string.IsNullOrEmpty(_originalUser.LinkedAccountsId))
                    {
                        //у нашего основного юзера (чей профиль) нет привязки

                        if (string.IsNullOrEmpty(boostyUserViewModel.LinkedAccountsId))
                        {
                            //бусти аккаунт так же без привязки
                            //создаем первичную привязку аккаунта для пользователя и объединяем его баланс
                            //так как тут просто бусти аккаунт, то баланс остается как был


                            string id = _originalUser.UserId + "-" + boostyUserViewModel.UserId + Guid.NewGuid().ToString();

                            var linkedUsersId = new List<string>() { _originalUser.UserId, boostyUserViewModel.UserId };

                            boostyUserViewModel.LinkedAccountsId = id;
                            _originalUser.LinkedAccountsId = id;
                            _originalUserViewModel.LinkedAccountsId = id;


                            int score = _originalUser.Score;

                            var originalUserView = await BoostyUser.GetBoostyUserAsync(boostyUserViewModel.Id);
                            if (originalUserView != null)
                            {
                                originalUserView.LinkedAccountsId = id;
                                await DbSqlite.UpdateBoostyUserAsync(originalUserView);

                            }

                            var userLinkedAccaount = new UserLinkedAccount(id, score, linkedUsersId);

                            //создаем залинкованный аккаунт для юзера
                            await DbSqlite.AddUserLinkedAccountAsync(userLinkedAccaount);

                            //у обоих юзеров проставляем залинкованный id 
                            await DbSqlite.EditUserLinkedAccountsIdAsync(_originalUser.UserId, _originalUser.LinkedAccountsId);

                            //обновляем баланс  юзеров
                            await _originalUser.EditScoreAsync(score);




                            Service.SendMessage($"Аккаунт {_originalUser.Name} с платформы {_originalUser.PlatformName} связан с бусти аккаунтом {boostyUserViewModel.Name}");
                        }
                        else
                        {
                            //бусти аккаунт с привязкой
                            //Добавляем к уже существующей привязки новый аккаунт платформы которую нужно связать с бусти

                            
                            var userLinedAccaount = await DbSqlite.GetUserLinkedAccountAsync(boostyUserViewModel.LinkedAccountsId);
                            if (userLinedAccaount == null)
                            {
                                Service.SendMessage($"При попытке получить данные связанного аккаунта с базы данных вернулся null, но у юзера проставлен LinkedAccountsId");
                                return;
                            }

                            _originalUserViewModel.LinkedAccountsId = userLinedAccaount.LinkedAccountsId;
                            _originalUserViewModel.Score += userLinedAccaount.Score;
                            await userLinedAccaount.AddUserLinkedAccountInBoostyAsync(boostyUserViewModel, _originalUser);


                        }
                    }
                    else
                    {
                        //у нашего юзера есть привязка

                        if (string.IsNullOrEmpty(boostyUserViewModel.LinkedAccountsId))
                        {
                            //бусти аккаунт на который кликнули в списке без привязки
                            //Добавляем к уже существующей привязки новый аккаунт (тот что выбрали из списка в "связать")

                            var userLinedAccaount = await DbSqlite.GetUserLinkedAccountAsync(_originalUser.LinkedAccountsId);
                            if (userLinedAccaount == null)
                            {
                                Service.SendMessage($"При попытке получить данные связанного аккаунта с базы данных вернулся null, но у юзера проставлен LinkedAccountsId");
                                return;
                            }

                            
                            await userLinedAccaount.AddUserLinkedAccountAsync(_originalUser, boostyUserViewModel);

                        }
                        else
                        {
                            Service.SendMessage($"У обоих аккаунтов уже есть разная привязка! у того чей профиль {_originalUser.LinkedAccountsId}, у того что выбрали в списке {boostyUserViewModel.LinkedAccountsId} ");
                        }

                    }

                }


                //после всей этой процедуры, запускаем метод который проверит получилось в итоге связать аккаунт?
                //если да то если у нашего базового юзера история спинов рулетки? если есть меняем там UserId на новый LinkedAccountsId

                await ChekUpdateUserIdForSpinResultAsync(_originalUser);




            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. btn_linked_Click");
            }

        }

        public async Task ChekUpdateUserIdForSpinResultAsync(User user)
        {
            try
            {
                if(String.IsNullOrEmpty(user.LinkedAccountsId))
                {
                    return;
                }

                var userPinResul = await DbSqlite.GetUserRouletteSpinResult(user.UserId);

                if (userPinResul == null) return;

                if(userPinResul.Any(u => u.UserId != user.LinkedAccountsId))
                {
                    await DbSqlite.UpdateUserIForSpinResult(user.UserId, user.LinkedAccountsId);
                }

                
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. UserProfile.ChekUpdateUserIdForSpinResultAsync");
            }
        }

        async void btn_openLinkedProfile_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if(button.DataContext is UserViewModel)
            {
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
            else
            {
                var userView = (BoostyUserViewModel)button.DataContext;
                if (userView == null)
                    return;

                var user = await Model.UserFolder.BoostyUser.GetBoostyUserAsync(userView.Id);
                if (user == null) return;

                button.Focus();
                Keyboard.ClearFocus();

                UserProfile window = new UserProfile(user);
                window.Title = $"Профиль: {user.Name}";
                window.Owner = this;
                window.Show();
            }
        }

        private async void tb_changeGender_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {

                    TextBox textBox = sender as TextBox;
                    UserViewModel userView = (UserViewModel)textBox.DataContext;

                    if (userView == null)
                        return;

                    userView.Gender = textBox.Text;
                    var user = await User.GetUserAsync(userView.UserId);
                    if (user == null) return;
                    await user.EditGenderAsync(textBox.Text);
                    textBox.Focus();
                    Keyboard.ClearFocus();
                    Service.SendMessage($"Пользователю {user.Name} установлен новый гендер: {textBox.Text}");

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
                Service.SendMessage($"Ошибка: {ex.Message} В методе UserProfile.tb_changeGender_KeyDown");
            }
        }

        private async void tb_changeAdditionalInfo_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {

                    TextBox textBox = sender as TextBox;
                    UserViewModel userView = (UserViewModel)textBox.DataContext;

                    if (userView == null)
                        return;

                    userView.AdditionalInformation = textBox.Text;
                    var user = await User.GetUserAsync(userView.UserId);
                    if (user == null) return;
                    await user.EditAdditionalInformationAsync(textBox.Text);
                    textBox.Focus();
                    Keyboard.ClearFocus();
                    Service.SendMessage($"Обновлена доп. информация о пользователе {user.Name}");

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
                Service.SendMessage($"Ошибка: {ex.Message} В методе UserProfile.tb_changeGender_KeyDown");
            }
        }


        private async void btn_spinResultSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                if (button.DataContext is UserViewModel)
                {
                    var userView = (UserViewModel)button.DataContext;
                    if (userView == null)
                        return;

                    var user = await Model.UserFolder.User.GetUserAsync(userView.UserId);
                    if (user == null) return;

                    var spinResult = new SpinResult();
                    spinResult.UserId = user.LinkedAccountsId == string.Empty ? user.UserId : user.LinkedAccountsId;
                    spinResult.MonsterName = tb_sr_MonsterName.Text.Trim();
                    spinResult.MonsterSpinCount = Convert.ToInt32(tb_sr_MonsterSpinCount.Text.Trim());

                    await DbSqlite.AddUserSpinResultAsync(spinResult, user.UserId);
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} В методе UserProfile.btn_spinResultSave_Click");
            }
        }

        private void tb_linkedAccaunt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            TextBox tb = sender as TextBox;
            var userView = (UserViewModel)tb.DataContext;


            var filtered = MainContextViewModel.Users.Where(user => user.Name.ToLower().Contains(userView.Name.ToLower())).ToList();
            var boostyUserFiltered = MainContextViewModel.BoostyUsers.Where(user => user.Name.ToLower().Contains(userView.Name.ToLower())).ToList();
            MainContextViewModel.FiltredUser.FilteredUsers.Clear();
            if (filtered.Count > 0)
            {
                //MainContextViewModel.FiltredUser.FilteredUsers.Clear();
                foreach (var user in filtered)
                {
                    MainContextViewModel.FiltredUser.FilteredUsers.Add(user);
                }

            }
            if (boostyUserFiltered.Count > 0)
            {
                //MainContextViewModel.FiltredUser.FilteredUsers.Clear();
                foreach (var user in boostyUserFiltered)
                {
                    user.PlatformName = "boosty";
                    user.PlatformUrl = "https://i.ibb.co/kJQpvHM/Color.png";
                    MainContextViewModel.FiltredUser.FilteredUsers.Add(user);
                }
            }
            if (filtered.Count == 0 && boostyUserFiltered.Count == 0)
            {
                // MainContextViewModel.FiltredUser.FilteredUsers.Clear();

            }
        }
    }

}

