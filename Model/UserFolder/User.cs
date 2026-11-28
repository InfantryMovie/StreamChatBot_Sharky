using ChatBot_Sharky.Model.DonationPlatformFolder;
using ChatBot_Sharky.Model.SoundFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.ViewModel;
using Google.Apis.Util;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TwitchLib.PubSub.Models.Responses.Messages.AutomodCaughtMessage;
using static System.Formats.Asn1.AsnWriter;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace ChatBot_Sharky.Model.UserFolder
{
    public class User : BaseUser
    {
        private static List<User> Users { get; set; } = new List<User>();
        private static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);

        public string? Avatar { get; set; }
        public bool IsOwner { get; set; }
        public bool IsModerator { get; set; }
        public bool IsVip { get; set; }
        public bool IsSub { get; set; }
        public int Score { get; set; }   
        public int Karma { get; set; }
        public bool IsBan{ get; set; }
        public bool IsOnline { get; set; }

        public List<string> Messages { get; set; } = new List<string>();
        public int TotalDonateThisStream { get; set; }
        public string LastLogin { get; set; }
        public string PlatformName { get; set; }
        public string PlatformUrl { get; set; }

        public int TotalDonateAllTime { get; set; }
        public int MusicDonateCount { get; set; }
        public int ElexirAllTime { get; set; }
        public int ElexirThisStream { get; set; }
        public int ManaAllTime { get; set; }
        public int ManaThisStream { get; set; }
        public string AlternativeName { get; set; }
        public string? DateSub { get; set; }
        public string? LinkedAccountsId { get; set; }
        public string? Gender { get; set; }
        public string? AdditionalInformation { get; set; }

        public string AwaitUserConnection { get; set; } 

        public static readonly Dictionary<UserRanks, double> RankRates = new Dictionary<UserRanks, double>
        {
            { UserRanks.Зритель, 1.0 },
            { UserRanks.Приятель, 1.15 },
            { UserRanks.Соратник, 1.30 },
            { UserRanks.Покровитель, 1.45 },
            { UserRanks.Опекун, 1.60 },
            { UserRanks.Меценат, 1.75 },
            { UserRanks.Филантроп, 1.90 },
            { UserRanks.Спонсор, 2.05 },
            { UserRanks.Попечитель, 2.20 },
            { UserRanks.Инвестор, 2.35 },
            { UserRanks.Шейх, 2.50 }
        };


        public User() : base() 
        {
            
        }

        public async Task ChekUserLinked(string awaitUserConnetion, StreamMessage message)
        {
            //Проверяем можно соеденить аккаунты
            //Запускаем этот метод при поптыке пользователя соеденить аккаунты, в строке передаем данные второго аккаунта с которым хотим линк:  платформу + ник в формате "{platform} {nick}"
            //проверяем есть ли среди пользователей кто нибудь кто ждет соединения с текущим юзером ?
            //несли есть, соединяем. Если нет значит это запустил первй юзер, ждем запуска ответной команды
            //если это второй, провреяем совпадает ли ожидание обоих, если да соединяем
            //await Semaphore.WaitAsync();

            try
            {
                string[] secondUsersAndPlatfom = awaitUserConnetion.Trim().Split(" ");
                if (secondUsersAndPlatfom.Length < 2)
                {
                    Service.SendMessage($"ChekUserLinked: не правильная команда: {awaitUserConnetion}");
                    await StreamPlatform.SendMessageHandler($"{message.DisplayName} не правильная команда: {awaitUserConnetion}", message.PlatformName);
                    return;
                }

                string platform = secondUsersAndPlatfom[0].TrimStart('+');
                string secondUser = secondUsersAndPlatfom[1];


                //если хотят подключиться к данному юзеру, ожидаемая команда будет такая:
                string awaitingConnectionString = $"+{PlatformName.ToLower()} {Name}";

                //проверяем есть юзеры которые хотят подключения ?
                bool isUserAwaitLink = Users.Any(x => x.AwaitUserConnection == awaitingConnectionString);
                if (isUserAwaitLink)
                {
                    //есть ожидающий соединения аккаунт
                    //мы в этой секции если написали ответку с 2-го аккаунта

                    var awaitigUser = Users.FirstOrDefault(x => x.AwaitUserConnection == awaitingConnectionString);
                    if (awaitigUser == null)
                    {
                        Service.SendMessage($"ChekUserLinked: Не нашли ожидаемого юзера");
                        return;
                    }

                    //проверяем, мы хотим соедениться с ним, или другим?
                    if (secondUser == awaitigUser.Name && platform.ToLower() == awaitigUser.PlatformName.ToLower())
                    {
                        //хотим, погланли!
                        awaitigUser.AwaitUserConnection = string.Empty;
                        this.AwaitUserConnection = string.Empty;
                        await awaitigUser.LinkedUser(this, message);
                    }
                    else
                    {
                        Service.SendMessage($"Первый юзер {awaitigUser.Name} хочет соедениться, а вот второй {this.Name} нет.\n1-й писал: {awaitigUser.AwaitUserConnection}\n2-й: {awaitUserConnetion}");
                        await StreamPlatform.SendMessageHandler($"{awaitigUser.Name} хочет соедениться, а {this.Name} нет.\n1-й писал: {awaitigUser.AwaitUserConnection}\n2-й: {awaitUserConnetion}", message.PlatformName);
                        awaitigUser.AwaitUserConnection = string.Empty;
                        this.AwaitUserConnection = string.Empty;
                        return;
                    }
                }
                else
                {
                    //ожидающих подключения нет, в этой секции когда в чате написали первую команду и будем ждать ответа от второго.
                    this.AwaitUserConnection = awaitUserConnetion;
                    Service.SendMessage($"{this.Name} начал процесс привязки аккаунта: {awaitUserConnetion}");
                    await StreamPlatform.SendMessageHandler($"{this.Name} начал процесс привязки аккаунта: {awaitUserConnetion}, ожидаю ответной команды.", message.PlatformName);
                    //ждем ответа ответной команды
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе User.ChekUserLinked");
               
            }
            finally
            {
                //Semaphore.Release();
            }

            


        }

        public async Task LinkedUser(User secondUser, StreamMessage message)
        {
            //сюда попадаем когда оба юзера нашлись, текущий this.user основной, который начал инициализацию, secondUser второй аккаунт.
            // await StreamPlatform.SendMessageHandler("",message.PlatformName);
            try
            {
                if (!string.IsNullOrEmpty(this.LinkedAccountsId) && !string.IsNullOrEmpty(secondUser.LinkedAccountsId))
                {
                    //у обоих аккаунтов есть привязка

                    if (this.LinkedAccountsId == secondUser.LinkedAccountsId)
                    {
                        //оба аккаунта уже связаны друг с другом
                        Service.SendMessage($"Оба аккаунта  [{PlatformName}]{Name} и [{secondUser.PlatformName}]{secondUser.Name} уже связаны друг с другом");
                        await StreamPlatform.SendMessageHandler($"Оба аккаунта  [{PlatformName}]{Name} и [{secondUser.PlatformName}]{secondUser.Name} уже связаны друг с другом", message.PlatformName);
                        return;
                    }

                    Service.SendMessage($"Оба аккаунта [{PlatformName}]{Name} и [{secondUser.PlatformName}]{secondUser.Name}  уже связаны с другими аккаунтами");
                    await StreamPlatform.SendMessageHandler($"Оба аккаунта [{PlatformName}]{Name} и [{secondUser.PlatformName}]{secondUser.Name}  уже связаны с другими аккаунтами", message.PlatformName);
                    return;
                }


                if (string.IsNullOrEmpty(this.LinkedAccountsId))
                {
                    //у нашего основного юзера (чей профиль) нет привязки

                    if (string.IsNullOrEmpty(secondUser.LinkedAccountsId))
                    {
                        //второй аккаунт на который кликнули в списке так же без привязки
                        //создаем первичную привязку аккаунта для пользователя и объединяем его баланс


                        string id = this.UserId + "-" + secondUser.UserId + Guid.NewGuid().ToString();

                        var linkedUsersId = new List<string>() { this.UserId, secondUser.UserId };

                        secondUser.LinkedAccountsId = id;
                        this.LinkedAccountsId = id;


                        int score = this.Score + secondUser.Score;
                        secondUser.Score = score;

                        LinkedAccountsId = id;

                        var userLinkedAccaount = new UserLinkedAccount(id, score, linkedUsersId);

                        //создаем залинкованный аккаунт для юзера
                        await DbSqlite.AddUserLinkedAccountAsync(userLinkedAccaount);

                        //у обоих юзеров проставляем залинкованный id 
                        await DbSqlite.EditUserLinkedAccountsIdAsync(this.UserId, this.LinkedAccountsId);
                        await DbSqlite.EditUserLinkedAccountsIdAsync(secondUser.UserId, secondUser.LinkedAccountsId);

                        //обновляем баланс  юзеров
                        await this.EditScoreAsync(score);




                        Service.SendMessage($"Аккаунт [{this.PlatformName}]{this.Name} успешно связан с аккаунтом [{secondUser.PlatformName}]{secondUser.Name}");
                        await StreamPlatform.SendMessageHandler($"Аккаунт [{this.PlatformName}]{this.Name} успешно связан с аккаунтом [{secondUser.PlatformName}]{secondUser.Name}", message.PlatformName);
                    }
                    else
                    {
                        //второй аккаунт на который кликнули в списке с привязкой
                        //Добавляем к уже существующей привязки новый аккаунт (тот что выбрали из списка в "связать")

                        var userLinedAccaount = await DbSqlite.GetUserLinkedAccountAsync(secondUser.LinkedAccountsId);
                        if (userLinedAccaount == null)
                        {
                            Service.SendMessage($"При попытке получить данные связанного аккаунта с базы данных вернулся null, но у юзера проставлен LinkedAccountsId");
                            return;
                        }

                        await userLinedAccaount.AddUserLinkedAccountAsync(secondUser, this);

                        Service.SendMessage($"Аккаунт [{this.PlatformName}]{this.Name} успешно связан с аккаунтом [{secondUser.PlatformName}]{secondUser.Name}");
                        await StreamPlatform.SendMessageHandler($"Аккаунт [{this.PlatformName}]{this.Name} успешно связан с аккаунтом [{secondUser.PlatformName}]{secondUser.Name}", message.PlatformName);
                    }
                }
                else
                {
                    //у нашего юзера есть привязка

                    if (string.IsNullOrEmpty(secondUser.LinkedAccountsId))
                    {
                        //второй аккаунт на который кликнули в списке без привязки
                        //Добавляем к уже существующей привязки новый аккаунт (тот что выбрали из списка в "связать")

                        var userLinedAccaount = await DbSqlite.GetUserLinkedAccountAsync(this.LinkedAccountsId);
                        if (userLinedAccaount == null)
                        {
                            Service.SendMessage($"При попытке получить данные связанного аккаунта с базы данных вернулся null, но у юзера проставлен LinkedAccountsId");
                            return;
                        }

                        await userLinedAccaount.AddUserLinkedAccountAsync(this, secondUser);
                        Service.SendMessage($"Аккаунт [{this.PlatformName}]{this.Name} успешно связан с аккаунтом [{secondUser.PlatformName}]{secondUser.Name}");
                        await StreamPlatform.SendMessageHandler($"Аккаунт [{this.PlatformName}]{this.Name} успешно связан с аккаунтом [{secondUser.PlatformName}]{secondUser.Name}", message.PlatformName);

                    }
                    else
                    {
                        Service.SendMessage($"У обоих аккаунтов уже есть разная привязка! у того чей профиль {this.LinkedAccountsId}, у того что выбрали в списке {secondUser.LinkedAccountsId} ");
                        await StreamPlatform.SendMessageHandler($"{message.DisplayName} у обоих аккаунтов уже есть разная привязка.", message.PlatformName);
                    }

                }

                //после всей этой процедуры, запускаем метод который проверит получилось в итоге связать аккаунт?
                //если да то если у нашего базового юзера история спинов рулетки? если есть меняем там UserId на новый LinkedAccountsId

                await ChekUpdateUserIdForSpinResultAsync(this);

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. User.LinkedUser");
            }
        }

        public async Task ChekUpdateUserIdForSpinResultAsync(User user)
        {
            try
            {
                if (String.IsNullOrEmpty(user.LinkedAccountsId))
                {
                    return;
                }

                var userPinResul = await DbSqlite.GetUserRouletteSpinResult(user.UserId);

                if (userPinResul == null) return;

                if (userPinResul.Any(u => u.UserId != user.LinkedAccountsId))
                {
                    await DbSqlite.UpdateUserIForSpinResult(user.UserId, user.LinkedAccountsId);
                }


            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. User.ChekUpdateUserIdForSpinResultAsync");
            }
        }

        public static async Task ChekActualAllDonateFromAllUser()
        {
            await Semaphore.WaitAsync();
            try
            {
                Service.SendMessage("Начинаю проверку донатов от всех пользователей!");
                foreach (var user in Users)
                {

                    var totalDonateAmount = DonationAlerts.AllDonations
                        .Where(d => d.Username == user.Name)
                        .ToList()
                        .Sum(d => d.Amount);

                    if(user.Name == "ZigTheHedge")
                    {

                    }

                    if (user.TotalDonateAllTime >= totalDonateAmount) continue;


                    user.TotalDonateAllTime = Convert.ToInt32(totalDonateAmount);
                    await DbSqlite.UpdateUserTotalDonateAllTimeAsync(user);
                }

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе User.ChekActualAllDonateFromAllUser");

            }
            finally
            {
                Semaphore.Release();
            }



        }

        public static double GetRankRate(UserRanks rank)
        {
            if (!RankRates.TryGetValue(rank, out var rate))
            {
                throw new KeyNotFoundException($"Коэффициент для ранга '{rank}' не найден");
            }

            return rate;
        }

        public async Task ChekReNameUserAync(StreamMessage message)
        {
            try
            {
                if (Name == message.DisplayName)
                {

                    return;
                }

                Name = message.DisplayName;
                await DbSqlite.EditUserNameAsync(UserId, Name);
                
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе User.ChekReNameUserAync");
            }
        }

        public async Task ChekUpdateAvatarAsync(StreamMessage message)
        {
            try
            {
                if (Avatar == message.ProfileImageUrl)
                {

                    return;
                }

                Avatar = message.ProfileImageUrl;
                await DbSqlite.EditUserAvatarAsync(UserId, Avatar);

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе User.ChekUpdateAvatarAsync");
            }
        }

        public static async Task ChekUserFirstMessage(StreamMessage message, User user)
        {
            //метод получает id пользователя с любого стрима в параметрах
            //целью метода является проверка, текущий пользователь написал первое сообщение на стриме? или уже ранее что то писал
            //если это первое сообщение, то добавить его в список ListUsersThisStream, если не первое - ничего не делать

            try
            {
                if (await UserThisStream.ChekContainsUser(message.ChannelId))
                    return;
                
                await UserThisStream.AddUserOnlineList(message);
                await Server.SendMessage(message,"chinchin");
                ChinChinSound chinChin = new ChinChinSound();
                await chinChin.RunSound();
                

                /*if(user.IsVip || user.IsSub )
                {
                    TimeZoneInfo moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
                    DateTimeOffset moscowTime = TimeZoneInfo.ConvertTime(DateTime.Parse(message.PublishedAt), moscowTimeZone);
                    DateTime dateTime = moscowTime.DateTime;

                    if (MyStream.StartedTime < dateTime)
                    {
                        // юзер из списка вип, первый раз написал сообщение на стриме, добавляем приветствие 
                        string[] friendlyGreetings =
                        {
                            "Добро пожаловать дорогой! усаживайся поудобнее, бери вкусняшки и приятного просмотра, тебе тут рады",
                            "Приветик, дорогой друг! Заходи, расслабься, угощайся вкусняшками и готовься к увлекательному просмотру. Очень рады тебя видеть здесь :)",
                            "С возвращением! Найди самое уютное местечко, окружи себя любимыми лакомствами и наслаждайся моментом. Твоё присутствие освещает всё вокруг!",
                            "Эй, прекрасный! Добро пожаловать назад! Чувствуй себя как дома, хватай чего-нибудь вкусненького и погрузись в атмосферу радости. Ты знаешь, мы всегда рады тебе :)",
                            "Привет, уникальный! Твоё любимое место уже ждёт, а угощения только самые изысканные. Позволь себе расслабиться и насладиться каждой минутой здесь.",
                            "Здорово увидеть тебя, драгоценный гость! Ты как всегда вовремя. Устраивайся поудобнее, выбирай из лучших угощений и дай волю наслаждению.",
                            "С возвращением, замечательный! Скучали по тебе! Подготовься к прекрасному вечеру, окружи себя вкусняшками и настройся на отличный просмотр.",
                            "Привет, дорогой! Давай сделаем этот вечер незабываемым. Хватай свои любимые угощения, устройся поудобнее и расслабься. Рады видеть тебя снова!",
                            "Приветствую тебя! Мы подготовили для тебя место, где можно отдохнуть душой. Выбирай лучшие угощения и наслаждайся каждой минуткой здесь.",
                            "Здравствуй, дорогой! Приготовили для тебя самые уютные уголки и выбрали изысканные вкусняшки. Пусть этот просмотр будет для тебя настоящим наслаждением.",
                            "Добро пожаловать, друг мой! Здесь ты всегда найдешь тепло, комфорт и радость. Выбери свои любимые лакомства, расслабься как дома и погрузись в атмосферу нашего вечера.",
                            "Эй, лучший из лучших! Как здорово, что ты с нами сегодня. Находи своё любимое местечко, захвати пару вкусняшек и погрузись в атмосферу уюта. Ты – звезда этого вечера!",
                            "О, вот и ты! Мы так рады видеть тебя снова. Подбери себе что-нибудь вкусненькое, устроись поудобнее и давай наслаждаться моментом вместе.",
                            "Привет, незаменимый! Твоё специальное место уже ждёт тебя. Подготовили массу угощений, так что выбирай на свой вкус и готовься к захватывающему вечеру.",
                            "Добро пожаловать обратно, герой нашего времени! Ты точно знаешь, как поднять настроение всем вокруг. Захвати свои любимые снеки, и кайфани =)",
                            "Снова вместе, и это прекрасно! Устроись поудобнее, ведь мы подготовили много интересного. Твоя улыбка – лучшее украшение нашего вечера.",
                            "Здравствуй, душа компании! Ты как всегда в самый нужный момент. Забудь о всех заботах, погрузись в мир нашего общения и наслаждения.",
                            "Приятно видеть тебя снова, звезда нашего стрима! Не забудь взять парочку вкусняшек и устроиться поудобнее, ведь мы готовим что-то особенное. !",
                            "Привет, драгоценный друг! Ты всегда знаешь, как поднять настроение. Возьми свои любимые угощения, устройся расслабленно и наслаждайся каждой минутой. ",
                            "Добро пожаловать, сердце нашего стрима! Твоё место уже готово, а угощения ждут тебя. Пусть этот вечер будет полон смеха, радости и незабываемых моментов. ",
                            "Эй, ценный гость! Твоё присутствие освещает всё вокруг. Подготовься к незабываемому вечеру, наполненному теплом и уютом. Твоя улыбка – наша лучшая награда.",
                            "Снова вместе, и это чудо! Угощения уже на столе, а теплое местечко ждёт тебя. Пусть этот вечер станет ярким воспоминанием. Твоя компания – наше вдохновение!",
                            "Приветствую тебя, душа нашего стрима! Готовься к увлекательному вечеру, ведь мы всё подготовили именно для тебя. Твоё счастье – наш приоритет!",
                            "Здравствуй, важнейший гость! Ты как всегда в самое время. Устроись поудобнее и дай волю своим желаниям. Вместе мы сделаем этот вечер незабываемым!",
                            "Привет, мой дорогой друг! Ты – наша гордость и радость. Захвати что-нибудь вкусненькое, расслабься и наслаждайся прекрасным вечером.",
                            "Добро пожаловать обратно, искра нашего вечера! Твоё настроение поднимает всех вокруг. Устроись поудобнее, хватай лучшие угощения и готовься к захватывающему просмотру.!",
                            "С тобой каждый вечер особенный, дорогой друг! Устроись уютно, выбери свои любимые вкусняшки и пусть этот стрим принесет массу веселья и радости.",
                            "Эй, радость нашего стрима! Твоё возвращение – настоящий праздник. Угощения уже готовы, место теплое – всё для тебя.",
                            "Привет, замечательный! Ты знаешь, как внести в наш стрим особенную атмосферу. Угощайся, устраивайся поудобнее и позволь себе расслабиться.",
                            "Добро пожаловать, самый ожидаемый гость! Мы всегда ждём тебя с нетерпением. Возьми что-нибудь вкусненькое, устройся как дома и давай наслаждаться каждой минутой вместе.",
                            "Эй, наш дорогой! Твоё место здесь, в кругу друзей. Угощения на столе уже ждут тебя. Пусть этот вечер будет полон ярких эмоций и незабываемых моментов."
                        };

                        //string greetings = friendlyGreetings[Random.Shared.Next(friendlyGreetings.Length)];
                        //await StreamPlatform.SendMessageHandler($"@{user.Name}, {greetings}", message.PlatformName);

                    }
                }*/

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе User.ChekUserFirstMessage");
            }
        }
        public static async Task ChekNewUserAsync(StreamMessage message)
        {
            //метод проверяет есть ли текущий пользователь в списке/базе? если нет то добавляем и загружаем в базу
            
            try
            {
                var user = await GetUserAsync(message.ChannelId);

                if (user != null) // такой юзер есть, проверяем не нужно ли изменить ник и делаем проверку на первое сообщение, выходим из метода
                {
                    if(!user.IsOnline)
                        user.IsOnline = true;

                    if(message.IsChatModerator)
                        user.IsModerator = true;

                   
                    
                    user.PlatformName = message.PlatformName;
                    user.PlatformUrl = message.PlatformUrl;
                    user.LastLogin = DateTime.Parse(message.PublishedAt).ToString("g");
                    user.Messages.Insert(0,DateTime.Parse(message.PublishedAt).ToString("g") + " " +message.MessageText.Trim());
                    await DbSqlite.AddUserMessagesAsync(user.UserId, DateTime.Parse(message.PublishedAt).ToString("g") + " " + message.MessageText.Trim(), user.Name);

                    await user.ChekReNameUserAync(message);
                    await user.ChekUpdateAvatarAsync(message);
                    await ChekUserFirstMessage(message, user);
                    await user.AddUserScoreAsync(await GetScoreForMessage(message.MessageText),"message");
                    return;
                }
                else //новый юзер, создаем и добавляем в список
                {
                    user = new User()
                    {
                        Id = await User.GetUserListCountAsync() + 1,
                        Avatar = message.ProfileImageUrl,
                        UserId = message.ChannelId,
                        Name = message.DisplayName,
                        IsModerator = message.IsChatModerator,
                        IsBan = false,
                        IsOwner = message.IsChatOwner,
                        IsSub = message.IsVipUser,
                        IsVip = message.IsVipUser,
                        Karma = 0,
                        Score = await GetScoreForMessage(message.MessageText),
                        IsOnline = true,
                        PlatformUrl = message.PlatformUrl,
                        PlatformName = message.PlatformName,
                        LastLogin = DateTime.Parse(message.PublishedAt).ToString("g"),
                        Messages = new List<string> { DateTime.Parse(message.PublishedAt).ToString("g") + " " + message.MessageText.Trim() },
                        LinkedAccountsId = "",
                        Gender = "М"
                    };

                    if (message.IsChatModerator)
                        user.IsModerator = true;

                    await user.AddUserList(user, message.PlatformName);
                    await DbSqlite.AddUserMessagesAsync(user.UserId, DateTime.Parse(message.PublishedAt).ToString("g") + " " + message.MessageText.Trim(), user.Name);
                    await ChekUserFirstMessage(message, user);

                }

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе User.ChekNewUser");

            }
            
        }

        public static async Task<int> GetScoreForMessage(string message)
        {
            int result = 0;
            try
            {
                int length = message.Length;
                if (message == null)
                    return await Task.FromResult(result);

                if(!Regex.IsMatch(message, @"^[a-zA-Az-яА-Я]") && length < 10)
                    return await Task.FromResult(result);


                if (length >= 10)
                {
                    result = length / 10 * 2;
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе User.GetScoreForMessage");
                return await Task.FromResult(result);
            }

            return await Task.FromResult(result);

        }

        public async Task AddUserListInDb(User user, string platform)
        {
            if (user == null)
                return;

            await Semaphore.WaitAsync();
            try
            {
                Users.Add(user);
                Semaphore.Release();
                /*await System.Windows.Application.Current.Dispatcher.BeginInvoke(() => {
                    MainContextViewModel.Users.Add(new UserViewModel(user));
                });*/
                MainContextViewModel.Users.Add(new UserViewModel(user));

            }
            catch (Exception ex)
            {

                Semaphore.Release();
            }
            
        }

        public static async Task<User> GetUserMaxSupportThisStream(User user)
        {
            if (user == null)
                return null;

            await Semaphore.WaitAsync();
            try
            {
                bool exist = Users.Any(u => u.UserId == user.UserId);
                if(!exist)
                {
                    return null;
                }

                var userMaxSupportThisStream = Users.MaxBy(u => u.TotalDonateThisStream);
                return userMaxSupportThisStream;
            }
            finally
            {
                Semaphore.Release();
            }
        }


        public async Task AddUserList(User user, string platform)
        {
            if (user == null)
                return;

            await Semaphore.WaitAsync();
            try
            {
                Users.Add(user);
                await DbSqlite.AddUserAsync(user, platform);
            }
            finally
            {

                Semaphore.Release();
            }
        }

        public async Task AddDateSub(string dateSub)
        {
            
            await Semaphore.WaitAsync();
            try
            {
                DateSub = dateSub;
                await DbSqlite.AddUserDateSubAsync(this);
            }
            finally
            {

                Semaphore.Release();
            }
        }


        public async Task AddUserScoreAsync(int amount, string type)
        {
            //в type нужно передавать тип операции из за которой мы увеличиваем кол-во баллов
            //вариации type: donation,message,system,music
           
            try
            {
                if (amount <= 0 )
                {
                    
                    return;
                }

                await Semaphore.WaitAsync();

                var rankRate = GetRankRate(this.GetRank());

                if (type == "donation" || type == "music")
                {
                    TotalDonateAllTime += amount;
                    TotalDonateThisStream += amount;

                    if(type == "music")
                    {
                        MusicDonateCount++;
                    }
                }

                if(string.IsNullOrEmpty(LinkedAccountsId))
                {
                    //аккаунт не залинкован
                    Score += Convert.ToInt32(Math.Round(amount * rankRate));
                    await DbSqlite.EditUserScoreInDonationsAsync(UserId, Score, TotalDonateAllTime, TotalDonateThisStream, MusicDonateCount);
                }

                Semaphore.Release();

                if(!string.IsNullOrEmpty(LinkedAccountsId))
                {
                    //у юзера есть линк на другие аккаунты, значит нужно прибавить баллы в залинкованный аккаунт

                    //далее присвоить значение баллов залинкованного аккаунта всем связным аккаунтам, в том числе текущему.

                    var linkedAccaunt = await DbSqlite.GetUserLinkedAccountAsync(LinkedAccountsId);
                    if(linkedAccaunt != null) 
                    {
                        linkedAccaunt.Score += Convert.ToInt32(Math.Round(amount * rankRate));
                        await DbSqlite.UpdateUserLinkedAccountAsync(linkedAccaunt);
                        AddUserScoreForLinkedAccount(linkedAccaunt, TotalDonateAllTime, TotalDonateThisStream, MusicDonateCount);
                       
                    }
                }


                
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе AddUserScoreAsync");
                Semaphore.Release();
            }
            
        }

        public static async void AddUserScoreForLinkedAccount(UserLinkedAccount linkedAccaunt, int totalDonate, int donateThisStream, int musicDonateCount)
        {
            
            try
            {
                
                if (linkedAccaunt.LinkedUsersId.Count > 0)
                {
                    foreach (var item in linkedAccaunt.LinkedUsersId)
                    {

                        //у всех залинкованных юзеров обновляем поля Score, в итоге у всех будет один баланс.
                        var user = await GetUserAsync(item);
                        if (user == null) { continue; }
                        await Semaphore.WaitAsync();
                        user.Score = linkedAccaunt.Score;
                        if(totalDonate > 0)
                        {
                            user.TotalDonateAllTime = totalDonate;
                            user.TotalDonateThisStream = donateThisStream;
                            user.MusicDonateCount = musicDonateCount;
                            await DbSqlite.EditUserScoreInDonationsAsync(user.UserId, user.Score, user.TotalDonateAllTime, user.TotalDonateThisStream, user.MusicDonateCount);

                        }
                        await DbSqlite.EditUserScoreAsync(user.UserId, user.Score);
                        Semaphore.Release();
                    }
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе AddUserScoreForLinkedAccount");

            }

        }

        public async Task SubtractUserScoreAsync(int amount)
        {
           
            try
            {
                if (amount <= 0)
                {
                    return;
                }

                await Semaphore.WaitAsync();

                if (string.IsNullOrEmpty(LinkedAccountsId))
                {
                    //аккаунт не залинкован
                    Score -= amount;
                    await DbSqlite.EditUserScoreInDonationsAsync(UserId, Score);
                }

                Semaphore.Release();

                if (!string.IsNullOrEmpty(LinkedAccountsId))
                {
                    //у юзера есть линк на другие аккаунты, значит нужно прибавить баллы в залинкованный аккаунт

                    //далее присвоить значение баллов залинкованного аккаунта всем связным аккаунтам, в том числе текущему.

                    var linkedAccaunt = await DbSqlite.GetUserLinkedAccountAsync(LinkedAccountsId);
                    if (linkedAccaunt != null)
                    {
                        linkedAccaunt.Score -= amount;
                        await DbSqlite.UpdateUserLinkedAccountAsync(linkedAccaunt);
                        SubtractUserScoreForLinkedAccount(linkedAccaunt);

                    }
                }



               
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе SubtractUserScoreAsync");

            }
            finally
            {

               
            }

            await DbSqlite.EditUserScoreInDonationsAsync(UserId, Score);

        }

        async void SubtractUserScoreForLinkedAccount(UserLinkedAccount linkedAccaunt)
        {
            try
            {
                if (linkedAccaunt.LinkedUsersId.Count > 0)
                {
                    foreach (var item in linkedAccaunt.LinkedUsersId)
                    {
                        //у всех залинкованных юзеров обновляем поля Score, в итоге у всех будет один баланс.

                        var user = await GetUserAsync(item);
                        if (user == null) { continue; }
                        await Semaphore.WaitAsync();
                        user.Score = linkedAccaunt.Score;
                        await DbSqlite.EditUserScoreAsync(user.UserId, user.Score);
                        Semaphore.Release();
                    }
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе SubtractUserScoreForLinkedAccount");

            }
        }



        public async Task EditUserScoreAsync(int amount)
        {
            await Semaphore.WaitAsync();
            try
            {
                
                Score = amount;
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе EditUserScoreAsync");

            }
            finally
            {

                Semaphore.Release();
            }

            await DbSqlite.EditUserScoreInDonationsAsync(UserId, Score);

        }

        public async Task EditAlternativeNameAsync (string name)
        {
            await Semaphore.WaitAsync();
            try
            {
               AlternativeName = name;
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе User.EditAlternativeName");

            }
            finally
            {

                Semaphore.Release();
            }

            await DbSqlite.EditUserAlternativeNameAsync(UserId, AlternativeName);

        }

        public static async Task<User?> GetUserInNameAsync(string name)
        {
            //данный метод вызывается при донате, мы берем ник из доната и пытаемся найти такого же пользователя среди нашего списка
            //если такой 1 - возвращаем этого пользователя, если больше 1-го то возвращаем null 

            //UPDT 03022026 - делаем проверку ников с тех платформ которые сейчас онлай.

            await Semaphore.WaitAsync();
            var user = new User();
            user = null;
            try
            {
                if(Users.Any(u => u.Name.ToLower().Trim() == name.ToLower().Trim())) 
                {

                    // Получаем имена платформ из списка StreamPlatform.StreamPlatforms
                    var platformNames = StreamPlatform.StreamPlatforms.Select(p => p.PlatformName.ToLower()).ToHashSet(); // Используем HashSet для быстрого поиска

                    // Фильтруем пользователей сначала по имени, потом проверяем принадлежность платформы
                    var matchingUsers = Users
                        .Where(u =>
                               u.Name.ToLower().Trim() == name.ToLower().Trim()
                            && platformNames.Contains(u.PlatformName.ToLower()))
                        .ToList();


                    //var matchingUsers = Users.Where(u => u.Name.ToLower().Trim() == name.ToLower().Trim()).ToList();




                    if (matchingUsers.Count == 1)
                    {
                        user = matchingUsers.FirstOrDefault();
                    }
                    else
                    {
                        //пользователей с таким же ником больше 1-го в базе среди текущих запузенных стрим платформ
                        //проверяем среди тех кто у нас в базе с таким ником, все эти пользователи залинкованы ?
                        //если да то начисляем любому из них баллы, 
                        //если средит тех у кого такой ник есть и залинкованные и не залинкованные, возвращаем null, и начисляем за донат вручную


                        // Проверяем, есть ли среди пользователей с одинаковым именем те, кто не залинкован
                        bool allLinked = matchingUsers.All(u => !string.IsNullOrEmpty(u.LinkedAccountsId));

                        if (allLinked)
                        {
                            // Выбираем первого пользователя для начисления баллов, если все залинкованы
                            // Проверяем, что все LinkedAccountsId совпадают
                            var firstLinkedAccountId = matchingUsers.First().LinkedAccountsId;
                            bool allHaveSameLinkedAccountId = matchingUsers.All(u => u.LinkedAccountsId == firstLinkedAccountId);

                            if (allHaveSameLinkedAccountId)
                            {
                                // Все пользователи залинкованы между собой
                                // берем 1-го пользователя и возвращаем его
                                user = matchingUsers.First();
                            }
                            else
                            {
                              

                                // Среди пользователей есть как залинкованные, так и не залинкованные
                                return null; // Начисляем баллы вручную
                            }
                        }
                        else
                        {
                            // Среди пользователей есть как залинкованные, так и не залинкованные
                            string msgNeedLink = string.Empty;

                            foreach (var account in matchingUsers)
                            {
                                msgNeedLink += $"[{account.PlatformName.ToLower()}]" + account.Name + ", ";
                            }

                            string msg = $"Получена поддержка, с ником {name}, в базе данных есть не связанные аккаунты с таким ником, не могу начислить баллы, свяжите аккаунты: {msgNeedLink.Trim().TrimEnd(',')}";

                            await StreamPlatform.SendMessageToAllPlatforms(msg, "all");

                            return null; // Начисляем баллы вручную
                        }
                    }
                }
                else
                {

                }
                
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе User.GetUserInNameAsync");
            }
            finally { Semaphore.Release(); }


            return user;
        }

        public async Task<(VintageStoryTitle vintageStoryTitle, string msg)> GetUserTitlesInVintageStoryWhisMonsterName(string monsterName)
        {
            VintageStoryTitle vintageStoryTitle = null;
            string msg = string.Empty;
            try
            {

                var userSpinResults = await DbSqlite.GetUserRouletteSpinResult(this.LinkedAccountsId == string.Empty ? this.UserId : this.LinkedAccountsId);
                if (userSpinResults == null)
                {
                    return (vintageStoryTitle, $"@{this.Name} Вы еще не крутили рулетку");
                }

                var currectMonster = userSpinResults.FirstOrDefault(m => m.MonsterName == monsterName);
                if(currectMonster == null)
                {
                    return (vintageStoryTitle, $"@{this.Name} Вы еще не выкручивали из рулетки монстра {monsterName}");
                }

                //получаем titelevel чтобы по нему узнать титул и бонус
                int titleLevel = (int)Math.Floor((double)currectMonster.MonsterSpinCount / 10);
                var title = await DbSqlite.GetVintageStoryTitleAsync(titleLevel, currectMonster.MonsterName);
                if (title == null)
                {
                    return (vintageStoryTitle, $"@{this.Name} Не смог найти подходящий титул");
                }

                if (currectMonster.MonsterSpinCount < 10 )
                {
                    msg = $"@{this.Name} Ближайший возможный титул с монстром {monsterName}: {title.TitleName}, бонус спавн: x{title.BonusSpawn}, осталось спинов: {10 - currectMonster.MonsterSpinCount}";
                }
                else
                {
                    msg = $"@{this.Name} Ваш титул: {title.TitleName}, бонус к спавну: x{title.BonusSpawn} коллвичество спинов: {currectMonster.MonsterSpinCount}";
                }

                vintageStoryTitle = title;

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе User.GetUserTitlesInVintageStoryWhisMonsterName");
            }

            return (vintageStoryTitle, msg);



        }

        public async Task<(List<VintageStoryTitle?> vintageStoryTitle, string msg)> GetUserTitlesInVintageStory()
        {
            List<VintageStoryTitle> vintageStoryTitles = null;
            try
            {
                var userSpinResults = await DbSqlite.GetUserRouletteSpinResult(this.LinkedAccountsId == string.Empty? this.UserId : this.LinkedAccountsId);

                if (userSpinResults == null)
                {
                    return (vintageStoryTitles, string.Empty);
                }

                //проверяем есть ли хотя бы 1 монстр которого выкрутили 10 или более раз?
                var sortedSpinList = userSpinResults.Where(s => s.MonsterSpinCount >= 10).ToList();

                if (sortedSpinList.Count == 0)
                {
                    //в данном случае нет ни 1-го монстра который выпал 10 раз, значит и титула не может быть!

                    //проверяем был ли ранее выкручен хоть кто то, если такие есть проверяем ближайшего кондидата с возможным титулом
                    var maxMonsterSpinResult = userSpinResults.Where(s => s.MonsterSpinCount > 0).MaxBy(m => m.MonsterSpinCount);

                    if (maxMonsterSpinResult == null)
                    {
                        //человек ни разу не крутил рулетку, у него ничего нет
                        return (vintageStoryTitles, string.Empty);
                    }
                    else
                    {
                        //получаем titelevel чтобы по нему узнать титул и бонус
                        int titleLevel = (int)Math.Floor((double)maxMonsterSpinResult.MonsterSpinCount / 10);
                        var title = await DbSqlite.GetVintageStoryTitleAsync(titleLevel, maxMonsterSpinResult.MonsterName);
                        //что то уже крутил, сообщаем ближайший возможный титул
                        return (vintageStoryTitles, $"Ближайший возможный титул: {title.TitleName}, нужное кол-во спинов с монстром {title.MonsterName}:  {10 - maxMonsterSpinResult.MonsterSpinCount}");
                    }
                }

                //есть как минимум 1 титул, может больше, выводим все титулы юзера

                vintageStoryTitles = new List<VintageStoryTitle>();

                foreach (var item in sortedSpinList)
                {
                    //получаем titelevel чтобы по нему узнать титул и бонус
                    int titleLevel = (int)Math.Floor((double)item.MonsterSpinCount / 10);
                    var title = await DbSqlite.GetVintageStoryTitleAsync(titleLevel, item.MonsterName);
                    if (title == null) continue;

                    vintageStoryTitles.Add(new VintageStoryTitle()
                    {
                        TitleName = title.TitleName,
                        TitleLevel = title.TitleLevel,
                        MonsterName = title.MonsterName,
                        BonusSpawn = title.BonusSpawn
                    });
                }
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе User.GetUserTitlesInVintageStory");
            }
            

            return (vintageStoryTitles, string.Empty);
        }

        public UserRanks GetNextRank()
        {
            var rank = GetRank();
            var values = Enum.GetValues(typeof(UserRanks)).Cast<UserRanks>().ToArray();
            int index = Array.IndexOf(values, rank);

            if (index == values.Length - 1)
                return rank;

            return values[index + 1];
        }

        public UserRanks GetRank()
        {
            if(TotalDonateAllTime < 1000)
            {
                return UserRanks.Зритель;
            }

            foreach (var rank in Enum.GetValues<UserRanks>())
            {
                if ((int)rank >= TotalDonateAllTime)
                {
                    return rank;
                }
                else if (rank == UserRanks.Шейх && (int)rank < TotalDonateAllTime)
                {
                    return rank;
                }

            }

            throw new ArgumentOutOfRangeException(nameof(TotalDonateAllTime), "Неизвестный уровень поддержки.");
        }

        public static async Task<User?> GetUserAsync(string userId)
        {
            await Semaphore.WaitAsync();
            User user = null;
            try
            {
                bool exist = Users.Any(u => u.UserId == userId);
                if(exist)
                {
                    user = Users.FirstOrDefault(u => u.UserId == userId);
                }
                
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе GetUser");
            }
            finally { Semaphore.Release(); }
            

            return user;
        }

        public static Task<List<User>> GetUserListAsync()
        {
            return Task.FromResult(Users);
        }

        public static async Task<int> GetUserListCountAsync()
        {
            await Semaphore.WaitAsync();
            int count = 0;
            try
            {
                 count = Users.Count();
                return count;
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе GetUserListCountAsync");
                return count;

            }
            finally 
            {
                Semaphore.Release();
            }
            
        }

        public static async Task AddLoadAllMessageAsync(string userId, string message)
        {
            await Semaphore.WaitAsync();
            
            try
            {
                var user = Users.FirstOrDefault(u => u.UserId == userId);
                if(user == null) {
                    
                    return;
                }
                user.Messages.Add(message);
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе User.AddLoadAllMessageAsync");

            }
            finally
            {
                Semaphore.Release();
            }
        }

        public async Task EditScoreAsync(int amount)
        {
            
            try
            {
                if (amount <= 0)
                {
                    return;
                }

                await Semaphore.WaitAsync();
                if (string.IsNullOrEmpty(LinkedAccountsId))
                {
                    //аккаунт не залинкован

                    Score = amount;
                    await DbSqlite.EditUserScoreAsync(UserId, Score);

                }
                Semaphore.Release();

                if (!string.IsNullOrEmpty(LinkedAccountsId))
                {
                    //аккаунт залинкован, значит нужно прибавить баллы в залинкованный аккаунт
                    //далее присвоить значение баллов залинкованного аккаунта всем связным аккаунтам, в том числе текущему.

                    var linkedAccaunt = await DbSqlite.GetUserLinkedAccountAsync(LinkedAccountsId);
                    if (linkedAccaunt != null)
                    {
                        linkedAccaunt.Score = amount;

                        EditUserScoreForLinkedAccount(linkedAccaunt);
                        return;
                    }
                }

                
            }
            catch (Exception ex)
            {
                Semaphore.Release();
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе EditScoreAsync");

            }
        }

        async void EditUserScoreForLinkedAccount(UserLinkedAccount linkedAccaunt)
        {
            try
            {
                await DbSqlite.UpdateUserLinkedAccountAsync(linkedAccaunt);


                if (linkedAccaunt.LinkedUsersId.Count > 0)
                {
                    foreach (var item in linkedAccaunt.LinkedUsersId)
                    {

                        //у всех залинкованных юзеров обновляем поля Score, в итоге у всех будет один баланс.
                        var user = await GetUserAsync(item);
                        if(user == null) { continue; }
                        await Semaphore.WaitAsync();
                        user.Score = linkedAccaunt.Score;
                        await DbSqlite.EditUserScoreAsync(user.UserId, user.Score);
                        Semaphore.Release();
                    }
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе EditUserScoreForLinkedAccount");

            }
           
        }

        public static async Task ChekBoostySubAsync()
        {
            //TODO: ПЕРЕДЕЛАТЬ ЛОГИКУ, СЛИШКОМ МНОГО ЦИКЛОВ, ЕСЛИ ЕСТЬ user.LinkedAccountsId ПРОЩЕ ПО LinkedAccountsId
            //СДЕЛАТЬ 1 ЗАПРОС И ПОЛУЧИТЬ ВСЕ ID АККАУНТОВ КОТОРЫМ НУЖНО ПРОСТАВИТЬ САБКУ

            await Semaphore.WaitAsync();
            try
            {
                foreach (var user in Users)
                {
                    if(user.IsVip && user.IsSub)
                    { continue; }

                    if(string.IsNullOrEmpty(user.LinkedAccountsId)) //есть привязка
                    { continue; }

                    var accaunt =  await DbSqlite.GetUserLinkedAccountAsync(user.LinkedAccountsId); //получаем привязанный аккаунт
                    if (accaunt == null)
                    { continue;  }

                    foreach (var _id in accaunt.LinkedUsersId) //проходимся по всем привязанным id
                    {
                        if(int.TryParse(_id, out int result)) //у бусти id состоит из цифр
                        {
                            var boostyUser = await BoostyUser.GetBoostyUserAsync(result); //ищем бусти аккаунт
                            if(boostyUser == null)
                            { continue; }

                            if(boostyUser.Price > 0) 
                            {
                                //нашли бусти аккаунт с активной подпиской, теперь нужно всем привязанным к ним юзерам проставить сабку
                                var userList = Users.Where(u => u.LinkedAccountsId == user.LinkedAccountsId).ToList();
                                if(userList.Count > 0)
                                {
                                    foreach (var item in userList)
                                    {
                                        item.IsVip = true;
                                        item.IsSub = true;
                                        //Service.SendMessage($"{item.Name} бусти подписчик");
                                    }
                                }

                                break; 
                            }


                        }
                        else
                        { continue; }
                    }
                }

               

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе User.ChekBoostySubAsync");
                
            }
            finally { Semaphore.Release(); }
        }

        public async Task DeleteBoostyAsync()
        {
            await Semaphore.WaitAsync();
            try
            {
                IsSub = false;
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе User.DeleteBoostyAsync");
            }
            finally { Semaphore.Release(); }
        }

        public async Task EditGenderAsync(string text)
        {
            await Semaphore.WaitAsync();
            try
            {
                Gender = text;
                var userIndex = Users.IndexOf(this);
                var user = Users[userIndex];
                user.Gender = text;
                Users[userIndex] = user;

                if(!string.IsNullOrEmpty(this.LinkedAccountsId))
                {
                    Dictionary<string,int> usersDictionary = new Dictionary<string, int>();
                    var users = Users.Where( u => u.LinkedAccountsId == this.LinkedAccountsId ).ToList();
                    foreach (var item in users)
                    {
                        if(!usersDictionary.ContainsKey(item.UserId))
                        {
                            usersDictionary.Add(item.UserId, Users.IndexOf(item));
                        }
                    }

                    foreach (var item in usersDictionary) 
                    {
                        var _user = Users[item.Value];
                        _user.Gender = text;
                        Users[item.Value] = _user;
                    }

                }


                await DbSqlite.EditUserGenderAsync(this);

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе User.EditGenderAsync");
            }
            finally { Semaphore.Release(); }
        }

        public async Task EditAdditionalInformationAsync(string text)
        {
            await Semaphore.WaitAsync();
            try
            {
                AdditionalInformation = text;
                await DbSqlite.EditUserAdditionalInformationAsync(this);
            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе User.EditAdditionalInformationAsync");
            }
            finally { Semaphore.Release(); }
        }

    }
}
