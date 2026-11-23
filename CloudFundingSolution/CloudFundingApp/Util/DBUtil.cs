using System;
using System.Collections.Generic;
using System.Text;


using Microsoft.Data.SqlClient;

namespace CrowdfundingApp.Util
{
    public class DBUtil
    {
        public static SqlConnection GetDBConnection()
        {
            SqlConnection con = new SqlConnection("Data Source = localhost; Initial Catalog = OnlineDonationCrowdingPlatform; Integrated Security = True; Encrypt = False");
            return con;
        }
    }
}
