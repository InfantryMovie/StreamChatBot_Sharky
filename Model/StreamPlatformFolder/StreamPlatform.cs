using Google.Apis.Auth.OAuth2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Media.Animation;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public abstract class StreamPlatform : MyStream
    {
        public static List<StreamPlatform> StreamPlatforms { get; set; } = new List<StreamPlatform>();

        public string PlatformName { get; set; }
        public static DateTime StreamUpTime { get; set; }

        public string ChannelId { get; set; }
        
        public string AccessToken { get; set; }
      
        public string AccessTokenSharky { get; set; }
        
        public bool IsOnline { get; set; }
        
        public int CurrentViewers { get; set; }
        
        public string PlatformUrl { get; set; }
        public string? NameGame { get; set; }

        //public static int MessageCountToRepeat { get; set; }

        public abstract Task SendMessage(string msg);
        public abstract Task SendMessageToReapetMessage(string sendMessage);

        public static async Task SendMessageHandler(string message, string platformName)
        {
            //данный метод принимает сообщение которое нужно отправить и название платформы на которую нужно отправить сообщение
            try
            {
                foreach (var item in StreamPlatforms)
                {
                    if (item == null) continue;
                    if (!item.IsOnline || item.PlatformName != platformName)
                        continue;

                    await item.SendMessage(message);
                }

            }
            catch (Exception ex)
            {

                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message} в методе StreamPlatform.SendMessageHandler");
            }
        }
        public static bool HasLink(string input)
        {
            string pattern = @"(https?://[^\s]+)";
            Regex regex = new Regex(pattern);
            Match match = regex.Match(input);

            return match.Success;
        }

        public static async Task SendMessageToAllPlatforms(string msg, string platformName)
        {
            try
            {
                if(platformName != "all") // сообщение уходит в платформу platformName 
                {
                    foreach (var item in StreamPlatforms)
                    {
                        if (!item.IsOnline || item.PlatformName.ToLower() != platformName)
                            continue;

                        await item.SendMessage(msg);
                    }
                }
                else // сообщение уходит на все платформы
                {
                    foreach (var item in StreamPlatforms)
                    {
                        if (!item.IsOnline)
                            continue;

                        await item.SendMessageToReapetMessage(msg);

                    }
                }

            }
            catch (Exception ex)
            {

                Service.SendMessage("Ошибка: " + ex.Message + " в методе StreamPlatform.SendMessageToAllPlatforms");
                Service.AddCrashlog(ex);
            }
    }
}
}
