using System.Data.SqlClient;

namespace Com.Wipro.Court.Util
{
    public class DBUtil
    {
        public static SqlConnection GetDBConnection()
        {
            SqlConnection con = new SqlConnection(
                "Data Source=localhost;Initial Catalog=CourtDB;Integrated Security=True;Encrypt=False"
            );
            return con;
        }
    }
}
