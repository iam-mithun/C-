using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;


namespace demoWebApp.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string Department { get; set; }

        [BindProperty]
        public int Year { get; set; }

        public string Message { get; set; }
        public void OnPost()
        {
            string connectionString = "Data Source=localhost;Initial Catalog=StudentDB;Integrated Security=True;Encrypt=False";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO students (name, department, year) VALUES (@name, @department, @year)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", Name);
                cmd.Parameters.AddWithValue("@department", Department);
                cmd.Parameters.AddWithValue("@year", Year);

                con.Open();
                int rows = cmd.ExecuteNonQuery();

                if(rows > 0)
                {
                    Message = "Student Added Successfully";
                }
                else
                {
                    Message = "Insertion Failed";
                }
            }
        }

    }
}
