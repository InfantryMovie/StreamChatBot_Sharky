using ChatBot_Sharky.Model.CommandsFolder;
using ChatBot_Sharky.Model.FundRaisingFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using ChatBot_Sharky.ViewModel;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ChatBot_Sharky.Model.DonationPlatformFolder
{
    public class StreamSupport
    {
        //данный класс отображает любую поддержку, донат, заказ музыки, мана, элексиры, платные подписки, рейды и т.д.

        static List<StreamSupport> Supports { get; set; } = new List<StreamSupport>();

        static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);
        static Object ObjectContains = new object();
        public string Id { get; set; }
        public string Name { get; set; }    
        public string Type { get; set; }
        public string Message { get; set; }
        public double Amount { get; set; }
        public string Currency { get; set; }
        public DateTime Create_At { get; set; }
        public string PlatformName { get; set; }
        public double Amount_in_user_currency { get; set; }
        public string PlatformUrl { get; set; }


        public static async Task AddSupport(string id, string name, string userId, string type, string message, double amount, double amount_in_user_currency, string currency, DateTime create_At, string platformUrl)
        {
            var support = new StreamSupport();
            await Semaphore.WaitAsync();
            try
            {
                support.Id = id;
                support.Type = type;
                support.Message = message;
                support.Amount = amount;
                support.Currency = currency;
                support.Create_At = create_At;
                support.Name = name.Trim();
                support.Amount_in_user_currency = amount_in_user_currency;
                support.PlatformUrl = platformUrl;

                Supports.Insert(0, support);

                if (create_At > MainWindow.StreamUpTime)
                {

                    if (amount_in_user_currency == 555 || amount_in_user_currency == 1110 || amount_in_user_currency == 1777 || amount_in_user_currency == 2222)
                    {
                        await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency),1,1); });
                    }

                    if (support.Name != "test")
                    {
                        if (type != "music_promo")
                        {
                            await BaseFundRaising.FundRaisingHandler(support);
                            await DbSqlite.AddDonationAsync(support);

                            var user = await User.GetUserAsync(userId);
                            if (user != null)
                            {
                                await user.AddUserScoreAsync(Convert.ToInt32(amount_in_user_currency), type);
                               
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.AddSupport");

            }
            finally { Semaphore.Release(); }

            await UpdateTopStreamAsync();
            await UpdateTopStreamersAsync();

            await MainContextViewModel.AddStreamSupportViewModel(support);
        }

        /*public static async Task UpdateTopStreamMonthAsync()
        {
            //обновляем топ 5 донатеров за месяц
            await Semaphore.WaitAsync();
            try
            {
                var currentDate = DateTime.Today;
                var startOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);

                var topSupportersToMonth = Supports
                    .Where(s => s.Create_At.Date >= startOfMonth && s.Create_At.Date <= currentDate)
                    .Where(s => s.Type != "TrovoSpell" && s.Type != "TrovoGiftSub" && s.Type != "TrovoRaid" && s.Type != "TrovoSub") // Исключаем объекты с Type "TrovoSpell" и "TrovoGiftSub"// Фильтруем донаты за текущий месяц
                    .GroupBy(s => s.Name) // Группируем донаты по имени донатера
                    .Select(g => new
                    {
                        Name = g.Key, // Имя донатера
                        TotalAmount = g.Sum(s => s.Amount_in_user_currency) // Сумма донатов от данного донатера
                    })
                    .OrderByDescending(g => g.TotalAmount) // Сортируем по убыванию суммы донатов
                    .Take(5) // Возьмем топ 5
                    .ToList(); // Преобразуем результат в список

                // Проверка на null, в случае если донатов за сегодня не было
                if (!topSupportersToMonth.Any())
                {
                    return;
                }
                var topList = new List<StreamSupport>();
                foreach (var supporter in topSupportersToMonth)
                {
                    Console.WriteLine($"Имя: {supporter.Name}, Сумма: {supporter.TotalAmount}");
                    
                    topList.Add(new StreamSupport() 
                    {
                        Name = supporter.Name, 
                        Amount_in_user_currency = Math.Round(supporter.TotalAmount) 
                    });
                }

                if(topList.Count > 0) { await SettingMainContext.UpdateTopStreamMonths(topList); }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.UpdateTopStreamMonthAsync");
            }
            finally { Semaphore.Release(); }
        }*/

        public static async Task UpdateTopStreamersAsync()
        {
            await Semaphore.WaitAsync();
            try
            {
                // Топ 10 донатеров за все время
                var topSupportersAllTime = Supports
                    .Where(s => s.Type == "donation")
                    .GroupBy(s => s.Name)
                    .Select(g => new
                    {
                        Name = g.Key,
                        TotalAmount = g.Sum(s => s.Amount_in_user_currency)
                    })
                    .OrderByDescending(g => g.TotalAmount)
                    .Take(10) // Теперь берем топ 10
                    .ToList();

                var currentDate = DateTime.Today;
                var startOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);

                // Топ 5 донатеров за текущий месяц
                var topSupportersThisMonth = Supports
                    .Where(s => s.Create_At.Date >= startOfMonth && s.Create_At.Date <= currentDate)
                    .Where(s => s.Type != "TrovoSpell" && s.Type != "TrovoGiftSub" && s.Type != "TrovoRaid" && s.Type != "TrovoSub")
                    .GroupBy(s => s.Name)
                    .Select(g => new
                    {
                        Name = g.Key,
                        TotalAmount = g.Sum(s => s.Amount_in_user_currency)
                    })
                    .OrderByDescending(g => g.TotalAmount)
                    .Take(5)
                    .ToList();

                // Объединяем списки
                var combinedList = new List<StreamSupport>();

                

                /*foreach (var supporter in topSupportersAllTime)
                {
                    combinedList.Add(new StreamSupport()
                    {
                        Name = supporter.Name,
                        Amount_in_user_currency = Math.Round(supporter.TotalAmount)
                    });
                }*/

                foreach (var supporter in topSupportersThisMonth)
                {
                    combinedList.Add(new StreamSupport()
                    {
                        Name = supporter.Name,
                        Amount_in_user_currency = Math.Round(supporter.TotalAmount)
                    });
                }

                // Обновляем данные в базе, если нужно
                if (combinedList.Count > 0) {  await SettingMainContext.UpdateTopStreamMonths(combinedList); }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.UpdateTopStreamersAsync");
            }
            finally { Semaphore.Release(); }
        }

        public static async Task UpdateTopStreamAsync()
        {
            //обновляем топ донатера за сегодня
            await Semaphore.WaitAsync();
            try
            {
                var topSupporterToday = Supports
                .Where(s => s.Create_At.Date == DateTime.Today) // Фильтруем донаты только за сегодняшний день
                .Where(s => s.Type == "donation") // Исключаем объекты с Type "TrovoSpell" и "TrovoGiftSub"
                .GroupBy(s => s.Name) // Группируем донаты по имени донатера
                .Select(g => new
                {
                    Name = g.Key, // Имя донатера
                    TotalAmount = g.Sum(s => s.Amount_in_user_currency) // Сумма донатов от данного донатера
                })
                .MaxBy(g => g.TotalAmount); // Выбираем донатера с максимальной суммой донатов

                // Проверка на null, в случае если донатов за сегодня не было
                if (topSupporterToday != null)
                {
                    await SettingMainContext.UpdateTopStreams("Топ донат дня:  " + topSupporterToday.Name + " - ", Math.Round(topSupporterToday.TotalAmount).ToString() + " RUB");
                }
                else
                {
                    await SettingMainContext.UpdateTopStreams("Донатов за сегодня еще не было               ", " ");
                }
                

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.UpdateTopStreamAsync");
            }
            finally { Semaphore.Release(); }
        }

        public static async Task AddSupportInDb(string id, string name, string type, string message, double amount, double amount_in_user_currency, string currency, DateTime create_At, string platformName)
        {
            var support = new StreamSupport();
            await Semaphore.WaitAsync();
            try
            {
                support.Id = id;
                support.Type = type;
                support.Message = message;
                support.Amount = amount;
                support.Currency = currency;
                support.Create_At = create_At;
                support.Name = name.Trim();
                support.Amount_in_user_currency = amount_in_user_currency;
                support.PlatformName = platformName;

                Supports.Insert(0, support);

                await MainContextViewModel.AddStreamSupportViewModel(support);
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.AddSupport");
            }
            finally { Semaphore.Release(); }
        }

        public static async Task AddSupport(string id, string name, string type, string message, double amount, double amount_in_user_currency, string currency, DateTime create_At, string platformName, string platformUrl)
        {
            var support = new StreamSupport();
            await Semaphore.WaitAsync();
            try
            {
               
                support.Id = id;
                support.Type = type;
                support.Message = message;
                support.Amount = amount;
                support.Currency = currency;
                support.Create_At = create_At;
                support.Name = name.Trim();
                support.Amount_in_user_currency = amount_in_user_currency;
                support.PlatformName = platformName;
                support.PlatformUrl = platformUrl;

                Supports.Insert(0,support);

                if(create_At > MainWindow.StreamUpTime)
                {

                }

                if (YouTube.ProfileName != "Damir Live")
                {
                    if (StreamGame.Name.ToLower() == "warface")
                    {
                        if (amount_in_user_currency == 555 || amount_in_user_currency == 1110 || amount_in_user_currency == 1777 || amount_in_user_currency == 2222)
                        {
                            //крутим рулетку 1 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 1, 1); });
                        }
                    }
                        



                    /*if (amount_in_user_currency == 1499 || amount_in_user_currency == 2555 || amount_in_user_currency == 3555)
                    {
                        //крутим рулетку 5 раз
                        await Task.Delay(5000);
                        await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку 5 раз!");
                        await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                        {
                            RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 5,1);
                            await Task.Delay(300);

                            RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 5,1);
                            await Task.Delay(300);

                            RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 5,1);
                            await Task.Delay(300);

                            RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 5,1);
                            await Task.Delay(300);

                            RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 5,1);
                            await Task.Delay(300);


                        });

                    }*/

                }
                else
                {
                    if(StreamGame.Name.ToLower() == "enshrauded")
                    {
                        if (amount_in_user_currency == 1333)
                        {
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                            {
                                RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 1, 1);

                            });
                        }
                    }
                    if(StreamGame.Name == "vrising")
                    {
                        if (amount_in_user_currency == 1333)
                        {
                            //крутим рулетку 1 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                            {
                                RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 1, 1);

                            });
                        }

                        if (amount_in_user_currency == 1024 && StreamGame.Name == "vrising")
                        {
                            //крутим рулетку 1 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                            {
                                int spinCount = 4;
                                for (int i = 0; i < 4; i++)
                                {
                                    RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 4, spinCount - i);
                                    await Task.Delay(1000);
                                }

                            });
                        }
                    }
                    else if (StreamGame.Name.ToLower() == "eldenring")
                    {
                        if (amount_in_user_currency == 1024)
                        {
                            //крутим рулетку 1 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                            {
                                RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 1, 1);
                                await Task.Delay(1000);

                            });
                        }
                    }
                    else
                    {
                        if (amount_in_user_currency == 333 || (currency.ToLower() == "eur" && amount == 4))
                        {
                            //крутим рулетку 1 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                            {
                                RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 1, 1);

                            });
                        }

                        if (amount_in_user_currency == 555 || (currency.ToLower() == "eur" && amount == 6))
                        {
                            //крутим рулетку 1 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                            {
                                RouletteRandowWeaponWindow.Start(name, 2, Convert.ToInt32(amount_in_user_currency), 1, 1);

                            });
                        }



                        if (amount_in_user_currency == 1010 || (currency.ToLower() == "eur" && amount == 11))
                        {
                            //крутим рулетку 1 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                            {
                                RouletteRandowWeaponWindow.Start(name, 4, Convert.ToInt32(amount_in_user_currency), 1, 1);

                            });
                        }

                        if (amount_in_user_currency == 1920 || (currency.ToLower() == "eur" && amount == 21))
                        {
                            //крутим рулетку 1 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                            {
                                RouletteRandowWeaponWindow.Start(name, 8, Convert.ToInt32(amount_in_user_currency), 1, 1);

                            });
                        }

                        if (amount_in_user_currency == 3650 || (currency.ToLower() == "eur" && amount == 40))
                        {
                            //крутим рулетку 1 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                            {
                                RouletteRandowWeaponWindow.Start(name, 16, Convert.ToInt32(amount_in_user_currency), 1, 1);

                            });
                        }


                        if (amount_in_user_currency == 1499 || (currency.ToLower() == "eur" && amount == 16))
                        {
                            //крутим рулетку 5 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку 5 раз!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                            {
                                int spinCount = 5;
                                for (int i = 0; i < 5; i++)
                                {
                                    RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 5, spinCount - i);
                                    await Task.Delay(300);
                                }

                            });

                        }


                        if (amount_in_user_currency == 2121 ||
                            amount_in_user_currency == 2122 ||
                            amount_in_user_currency == 2123 ||
                            amount_in_user_currency == 2124 ||
                            amount_in_user_currency == 10567 ||
                            amount_in_user_currency == 2126 ||
                            amount_in_user_currency == 2127 ||
                            amount_in_user_currency == 1919 ||
                            amount_in_user_currency == 2567)
                        {
                            //это потенциальный вызов группы монстров для винтажки

                            //проверяем есть ли сейчас готовые для вызова группы
                            var readyGroup = await VintageStoryGroupMonster.GetReadyToSpawnGroupMonster();
                            if (readyGroup == null)
                            {
                                //сейчас готовых групп нет!
                                var readyGroup4Mine = await MinecraftGroupMonster.GetReadyToSpawnGroupMonster();
                                if(readyGroup4Mine == null)
                                {
                                    Service.SendMessage($"Нет доступных групп монстров для вызова");
                                }
                                else
                                {
                                    await readyGroup4Mine.SpawnAsync(name);
                                    readyGroup4Mine.IsOn = false;
                                    readyGroup4Mine.LastUse = DateTime.Today.ToShortDateString();
                                    Service.SendMessage($"Группа: {readyGroup4Mine.GroupName} выезжает за бородой!");
                                }
                            }
                            else
                            {
                                await readyGroup.SpawnAsync(name);
                                readyGroup.IsOn = false;
                                readyGroup.LastUse = DateTime.Today.ToShortDateString();
                                Service.SendMessage($"Группа: {readyGroup.GroupName} выезжает за бородой!");
                            }
                        }

                        if (amount_in_user_currency == 2888 || (currency.ToLower() == "eur" && amount == 32))
                        {
                            //крутим рулетку 5 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку 5 раз!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                            {
                                int spinCount = 5;
                                for (int i = 0; i < 5; i++)
                                {
                                    RouletteRandowWeaponWindow.Start(name, 2, Convert.ToInt32(amount_in_user_currency), 5, spinCount - i);
                                    await Task.Delay(300);
                                }
                            });

                        }

                        if (amount_in_user_currency == 4905 || (currency.ToLower() == "eur" && amount == 54))
                        {
                            //крутим рулетку 5 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку 5 раз!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                            {
                                int spinCount = 5;
                                for (int i = 0; i < 5; i++)
                                {
                                    RouletteRandowWeaponWindow.Start(name, 4, Convert.ToInt32(amount_in_user_currency), 5, spinCount - i);
                                    await Task.Delay(300);
                                }

                            });

                        }

                        if (amount_in_user_currency == 6888 || (currency.ToLower() == "eur" && amount == 76))
                        {
                            //x25
                            //крутим рулетку 25 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку 25 раз!");
                            int spinCount = 25;
                            for (int i = 0; i < 5; i++)
                            {
                                await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                                {
                                    for (int index = 0; index < 5; index++)
                                    {
                                        // Передаем оставшиеся спины в метод Start
                                        RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 5, spinCount);

                                        // Уменьшаем счетчик оставшихся спинов
                                        spinCount--;
                                        //Service.SendMessage($"Осталось спинов: {spinCount}");
                                        await Task.Delay(300);
                                    }
                                });
                            }
                        }

                        if (amount_in_user_currency == 12777 || (currency.ToLower() == "eur" && amount == 142))
                        {
                            //x50
                            //крутим рулетку 50 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку 50 раз!");
                            int spinCount = 50;
                            for (int i = 0; i < 10; i++)
                            {
                                await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                                {
                                    for (int index = 0; index < 5; index++)
                                    {
                                        RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 5, spinCount);
                                        spinCount--;
                                        await Task.Delay(300);
                                    }
                                });
                            }
                        }

                        if (amount_in_user_currency == 23777 || (currency.ToLower() == "eur" && amount == 264))
                        {
                            //x100
                            //крутим рулетку 100 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку 100 раз!");
                            int spinCount = 100;
                            for (int i = 0; i < 100; i++)
                            {
                                await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                                {
                                    for (int index = 0; index < 5; index++)
                                    {
                                        RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 5, spinCount);
                                        spinCount--;
                                        await Task.Delay(300);
                                    }
                                });
                            }
                        }

                        if (amount_in_user_currency == 1000000 || (currency.ToLower() == "eur" && amount == 11111))
                        {
                            //ЖЕСТЬ ЗА ЛЯМ
                            //x10000
                            //крутим рулетку 10000 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку 10000 раз!");
                            int spinCount = 10000;
                            for (int i = 0; i < 2000; i++)
                            {
                                await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                                {
                                    for (int index = 0; index < 5; index++)
                                    {
                                        RouletteRandowWeaponWindow.Start(name, 1, Convert.ToInt32(amount_in_user_currency), 5, spinCount);
                                        spinCount--;
                                        await Task.Delay(300);
                                    }
                                });
                            }
                        }

                        if (amount_in_user_currency == 9222 || (currency.ToLower() == "eur" && amount == 102))
                        {
                            //крутим рулетку 5 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку 5 раз!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                            {
                                int spinCount = 4;
                                for (int i = 0; i < 5; i++)
                                {
                                    RouletteRandowWeaponWindow.Start(name, 8, Convert.ToInt32(amount_in_user_currency), 5, spinCount - i);
                                    await Task.Delay(300);
                                }
                            });

                        }

                        if (amount_in_user_currency == 17200 || (currency.ToLower() == "eur" && amount == 191))
                        {
                            //крутим рулетку 5 раз
                            await Task.Delay(5000);
                            await Voice.VoiceRunAsync($"Шельмец  {support.Name} крутит рулетку 5 раз!");
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(async () =>
                            {
                                int spinCount = 4;
                                for (int i = 0; i < 5; i++)
                                {
                                    RouletteRandowWeaponWindow.Start(name, 16, Convert.ToInt32(amount_in_user_currency), 5, spinCount - i);
                                    await Task.Delay(300);
                                }
                            });

                        }
                    }
                }

                

                if (support.Name != "test")
                {
                    if (type != "music_promo")
                    {
                        if (type != "TrovoSpell" && type != "TrovoGirfSub" && type != "TrovoRaid" && type != "TrovoSub")
                        {
                            switch (StreamGame.Name.ToLower())
                            {

                                case "warface":

                                    break;

                                case "minecraft":
                                    await MinecraftCommand.ChekerMinecraftCommandInDonation(name, Convert.ToInt32(amount_in_user_currency));
                                    break;

                                case "vintagestory":
                                    await VintageStoryCommand.ChekerVintageStoryCommandInDonation(name, Convert.ToInt32(amount_in_user_currency));
                                    break;

                                default:
                                    break;
                            }
                            

                            await DbSqlite.AddDonationAsync(support);
                            if (message.StartsWith("Премиум на GoodGame, месяцев подряд")) return;
                            await BaseFundRaising.FundRaisingHandler(support);

                            if(support.Name.Contains("Sestra)"))
                            {
                                // яда
                                var user = await User.GetUserAsync("629347155");
                                if (user != null)
                                {
                                    await user.AddUserScoreAsync(Convert.ToInt32(amount_in_user_currency), type);
                                }
                            }
                            else
                            {
                                var user = await User.GetUserInNameAsync(support.Name);
                                if (user != null)
                                {
                                    await user.AddUserScoreAsync(Convert.ToInt32(amount_in_user_currency), type);
                                }
                                else
                                {
                                    Service.SendMessage($"Не могу начислить пользователю {support.Name} баллы за {amount_in_user_currency} RUB.");
                                }

                            }

                        }
                        else
                        {
                            await DbSqlite.AddDonationAsync(support);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.AddSupport");
                
            }
            finally { Semaphore.Release(); }

            await MainContextViewModel.AddStreamSupportViewModel(support);
            await UpdateTopStreamAsync();
            await UpdateTopStreamersAsync();
            await Server.SendDonationMsg(support);
            

            await DonationNotification.TryPlayAsync(amount_in_user_currency);
            if (type == "donation" || type == "basic")
            {
                if (!string.IsNullOrEmpty(support.Message))
                {
                    string msgToVoice = $"{support.Name} Отправил {(int)Math.Round(amount_in_user_currency)} рублей и говорит: {message}";
                    await Voice.VoiceRunAsync(msgToVoice);
                }
            }
            
                
        }

        public static async Task<bool> Contains(string id)
        {
            bool exist = false;
            
            try
            {
                lock(ObjectContains)
                {
                    exist = Supports.Any( support => support.Id == id );
                }
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.AddSupport");
                return await Task.FromResult(exist);
            }

            return await Task.FromResult(exist);
        }

        public async static Task CheckNewSupportAsync(StreamSupport donate, string type, string platformName)
        {
            
            try
            {
                if(type == "db")
                {
                    await AddSupportInDb(donate.Id, donate.Name, donate.Type, donate.Message, donate.Amount, donate.Amount_in_user_currency, donate.Currency, donate.Create_At, platformName);
                    return;
                }

                if (await DbSqlite.ChekDonationFromIdAsnyc(donate.Id))
                {
                    return;
                }




                if(type == "basic")
                {
                    await AddSupport(donate.Id, donate.Name, donate.Type, donate.Message, donate.Amount, donate.Amount_in_user_currency, donate.Currency, donate.Create_At, platformName, donate.PlatformUrl);

                }

               


            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.CheckNewSupportAsync");
            }
        }

        

    }
}
