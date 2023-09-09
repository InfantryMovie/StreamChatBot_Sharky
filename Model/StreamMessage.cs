using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model
{
    public class StreamMessage : MyStream
    {
        private string id;
        private string displayName;
        private string profileImageUrl;
        private string channelId;
        private bool isChatModerator;
        private bool isChatOwner;
        private string messageText;
        private bool showThisMessage;
        private string publishedAt;
        private bool isVipUser;
        private string imageModerator;
        private string imageVip;
        private bool dedicated;
        private string platformUrl;
        private string platformName;


        private string Id
        {
            get { return id; }
            set { id = value; }
        }
        private string DisplayName
        {
            get { return displayName; }
            set { displayName = value; }
        }

        private string ProfileImageUrl
        {
            get { return profileImageUrl; }
            set { profileImageUrl = value; }
        }
        private string ChannelId
        {
            get { return channelId; }
            set { channelId = value; }
        }
        private bool IsChatModerator
        {
            get { return isChatModerator; }
            set { isChatModerator = value; }
        }
        private bool IsChatOwner
        {
            get { return isChatOwner; }
            set { isChatOwner = value; }
        }
        private string MessageText
        {
            get { return messageText; }
            set { messageText = value; }
        }
        private bool ShowThisMessage
        {
            get { return showThisMessage; }
            set { showThisMessage = value; }
        }
        private string PublishedAt
        {
            get { return publishedAt; }
            set { publishedAt = value; }
        }
        private bool IsVipUser
        {
            get { return isVipUser; }
            set { isVipUser = value; }
        }
        private string ImageModerator
        {
            get { return imageModerator; }
            set { imageModerator = value; }
        }
        private string ImageVip
        {
            get { return imageVip; }
            set { imageVip = value; }
        }
        private bool Dedicated
        {
            get { return dedicated; }
            set { dedicated = value; }
        }

        private string PlatformUrl
        {
            get { return platformUrl; }
            set { platformUrl = value; }
        }

        private string PlatformName
        {
            get { return platformName; }
            set { platformName = value; }
        }


        public static Dictionary<string, string> Emotes = new Dictionary<string, string>();
        private static List<StreamMessage> streamMessages = new List<StreamMessage>();
        private static object BlockStreamMessages = new object();

        public StreamMessage(string id, string displayName, string profileImageUrl, string channelId, bool IsChatModerator, bool isChatOwner, string messageText,
            bool showTihsMessage, string publishedAt, bool isVipUser, string imageModerator, string imageVip, bool dedicated, string platformUrl, string platformName)
        {
            this.id = id;
            this.displayName = displayName;
            this.profileImageUrl = profileImageUrl;
            this.channelId = channelId;
            this.IsChatModerator = isChatModerator;
            this.isChatOwner = isChatOwner;
            this.messageText = messageText;
            this.showThisMessage = showTihsMessage;
            this.publishedAt = publishedAt;
            this.IsVipUser = isVipUser;
            this.imageModerator = imageModerator;
            this.imageVip = imageVip;
            this.dedicated = dedicated;
            this.platformUrl = platformUrl;
            this.platformName = platformName;

        }

       

        public static async Task<bool> ChekNewMessageAsync(string id)
        {
            bool result = false;
            await Task.Run(() => 
            {
                lock(BlockStreamMessages)
                {
                    result = streamMessages.Any(m => m.Id == id);
                }    
            });
            return await Task.FromResult(result);
        }

        public static async Task AddStreamMessageAsync(string id, string displayName, string profileImageUrl, string channelId, bool IsChatModerator, bool isChatOwner, string messageText,
            bool showTihsMessage, string publishedAt, bool isVipUser, string imageModerator, string imageVip, bool dedicated, string platformUrl, string platformName)
        {
            await Task.Run(async () => 
            {
                lock (BlockStreamMessages)
                {
                    streamMessages.Add(new StreamMessage(id, displayName, profileImageUrl, channelId, IsChatModerator, isChatOwner, messageText, showTihsMessage, publishedAt,
                        isVipUser, imageModerator, imageVip, dedicated, platformUrl, platformName));
                }

                string nickColor = "#ffffff";
                string msgColor = "#ffffff";
                if (isVipUser)
                {
                    nickColor = "#ffc300";
                }
                await StreamMessageViewModel.AddStreamMessageViewModelAsync(id, messageText, displayName, publishedAt, profileImageUrl, platformUrl, platformName, msgColor, nickColor, IsChatModerator, isChatOwner,
                    isVipUser, publishedAt, dedicated, imageModerator, imageVip);
            });
        }

        public async Task<string> GetId()
        {
            return await Task.FromResult(id);
        }

        public async Task<string> GetDisplayName()
        {
            return await Task.FromResult(displayName);
        }

        public async Task<string> GetProfileImageUrl()
        {
            return await Task.FromResult(profileImageUrl);
        }

        public async Task<string> GetChannelId()
        {
            return await Task.FromResult(channelId);
        }

        public async Task<bool> GetIsChatModerator()
        {
            return await Task.FromResult(isChatModerator);
        }

        public async Task<bool> GetIsChatOwner()
        {
            return await Task.FromResult(isChatOwner);
        }

        public async Task<string> GetMessageText()
        {
            return await Task.FromResult(messageText);
        }

        public async Task<bool> GetShowThisMessage()
        {
            return await Task.FromResult(showThisMessage);
        }

        public async Task<bool> GetDedicated()
        {
            return await Task.FromResult(dedicated);
        }
       

        public async Task<string> GetImageVip()
        {
            return await Task.FromResult(imageVip);
        }
        public async Task<string> GetImageModerator()
        {
            return await Task.FromResult(imageModerator);
        }
        public async Task<bool> GetIsVipUser()
        {
            return await Task.FromResult(isVipUser);
        }

        public async Task<string> GetPublishedAt()
        {
            return await Task.FromResult(publishedAt);
        }

    }
}

