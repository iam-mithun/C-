using CrowdfundingApp.Util;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Xml;
using CrowdfundingApp.Bean;

namespace CrowdfundingApp.Dao
{
    public class CrowdfundingDAO
    {
        public int generateSequenceNumber()
        {
            return new Random().Next(1000, 9999);
        }

        public bool validateCampaign(string campaignID)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Campaign_tbl WHERE Campaign_ID=@id AND Status='Active'", con);
            cmd.Parameters.AddWithValue("@id", campaignID);
            int count = (int)cmd.ExecuteScalar();
            con.Close();
            return count > 0;
        }

        public bool checkCampaignStatus(string campaignID)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT Status FROM Campaign_tbl WHERE Campaign_id=@id", con);
            cmd.Parameters.AddWithValue("@id", campaignID);
            string status = cmd.ExecuteScalar().ToString();
            con.Close();
            return status.Equals("Active");

        }

        public double getCollectedAmount(string campaignID)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT Collected_Amount FROM Campaign_tbl WHERE Campaign_id=@id", con);
            cmd.Parameters.AddWithValue("@id", campaignID);
            string collectedAmount = cmd.ExecuteScalar().ToString();

            double result = Convert.ToDouble(collectedAmount);
            con.Close();
            return result;
        }

        public bool updateCollectedAmount(string campaignID, double newAmount)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            con.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Campaign_tbl SET Collected_Amount = @amount WHERE CAmpaign_id=@id", con);
            cmd.Parameters.AddWithValue("@amount", newAmount);
            cmd.Parameters.AddWithValue("@id", campaignID);

            int rowsAffected = cmd.ExecuteNonQuery();

            return rowsAffected > 0;
        }

        public bool contribute(ContributionBean contributionBean)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            con.Open();

            int contributionID = generateSequenceNumber();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Contribution_tbl VALUES (@contributionID, @campaignID, @donorName, @donationAmount, @contributionDate)", con);
            cmd.Parameters.AddWithValue("@contributionID", contributionID);
            cmd.Parameters.AddWithValue("@campaignID", contributionBean.CampaignID);
            cmd.Parameters.AddWithValue("@donorName", contributionBean.DonorName);
            cmd.Parameters.AddWithValue("@donationAmount", contributionBean.DonationAmount);
            cmd.Parameters.AddWithValue("@contributionDate", contributionBean.ContributionDate);

            int rows = cmd.ExecuteNonQuery();

            return rows > 0;
        }

    }
}
