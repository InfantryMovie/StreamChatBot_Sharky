using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.VoiceFolder;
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

                Service.SendMessage($"Создан сбор \"{name}\" на сумму {targetAmount}руб, для рулетки");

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
            CurrentAmount -= amount;
            SettingMainContext.SubtractDonateFundRaising(Id, amount);
            await DbSqlite.FundRaisingToRandomChallengeUpdateAsync(this);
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
                    await DbSqlite.FundRaisingToRandomChallengeUpdateAsync(this);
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

                    //собрали сумму, вызываем рандомную рулетку исходя из суммы сбора

                    switch (TargetAmount)
                    {
                        case 333:
                            await Task.Delay(5000);

                            string msg333 = string.Empty;
                            if(YouTube.ProfileName.ToLower() != "damir live")
                            {
                                //варфейс
                                msg333 = $"Усилиями чатика, рулетка c пушками из текущей меты гатова, пришло время нагибать!";
                            }


                            await Voice.VoiceRunAsync(msg333);
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { RouletteRandowWeaponWindow.Start("Чатик", 1, 333, 1,1); });
                            break;

                        case 555:
                            await Task.Delay(5000);
                            string msg555 = string.Empty;
                            if (YouTube.ProfileName.ToLower() != "damir live")
                            {
                                //варфейс
                                msg555 = $"Усилиями чатика, рулетка c пушками из прошлой меты гатова, пришло время напрячься!";
                            }
                            await Voice.VoiceRunAsync(msg555);
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { RouletteRandowWeaponWindow.Start("Чатик", 1, 555, 1,1); });
                            break;

                        case 777:
                            await Task.Delay(5000);
                            string msg777 = string.Empty;
                            if (YouTube.ProfileName.ToLower() != "damir live")
                            {
                                //варфейс
                                msg777 = $"Усилиями чатика, рулетка из старых говно пушек гатова, пришло время страдать!";
                            }
                            await Voice.VoiceRunAsync(msg777);
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { RouletteRandowWeaponWindow.Start("Чатик", 1, 777, 1,1); });
                            break;

                        case 888:
                            await Task.Delay(5000);
                            string msg888 = string.Empty;
                            if (YouTube.ProfileName.ToLower() != "damir live")
                            {
                                //варфейс
                                msg888 = $"Усилиями чатика, рулетка из всех категорий гатова, пришло время удачи!";
                            }
                            await Voice.VoiceRunAsync(msg888);
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { RouletteRandowWeaponWindow.Start("Чатик", 1, 888, 1,1); });
                            break;

                        case 1111:
                            await Task.Delay(5000);
                            string msg1111 = string.Empty;
                            if (YouTube.ProfileName.ToLower() != "damir live")
                            {
                                //варфейс
                                msg1111 = $"Усилиями чатика, рулетка из пистолетов гатова, бегите глупцы! Пришло время чпоньков";
                            }
                            await Voice.VoiceRunAsync(msg1111);
                            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { RouletteRandowWeaponWindow.Start("Чатик", 1, 1111, 1,1); });
                            break;

                        default:
                            Service.SendMessage($"Завершился сбор для рулетки, но сумма сбора {TargetAmount} не подходит не для одной из рулеток. FundRaisingToRandomChallenge.AddAmount");
                            break;
                    }

                    RandomChallenge.IsGet = false;
                    // сбор завершен, не удаляем текущий сбор, просто обнуляем его делая его "как бы" новым
                    CurrentAmount = 0;
                    SettingMainContext.AddAmountFundRaising(Id, 0);


                }
                    
                //await Server.SendMessage(this, "FundRaising");
                await DbSqlite.FundRaisingToRandomChallengeUpdateAsync(this);
                await DbSqlite.MainFundRaisingHistoryAddAsync(donation, this);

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
