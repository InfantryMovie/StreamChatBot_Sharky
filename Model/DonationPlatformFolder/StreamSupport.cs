using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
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

        public string Id { get; set; }
        public string Type { get; set; }
        public string Message { get; set; }
        public double Amount { get; set; }
        public string Currency { get; set; }
        public DateTime Create_At { get; set; }

       
        public static async Task AddSupport(string id, string type, string message, double amount, string currency, DateTime create_At)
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

                Supports.Add(support);
                
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.AddSupport");
                
            }
            finally { Semaphore.Release(); }

            await MainContextViewModel.AddStreamSupportViewModel(support);
        }

        public static async Task<bool> Contains(string id)
        {
            bool exist = false;
            await Semaphore.WaitAsync();
            try
            {
                exist = Supports.Any( support => support.Id == id );
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В StreamSupport.AddSupport");
                return exist;
            }
            finally { Semaphore.Release(); }
            return exist;
        }


    }
}
