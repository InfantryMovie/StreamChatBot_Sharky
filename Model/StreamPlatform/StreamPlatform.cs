using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.StreamPlatform
{
    public class StreamPlatform : MyStream
    {
        //название игры на стриме
        private string channelId;
        private string accessToken;
        private bool isOnline;
        private int currentViewers;
        private DateTime startedTime;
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

        public DateTime StartedTime
        {
            get { return startedTime; }
            set { startedTime = value; }
        }
    }
}
