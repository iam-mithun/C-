using Microsoft.AspNetCore.Mvc;

namespace thirdWebAPI.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class StudentController:ControllerBase
    {
        [HttpGet]
        public string GetStudents()
        {
            return "Reading students from the database";
        }

        [HttpGet("{id}")]
        public string GetStudent(int id)
        {
            return $"Reading student fom the database with id: {id}";
        }

        [HttpPost]
        public string UpdateStudent()
        {
            return "Update student in the database";
        }

        [HttpPost("{id}")]
        public string UpdateStudent(int id)
        {
            return $"Update student from the table wit id: {id}";
        }

        [HttpDelete]
        public string DeleteStudent()
        {
            return "Allows to delete student from the database";
        }

        [HttpDelete("{id}")]
        public string DeleteStudent(int id)
        {
            return $"Delete student from the database with id: {id}";
        }
    }
}
