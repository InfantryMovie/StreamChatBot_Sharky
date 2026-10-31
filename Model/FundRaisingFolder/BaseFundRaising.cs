using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using System.Xml.Linq;

namespace ChatBot_Sharky.Model.FundRaisingFolder
{
    public abstract class BaseFundRaising
    {
        /*  Это базовый класс для разных типов сбора средств, в классе MainFundRaising мы создаем текущий активный общий сбор, в который попадает вся полученная
            поддержка, до тех пока пока сбор не будет собран, а в классе FundRaisingToRandomChallengе мы создаем челлендж который посоянно будут открываться и закрываться,
            ибо сумма сбора будет не большой, таким образом за 1 стрим у нас может быть много открытых и закрытых сборов на челленджи, но как правило будет 1 общий сбор,
            в котором будет сумма собранная минимум за 1 стрим 
        */

        public static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
        public string? Name { get; set; }
        public int TargetAmount { get; set; }
        public int CurrentAmount { get; set; }
        public int Id { get; set; }
        public bool IsClosed { get; set; }
        public string Type { get; set; }
        public bool IsDonationEnabled { get; set; }

        protected static List<BaseFundRaising> FundRaisings { get; set; } = new List<BaseFundRaising>();




        public abstract Task AddFundRaising(string name, int targetAmount, int currentAmount);

        public abstract Task DeleteFundRaising(int id);

        public abstract Task AddAmount(StreamSupport donation);
        public abstract Task SubtractDonate(int amount);
        public virtual int GenerateId()
        {
            int uniqueId;
            Random random = new Random();
            do
            {
                uniqueId = random.Next();
            } while (FundRaisings.Any(x => x.Id == uniqueId));

            return uniqueId;
        }

        public static async Task FundRaisingHandler(StreamSupport donation)
        {
            await Semaphore.WaitAsync();
            try
            {
                foreach (var item in FundRaisings)
                {
                    if(item.IsClosed || !item.IsDonationEnabled) continue;


                    bool isComplete = true;
                    bool isOldComplete = false;

                    if(item.CurrentAmount < item.TargetAmount)
                    {
                        isComplete = false;
                    }
                    else isOldComplete = true;


                    await item.AddAmount(donation);
                    await Server.SendDonateProgressBarMsg(item);


                    if (item.CurrentAmount >= item.TargetAmount)
                    {
                        isComplete = true;
                        if (isComplete && !isOldComplete)
                        {
                            //собрали сбор
                            string msg = $"Сбор: {item.Name} завершен! Собрали {item.CurrentAmount} рублей. Сбор завершил {donation.Name}";
                            Service.SendMessage(msg);
                            await Voice.VoiceRunAsync(msg);
                        }
                    }

                   
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе BaseFundRaising.GetDonation");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }

        public static async Task<BaseFundRaising?> GetDonation()
        {
            await Semaphore.WaitAsync();
            BaseFundRaising bf  = null;
            try
            {
                foreach (var item in FundRaisings)
                {
                    if (item.IsClosed || !item.IsDonationEnabled) continue;
                    bf = item;
                    await Server.SendDonateProgressBarMsg(bf);
                    return item;
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе BaseFundRaising.GetDonation");
                Service.AddCrashlog(ex);
                return bf;

            }
            finally 
            {
                Semaphore.Release();
                
            }

            return bf;
        }
        public static async Task DeleteDonation(DonationHistoryViewModel donate)
        {
            await Semaphore.WaitAsync();
            try
            {
                foreach (var item in FundRaisings)
                {
                    if (item.Id != donate.FundRaisingId) continue;

                    await item.SubtractDonate(donate.Amount);
                    await Server.SendDonateProgressBarMsg(item);
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка: {ex.Message}. В методе BaseFundRaising.DeleteDonation");
                Service.AddCrashlog(ex);

            }
            finally { Semaphore.Release(); }
        }

        /// <summary>
        /// Метод обновляет все данные текущего сбора
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public abstract Task UpdateTargetAmount(int id, int targetAmount);
        

    }
}
