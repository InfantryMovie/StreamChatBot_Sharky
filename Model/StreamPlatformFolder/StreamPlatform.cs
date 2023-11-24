using Google.Apis.Auth.OAuth2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public abstract class StreamPlatform : MyStream
    {
        public static List<StreamPlatform> StreamPlatforms = new List<StreamPlatform>();

        public  string PlatformName { get; set; }
        public static DateTime StreamUpTime { get; set; }

        public string ChannelId { get; set; }
        
        public string AccessToken { get; set; }
      

        public string AccessTokenSharky { get; set; }
        
        public bool IsOnline { get; set; }
        
        public int CurrentViewers { get; set; }
        
        public string PlatformUrl { get; set; }


        public abstract Task SendMessage(string msg);

        public static bool HasLink(string input)
        {
            string pattern = @"(https?://[^\s]+)";
            Regex regex = new Regex(pattern);
            Match match = regex.Match(input);

            return match.Success;
        }

    }
}
