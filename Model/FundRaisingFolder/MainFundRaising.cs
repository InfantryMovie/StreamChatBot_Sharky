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
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);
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
        public override async Task  AddFundRaising(string name, int targetAmount, int currentAmount)
        {
            await Semaphore.WaitAsync();
            try
            {
                MainFundRaising fundRaising = new MainFundRaising(name, targetAmount, currentAmount);
                FundRaisings.Add(fundRaising);

                //добавить сбор в базу данных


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

        public void EnableDonation()
        {
            IsDonationEnabled = true;
        }

        public void  DisableDonation()
        {
            IsDonationEnabled = false;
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

        public override async Task AddAmount(int amount)
        {
            await Semaphore.WaitAsync();
            try
            {
                if(amount <= 0)
                {
                    Service.SendMessage($"Ошибка! Сумма для добавления в сбор не может быть 0 или меньше. Текущая сумма \"{amount}\"");
                    return;
                }

                foreach (var fundRaising in FundRaisings)
                {
                    if(!fundRaising.IsClosed && fundRaising is MainFundRaising)
                    {
                        fundRaising.CurrentAmount += amount;
                        await Server.SendMessage(fundRaising, "FundRaising");

                        //Добавить изменения в бд
                    }
                }

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.AddAmount");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }
    }
}
