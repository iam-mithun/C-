using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MVC_Project1.Models;
using System.Data.SqlTypes;
using System.Diagnostics;

namespace MVC_Project1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration, ILogger<HomeController> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<Student> students = new List<Student>();
            string conStr = _configuration.GetConnectionString("CollegeConnection");

            using(SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT * FROM students";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        StudentId = Convert.ToInt32(reader["student_id"]),
                        Name = reader["name"].ToString(),
                        Dept = reader["department"].ToString(),
                        Year = Convert.ToInt32(reader["year"])
                    });
                }
            }
            return View(students);
        }

        [HttpPost]
        public IActionResult Add(Student student)
        {
            string conStr = _configuration.GetConnectionString("CollegeConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "INSERT INTO students (name, department, year) VALUES (@name, @department, @year)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", student.Name);
                cmd.Parameters.AddWithValue("@department", student.Dept);
                cmd.Parameters.AddWithValue("@year", student.Year);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            string conStr = _configuration.GetConnectionString("CollegeConnection");

            using(SqlConnection con = new SqlConnection(conStr)) 
            {
                string query = "DELETE FROM students WHERE student_id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
