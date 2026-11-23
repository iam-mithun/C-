using CrowdfundingApp.Dao;
using CrowdfundingApp.Bean;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFundingApp.Services
{
    public class CrowdfundingMain
    {
        CrowdfundingDAO dao = new CrowdfundingDAO();


        public string viewCampaign(string campaignID)
        {
            if (dao.validateCampaign(campaignID))
                return "CAMPAIGN DETAILS FOUND";
            else
                return "CAMPAIGN DETAILS NOT FOUND";
        }

        public bool checkCampaign(string campaignID)
        {
            if (dao.checkCampaignStatus(campaignID))
                return true;
            else
                return false;
        }

        public string getCollectedAmount(string campaignID)
        {
            return "Collected Amount: " + Convert.ToString(dao.getCollectedAmount(campaignID));
        }

        public string newCollectedAmount(string campaignID, double newAmount)
        {
            if (dao.updateCollectedAmount(campaignID, newAmount))
                return "New Collected Amount Updated!";
            else
                return "Enter a valid Amount!";
        }

        public string contribute(ContributionBean contributionBean)
        {
            if(contributionBean == null)
            {
                return "INVALID";
            }

            if (!dao.validateCampaign(contributionBean.CampaignID))
            {
                return "INVALID DETAILS";
            }

            if(contributionBean.DonationAmount <= 0)
            {
                return "INVALID";
            }
            
        }

        public static void Main(string[] args)
        {
            CrowdfundingMain crowdfundingMain = new CrowdfundingMain();
            Console.WriteLine(crowdfundingMain.viewCampaign("C902"));
            Console.WriteLine(crowdfundingMain.viewCampaign("C1001"));

            Console.WriteLine(crowdfundingMain.checkCampaign("C1001"));
            Console.WriteLine(crowdfundingMain.checkCampaign("C901"));

            Console.WriteLine(crowdfundingMain.getCollectedAmount("C1001"));
            Console.WriteLine(crowdfundingMain.getCollectedAmount("C901"));

            Console.WriteLine(crowdfundingMain.newCollectedAmount("C1001", 150000));
            Console.WriteLine(crowdfundingMain.newCollectedAmount("C901", 250000.00));

            Console.WriteLine(crowdfundingMain.getCollectedAmount("C1001"));


        }

    }
}
