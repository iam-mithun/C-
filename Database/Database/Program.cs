using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connStr =
        "Data Source=localhost;Initial Catalog=TestDB;Integrated Security=True;Encrypt=False";

        using (SqlConnection con = new SqlConnection(connStr))
        {
            try
            {
                con.Open();
                Console.WriteLine("✅ Connected to SQL Server successfully!");

                string query = "SELECT * FROM student";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Console.WriteLine(dr["name"]);
                    Console.WriteLine(dr["Id"]);
                    Console.WriteLine(dr["Age"]);
                }

                dr.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Connection failed");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
