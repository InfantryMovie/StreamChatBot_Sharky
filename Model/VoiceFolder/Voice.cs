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

        static object Block = new object();
        protected static bool WorkStatus { get; set; }
        protected static List<VoiceHelper> VoiceQueue = new List<VoiceHelper>();
        public static string _voiceName { get; set; } = string.Empty;




        static string ReplaceNonAlphanumeric(string input)
        {
            string pattern = "[^a-zA-Zа-яА-ЯёЁ0-9\\s]";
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


        public async static Task VoiceRunAsync(string msg)
        {
            try
            {
                msg = ReplaceNonAlphanumeric(msg);
                await Task.Run(async () =>
                {
                    lock (Block)
                    {
                        VoiceQueue.Add(new VoiceHelper()
                        {
                            Message = msg.Trim(),
                            Voiced = false
                        });
                    }


                    if (!await ChekVoiceNeded())
                        return;



                    while (await ChekVoiceNeded())
                    {
                        var voice = await GetNonVoiced();
                        if (voice == null)
                            continue;

                        if (WorkStatus)
                        {
                            while (WorkStatus)
                                await Task.Delay(100);
                        }
                        else
                        {
                            TextToVoice(voice);
                        }
                        await Task.Delay(100);
                    }

                });

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message}. В методе VoiceRunAsync");
            }
        }

        public static async void TextToVoice(VoiceHelper voice)
        {
            try
            {
                bool status =  await ChatGptTtsAsync(voice);
                if (!status)
                {
                    DefaultTTS(voice);
                    return;
                }

                

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message}. В методе TextToVoice");
            }
        }

        public static async Task<bool> ChatGptTtsAsync(VoiceHelper voice)
        {
            //alloy echo fable onyx nova shimmer
            _voiceName = "nova";

            var audioContent = TextToSpeech(voice.Message, _voiceName).Result;

            if (audioContent != null)
            {
                WorkStatus = true;
                string fileName = $"./Tts/output_{DateTime.Now:yyyyMMddHHmmssffff}.mp3";
                System.IO.File.WriteAllBytes(fileName, audioContent);
                await SoundQueue.RunBasicSound(fileName); 
                WorkStatus = false;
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

        private static void Synthesizer_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            throw new NotImplementedException();
        }
    }

    public class VoiceHelper : Voice
    {
        public string Message { get; set; }
        public bool Voiced { get; set; }
    }
}
