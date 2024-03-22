using ChatBot_Sharky.Model.FundRaisingFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.ViewModel;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.DonationPlatformFolder
{
    public class StreamSupport
    {
        //данный класс отображает любую поддержку, донат, заказ музыки, мана, элексиры, платные подписки, рейды и т.д.

        static List<StreamSupport> Supports = new List<StreamSupport>();

        static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);
        static Object ObjectContains = new object();
        public string Id { get; set; }
        public string Name { get; set; }    
        public string Type { get; set; }
        public string Message { get; set; }
        public double Amount { get; set; }
        public string Currency { get; set; }
        public DateTime Create_At { get; set; }
        public double Amount_in_user_currency { get; set; }


        public static async Task AddSupport(string id, string name, string userId, string type, string message, double amount, double amount_in_user_currency, string currency, DateTime create_At)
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
                support.Name = name;
                support.Amount_in_user_currency = amount_in_user_currency;

                Supports.Insert(0, support);

                if (create_At > MainWindow.StreamUpTime)
                {

                    if (amount_in_user_currency == 333)
                    {
                        await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { RouletteRandowWeaponWindow.Start(); });
                    }

                    if (support.Name != "test")
                    {
                        if (type != "music_promo")
                        {
                            await BaseFundRaising.GetDonation(support);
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

            await MainContextViewModel.AddStreamSupportViewModel(support);
        }
        public static async Task AddSupport(string id, string name, string type, string message, double amount, double amount_in_user_currency, string currency, DateTime create_At)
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
                support.Name = name;
                support.Amount_in_user_currency = amount_in_user_currency;

                Supports.Insert(0,support);

                if(create_At > MainWindow.StreamUpTime)
                {
                    
                    if(amount_in_user_currency == 333)
                    {
                        await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { RouletteRandowWeaponWindow.Start(); });
                    }

                    if (support.Name != "test")
                    {
                        if (type != "music_promo")
                        {
                            await DbSqlite.AddDonationAsync(support);
                            await BaseFundRaising.GetDonation(support);

                            var user = await User.GetUserInNameAsync(name);
                            if(user != null)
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

            await MainContextViewModel.AddStreamSupportViewModel(support);
        }

        public static async Task AddSupport(List<StreamSupport> supportList)
        {
            //метод для загрузки донатов из базы данных
            var obsList = new ObservableCollection<StreamSupportViewModel>();
            await Semaphore.WaitAsync();
            try
            {
                Supports = supportList;

                foreach (var item in supportList)
                {
  
                    var support = new StreamSupportViewModel()
                    {
                        Type = item.Type,
                        Message = item.Message,
                        Amount = item.Amount,
                        Created_at = item.Create_At.ToString(),
                        Currency = item.Currency,
                        Id = item.Id,
                        Name = item.Name,
                    };


                    obsList.Add(support);
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.AddSupport");

            }
            finally { Semaphore.Release(); }

            await MainContextViewModel.AddStreamSupportViewModel(obsList);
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

        public async static Task CheckNewSupportAsync(StreamSupport donate)
        {
            
            try
            {
                bool exist = await Contains(donate.Id);
                if (exist)
                {
                    //Service.SendMessage($"DonationAlerts: Новых донатов нет.");
                    return;
                }


                //Service.SendMessage($"DonationAlerts: Найден новый донат.");
                await AddSupport(donate.Id, donate.Name, donate.Type, donate.Message, donate.Amount, donate.Amount_in_user_currency, donate.Currency, donate.Create_At);

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.CheckNewSupportAsync");
            }
        }

        

    }
}
