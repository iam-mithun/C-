using fifthWebAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace fifthWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController:ControllerBase
    {

        [HttpPost]
        public string AddStudent([FromBody]Student student)
        {
            return $"Creating a new student with Name: {student.Name}, Register No: {student.RegNo}, Department: {student.Department}";
        }

        [HttpGet]
        public string ReadStudent()
        {
            return "Reading from students database";
        }

    }
}
