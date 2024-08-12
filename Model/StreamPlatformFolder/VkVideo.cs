using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public class VkVideo : StreamPlatform
    {
        VkVideo _VkVideo {  get; set; } 
        string AppId { get; set; }
        string AppProtectedKey { get; set; }
        string AppServiceKey { get; set; }
        public VkVideo() 
        {
            PlatformUrl = "https://i.postimg.cc/rsFvFx4F/vkvideologo.png";
            StreamTags = new List<string>();
            PlatformName = "vkvideo";
            _VkVideo = this;
            AppId = "51781391";
            AppProtectedKey = "T25oT7fH26LD4fNjNAN2";
            AppServiceKey = "47a7be3647a7be3647a7be366944b1a139447a747a7be3622991dc16873131f6acb201c";

            if (!StreamPlatform.StreamPlatforms.Contains(this))
            {
                StreamPlatform.StreamPlatforms.Add(this);

            }
        }    




        public override Task SendMessage(string msg)
        {
            throw new NotImplementedException();
        }

        public override Task SendMessageToReapetMessage(string sendMessage)
        {
            throw new NotImplementedException();
        }
    }
}
