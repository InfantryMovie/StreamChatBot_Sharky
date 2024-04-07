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

        public static async void Start()
        {
            if(_cancellationTokenSource == null)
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
                    AccessToken = await File.ReadAllTextAsync(@"C:\Users\Дамир\Documents\Project\в разработке\Keys\boostyAccessToken.TXT");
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
                                                continue;
                                            }

                                            Service.SendMessage($"Boosty: Пользователь {user.Name} изменил уровень подписки с {mainUser.Price} на {user.Price}");

                                            //НУЖНО: обработать изменение подписки
                                        }

                                        if(user.Payments != mainUser.Payments)
                                        {
                                            //изменился показатель общей поддержки от пользователя, значит он или продлил подписки или задонатил
                                            //если это изменился уровень подписки, то выше мы должны были это обработать, значит тут нужно прибавить баллов за новое действие.

                                            if(!string.IsNullOrEmpty(mainUser.LinkedAccountsId))
                                            {
                                                //этот бусти пользователь привязан к какому то аккаунту
                                                //получаем залинкованный аккаунт к которому могут быть привязаны несколько аккаунтов

                                                var linkedAccaunt = await DbSqlite.GetUserLinkedAccountAsync(mainUser.LinkedAccountsId);
                                                if (linkedAccaunt == null)
                                                    continue;

                                                //исходя из разныцы старых и новых данных о Payments получаем сумму на котороую пользователь нас поддержал!
                                                double _amount = user.Payments - mainUser.Payments;

                                                if (_amount <= 0)
                                                {
                                                    Service.SendMessage($"Boosty: на проверке amount <= 0, amount был == {_amount}");
                                                    continue;

                                                }

                                                //проверяем это действие "поддержка" это переподписка или что то другое?
                                                if (Enum.IsDefined(typeof(BoostySubLvl), _amount))
                                                {
                                                    BoostySubLvl boostySubLvl = (BoostySubLvl)_amount;
                                                    string description = BoostyUser.GetEnumDescription(boostySubLvl);
                                                    Service.SendMessage($"Boosty: Пользователь {user.Name} переподписался на канал! уровень подписки {boostySubLvl} стоимостью {(int)boostySubLvl} RUB");

                                                   
                                                }
                                                else
                                                {
                                                    //это не переподписка
                                                    Service.SendMessage($"Boosty: Пользователь {user.Name} сделал поддержку на сумму {_amount}, это не переподписка того же уровня и не подписка");
                                                }

                                                //добавляем к балансу всех привязанных аккаунтов баллы за поддержку
                                                await mainUser.UpdateBoostyUserAsync(user);
                                                linkedAccaunt.Score += Convert.ToInt32(_amount);
                                                await DbSqlite.UpdateUserLinkedAccountAsync(linkedAccaunt);
                                                User.AddUserScoreForLinkedAccount(linkedAccaunt);

                                                continue;
                                            }

                                            await mainUser.UpdateBoostyUserAsync(user);
                                            //проверяем это действие "поддержка" это переподписка или что то другое?
                                            double amount = user.Payments - mainUser.Payments;
                                            if (amount <= 0)
                                            {
                                                //Service.SendMessage($"Boosty: на проверке amount <= 0, amount был == {_amount}");
                                                continue;

                                            }
                                            if (Enum.IsDefined(typeof(BoostySubLvl), amount))
                                            {
                                                BoostySubLvl boostySubLvl = (BoostySubLvl)amount;
                                                string description = BoostyUser.GetEnumDescription(boostySubLvl);
                                                Service.SendMessage($"Boosty: Пользователь {user.Name} переподписался на канал! уровень подписки {boostySubLvl} стоимостью {(int)boostySubLvl} RUB");
                                                await Voice.VoiceRunAsync($"Пользователь {user.Name} переподписался на бусти, уровень подписки {BoostyUser.GetEnumDescription(user.SubLvl)} за {user.Price} рублей");

                                            }
                                            else
                                            {
                                                //это не переподписка
                                                Service.SendMessage($"Boosty: Пользователь {user.Name} сделал поддержку на сумму {amount} через Бусти");
                                            }


                                            await Voice.VoiceRunAsync($"Пользователь {user.Name} оформил подписку уровня {BoostyUser.GetEnumDescription(user.SubLvl)} за {user.Price} рублей");

                                            Service.SendMessage($"Boosty: У Пользователя {user.Name} изменился Payments с {mainUser.Payments} на {user.Payments}, разница {user.Payments - mainUser.Payments}");
                                        }

                                        continue;
                                        
                                    }
                                    else
                                    {
                                        //новый пользователь оформил подписку!

                                        if (user.Price == 0) //бесплатный подписчик
                                        {

                                            Service.SendMessage($"Boosty: Пользователь {user.Name} оформил БЕСПЛАТНУЮ подписку");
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
                                            Service.SendMessage($"Boosty: Пользователь {user.Name} оформил подписку уровня {BoostyUser.GetEnumDescription(user.SubLvl)} за {user.Price} рублей");
                                            //await Voice.VoiceRunAsync($"Пользователь {user.Name} оформил подписку уровня {BoostyUser.GetEnumDescription(user.SubLvl)} за {user.Price} рублей");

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

                await Task.Delay(60000);
            }
            
        }
    }
}
