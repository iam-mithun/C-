using System;
using System.Collections.Generic;
using System.Text;

namespace CrowdfundingApp.Bean
{
    public class ContributionBean
    {
        private int contributionID;
        private string campaignID;
        private string donorName;
        private double donationAmount;
        private DateTime contributionDate;

        public int ContributionID
        {
            get { return contributionID; }
            set { contributionID = value; }
        }

        public string CampaignID
        {
            get { return campaignID; }
            set { campaignID = value; }
        }

        public string DonorName
        {
            get { return donorName; }
            set { donorName = value; }
        }

        public double DonationAmount
        {
            get { return donationAmount; }
            set { donationAmount = value; }
        }

        public DateTime ContributionDate
        {
            get { return contributionDate; }
            set { contributionDate = value; }
        }      

    }
}
