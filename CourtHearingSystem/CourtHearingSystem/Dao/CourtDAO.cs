using System;
using System.Data.SqlClient;
using Com.Wipro.Court.Bean;
using Com.Wipro.Court.Util;

namespace Com.Wipro.Court.Dao
{
    public class CourtDAO
    {
        public int generateSequenceNumber()
        {
            return new Random().Next(1000, 9999);
        }

        public bool validateCase(string caseID)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            con.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM CASE_TBL WHERE Case_ID=@id AND Status='Open'", con);
            cmd.Parameters.AddWithValue("@id", caseID);
            int count = (int)cmd.ExecuteScalar();
            con.Close();
            return count > 0;
        }

        public bool validateJudge(string judgeID)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            con.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM JUDGE_TBL WHERE Judge_ID=@id", con);
            cmd.Parameters.AddWithValue("@id", judgeID);
            int count = (int)cmd.ExecuteScalar();
            con.Close();
            return count > 0;
        }

        public bool checkJudgeAvailability(string judgeID)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            con.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT Availability FROM JUDGE_TBL WHERE Judge_ID=@id", con);
            cmd.Parameters.AddWithValue("@id", judgeID);
            string status = cmd.ExecuteScalar().ToString();
            con.Close();
            return status.Equals("Available");
        }

        public bool scheduleHearing(HearingBean h)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            con.Open();

            int hid = generateSequenceNumber();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO HEARING_TBL VALUES (@hid,@cid,@jid,@date)", con);
            cmd.Parameters.AddWithValue("@hid", hid);
            cmd.Parameters.AddWithValue("@cid", h.CaseID);
            cmd.Parameters.AddWithValue("@jid", h.JudgeID);
            cmd.Parameters.AddWithValue("@date", h.HearingDate);

            int rows = cmd.ExecuteNonQuery();

            SqlCommand update = new SqlCommand(
                "UPDATE JUDGE_TBL SET Availability='Busy' WHERE Judge_ID=@jid", con);
            update.Parameters.AddWithValue("@jid", h.JudgeID);
            update.ExecuteNonQuery();

            con.Close();
            return rows > 0;
        }
    }
}


