using ChatBot_Sharky.Model.CommandsFolder;
using ChatBot_Sharky.Model.StreamPlatformFolder;
using ChatBot_Sharky.Model.UserFolder;
using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace ChatBot_Sharky.Model
{
    public class StreamMessage : MyStream
    {

        public string Id { get; set; }

        public string DisplayName { get; set; }

        public string ProfileImageUrl { get; set; }

        public string ChannelId { get; set; }

        public bool IsChatModerator { get; set; }
        public bool IsSub {get; set;}

        public bool IsChatOwner { get; set; }

        public string MessageText { get; set; }

        public bool ShowThisMessage { get; set; }
        public string PublishedAt { get; set; }

        public bool IsVipUser { get; set; }

        public string ImageModerator { get; set; }

        public string ImageVip { get; set; }

        public bool Dedicated { get; set; }


        public string PlatformUrl { get; set; }


        public string PlatformName { get; set; }

        public string VkPlaySubAvatar { get; set; }
        public bool IsVkPlaySUb { get; set; }

        static HashSet<string> russianWords { get; set; }
        static Dictionary<char, char> engToRusMap { get;set;}
        static Dictionary<char, char> rusToEngMap { get; set; }
        public static Dictionary<string, string> Emotes { get; set; } = new Dictionary<string, string>();
        private static List<StreamMessage> streamMessages = new List<StreamMessage>();
        private static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);

        public StreamMessage()
        {

        }
        public StreamMessage(string id, string displayName, string profileImageUrl, string channelId, bool isChatModerator, bool isChatOwner, string messageText,
            bool showTihsMessage, string publishedAt, bool isVipUser, string imageModerator, string imageVip, bool dedicated, string platformUrl, string platformName, bool isSub)
        {
            Id = id;
            DisplayName = displayName;
            ProfileImageUrl = profileImageUrl;
            ChannelId = channelId;
            IsChatModerator = isChatModerator;
            IsChatOwner = isChatOwner;
            MessageText = messageText;
            ShowThisMessage = showTihsMessage;
            PublishedAt = publishedAt;
            IsVipUser = isVipUser;
            ImageModerator = imageModerator;
            ImageVip = imageVip;
            Dedicated = dedicated;
            PlatformUrl = platformUrl;
            PlatformName = platformName;
            IsSub = isSub;

        }


         public static async Task<StreamMessage>? GetStreamMessage(string userName, string msg)
        {
            StreamMessage streamMessage = null;
            await Semaphore.WaitAsync();
            try
            {
                bool exist = streamMessages.Any(m => m.DisplayName == userName && m.MessageText == msg);
                if (!exist)
                    return await Task.FromResult(streamMessage);

                streamMessage = streamMessages.FirstOrDefault(m => m.DisplayName == userName && m.MessageText == msg);
                return await Task.FromResult(streamMessage);

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе StreamMessage.GetStreamMessage");
                return await Task.FromResult(streamMessage);

            }
            finally { Semaphore.Release(); }
        }
        public static async Task<bool> ChekNewMessageAsync(string id)
        {
            bool result = false;
            await Semaphore.WaitAsync();
            try
            {
                result = streamMessages.Any(m => m.Id == id);
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе StreamMessage.ChekNewMessageAsync");
            }
            finally { Semaphore.Release(); }
            
            return await Task.FromResult(result);
        }

        public static async Task AddStreamMessageAsync(string id, string displayName, string profileImageUrl, string channelId, bool IsChatModerator, bool isChatOwner, string messageText,
            bool showTihsMessage, DateTime? time, bool isVipUser, string imageModerator, string imageVip, bool dedicated, string platformUrl, string platformName, string[] badges, bool isSub)
        {
            await Semaphore.WaitAsync();
            try
            {
                //if (displayName == "Bot_Sharky" || displayName == "Bot Sharky" || displayName.ToLower() == "infantryman" || displayName.ToLower() == "infantrymovie")
                bool isBot = false;
                if (displayName == "Bot_Sharky" || displayName == "SharkyBot" || displayName == "Bot Sharky" || displayName.ToLower() == "infantryman")
                {
                    isBot = true;
                }

                // Получить информацию о часовом поясе Москвы
                TimeZoneInfo moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");

                // Конвертировать в московское время
                DateTimeOffset moscowTime = TimeZoneInfo.ConvertTime(DateTime.Parse(time.ToString()), moscowTimeZone);

                DateTime dateTime = moscowTime.DateTime;

                var streamMessage = new StreamMessage(id, displayName, profileImageUrl, channelId, IsChatModerator, isChatOwner, messageText, showTihsMessage, dateTime.ToString("t"),
                        isVipUser, imageModerator, imageVip, dedicated, platformUrl, platformName, isSub);

                streamMessages.Add(streamMessage);

                string nickColor = "#00ff94";
                string msgColor = "#ffffff";
                if (isVipUser || isChatOwner)
                {
                    nickColor = "#ffc300";
                }

               
                await User.ChekNewUserAsync(streamMessage);

                await MainContextViewModel.AddStreamMessageViewModelAsync(streamMessage, nickColor, msgColor, dedicated, badges);

                HtmlStreamMessage htmlNewMsg = new HtmlStreamMessage
                {
                    Id = streamMessage.Id,
                    StreamPlatformAvatar = platformName,
                    ModeratorAvatar = imageModerator,
                    VipAvatar = imageVip,
                    UserAvatar = profileImageUrl,
                    UserName = displayName.Trim(),
                    UserMessage = messageText.Trim(),
                    StreamPlatform = platformUrl,
                    Emotes = StreamMessage.Emotes,
                    VkEmotes = VkPlayLive.Emotes,
                    YouTubeEmotes = YouTube.youtubeEmojis,
                    GoodGameEmotes = GoodGame.Emotes,
                    TwitchEmotes = Twitch.Emotes,
                    IsModerator = IsChatModerator,
                    IsOwner = isChatOwner,
                    IsVip = isVipUser,
                    PlatformName = platformName,
                };

                

                if (isBot) return;

                if (MyStream.StartedTime < dateTime)
                {

                    await BaseCommand.HandleMEssage(streamMessage);
                    switch (StreamGame.Name.ToLower())
                    {

                        case "warface":

                            break;

                        case "minecraft":
                            MinecraftCommand.ChekerMinecraftCommand(streamMessage.MessageText.Trim(), streamMessage.ChannelId, streamMessage.PlatformName);
                            break;

                        case "vintagestory":
                            VintageStoryCommand.ChekerVintageStoryCommand(streamMessage.MessageText.Trim(), streamMessage.ChannelId, streamMessage.PlatformName);
                            break;

                        default:
                            break;
                    }

                    await Server.SendMessage(htmlNewMsg, "new_message");
                    
                    await CheckingLayout(streamMessage);
                }
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе StreamMessage.AddStreamMessageAsync");
            }
            finally { Semaphore.Release(); }  
        }

        static async Task CheckingLayout(StreamMessage message)
        {
            // Проверка, на каком языке сообщение
            try
            {
                if (message.DisplayName.Contains("ms_yada_kristo")) return;

                if (IsRussian(message.MessageText.ToLower())) return;

                string translated = TranslateToRussian(message.MessageText, engToRusMap);
                if (ContainsRussianWords(translated, 0.4))
                {
                    string msg = $"@{message.DisplayName} возможно ты имел в виду: {translated}";
                    await StreamPlatform.SendMessageHandler(msg, message.PlatformName);
                    Service.SendMessage($"Пользователь {message.DisplayName} опечатался, возможно имел в виду: {translated}");
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Ошибка {ex.Message} в методе StreamMessage.CheckingLayout");
                Service.AddCrashlog(ex);
            }
        }

        // Функция проверки, состоит ли текст из русских букв
        static bool IsRussian(string text)
        {
            return text.Any(c => (c >= 'а' && c <= 'я') || c == 'ё');


        }

        // Функция перевода текста с английской раскладки на русскую
        static string TranslateToRussian(string text, Dictionary<char, char> engToRusMap)
        {
            char[] translated = text.Select(c => engToRusMap.ContainsKey(c) ? engToRusMap[c] : c).ToArray();
            return new string(translated);
        }

        static string TranslateToEn(string text)
        {
            char[] translated = text.Select(c => rusToEngMap.ContainsKey(c) ? rusToEngMap[c] : c).ToArray();
            return new string(translated);
        }


        static bool ContainsRussianWords(string text, double thresholdPercentage)
        {
            //метод проверяет есть ли русские слова в тексте? в каком % соотношении? если больше или равен значение в thresholdPercentage вернет true
            // так же вернет список с теми словами которые не смог перевести на русский и то что смог перевести

            var words = text.Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries);
            int totalWordsCount = words.Length;
            int russianWordsCount = words.Count(word => russianWords.Contains(word));

            double percentageOfRussianWords = (double)russianWordsCount / totalWordsCount;
            return percentageOfRussianWords >= thresholdPercentage;
        }

        public static async Task LoadRussianDictionaryAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Service.SendMessage("Файл словаря не найден: " + filePath);
                return;
            }

            // Карта перевода английских символов в русскую раскладку
            engToRusMap = new Dictionary<char, char>
            {
                {'q', 'й'}, {'w', 'ц'}, {'e', 'у'}, {'r', 'к'}, {'t', 'е'}, {'y', 'н'}, {'u', 'г'}, {'i', 'ш'}, {'o', 'щ'}, {'p', 'з'},
                {'[', 'х'}, {']', 'ъ'}, {'a', 'ф'}, {'s', 'ы'}, {'d', 'в'}, {'f', 'а'}, {'g', 'п'}, {'h', 'р'}, {'j', 'о'}, {'k', 'л'},
                {'l', 'д'}, {';', 'ж'}, {'\'', 'э'}, {'z', 'я'}, {'x', 'ч'}, {'c', 'с'}, {'v', 'м'}, {'b', 'и'}, {'n', 'т'}, {'m', 'ь'},
                {',', 'б'}, {'.', 'ю'}, {'/', '.'}, 
            };

            rusToEngMap = new Dictionary<char, char>
            {
                {'й', 'q'}, {'ц', 'w'}, {'у', 'e'}, {'к', 'r'}, {'е', 't'}, {'н', 'y'}, {'г', 'u'}, {'ш', 'i'}, {'щ', 'o'}, {'з', 'p'},
                {'х', '['}, {'ъ', ']'}, {'ф', 'a'}, {'ы', 's'}, {'в', 'd'}, {'а', 'f'}, {'п', 'g'}, {'р', 'h'}, {'о', 'j'}, {'л', 'k'},
                {'д', 'l'}, {'ж', ';'}, {'э', '\''}, {'я', 'z'}, {'ч', 'x'}, {'с', 'c'}, {'м', 'v'}, {'и', 'b'}, {'т', 'n'}, {'ь', 'm'},
                {'б', ','}, {'ю', '.'}, {'.', '/'},
            };

            russianWords = new HashSet<string>(await File.ReadAllLinesAsync(filePath));
            Service.SendMessage("Словарь загружен");
        }


    }
}

