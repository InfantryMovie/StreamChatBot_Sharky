using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot_Sharky.Model.DonationPlatform
{
    public abstract class BaseDonationPlatform
    {
        protected string name;
        protected string platformLogoUrl;

        public string Name { get { return name; } set { name = value; } }
        public string PlatformLogoUrl { get { return platformLogoUrl; } set { platformLogoUrl = value; } }

        public BaseDonationPlatform(string name, string platformLogoUrl)
        {
            Name = name;
            PlatformLogoUrl = platformLogoUrl;
        }
        public abstract Task Connect();


    }
}
