using Google.Apis.Auth.OAuth2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.StreamPlatform
{
    public abstract class StreamPlatform : MyStream
    {
        private string channelId;
        private string accessToken;
        private string accessTokenSharky;
        private bool isOnline;
        private int currentViewers;
        private string platformUrl;

        protected string ChannelId
        {
            get { return channelId; }
            set { channelId = value; }
        }
        protected string AccessToken
        {
            get { return accessToken; }
            set { accessToken = value; }
        }

        protected string AccessTokenSharky
        {
            get { return accessTokenSharky; }
            set { accessTokenSharky = value; }
        }
        protected bool IsOnline
        {
            get { return isOnline; }
            set { isOnline = value; }
        }
        protected int CurrentViewers
        {
            get { return currentViewers; }
            set { currentViewers = value; }
        }
        protected string PlatformUrl
        {
            get { return platformUrl; }
            set { platformUrl = value; }
        }


        //подключаемся к стриму
        public abstract Task ConnectStream();

        //переподключаемся к стриму
        public abstract Task ReConnectStream();

        //подключаемся к чату
        public abstract void ConnectChat();

        //переподключаемся к чату
        public abstract void ReConnectChat();

        //получаем статистику стрима
        public abstract Task GetStreamStat();

        //отправляем сообщение на стрим
        public abstract Task SendMessage();


    }
}
