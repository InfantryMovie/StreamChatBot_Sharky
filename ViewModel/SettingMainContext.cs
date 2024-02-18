using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.FundRaisingFolder;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.ViewModel
{
    public class SettingMainContext
    {
        public static ObservableCollection<FundRaisingViewModel> FundRaisings { get; set; } = new ObservableCollection<FundRaisingViewModel>();

        public static async Task AddFundRaisingViewModelAsync(BaseFundRaising fundRaising)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    FundRaisings.Add(new FundRaisingViewModel() 
                    {
                        Name = fundRaising.Name,
                        CurrentAmount = fundRaising.CurrentAmount,
                        TargetAmount = fundRaising.TargetAmount,
                        IsClosed = fundRaising.IsClosed,
                        Type = fundRaising.Type,
                        Id = fundRaising.Id,
                        IsDonationEnabled = fundRaising.IsDonationEnabled,
                    });

                }
                catch (Exception ex)
                {
                   Service.AddCrashlog(ex);
                   Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddFundRaisingViewModelAsync");
                }
            });
        }
    }
}
