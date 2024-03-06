using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.FundRaisingFolder
{
    public class FundRaisingToRandomChallenge : BaseFundRaising
    {
        public FundRaisingToRandomChallenge(string name, int targetAmount, int currentAmount)
        {
            Name = name;
            TargetAmount = targetAmount;
            CurrentAmount = currentAmount;
            Id = GenerateId();
            Type = "FundRaisingToRandomChallenge";
            IsDonationEnabled = true;
        }

        public FundRaisingToRandomChallenge()
        {

        }

        public static async Task<FundRaisingToRandomChallenge> GetFundRaising(int id)
        {
            FundRaisingToRandomChallenge fundRaising = null;
            await Semaphore.WaitAsync();
            try
            {
                bool exist = FundRaisings.Any(x => x.Id == id);
                if (!exist)
                    return fundRaising;

                var fundR = FundRaisings.FirstOrDefault(x => x.Id == id);
                if (fundR != null && fundR is FundRaisingToRandomChallenge)
                {
                    fundRaising = (FundRaisingToRandomChallenge)fundR;
                }

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе FundRaisingToRandomChallenge.GetFundRaising");
                Service.AddCrashlog(ex);
                return fundRaising;
            }
            finally { Semaphore.Release(); }

            return fundRaising;
        }
        public override async Task AddFundRaising(string name, int targetAmount, int currentAmount)
        {
            await Semaphore.WaitAsync();
            try
            {
                FundRaisingToRandomChallenge fundRaising = new FundRaisingToRandomChallenge(name, targetAmount, currentAmount);
                FundRaisings.Add(fundRaising);
                await SettingMainContext.AddFundRaisingViewModelAsync(fundRaising);
                await DbSqlite.FundRaisingToRandomChallengeAddAsync(fundRaising);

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

        public  async Task AddFundRaising(FundRaisingToRandomChallenge fundRaising)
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
            await DbSqlite.FundRaisingToRandomChallengeUpdateAsync(this);
        }

        public async void DisableDonation()
        {
            IsDonationEnabled = false;
            await DbSqlite.FundRaisingToRandomChallengeUpdateAsync(this);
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
                    await DbSqlite.FundRaisingToRandomChallengeUpdateAsync(this);
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.DeleteFundRaising");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }

        public override async Task SubtractDonate(int amount)
        {

        }
        public override async Task AddAmount(StreamSupport donation)
        {
           
            try
            {
                int amount = Convert.ToInt32(donation.Amount_in_user_currency);

                if (amount <= 0)
                {
                    Service.SendMessage($"Ошибка! Сумма для добавления в сбор не может быть 0 или меньше. Текущая сумма \"{amount}\"");
                    return;
                }

                CurrentAmount += amount;
                SettingMainContext.AddAmountFundRaising(Id, amount);

                if (CurrentAmount >= TargetAmount && !RandomChallenge.IsGet)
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

                   // await Server.SendMessage(Object, "roulette");
                }
                    
                //await Server.SendMessage(this, "FundRaising");
                await DbSqlite.FundRaisingToRandomChallengeUpdateAsync(this);

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.AddAmount");
                Service.AddCrashlog(ex);

            }
           
        }

        public async Task Delete()
        {
            await Semaphore.WaitAsync();
            try
            {
                FundRaisings.Remove(this);
                IsClosed = true;
                await DbSqlite.DeleteFundRaisingToRandomChallengeAsync(this);

            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе MainFundRaising.Delete");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }
    }
}
