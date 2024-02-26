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
        public static FundRaisingViewModel FundRaisingViewModel { get; set; } = new FundRaisingViewModel();
        public static ObservableCollection<FundRaisingViewModel> FundRaisings { get; set; } = new ObservableCollection<FundRaisingViewModel>();
        public static RepeatMessageViewModel RepeatMessageViewModel { get; set; } = new RepeatMessageViewModel();
        public static ObservableCollection<RepeatMessageViewModel> RepeatMessages { get; set; } = new ObservableCollection<RepeatMessageViewModel>();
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

        public static async Task AddRepeatMessageViewModel(RepeatMessage rM)
        {
            if (rM == null)
                return;

            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    RepeatMessages.Add(new RepeatMessageViewModel()
                    {
                        Message = rM.Message,
                        Delay = rM.Delay,
                        IsRun = rM.IsRun,
                        MessageCount = rM.MessageCount,
                        Id = rM.Id
                    });

                }
                catch (Exception ex)
                {

                    Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddRepeatMessageViewModel");
                    Service.AddCrashlog(ex);
                }
            });
        }

        public static async Task AddAmountFundRaising(int id, int amount)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                var fundRaising = FundRaisings.FirstOrDefault(x => x.Id == id);
                if (fundRaising == null) return;
                fundRaising.CurrentAmount += amount;

            });
        }
    }
}
