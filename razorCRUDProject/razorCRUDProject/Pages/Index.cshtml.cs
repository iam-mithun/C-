using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using Microsoft.Data.SqlClient;

namespace razorCRUDProject.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public IndexModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public int StudentID { get; set; }

        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string Department { get; set; }

        [BindProperty]
        public int Year { get; set; }

        [BindProperty]
        public bool IsEdit { get; set; }

        public List<dynamic> StudentList { get; set; } = new List<dynamic>();

        public void OnGet()
        {
            LoadStudents();
        }

        public IActionResult OnPostAdd()
        {
            string conStr = _configuration.GetConnectionString("CollegeConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "INSERT INTO students (name, department, year, student_id) VALUES (@name, @department, @year, @student_id)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", Name);
                cmd.Parameters.AddWithValue("@department", Department);
                cmd.Parameters.AddWithValue("@year", Year);
                cmd.Parameters.AddWithValue("@student_id", StudentID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToPage();
        }


        private void LoadStudents()
        {
            string conStr = _configuration.GetConnectionString("CollegeConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT * FROM students";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    StudentList.Add(new
                    {
                        StudentID = Convert.ToInt32(reader["student_id"]),
                        Name = reader["name"].ToString(),
                        Department = reader["department"].ToString(),
                        Year = Convert.ToInt32(reader["year"])
                    });
                }
            }
        }


        public IActionResult OnGetDelete(int id)
        {
            string conStr = _configuration.GetConnectionString("CollegeConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "DELETE FROM students WHERE student_id = @id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToPage();
        }

        public void OnGetEdit(int id)
        {
            string conStr = _configuration.GetConnectionString("CollegeConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT * FROM students WHERE student_id = @id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    StudentID = Convert.ToInt32(reader["student_id"]);
                    Name = reader["name"].ToString();
                    Department = reader["department"].ToString();
                    Year = Convert.ToInt32(reader["year"]);
                }
            }

            IsEdit = true;
            LoadStudents();
        }

        public IActionResult OnPostUpdate()
        {
            string conStr = _configuration.GetConnectionString("CollegeConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "UPDATE students SET name=@name, department=@department, year=@year WHERE student_id=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", Name);
                cmd.Parameters.AddWithValue("@department", Department);
                cmd.Parameters.AddWithValue("@year", Year);
                cmd.Parameters.AddWithValue("@id", StudentID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToPage();
        }

    }
}
