using ChatBot_Sharky.ViewModel;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatBot_Sharky.Model.UserFolder
{
    public class BoostyUser : BaseUser
    {
        static SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
        public static List<BoostyUser> Users { get; set; } = new List<BoostyUser>();
        public string? Email { get; set; }
        public string? Avatar { get; set; }
        public double Price { get; set; } // текущая цена подписки (тир подписки)
        public bool Subscribed { get; set; } // подписан ли, в том числе для бесплатных подписчиков
        public double Payments { get; set; } // сумма поддержки от пользователя за все время, в том числе подписки/донаты на бусти
        public long OnTime { get; set; }
        public long? OffTime { get; set; }
        public long? NextPayTime { get; set; }
        public DateTime? NextSubPayTim { get; set; }
        public DateTime? OffSubTime { get; set; }
        public BoostySubLvl SubLvl { get; set; }
        public string PlatformName { get; set; }
        public string PlatformUrl { get; set; }
        public string LinkedAccountsId { get; set; }


        public BoostyUser() : base()
        {
            PlatformName = "boosty";
            PlatformUrl = "https://i.ibb.co/kJQpvHM/Color.png";
            
        }

        public static async void GetSubCountInfo()
        {
            await Task.Run(async () => 
            {
                while(true)
                {
                    int count = 0;
                    await Semaphore.WaitAsync();
                    try
                    {
                        count = Users.Where(u => u.Price > 0).Count();
                        await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => { SettingMainContext.BoostySubFund.Info = $"{count} / 200"; });
                   

                    }
                    catch (Exception ex)
                    {

                        Service.AddCrashlog(ex);
                        Service.SendMessage($"Ошибка: {ex.Message}. В методе BoostyUser.GetSubCountInfo");
                    }
                    finally { Semaphore.Release(); }


                    await Task.Delay(60000);
                }

            });
        }


        public static async Task AddBoostyUserAsync(BoostyUser user)
        {
            await Semaphore.WaitAsync();
            try
            {
                bool exist = Users.Any(u => u.Id == user.Id);
                if(exist) { return; }

                Users.Add(user);
                await DbSqlite.AddBoostyUserAsync(user);
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе BoostyUser.AddBoostyUserAsync");
            }
            finally { Semaphore.Release(); }
        }

        public static async Task<bool> ChekContainUserAsync(BoostyUser user)
        {
            await Semaphore.WaitAsync();
            bool exist = false;
            try
            {
                exist = Users.Any(u => u.Id == user.Id);
                               
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе BoostyUser.ChekContainUserAsync");
            }
            finally { Semaphore.Release(); }
            return exist;
        }

        public static async Task LoadBoostyUserInDbAsync(BoostyUser user)
        {
            await Semaphore.WaitAsync();
            try
            {
                
                Users.Add(user);
                BoostyUserViewModel userView = new BoostyUserViewModel();
                userView.Name = user.Name;
                userView.UserId = user.UserId;
                userView.Avatar = user.Avatar;
                userView.LinkedAccountsId = user.LinkedAccountsId;
                userView.Id = user.Id;
                userView.Price = user.Price;
                userView.Email = user.Email;
                userView.Payments = user.Payments;
                userView.OnTime = user.OnTime;
                userView.SubLvl = user.SubLvl;

                userView.OffTime = user.OffTime;
                if(userView.OffTime > 0) 
                {
                    DateTime t = (DateTime)ConvertUnixTimeSecondsToDateTime(userView.OffTime);
                    userView.OffSubTime = t.ToString("g");
                }

                userView.NextPayTime = user.NextPayTime;
                if(userView.NextPayTime > 0)
                {
                    DateTime t = (DateTime)ConvertUnixTimeSecondsToDateTime(userView.NextPayTime);
                    userView.NextSubPayTime = t.ToString("g");
                }


                MainContextViewModel.BoostyUsers.Add(userView);
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе BoostyUser.LoadBoostyUserAsync");
            }
            finally { Semaphore.Release(); }
        }

        public static async Task<BoostyUser?> GetBoostyUserAsync(int id)
        {
            await Semaphore.WaitAsync();
            BoostyUser user = null;

            try
            {
                bool exist = Users.Any(u => u.Id == id);
                if (!exist) { return user; }

                user = Users.FirstOrDefault(u => u.Id == id);

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе BoostyUser.UpdateBoostyUserAsync");
            }
            finally { Semaphore.Release(); }

            return user;
        }
        public  async Task UpdateBoostyUserAsync(BoostyUser user)
        {
            await Semaphore.WaitAsync();
            try
            {
                if(Id != user.Id)
                {
                    Service.SendMessage($"При попытки выполнить метод UpdateBoostyUserAsync для обновления данных бусти пользователя, Id не сошлись");
                    return;
                }

                Name = user.Name.Trim();
                Avatar = user.Avatar;
                Email = user.Email;
                Price = user.Price;
                Payments = user.Payments;
                OnTime = user.OnTime;
                SubLvl = user.SubLvl;
                LinkedAccountsId = user.LinkedAccountsId;
                NextPayTime = user.NextPayTime;
                OffTime = user.OffTime;



                await DbSqlite.UpdateBoostyUserAsync(this);

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе BoostyUser.UpdateBoostyUserAsync");
            }
            finally { Semaphore.Release(); }
        }

        public static BoostySubLvl GetSubLevelFromPrice(double price)
        {
            if (price == (double)BoostySubLvl.Соратник)
                return BoostySubLvl.Соратник;
            else if (price == (double)BoostySubLvl.Боец)
                return BoostySubLvl.Боец;
            else if (price == (double)BoostySubLvl.Свой_Человек)
                return BoostySubLvl.Свой_Человек;
            else if (price == (double)BoostySubLvl.Бывалый)
                return BoostySubLvl.Бывалый;
            else if (price == (double)BoostySubLvl.Капитан)
                return BoostySubLvl.Капитан;
            else if (price == (double)BoostySubLvl.Генерал)
                return BoostySubLvl.Генерал;
            else if (price == (double)BoostySubLvl.Маршал)
                return BoostySubLvl.Маршал;
            else if (price == (double)BoostySubLvl.Босс)
                return BoostySubLvl.Босс;
            else
                return BoostySubLvl.Бесплатная_Подписка;
        }

        public static DateTime? ConvertUnixTimeSecondsToDateTime(long? secondsSinceEpoch)
        {
            if(secondsSinceEpoch == null || secondsSinceEpoch == 0)
                return null;

            DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds((long)secondsSinceEpoch);
            return dateTimeOffset.LocalDateTime;
        }

        public static string GetEnumDescription(Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());
            DescriptionAttribute attribute = (DescriptionAttribute)field.GetCustomAttribute(typeof(DescriptionAttribute));
            return attribute.Description;
        }
    }

    public enum BoostySubLvl
    {
        [Description("Бесплатная подписка")]
        Бесплатная_Подписка = 0,
        [Description("Соратник")]
        Соратник = 49,
        [Description("Боец")]
        Боец = 99,
        [Description("Свой Человек")]
        Свой_Человек = 249,
        [Description("Бывалый")]
        Бывалый = 1000,
        [Description("Капитан")]
        Капитан = 3799,
        [Description("Генерал")]
        Генерал = 4999,
        [Description("Маршал")]
        Маршал = 29999,
        [Description("Босс")]
        Босс = 99999


    }
}
