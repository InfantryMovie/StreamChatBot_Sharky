using Google.Apis.Auth.OAuth2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.StreamPlatformFolder
{
    public abstract class StreamPlatform : MyStream
    {
        private string channelId;
        private string accessToken;
        private string accessTokenSharky;
        private bool isOnline;
        private int currentViewers;
        private string platformUrl;

        public string ChannelId
        {
            get { return channelId; }
            set { channelId = value; }
        }
        public string AccessToken
        {
            get { return accessToken; }
            set { accessToken = value; }
        }

        public string AccessTokenSharky
        {
            get { return accessTokenSharky; }
            set { accessTokenSharky = value; }
        }
        public bool IsOnline
        {
            get { return isOnline; }
            set { isOnline = value; }
        }
        public int CurrentViewers
        {
            get { return currentViewers; }
            set { currentViewers = value; }
        }
        public string PlatformUrl
        {
            get { return platformUrl; }
            set { platformUrl = value; }
        }


        //подключаемся к стриму
        protected abstract Task ConnectStream();

        //подключаемся к чату
        protected abstract void ConnectChat();


        //получаем статистику стрима
        protected abstract void GetStreamStat();

        //отправляем сообщение на стрим
        public abstract Task SendMessage(string sendMessage);


    }
}
