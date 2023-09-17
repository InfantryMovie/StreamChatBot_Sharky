using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.DonationPlatformFolder
{
    public class DonationAlerts : BaseDonationPlatform
    {

        private string apiKey;
        private int clientId;
        private string redirectUri;
        private string code;
        private string accessToken;
        private bool isDonationListWork;

        private string socketConnectionToken;
        private int userId;
        private string daAccessTokenNew;
        private string centrifugoClientId;
        private string centrifugoChannelName;
        private string centrifugoConnectionToken;

        private WebSocket sokect;
        private static DateTime localTime;
        private static DonationAlerts donationAlerts = new DonationAlerts();

        public string ApiKey { get { return apiKey; } set { apiKey = value; } }
        public int ClientId { get { return clientId; } set { clientId = value; } }
        public string RedirectUri { get { return redirectUri; } set { redirectUri = value; } }
        public string Code { get { return code; } set { code = value; } }
        public string AccessToken { get { return accessToken; } set { accessToken = value; } }
        public bool IsDonationListWork { get { return isDonationListWork; } set { isDonationListWork = value; } }

        public string SocketConnectionToken { get { return socketConnectionToken; } set { socketConnectionToken = value; } }
        public int UserId { get { return userId; } set { userId = value; } }
        public string DaAccessTokenNew { get { return daAccessTokenNew;} set { daAccessTokenNew = value; } }
        public string CentrifugoClientId { get { return centrifugoClientId; } set { centrifugoClientId = value; } }
        public string CentrifugoChannelName { get { return centrifugoChannelName; } set { centrifugoChannelName = value; } }
        public string CentrifugoConnectionToken { get { return centrifugoConnectionToken; } set { centrifugoConnectionToken = value; } }

        public WebSocket Sokect { get { return sokect; } set { sokect = value; } }


        public DonationAlerts() : base()
        {
            Name = "DonationAlerts";
            platformLogoUrl = @"https://i.ibb.co/Tc2nx1K/donation-Alerts-Logo.png";
        }

        public override async Task Connect()
        {
            await Task.Run(async() => 
            {

            });
        }
    }
}
