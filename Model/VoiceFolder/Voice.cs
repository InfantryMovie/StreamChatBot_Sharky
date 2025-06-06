using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Speech.Synthesis;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Interop;
using ChatBot_Sharky.Model.SoundFolder;
using System.IO;
using NAudio.Wave;
using System.Threading;
using Newtonsoft.Json.Linq;
using Google.Apis.Auth.OAuth2.Responses;
using System.Security.Cryptography;
using Jose;
using ChatBot_Sharky.Model.UserFolder;
using Microsoft.CodeAnalysis.CSharp.Syntax;


namespace ChatBot_Sharky.Model.VoiceFolder
{
    public class Voice
    {
        /*
         *  Класс Voice управляет голосом бота !
         *  Булевое поле WorkStatus показывает работает ли озвучка сейчас
         *  Список  VoiceQueue содержит объекты класса VoiceHelper, в котором есть 2 поле Message в котором храм сообщение на озвучку
         *  и булевый Voised благодаря которому можно определить, было ли озвучено сообщение
         *  
         *  Чтобы бот озвучил текст нужно использовать метод VoiceRunAsync(string msg) который в параметре ожидает ваше сообщение для озвучки.
         * 
         */
        static string IAMToken { get; set; }
        static object Block = new object();
        public static bool WorkStatus { get; set; }
        protected static List<VoiceHelper> VoiceQueue = new List<VoiceHelper>();
        static SemaphoreSlim Semaphore { get; set; } = new SemaphoreSlim(1,1);
        public static string _voiceName { get; set; } = string.Empty;

        static MediaPlayerQueue mediaPlayerQueue { get; set; } = new MediaPlayerQueue();


        static string ReplaceNonAlphanumeric(string input)
        {
            
            string pattern = @"[^a-zA-Zа-яА-ЯёЁ0-9\s.,]";
            string replacement = "";
            return Regex.Replace(input, pattern, replacement);
        }


        public async static Task<bool> ChekVoiceNeded()
        {
            bool result = false;
            try
            {
                await Task.Run(() =>
                {
                    lock (Block)
                    {
                        result = VoiceQueue.Any(v => v.Voiced == false);
                    }
                });
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message}. В методе ChekVoiceNeded");
            }

            return await Task.FromResult(result);
        }

        public async static Task<VoiceHelper> GetNonVoiced()
        {
            var voice = new VoiceHelper();
            try
            {
                await Task.Run(() =>
                {
                    lock (Block)
                    {
                        voice = VoiceQueue.FirstOrDefault(v => v.Voiced == false);
                    }
                });
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message}. В методе GetNonVoiced");
            }

            return await Task.FromResult(voice);
        }


        public static async Task<bool> YandexTtsAsync(string msg, string gender)
        {
            bool result = false;
            try
            {
                //Service.SendMessage("Отправляю запрос в YandexTTs");
                // "ermil_with_tuning", "sasha", "tanya", "levitan", "smoky", "oksana", "zhenya", "tatyana_abramova", "nastya", "omazh", "ermilov", "alyss", "zombie"
                string speaker = "";
                if (gender == "М") speaker = "ermil_with_tuning";
                else speaker = "oksana";
                
                if(gender == "") speaker = "ermil_with_tuning";

                HttpClient http = new HttpClient();
                string Url = "http://tts.voicetech.yandex.net/tts";
                http.Timeout = TimeSpan.FromSeconds(5);
                FormUrlEncodedContent formFields = new FormUrlEncodedContent(
                    new Dictionary<string, string>()
                    {
                    { "format", "mp3" },
                    { "lang", "ru_RU" },
                    { "speed", "1.0" },
                    { "emotion", "neutral" },
                    { "robot", "1" },
                    { "speaker", speaker },
                    { "text", msg }
                    }
                    );
                Stopwatch stopwatch = Stopwatch.StartNew();
                var response = http.PostAsync(Url, formFields).Result;
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    stopwatch.Stop();
                    //Service.SendMessage($"Получен ответ от YandexTTS, за {stopwatch.Elapsed.TotalSeconds} секунд");
                    var audioContent = await response.Content.ReadAsByteArrayAsync();

                    string fileName = $"./Tts/output_{DateTime.Now:yyyyMMddHHmmssffff}.mp3";

                    System.IO.File.WriteAllBytes(fileName, audioContent);
                    //Service.SendMessage("Создали файл озвучки от ЯндексТТС");
                    mediaPlayerQueue.AddTrack(fileName);
                    //await SoundQueue.RunBasicSound(fileName);

                    result = true;
                    Console.WriteLine("_______________________________________________________________________________");
                }
                else
                {
                    result = false;
                    Console.WriteLine("Получен ответ от YandexTTS, что то пошло не так:\n " + await response.Content.ReadAsStringAsync());
                }

            }
            catch (Exception ex)
            {

                return false;
            }

            return result;
        }

        
        

        public async static Task VoiceRunAsync(string msg)
        {
            await Semaphore.WaitAsync();
            try
            {
                string[] msgs = msg.Split(" ");
                msg = RemoveLink(msg);
                string userName = msgs[0].Replace("@", "");
                var user = await User.GetUserInNameAsync(userName);
                string gender = "";
                if (user == null) gender = "М";
                else
                {
                    if (string.IsNullOrEmpty(user.Gender)) gender = "М";
                    else gender = user.Gender;
                }
                msg = ReplaceNonAlphanumeric(msg);
                msg = PrepareTextForTts(msg);
                await TextToVoice(msg, gender);
                

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message}. В методе VoiceRunAsync");
            }
            finally { Semaphore.Release(); }
        }

        static string RemoveLink(string msg)
        {

            if (!msg.Contains("https://")) return msg;

            string[] msgs = msg.Split(" ");
            int index = Array.FindIndex(msgs, x => x.Contains("https://"));
            var link = msgs[index];
            link = " ";
            msgs[index] = link;

            return string.Join(" ", msgs);
        }

        private static string PrepareTextForTts(string input)
        {
            // Регулярное выражение для поиска чисел с десятичным знаком
            var regex = new Regex(@"\d+([.,]\d+)?");

            return regex.Replace(input, match =>
            {
                if (match.Value.Contains(','))
                {
                    // Если число содержит запятую, заменяем её на точку
                    var parts = match.Value.Split(',');
                    var integerPart = parts[0];
                    var fractionalPart = parts.Length > 1 ? parts[1] : "";

                    return $"{integerPart} {GetCorrectForm(integerPart)} {FormatFraction(fractionalPart)}";
                }

                if (match.Value.Contains('.'))
                {
                    // Если число содержит точку, аналогично
                    var parts = match.Value.Split('.');
                    var integerPart = parts[0];
                    var fractionalPart = parts.Length > 1 ? parts[1] : "";

                    return $"{integerPart} {GetCorrectForm(integerPart)} {FormatFraction(fractionalPart)}";
                }

                return match.Value;
            });
        }

        private static string FormatFraction(string fraction)
        {
            switch (fraction.Length)
            {
                case 1:
                    return $"{fraction} десятая";
                case 2:
                    return $"{fraction} сотая";
                case 3:
                    return $"{fraction} тысячная";
                default:
                    return $"{fraction} {GetOrdinalSuffix(fraction.Length)}";
            }
        }

        private static string GetOrdinalSuffix(int length)
        {
            var lastDigit = length % 10;
            if (lastDigit == 1 && length % 100 != 11)
            {
                return "доля";
            }
            else if (lastDigit >= 2 && lastDigit <= 4 && !(length % 100 >= 12 && length % 100 <= 14))
            {
                return "доли";
            }
            else
            {
                return "долей";
            }
        }

        private static string GetCorrectForm(string number)
        {
            int n = int.Parse(number);
            if (n % 10 == 1 && n % 100 != 11)
            {
                return "целый";
            }
            else if ((n % 10 >= 2 && n % 10 <= 4) && !(n % 100 >= 12 && n % 100 <= 14))
            {
                return "целых";
            }
            else
            {
                return "целая";
            }
        }

        public static async Task TextToVoice(string msg, string gender)
        {
            try
            {
                /*bool jarviceStatus =  await IIElevenLabsTTS(msg);
                if (!jarviceStatus)
                {
                    bool status = await ChatGptTtsAsync(msg);
                    if (!status)
                    {
                        DefaultTTS(msg);
                        return;
                    }

                }*/

                bool yandexTtsStatus = await YandexTtsAsync(msg, gender);
                if (!yandexTtsStatus)
                {
                    DefaultTTS(msg);
                    /*bool status = await ChatGptTtsAsync(msg);
                    if (!status)
                    {
                        DefaultTTS(msg);
                        return;
                    }*/

                }

                //Service.SendMessage("Вышел из метода TextToVoice");
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message}. В методе TextToVoice");
            }
        }

        public static async Task TextToVoice(VoiceHelper voice, string gender)
        {
            try
            {
                /*bool jarviceStatus =  await IIElevenLabsTTS(voice);
                if (jarviceStatus) return;

                if(jarviceStatus)
                {
                    return;

                }*/

                var v = new Voice();
                Service.SendMessage("Зашел в метод TextToVoice");
                bool yandexTtsStatus = await YandexTtsAsync(voice.Message, gender);
                if(yandexTtsStatus)
                {
                    voice.Voiced = true;
                }
                else
                {
                    bool status = await ChatGptTtsAsync(voice);
                    if (!status)
                    {
                        DefaultTTS(voice);
                        return;
                    }

                }
                Service.SendMessage("Вышел из метода TextToVoice");
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message}. В методе TextToVoice");
            }
        }

        public static void AdjustVolume(string inputFilePath, string outputFilePath, float volume) // volume is a float value between 0.0 and 1.0
        {
            using (var reader = new AudioFileReader(inputFilePath))
            {
                using (var writer = new WaveFileWriter(outputFilePath, reader.WaveFormat))
                {
                    var buffer = new float[reader.WaveFormat.SampleRate];
                    int samplesRead;
                    while ((samplesRead = reader.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        for (int n = 0; n < samplesRead; n++)
                        {
                            buffer[n] *= volume;
                        }
                        writer.WriteSamples(buffer, 0, samplesRead);
                    }
                }
            }
        }


        //старые параметры VoiceHelper voice
        static async Task<bool> IIElevenLabsTTS(string msg)
        {
            WorkStatus = true;
            bool result = false;
            string apiKey = "7e2427b488cd6015875955d19c6d485a";
            string voice_id = "aVqqjcXzMu2DiDfVYkNQ";
            string url = $"https://api.elevenlabs.io/v1/text-to-speech/{voice_id}";
            var data = new
            {
                text = msg,
                model_id = "eleven_multilingual_v2",
                voice_settings = new
                {
                    stability = 0.5,
                    similarity_boost = 0.8
                }
            };
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("audio/mpeg"));
                client.DefaultRequestHeaders.Add("xi-api-key", apiKey);
                var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
                try
                {
                    var respons = await client.PostAsync(url, content);
                    if (respons.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        Console.WriteLine("Получен ответ от ElevenLabs");
                        var audioContent = await respons.Content.ReadAsByteArrayAsync();
                        string fileName = $"./Tts//output_jarvise_{DateTime.Now:yyyyMMddHHmmssffff}.mp3";
                        await File.WriteAllBytesAsync(fileName, audioContent);
                        string outputFilePath = $"./Tts//output_jarvise_{DateTime.Now:yyyyMMddHHmmssffff}_volumePlus.mp3";
                        await Task.Run(() => { AdjustVolume(fileName, outputFilePath, 2); });
                        Console.WriteLine("Создан файл озвучки");
                        Console.WriteLine("Запускаю файл озвучки");
                        Console.WriteLine();

                        await SoundQueue.RunBasicSound(outputFilePath);
                        
                        result = true;

                    }
                    else
                    {
                       
                        //Console.WriteLine($"{respons.StatusCode} {respons.Content.ToString()}");
                        Service.SendMessage("IIElevenLabsTTS: Не удалось преобразовать текст в речь.");
                        //Service.SendMessage($"IIElevenLabsTTS: в ответ получен статус: {respons.StatusCode}, контент: {respons.Content.ToString()}");
                        result = false;
                    }

                }
                catch (Exception ex)
                {
                    WorkStatus = false;
                    result = false;
                    Service.AddCrashlog(ex);
                    Service.SendMessage("IIElevenLabsTTS: Не удалось преобразовать текст в речь.");
                }
            }
            return result;
        }

        public static  async Task<bool> ChatGptTtsAsync(VoiceHelper voice)
        {
            //alloy echo fable onyx nova shimmer
            _voiceName = "onyx";

            var audioContent = TextToSpeech(voice.Message, _voiceName).Result;

            if (audioContent != null)
            {
                
                string fileName = $"./Tts/output_{DateTime.Now:yyyyMMddHHmmssffff}.mp3";
                System.IO.File.WriteAllBytes(fileName, audioContent);
                await SoundQueue.RunBasicSound(fileName); 
                
                voice.Voiced = true;
                return true;
            }
            else
            {
                Console.WriteLine("Не удалось преобразовать текст в речь.");
                Service.SendMessage("ChatGptTtsAsync: Не удалось преобразовать текст в речь.");
                return false;
            }
        }

        public static async Task<bool> ChatGptTtsAsync(string msg)
        {
            try
            {
                //alloy echo fable onyx nova shimmer
                _voiceName = "onyx";

                var audioContent = TextToSpeech(msg, _voiceName).Result;

                if (audioContent != null)
                {

                    string fileName = $"./Tts/output_{DateTime.Now:yyyyMMddHHmmssffff}.mp3";
                    System.IO.File.WriteAllBytes(fileName, audioContent);
                    mediaPlayerQueue.AddTrack(fileName);
                    //await SoundQueue.RunBasicSound(fileName);


                    return true;
                }
                else
                {
                    Console.WriteLine("Не удалось преобразовать текст в речь.");
                    Service.SendMessage("ChatGptTtsAsync: Не удалось преобразовать текст в речь.");
                    return false;
                }

            }
            catch (Exception ex)
            {

                return false;
            }
        }

        static async Task<byte[]> TextToSpeech(string inputText, string voice)
        {
            byte[] restul = null;
            try
            {
                using (var client = Service.CreateHttpClientWithProxy())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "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");

                    var requestData = new
                    {
                        model = "tts-1",
                        input = inputText,
                        voice = voice
                    };

                    var content = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");

                    var response = await client.PostAsync("https://api.openai.com/v1/audio/speech", content);
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        restul = await response.Content.ReadAsByteArrayAsync();

                    }
                    else
                    {
                        var responseBody = await response.Content.ReadAsStringAsync();
                        Console.WriteLine(responseBody);
                        return restul;

                    }
                }
            }
            catch (Exception ex)
            {
                Service.SendMessage($"Произошла ошибка: {ex.Message}. Voice.TextToSpeech");
                Service.AddCrashlog(ex);
                return null;
            }
            return restul;
        }

        public static void DefaultTTS(VoiceHelper voice)
        {
            WorkStatus = true;
            SpeechSynthesizer synthesizer = new SpeechSynthesizer();
            synthesizer.Volume = 100;  // 0...100
            synthesizer.Rate = 1;     // -10...10

            synthesizer.SpeakAsync($"{voice.Message}");

            synthesizer.SpeakCompleted += async (s, args) =>
            {
                WorkStatus = false;
                voice.Voiced = true;

            };
        }

        public static void DefaultTTS(string msg)
        {
            WorkStatus = true;
            SpeechSynthesizer synthesizer = new SpeechSynthesizer();
            synthesizer.Volume = 100;  // 0...100
            synthesizer.Rate = 1;     // -10...10

            synthesizer.SpeakAsync($"{msg}");

            synthesizer.SpeakCompleted += async (s, args) =>
            {
            };
        }

        static async Task<string> GetIamToken(string jwt)
        {
            using var client = new HttpClient();
            var requestContent = new StringContent(JsonConvert.SerializeObject(new { jwt = jwt }), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync("https://iam.api.cloud.yandex.net/iam/v1/tokens", requestContent);

            if (response.IsSuccessStatusCode)
            {
                string responseContent = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(responseContent);
                return tokenResponse?.IamToken;
            }
            else
            {
                // Обработка ошибок, если запрос не успешен
                Console.WriteLine($"Ошибка при запросе IAM-токена: {response.StatusCode}");
                return null;
            }
        }

        static async Task<string> GetJWT()
        {
            var serviceAccountId = "ajet8u4aqfra7oe3ooa8";
            var keyId = "ajeroas81u3uv233r2c0";
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            var headers = new Dictionary<string, object>()
            {
                { "kid", keyId }
            };

            var payload = new Dictionary<string, object>()
            {
                { "aud", "https://iam.api.cloud.yandex.net/iam/v1/tokens" },
                { "iss", serviceAccountId },
                { "iat", now },
                { "exp", now + 3600 }
            };

            using (var rsa = RSA.Create())
            {
                rsa.ImportFromPem(System.IO.File.ReadAllText(Path.Combine("./closeKey.TXT")).ToCharArray());
                return Jose.JWT.Encode(payload, rsa, JwsAlgorithm.PS256, headers);
            }
        }

        private static void Synthesizer_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            throw new NotImplementedException();
        }
    }

    class TokenResponse
    {
        [JsonProperty("iamToken")]
        public string IamToken { get; set; }

        [JsonProperty("expiresAt")]
        public string ExpiresAt { get; set; }
    }

    public class VoiceHelper : Voice
    {
        public string Message { get; set; }
        public bool Voiced { get; set; }
    }
}
