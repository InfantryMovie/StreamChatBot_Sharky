using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.Model.VoiceFolder;
using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Windows.Interop;
using System.Xml.Linq;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public class Boosty
    {
        public static string AccessToken { get; set; }
        public static CancellationTokenSource _cancellationTokenSource { get; set; } = null;
        public static bool IsFirstRun { get; set; }
        

        public static async void Start()
        {
            BoostyUser.GetSubCountInfo();

            if (_cancellationTokenSource == null)
            {
                _cancellationTokenSource = new CancellationTokenSource();
                await Task.Run(async () => 
                {
                    await GetSubInfoAsync(_cancellationTokenSource);
                }, _cancellationTokenSource.Token);

            }
            else
            {
                Stop();
                _cancellationTokenSource = new CancellationTokenSource();
                await Task.Run(async () =>
                {
                    await GetSubInfoAsync(_cancellationTokenSource);
                }, _cancellationTokenSource.Token);
            }

        }

        public static void Stop()
        {
            _cancellationTokenSource.Cancel();
            Service.SendMessage($"Boosty: поток остановлен.");
        }

        public static async Task LoadKey()
        {
            await Task.Run(async () =>
            {
                try
                {
                    AccessToken = await File.ReadAllTextAsync(@"C:\Users\Damir\Documents\Project\в разработке\Keys\boostyAccessToken.TXT");
                }
                catch (Exception ex)
                {
                    Service.SendMessage($"ошибка {ex.Message} в методе Boosty.LoadKey");
                    Service.AddCrashlog(ex);
                }
            });
        }
        static async Task GetSubInfoAsync(CancellationTokenSource cancellationTokenSource)
        {
            Service.SendMessage("Boosty: поток запущен.");
            IsFirstRun = true;
            while (!cancellationTokenSource.IsCancellationRequested)
            {
                int limit = 11;
                int offset = 0;
                int total = int.MaxValue; // Инициализируем total с максимальным значением для выполнения хотя бы одного запроса

                // Повторяем запросы до тех пор, пока не получим всех объектов
                while (offset < total)
                {
                    string baseUrl = "https://api.boosty.to/v1/blog/infantrymovie/subscribers";
                    string url = $"{baseUrl}?sort_by=on_time&limit={limit}&offset={offset}&is_active=true&level_ids=889483%2C893599%2C893606%2C893609%2C2169517%2C893619%2C2592302%2C2592352%2C2592361&order=gt";

                    using (HttpClient client = new HttpClient())
                    {
                        try
                        {
                            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + AccessToken);

                            HttpResponseMessage response = await client.GetAsync(url);

                            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                            {
                                Service.SendMessage("Boosty: Нужно обновить accessToken");
                                Stop();
                                return;
                            }
                            if (response.IsSuccessStatusCode)
                            {
                                string json = await response.Content.ReadAsStringAsync();
                                var result = JsonConvert.DeserializeObject<dynamic>(json);

                                total = result.total;

                                foreach (var item in result.data)
                                {
                                    BoostyUser user = new BoostyUser() //пользователь бусти
                                    {
                                        Name = item.name,
                                        Email = item.email,
                                        Avatar = item.avatar,
                                        Price = item.price,
                                        Subscribed = item.subscribed,
                                        Payments = item.payments,
                                        OnTime = item.onTime,
                                        Id = item.id,
                                        SubLvl = BoostyUser.GetSubLevelFromPrice(Convert.ToDouble(item.price)),
                                        OffTime = item.offTime,
                                        NextPayTime = item.nextPayTime,
                                    };

                                    if(await BoostyUser.ChekContainUserAsync(user))
                                    {
                                        //этот пользователь уже есть в нашей базе

                                        var mainUser = await BoostyUser.GetBoostyUserAsync(user.Id); //этот же пользователь с нашей базы
                                        if (mainUser == null)
                                            continue;

                                        if(mainUser.Price != user.Price)
                                        {
                                            //изменился уровень подписки

                                            if(user.Price == 0)
                                            {
                                                //пользователь отписался
                                                await mainUser.UpdateBoostyUserAsync(user);
                                                Service.SendMessage($"Boosty: Пользователь {user.Name} Отписался от бусти.");
                                                
                                                if(string.IsNullOrEmpty(mainUser.LinkedAccountsId))
                                                { continue;  }

                                                var accaunt = await DbSqlite.GetUserLinkedAccountAsync(mainUser.LinkedAccountsId);
                                                if (accaunt == null) { continue; }
                                                foreach (var _id in accaunt.LinkedUsersId)
                                                {
                                                    var subUser = await User.GetUserAsync(_id);
                                                    if (subUser == null) continue;
                                                    await subUser.DeleteBoostyAsync(); //снимаем сабку
                                                    //TODO: ВРЕМЕННО САБАМИ БУДУТ ТАК ЖЕ ВСЕ ИЗ СТАРОГО ВИП СПИСКА, НЕДЕЛИ ЧЕРЕЗ 2 ПОСЛЕ РУЧНОЙ ПРИВЯЗКИ ТЕХ КТО ПРИХОДИТ НА СТРИМ
                                                    //МОЖНО УДАЛЯТЬ ВСЕХ КТО ЗАДОНАТИЛ МЕНЬШЕ 50.000 РУБ ИЗ ВИП СПИСКА.
                                                }

                                                continue;
                                            }

                                            Service.SendMessage($"Boosty: Пользователь {user.Name} изменил уровень подписки с {mainUser.Price} на {user.Price}");

                                            //TODO: обработать изменение подписки

                                            mainUser.Price = user.Price;

                                            if(IsFirstRun)
                                            {

                                            }
                                            else
                                            {
                                                await Voice.VoiceRunAsync($"Пользователь {user.Name} изменил уровень подписки с {mainUser.SubLvl} на {user.SubLvl}");

                                            }
                                            await mainUser.UpdateBoostyUserAsync(user);
                                            if (string.IsNullOrEmpty(mainUser.LinkedAccountsId))
                                            {
                                                //этот бусти аккаунт не привязан, начислять не кому
                                                Service.SendMessage($"Boosty: Аккаунт {user.Name} не привязан, не кому начислять баллы.");
                                                continue;
                                            }

                                            continue;


                                        }

                                        if(user.Payments != mainUser.Payments)
                                        {
                                            //ЕСЛИ Payments ИЗМЕНИЛСЯ ЗНАЧИТ БУСТИ БОЛЬЗОВАТЕЛЬ ЗАДОНАТИЛ ИЛИ КАК ТО ПО ДРУГОМУ ПОДДЕРЖАЛ
                                            //НУЖНО СДЕЛАТЬ ПРОВЕРКУ НЕ ПЕРЕПОДПИСКА ЛИ ЭТО, ТАК ЖЕ МОЖЕТ БЫТЬ ИЗМЕНЕНИЕ УРОВНЯ ПОДПИСКИ
                                            //ЕСЛИ ЭТО ИЗМЕНЕНИЕ УРОВНЯ ПОДПИСКИ, ЗНАЧИТ ВЫШЕ МЫ ЭТО ОБРАБОТАЛИ, А ВОТ ЕСЛИ ПЕРЕПОДПИСКА
                                            //НУЖНО НАЧИСЛИТЬ БАЛЛЫ, НО ЧТОБЫ ТОЧНО ВЫЯВИТЬ ПЕРЕПОДПИСКИ, НУЖНО УЗНАТЬ КОММИСИЮ
                                            //ВЕДЬ В Payments ПРИХОДИТ С УЧЕТОМ КОМИССИИ, ЗА 1 ТИР ОТНИМЕТСЯ МЕНЬШЕ 49Р И ТАК ДАЛЕЕ.
                                            //КОМИССИЯ 10% ОТ Price


                                            if(!string.IsNullOrEmpty(mainUser.LinkedAccountsId))
                                            {
                                                //этот бусти пользователь привязан к какому то аккаунту
                                                //получаем залинкованный аккаунт к которому могут быть привязаны несколько аккаунтов
                                                //начисляем баллы

                                                var linkedAccaunt = await DbSqlite.GetUserLinkedAccountAsync(mainUser.LinkedAccountsId);
                                                if (linkedAccaunt == null)
                                                    continue;

                                                //исходя из разныцы старых и новых данных о Payments получаем сумму на котороую пользователь нас поддержал!
                                                double _amount = user.Payments - mainUser.Payments;
                                                int _correctedAmount = (int)Math.Round(_amount / 0.9);
                                                if (_amount <= 0)
                                                {
                                                    Service.SendMessage($"Boosty: на проверке amount <= 0, amount был == {_amount}");
                                                    continue;

                                                }

                                                

                                                //Добавляем сумму поддержки к балансу привязанных аккаунтов

                                                if(!string.IsNullOrEmpty(mainUser.LinkedAccountsId))
                                                {
                                                    user.LinkedAccountsId = mainUser.LinkedAccountsId;
                                                }
                                                await mainUser.UpdateBoostyUserAsync(user);
                                                linkedAccaunt.Score += _correctedAmount;
                                                await DbSqlite.UpdateUserLinkedAccountAsync(linkedAccaunt);
                                                User.AddUserScoreForLinkedAccount(linkedAccaunt,0,0,0);
                                                Service.SendMessage($"Boosty: получена поддержка от {mainUser.Name} на сумму {_correctedAmount}");
                                                if (IsFirstRun)
                                                {

                                                }
                                                else
                                                {
                                                    await Voice.VoiceRunAsync($"Бусти Пользователь {user.Name} поддержал на {_correctedAmount} рублей");

                                                }
                                                continue;
                                            }

                                            double amount = user.Payments - mainUser.Payments; 
                                            if (amount <= 0)
                                            {
                                                //Service.SendMessage($"Boosty: на проверке amount <= 0, amount был == {_amount}");
                                                continue;

                                            }



                                            //нет привязки, просто делаем оповещение
                                            //проверяем это действие "поддержка" это переподписка или что то другое?
                                            int correctedAmount = (int)Math.Round(amount / 0.9);

                                            if (Enum.IsDefined(typeof(BoostySubLvl), correctedAmount))
                                            {

                                                BoostySubLvl level = (BoostySubLvl)correctedAmount;
                                                string description = BoostyUser.GetEnumDescription(level);

                                                Service.SendMessage($"Boosty: Пользователь {user.Name} переподписался на канал! уровень подписки {description} стоимостью {correctedAmount} RUB");
                                                if (IsFirstRun)
                                                {

                                                }
                                                else
                                                {

                                                    await Voice.VoiceRunAsync($"Пользователь {user.Name} переподписался на бусти, уровень подписки {description} за {correctedAmount} рублей");
                                                }
                                                await mainUser.UpdateBoostyUserAsync(user);
                                                continue;
                                            }
                                           

                                            
                                            await mainUser.UpdateBoostyUserAsync(user);

                                            if (IsFirstRun)
                                            {

                                            }
                                            else
                                            {
                                                await Voice.VoiceRunAsync($"Бусти Пользователь {user.Name} поддержал на {correctedAmount} рублей");
                                            }

                                            Service.SendMessage($"Boosty: У Пользователя {user.Name} изменился Payments с {mainUser.Payments} на {user.Payments}, разница {user.Payments - mainUser.Payments}");
                                            
                                        }

                                    }
                                    else
                                    {
                                        //новый пользователь оформил подписку!

                                        if (user.Price == 0) //бесплатный подписчик
                                        {

                                            Service.SendMessage($"Boosty: Пользователь {user.Name} оформил БЕСПЛАТНУЮ подписку, нужно узнать чей это аккаунт и связать его.");
                                            await BoostyUser.AddBoostyUserAsync(user);
                                        }
                                        else
                                        {
                                            //Так как это новая подписка она не может быть автоматически связана с другим стрим аккаунтом, пока что это делаем вручную

                                            /* Возможная автоматизация: сделать проверку по имени и если такой только 1 то автоматически привязать, если таких несколько то оставить для
                                               ручной привязки, возможные минусы - популярные ники или имена, пример Андрей, если он у тебя в базе будет 1 то велик шанс что это не тот..
                                               как вариант дать возможность связывать аккаунт самим пользователями через команду в чатя, аля !addboosty ник на бусти, возможные проблемы?
                                               если имя в бусти не уникальное, будут ошибки
                                            */

                                            await BoostyUser.AddBoostyUserAsync(user);
                                            Service.SendMessage($"Boosty: Пользователь {user.Name} оформил подписку уровня {BoostyUser.GetEnumDescription(user.SubLvl)} за {user.Price} рублей, нужно узнать чей это аккаунт и связать его.");
                                            if (IsFirstRun)
                                            {

                                            }
                                            else
                                            {
                                                await Voice.VoiceRunAsync($"Пользователь {user.Name} оформил подписку уровня {BoostyUser.GetEnumDescription(user.SubLvl)} за {user.Price} рублей");

                                            }

                                        }

                                    }
                                
                                
                                }
                            }
                            else
                            {
                                Service.SendMessage($"Boosty: Ошибка в response, Status code: {response.StatusCode}");
                            }

                        }
                        catch (Exception ex)
                        {

                            Service.SendMessage($"Ошибка: {ex.Message}. В методе Boosty.GetSubInfoAsync");
                            Service.AddCrashlog(ex);
                        }
                    }

                    offset += limit;
                }

                IsFirstRun = false;

                await Task.Delay(60000);
            }
            
        }
    }
}
