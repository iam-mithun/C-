using System;
using System.Collections.Generic;
using System.Text;

namespace CrowdfundingApp.Util
{
    public class CampaignClosedException : Exception
    {
        public override string ToString()
        {
            return "Camopaign Closed";
        }
    }
}
