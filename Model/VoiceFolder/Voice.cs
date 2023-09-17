using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Speech.Synthesis;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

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

        public static async Task<string> RemoveSpecialCharacters(string input)
        {
            string result = "";
            await Task.Run(() =>
            {
                string pattern = "[^a-zA-Zа-яА-Я0-9]";
                string replacement = " ";
                Regex regex = new Regex(pattern);
                input = input.ToLower().Replace('ё', 'е');
                result = regex.Replace(input, replacement).Replace(" ", "");

            });

            return await Task.FromResult(result);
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

                        if (WorkStatus == true)
                        {
                            while (WorkStatus == true)
                                await Task.Delay(1000);
                        }
                        else
                        {
                            await TextToVoice(voice);
                        }
                        await Task.Delay(1000);
                    }

                });

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message}. В методе VoiceRunAsync");
            }
        }

        public static async Task TextToVoice(VoiceHelper voice)
        {
            try
            {
                WorkStatus = true;
                SpeechSynthesizer synthesizer = new SpeechSynthesizer();
                synthesizer.Volume = 100;  // 0...100
                synthesizer.Rate = 1;     // -10...10

                lock (Block)
                {
                    synthesizer.SpeakAsync($"{voice.Message}");
                    voice.Voiced = true;
                }

                await Task.Delay(10000);
                WorkStatus = false;

            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"ошибка: {ex.Message}. В методе TextToVoice");
            }
        }
    }

    public class VoiceHelper : Voice
    {
        public string Message { get; set; }
        public bool Voiced { get; set; }
    }
}
