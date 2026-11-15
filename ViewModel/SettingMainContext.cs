using ChatBot_Sharky.Model;
using ChatBot_Sharky.Model.CommandsFolder;
using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.FundRaisingFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Xml.Linq;
using static ChatBot_Sharky.Model.DonationPlatformFolder.DonatePay;
using TwitchLib.Api.Helix.Models.Charity.GetCharityCampaign;

namespace ChatBot_Sharky.ViewModel
{
    public class SettingMainContext
    {
        public static FundRaisingViewModel FundRaisingViewModel { get; set; } = new FundRaisingViewModel();
        public static ObservableCollection<FundRaisingViewModel> FundRaisings { get; set; } = new ObservableCollection<FundRaisingViewModel>();
        public static RepeatMessageViewModel RepeatMessageViewModel { get; set; } = new RepeatMessageViewModel();
        public static ObservableCollection<RepeatMessageViewModel> RepeatMessages { get; set; } = new ObservableCollection<RepeatMessageViewModel>();
        public static ObservableCollection<MinecraftCommandViewModel> MineCraftCommands { get; set; } = new ObservableCollection<MinecraftCommandViewModel>();
        public static ObservableCollection<VintageStoryCommandViewModel> VintageStoryCommands { get; set; } = new ObservableCollection<VintageStoryCommandViewModel>();
        public static ObservableCollection<WarFaceWeaponViewModel> SelectedWeapons { get; set; } = new ObservableCollection<WarFaceWeaponViewModel> ();
        public static ObservableCollection<RouletteWeaponViewModel> VRisingWeapons { get; set; } = new ObservableCollection<RouletteWeaponViewModel>();
        public static ObservableCollection<RouletteWeaponViewModel> EnshraudedWeapons { get; set; } = new ObservableCollection<RouletteWeaponViewModel>();
        public static ObservableCollection<RouletteWeaponViewModel> VRisingSkills { get; set; } = new ObservableCollection<RouletteWeaponViewModel>();
        public static ObservableCollection<RouletteWeaponViewModel> EldenRingWeapons { get; set; } = new ObservableCollection<RouletteWeaponViewModel>();
        public static ObservableCollection<MinecraftGroupMonsterViewModel> GroupMonsters { get; set; } = new ObservableCollection<MinecraftGroupMonsterViewModel>();
        public static ObservableCollection<NotificationViewModel> Notifications { get; set; } = new ObservableCollection<NotificationViewModel> ();
        public ObservableCollection<DonationNotificationViewModel> DonationNotifications { get; } = new ObservableCollection<DonationNotificationViewModel>();
        public static MinecraftBuffRateViewModel MinecraftBuffRate { get; set; } = new MinecraftBuffRateViewModel();
        public static MinecraftBuffRateViewModel MinecraftBuffRateChat { get; set; } = new MinecraftBuffRateViewModel();
        public static MinecraftBuffRateViewModel MinecraftBuffRateGroup { get; set; } = new MinecraftBuffRateViewModel();
        public static ObservableCollection<TodoViewModel> Todos { get; set; } = new ObservableCollection<TodoViewModel>();
        public static CustomTimerViewModel CustomTimer { get; set; } = new CustomTimerViewModel();
        public static TopStreamViewModel TopStreams { get; set; } = new TopStreamViewModel();
        public static TopStreamMonthViewModel TopStreamsMonths { get; set; } = new TopStreamMonthViewModel();
        public static BoostySubFundViewModel BoostySubFund { get; set; } = new BoostySubFundViewModel();
        static bool IsNotificationRun { get; set; } = false;

        public static async Task AddGroupMonstersViewModelAsyns(MinecraftGroupMonster gms)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    
                    GroupMonsters.Add(new MinecraftGroupMonsterViewModel()
                    {
                        Id = gms.Id,
                        GroupName = gms.GroupName,
                        Command = RebildComandString(gms.Command),
                        DonationCost = gms.DonationCost,
                        LastUse = gms.LastUse,
                        GroupImageUrl = new Uri(gms.GroupImageUrl),
                        IsOn = gms.IsOn,
                    });

                }
                catch (Exception ex)
                {
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddGroupMonstersViewModelAsyns");
                }
            });
        }

        public static async Task AddTodoViewModelAsyns(string userId, string todo, bool isClosed)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {

                    Todos.Add(new TodoViewModel()
                    {
                        UserId = userId,
                        Todo = todo,
                        IsClosed = isClosed
                    });

                }
                catch (Exception ex)
                {
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddTodoViewModelAsyns");
                }
            });
        }

        private static string RebildComandString(string[] command)
        {
            if (command == null || command.Length == 0)
                return string.Empty;

            // Получим список строк-команд: если массив содержит одну строку с запятыми — разобьём её,
            // иначе будем использовать элементы массива как есть.
            IEnumerable<string> items;
            if (command.Length == 1 && command[0].Contains(","))
            {
                items = command[0].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                  .Select(s => s.Trim());
            }
            else
            {
                items = command.Select(s => (s ?? string.Empty).Trim())
                               .Where(s => !string.IsNullOrEmpty(s));
            }

            // Посчитаем повторения
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var item in items)
            {
                if (counts.ContainsKey(item))
                    counts[item]++;
                else
                    counts[item] = 1;
            }

            if (counts.Count == 0)
                return string.Empty;

            // Сортируем: сначала по убыванию количества, затем по тексту команды
            var ordered = counts.OrderByDescending(kv => kv.Value)
                                .ThenBy(kv => kv.Key, StringComparer.Ordinal);

            // Формируем строку: каждая запись — "команда + пробел + число," + перенос строки
            var sb = new System.Text.StringBuilder();
            foreach (var kv in ordered)
            {
                sb.Append(kv.Key);
                sb.Append(' ');
                sb.Append(kv.Value);
                sb.Append(',');
                sb.AppendLine();
            }

            // При желании можно убрать последний перевод строки/запятую — но в примере они присутствовали.
            return sb.ToString();
        }

        public static async Task AddFundRaisingViewModelAsync(BaseFundRaising fundRaising)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    FundRaisings.Add(new FundRaisingViewModel() 
                    {
                        Name = fundRaising.Name,
                        TargetAmount = fundRaising.TargetAmount,
                        CurrentAmount = fundRaising.CurrentAmount,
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

        public static async void AddNotification(NotificationViewModel notification, string ImgPath)
        {
            await Task.Run(async() =>
            {
                while (IsNotificationRun)
                    await Task.Delay(1000);

            });

            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    
                    Notifications.Clear();
                    var uri = new Uri(ImgPath, UriKind.Absolute);
                    Notifications.Add(new NotificationViewModel()
                    {
                        ImageSource = new BitmapImage(uri),
                        TitleMsg = notification.TitleMsg,
                        MainMsg = notification.MainMsg,

                    });

                    IsNotificationRun = true;
                }
                catch (Exception ex)
                {
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddNotification");
                }
            });

            await Task.Run(async() => await Task.Delay(15000));
            StreamNotificationWindow.FadeOutListBox();
            await Task.Run(async () => await Task.Delay(1000));
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => Notifications.Clear());

            IsNotificationRun = false;
            StreamNotificationWindow.ListBoxOpacitiOn();

        }

        public static async void UpdateCustomTimer(string imgUrl, int timer_minutes)
        {
            await Task.Run(async () => 
            {
                int totalSecond = timer_minutes * 60;
                int index = 0;
                if (CustomTimer.Timer == "" || CustomTimer.Timer == null)
                {
                    //первый рапуск таймера
                    while (index < totalSecond)
                    {
                        TimeSpan timeRemaining = TimeSpan.FromSeconds(totalSecond - index);

                        await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                        {
                            if(imgUrl != "") CustomTimer.ImgUrl = new Uri(imgUrl).ToString();
                            CustomTimer.Timer = $"{timeRemaining.Minutes}:{timeRemaining.Seconds:D2}";
                        });


                        index+=1;
                        await Task.Delay(1000); 
                    }

                    await Voice.TextToVoice($"Таймер закончился", "М");

                    CustomTimer.Timer = "";
                    CustomTimer.ImgUrl = "";
                }
                else
                {
                    //попытка запустить новый таймер пока не закончился предыдущий

                    while(CustomTimer.Timer != "")
                    {
                        await Task.Delay(10000);
                    }

                    while (index < totalSecond)
                    {
                        TimeSpan timeRemaining = TimeSpan.FromSeconds(totalSecond - index);

                        await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                        {
                            if (imgUrl != "")  CustomTimer.ImgUrl = new Uri(imgUrl).ToString();
                            CustomTimer.Timer = $"{timeRemaining.Minutes}:{timeRemaining.Seconds:D2}";
                        });


                        index += 1;
                        await Task.Delay(1000); //обновляем раз в 10 сек
                    }

                    CustomTimer.Timer = "";
                    CustomTimer.ImgUrl = "";
                    await Voice.TextToVoice($"Таймер закончился", "М");
                }
               
            });
        }

        public static async Task UpdateTopStreams(string name, string amount)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                TopStreams.Name = name;
                TopStreams.Amount = amount;

                MainContextViewModel.TopStreams.Name = $"{name} {amount}";
                MainContextViewModel.TopStreams.Amount = amount;
            });

            
        }

        public static async Task UpdateTopStreamMonths(List<StreamSupport?> topList)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { 
                TopStreamsMonths.TopStreamMonths.Clear();
            });

            MainContextViewModel.TopStreamsMonths.Name = "Топ за месяц:    ";

            foreach (var top in topList) 
            {
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    TopStreamsMonths.TopStreamMonths.Add(new TopStreamMonthViewModel() 
                    {
                        Name = top.Name,
                        Amount = top.Amount_in_user_currency.ToString(),
                    });

                   

                    MainContextViewModel.TopStreamsMonths.Name += top.Name == string.Empty ? $"Анноним - {top.Amount_in_user_currency.ToString()} RUB         " : top.Name + " - " + top.Amount_in_user_currency.ToString() + " RUB         ";
                    //MainContextViewModel.TopStreamsMonths.Amount = top.Amount_in_user_currency.ToString() + " RUB";


                });

            }
        }

        public static async void AddSelectedWeapon(WarFaceWeapon weapon)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    SelectedWeapons.Add(new WarFaceWeaponViewModel()
                    {
                        WeaponName = weapon.WeaponName,
                        WeaponUri = weapon.WeaponUri,
                    });

                    
                }
                catch (Exception ex)
                {

                    Service.AddCrashlog(ex);
                    Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddSelectedWeaponAsync");
                }
            });
        }

        public static async void AddVRisingWeapon(RouletteWeapons weapon)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    VRisingWeapons.Add(new RouletteWeaponViewModel()
                    {
                        WeaponName = weapon.Name,
                        WeaponUri = new Uri(weapon.Path),
                        IsSelected = weapon.IsSelected,
                        Id = weapon.Id,
                        
                    });

                }
                catch (Exception ex)
                {

                    Service.AddCrashlog(ex);
                    Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddVRisingWeapon");
                }
            });
        }

        public static async void AddEnshraudedWeapon(RouletteWeapons weapon)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    EnshraudedWeapons.Add(new RouletteWeaponViewModel()
                    {
                        WeaponName = weapon.Name,
                        WeaponUri = new Uri(weapon.Path),
                        IsSelected = weapon.IsSelected,
                        Id = weapon.Id,

                    });

                }
                catch (Exception ex)
                {

                    Service.AddCrashlog(ex);
                    Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddEnshraudedWeapon");
                }
            });
        }

        public static async void AddEldenRingWeapon(RouletteWeapons weapon)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    EldenRingWeapons.Add(new RouletteWeaponViewModel()
                    {
                        WeaponName = weapon.Name,
                        WeaponUri = new Uri(weapon.Path),
                        IsSelected = weapon.IsSelected,
                        Id = weapon.Id,

                    });

                }
                catch (Exception ex)
                {

                    Service.AddCrashlog(ex);
                    Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddEldenRingWeapon");
                }
            });
        }

        public static async void AddVRisingSkill(RouletteWeapons weapon)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    VRisingSkills.Add(new RouletteWeaponViewModel()
                    {
                        WeaponName = weapon.Name,
                        WeaponUri = new Uri(weapon.Path),
                        IsSelected = weapon.IsSelected,
                        Id = weapon.Id

                    });

                }
                catch (Exception ex)
                {

                    Service.AddCrashlog(ex);
                    Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddVRisingSkill");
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

        public static async Task DeleteRepeatMessageViewModel(RepeatMessageViewModel rM)
        {
            if (rM == null)
                return;

            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    RepeatMessages.Remove(rM);

                }
                catch (Exception ex)
                {

                    Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.DeleteRepeatMessageViewModel");
                    Service.AddCrashlog(ex);
                }
            });
        }

        public static async Task AddMinecraftCommandsViewModelAsync()
        {
            if (MinecraftCommand.minecraftCommands.Count == 0)
                return;

            try
            {
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => MineCraftCommands.Clear());
                
                foreach (var mc in MinecraftCommand.minecraftCommands)
                {
                    
                    await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                    {

                        MineCraftCommands.Add(new MinecraftCommandViewModel() 
                        {
                            Name = mc.Name,
                            Command = mc.Command,
                            CommandCount = mc.CommandCount,
                            GroupCommand = mc.GroupCommand == null ? null : string.Join(',', mc.GroupCommand),
                            CoolDownTime = mc.CoolDownTime,
                            DonationCost = mc.DonationCost,
                            Amount = mc.Amount,
                            IsCoolDown = mc.IsCoolDown,
                            Negative = mc.Negative,
                            Type = mc.Type,
                            ImgPath = mc.ImgPath,
                        });
                    
                    });


                }



                //Service.SendMessage("Команды загружены в окно настройки");

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddMinecraftCommandsViewModelAsync");
                Service.AddCrashlog(ex);
            }





        }

        public static async Task AddMinecraftCommandsViewModelAsync(MinecraftCommand mc)
        {

            try
            {
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    MineCraftCommands.Add(new MinecraftCommandViewModel()
                    {
                        Name = mc.Name,
                        Command = mc.Command,
                        CommandCount = mc.CommandCount,
                        GroupCommand = mc.GroupCommand == null ? null : string.Join(',', mc.GroupCommand),
                        CoolDownTime = mc.CoolDownTime,
                        DonationCost = mc.DonationCost,
                        Amount = mc.Amount,
                        IsCoolDown = mc.IsCoolDown,
                        Negative = mc.Negative,
                        Type = mc.Type,
                        ImgPath = mc.ImgPath,

                    });

                });

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddMinecraftCommandsViewModelAsync");
                Service.AddCrashlog(ex);
            }

        }
        public static async Task AddAmountFundRaising(int id, int amount)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {

                if (amount == 0)
                {
                    //прошлая рулетка собрана, просто обновляем текущую до начального состояния
                    var fundRaising = FundRaisings.FirstOrDefault(x => x.Id == id);
                    if (fundRaising == null) return;
                    fundRaising.CurrentAmount = 0;
                }
                else
                {
                    var fundRaising = FundRaisings.FirstOrDefault(x => x.Id == id);
                    if (fundRaising == null) return;
                    fundRaising.CurrentAmount += amount;

                }

            });
        }

        public async static void DelWarFaceWeapon(WarFaceWeaponViewModel weapon)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                SelectedWeapons.Remove(weapon);
            });
        }

        public async static void DelWarFaceWeapon()
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                SelectedWeapons.Clear();
            });
        }

        public async static void SubtractDonateFundRaising(int id, int amount)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                var fundRaising = FundRaisings.FirstOrDefault(x => x.Id == id);
                if (fundRaising == null) return;
                fundRaising.CurrentAmount -= amount;

            });
        }

        public async static void UpdateTargetAmountFundRaising(int id, int amount)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                var fundRaising = FundRaisings.FirstOrDefault(x => x.Id == id);
                if (fundRaising == null) return;
                fundRaising.TargetAmount = amount;

            });
        }
        public static async Task AddVintageStoryCommandsViewModelAsync(VintageStoryCommand mc)
        {

            try
            {
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    VintageStoryCommands.Add(new VintageStoryCommandViewModel()
                    {
                        Id = mc.Id,
                        Name = mc.Name,
                        Command = mc.Command,
                        CommandCount = mc.CommandCount,
                        GroupCommand = mc.GroupCommand == null ? string.Empty : string.Join(",", mc.GroupCommand),
                        CoolDownTime = mc.CoolDownTime,
                        DonationCost = mc.DonationCost,
                        Amount = mc.Amount,
                        IsCoolDown = mc.IsCoolDown,
                        Negative = mc.Negative,
                        Type = mc.Type,

                    });

                });

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddMinecraftCommandsViewModelAsync");
                Service.AddCrashlog(ex);
            }

        }

        public static async Task AddVintageStoryCommandsViewModelAsync()
        {
            if (VintageStoryCommand.VintageStoryCommands.Count == 0)
                return;

            try
            {
                await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => VintageStoryCommands.Clear());

                var sortedList = VintageStoryCommand.VintageStoryCommands
                .OrderByDescending(c => c.Type)
                .ThenBy(t => t.Name.Substring(1))
                .ToList();

                foreach (var mc in sortedList)
                {

                    await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
                    {

                        VintageStoryCommands.Add(new VintageStoryCommandViewModel()
                        {
                            Id = mc.Id,
                            Name = mc.Name,
                            Command = mc.Command,
                            CommandCount = mc.CommandCount,
                            GroupCommand = mc.GroupCommand == null ? string.Empty : string.Join(",", mc.GroupCommand),
                            CoolDownTime = mc.CoolDownTime,
                            DonationCost = mc.DonationCost,
                            Amount = mc.Amount,
                            IsCoolDown = mc.IsCoolDown,
                            Negative = mc.Negative,
                            Type = mc.Type,
                        });

                    });


                }

            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message} в методе SettingMainContext.AddVintageStoryCommandsViewModelAsync");
                Service.AddCrashlog(ex);
            }

        }

        internal static async Task UpdateCurrentAmountFundRaisingAsync(int id, int currentAmount)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                var fundRaising = FundRaisings.FirstOrDefault(x => x.Id == id);
                if (fundRaising == null) return;
                fundRaising.CurrentAmount = currentAmount;

            });
        }

        internal static async Task UpdateNameFundRaisingAsync(int id, string text)
        {
            await System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                var fundRaising = FundRaisings.FirstOrDefault(x => x.Id == id);
                if (fundRaising == null) return;
                fundRaising.Name = text;

            });
        }
    }
}
