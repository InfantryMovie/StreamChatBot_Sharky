using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ChatBot_Sharky.Model.FundRaisingFolder
{
    public class MainFundRaising : BaseFundRaising
    {
        public MainFundRaising(string name, int targetAmount, int currentAmount)
        {
            Name = name;
            TargetAmount = targetAmount;
            CurrentAmount = currentAmount;
            Id = GenerateId();
            Type = "MainFundRaising";
            IsDonationEnabled = true;
        }
        public MainFundRaising() { }

        public static async Task<MainFundRaising> GetFundRaising(int id)
        {
            MainFundRaising fundRaising = null;
            await Semaphore.WaitAsync();
            try
            {
                bool exist = FundRaisings.Any(x => x.Id == id);
                if (!exist)
                    return fundRaising;

                var fundR = FundRaisings.FirstOrDefault(x => x.Id == id);
                if(fundR != null && fundR is MainFundRaising)
                {
                    fundRaising = (MainFundRaising)fundR;
                }

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.GetFundRaising");
                Service.AddCrashlog(ex);
                return fundRaising;
            }
            finally { Semaphore.Release(); }

            return fundRaising;
        }
        public override async Task  AddFundRaising(string name, int targetAmount, int currentAmount)
        {
            await Semaphore.WaitAsync();
            try
            {
                MainFundRaising fundRaising = new MainFundRaising(name, targetAmount, currentAmount);
                FundRaisings.Add(fundRaising);
                await SettingMainContext.AddFundRaisingViewModelAsync(fundRaising);
                await DbSqlite.MainFundRaisingAddAsync(fundRaising);


                Service.SendMessage($"Создан сбор \"{name}\" на сумму {targetAmount}руб");

                await Server.SendMessage(fundRaising, "FundRaising");
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.AddFundRaising");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }


        public override async Task UpdateTargetAmount(int id, int targetAmount)
        {
            await Semaphore.WaitAsync();
            try
            {
               
                if (!FundRaisings.Any(f => f.Id == id))
                {
                    Service.SendMessage($"Сбор с id \"{id}\" не найден.");
                    return;
                }

                var fundRaising = FundRaisings.FirstOrDefault(f => f.Id == id);
                if (fundRaising != null)
                {
                    fundRaising.TargetAmount = targetAmount;
                    await DbSqlite.MainFundRaisingUpdateAsync((MainFundRaising)fundRaising);
                    SettingMainContext.UpdateTargetAmountFundRaising(id, targetAmount);
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.UpdateTargetAmount");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }

        public async Task AddFundRaising(MainFundRaising fundRaising)
        {
            await Semaphore.WaitAsync();
            try
            {
                FundRaisings.Add(fundRaising);
                await SettingMainContext.AddFundRaisingViewModelAsync(fundRaising);
                await Server.SendMessage(fundRaising, "FundRaising");
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.AddFundRaising");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }

        
        public async void EnableDonation()
        {
            IsDonationEnabled = true;
            await DbSqlite.MainFundRaisingUpdateAsync(this);
        }

        public async void  DisableDonation()
        {
            IsDonationEnabled = false;
            await DbSqlite.MainFundRaisingUpdateAsync(this);
        }
        public override async Task DeleteFundRaising(int id)
        {
            await Semaphore.WaitAsync();
            try
            {
                bool exist = FundRaisings.Any(f => f.Id == id);
                if (!exist)
                {
                    Service.SendMessage($"Сбор с id \"{id}\" не найден.");
                    return;
                }

                var fundRaising = FundRaisings.FirstOrDefault(f => f.Id == id);
                if (fundRaising != null)
                {
                    fundRaising.IsClosed = true;
                    await DbSqlite.MainFundRaisingUpdateAsync((MainFundRaising)fundRaising);
                    //добавить изменения в базу данных
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.DeleteFundRaising");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }

        public override async Task AddAmount(StreamSupport donation)
        {
          
            try
            {
                int amount = Convert.ToInt32(donation.Amount_in_user_currency);

                if (amount <= 0)
                {
                    Service.SendMessage($"Ошибка! Сумма для добавления в сбор не может быть 0 или меньше. Текущая сумма \"{amount}\" MainFundRaising.AddAmount");
                    return;
                }

                CurrentAmount += amount;
                SettingMainContext.AddAmountFundRaising(Id, amount);
                await DbSqlite.MainFundRaisingUpdateAsync(this);
                await DbSqlite.MainFundRaisingHistoryAddAsync(donation, this);

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.AddAmount");
                Service.AddCrashlog(ex);

            }
            
        }

        public override async Task SubtractDonate(int amount)
        {
            try
            {

                CurrentAmount -= amount;
                SettingMainContext.SubtractDonateFundRaising(Id, amount);
                await DbSqlite.MainFundRaisingUpdateAsync(this);
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.SubtractDonate");
                Service.AddCrashlog(ex);

            }
        }

        public async Task Delete()
        {
            await Semaphore.WaitAsync();
            try
            {
                FundRaisings.Remove(this);
                IsDonationEnabled = false;
                IsClosed = true;
                await DbSqlite.DeleteMainFundRaisingAsync(this);

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.Delete");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }

        internal async Task UpdateCurrentAmount(int id, int currentAmount)
        {
            await Semaphore.WaitAsync();
            try
            {

                if (!FundRaisings.Any(f => f.Id == id))
                {
                    Service.SendMessage($"Сбор с id \"{id}\" не найден.");
                    return;
                }

                var fundRaising = FundRaisings.FirstOrDefault(f => f.Id == id);
                if (fundRaising != null)
                {
                    fundRaising.CurrentAmount = currentAmount;
                    await DbSqlite.MainFundRaisingUpdateAsync((MainFundRaising)fundRaising);
                    SettingMainContext.UpdateCurrentAmountFundRaisingAsync(id, currentAmount);
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.UpdateCurrentAmount");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }

        internal async Task UpdateName(int id, string text)
        {
            await Semaphore.WaitAsync();
            try
            {

                if (!FundRaisings.Any(f => f.Id == id))
                {
                    Service.SendMessage($"Сбор с id \"{id}\" не найден.");
                    return;
                }

                var fundRaising = FundRaisings.FirstOrDefault(f => f.Id == id);
                if (fundRaising != null)
                {
                    fundRaising.Name = text;
                    await DbSqlite.MainFundRaisingUpdateAsync((MainFundRaising)fundRaising);
                    SettingMainContext.UpdateNameFundRaisingAsync(id, text);
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.UpdateName");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }
    }
}
