using ChatBot_Sharky.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;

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


        public string Id
        {
            get { return id; }
            set { id = value; }
        }
        public string DisplayName
        {
            get { return displayName; }
            set { displayName = value; }
        }

        public string ProfileImageUrl
        {
            get { return profileImageUrl; }
            set { profileImageUrl = value; }
        }
        public string ChannelId
        {
            get { return channelId; }
            set { channelId = value; }
        }
        public bool IsChatModerator
        {
            get { return isChatModerator; }
            set { isChatModerator = value; }
        }
        public bool IsChatOwner
        {
            get { return isChatOwner; }
            set { isChatOwner = value; }
        }
        public string MessageText
        {
            get { return messageText; }
            set { messageText = value; }
        }
        public bool ShowThisMessage
        {
            get { return showThisMessage; }
            set { showThisMessage = value; }
        }
        public string PublishedAt
        {
            get { return publishedAt; }
            set { publishedAt = value; }
        }
        public bool IsVipUser
        {
            get { return isVipUser; }
            set { isVipUser = value; }
        }
        public string ImageModerator
        {
            get { return imageModerator; }
            set { imageModerator = value; }
        }
        public string ImageVip
        {
            get { return imageVip; }
            set { imageVip = value; }
        }
        public bool Dedicated
        {
            get { return dedicated; }
            set { dedicated = value; }
        }

        public string PlatformUrl
        {
            get { return platformUrl; }
            set { platformUrl = value; }
        }

        public string PlatformName
        {
            get { return platformName; }
            set { platformName = value; }
        }


        public static Dictionary<string, string> Emotes = new Dictionary<string, string>();
        private static List<StreamMessage> streamMessages = new List<StreamMessage>();
        private static SemaphoreSlim Semaphore = new SemaphoreSlim(1,1);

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

      
        public static async Task<StreamMessage>? GetStreamMessage(string userName, string msg)
        {
            StreamMessage streamMessage = null;
            await Semaphore.WaitAsync();
            try
            {
                bool exist = streamMessages.Any(m => m.displayName == userName && m.MessageText == msg);
                if (!exist)
                    return await Task.FromResult(streamMessage);

                streamMessage = streamMessages.FirstOrDefault(m => m.displayName == userName && m.MessageText == msg);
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
            bool showTihsMessage, string publishedAt, bool isVipUser, string imageModerator, string imageVip, bool dedicated, string platformUrl, string platformName)
        {
            await Semaphore.WaitAsync();
            try
            {
                streamMessages.Add(new StreamMessage(id, displayName, profileImageUrl, channelId, IsChatModerator, isChatOwner, messageText, showTihsMessage, publishedAt,
                        isVipUser, imageModerator, imageVip, dedicated, platformUrl, platformName));

                string nickColor = "#ffffff";
                string msgColor = "#ffffff";
                if (isVipUser)
                {
                    nickColor = "#ffc300";
                }
                await StreamMessageViewModel.AddStreamMessageViewModelAsync(id, messageText, displayName, publishedAt, profileImageUrl, platformUrl, platformName, msgColor, nickColor, IsChatModerator, isChatOwner,
                    isVipUser, publishedAt, dedicated, imageModerator, imageVip);
            }
            catch (Exception ex)
            {
                Service.AddCrashlog(ex);
                Service.SendMessage($"Ошибка: {ex.Message}. В методе StreamMessage.AddStreamMessageAsync");
            }
            finally { Semaphore.Release(); }  
        }


    }
}

