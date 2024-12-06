using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public class HtmlStreamMessage
    {
        public static List<HtmlStreamMessage> messages = new List<HtmlStreamMessage>();
        public static object BlockMessages = new object();
        public string Id { get; set; }
        public string StreamPlatformAvatar { get; set; }
        public string ModeratorAvatar { get; set; }
        public string VipAvatar { get; set; }
        public string UserAvatar { get; set; }
        public string UserName { get; set; }
        public string UserMessage { get; set; }
        public string StreamPlatform { get; set; }
        public bool IsVip { get; set; }
        public bool IsOwner { get; set; }
        public bool IsVkPlaySUb { get; set; }
        public string VkPlaySubAvatar { get; set; }
        public string VkPlayOwnerAvatar { get; set; }
        public string PlatformName { get; set; }

        public bool IsModerator { get; set; }
        public Dictionary<string, string> Emotes { get; set; }
        public Dictionary<string, string> VkEmotes { get; set; }
        public Dictionary<string, string> YouTubeEmotes { get; set; }
        public Dictionary<string, string> GoodGameEmotes { get; set; }
        public Dictionary<string, string> TwitchEmotes { get; set; }


        public HtmlStreamMessage()
        {
            Emotes = new Dictionary<string, string>();
        }
    }
}
