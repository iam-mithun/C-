using Microsoft.AspNetCore.Mvc;

namespace fourthWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController
    {
        [HttpGet]
        public string GetStudent()
        {
            return "Read client from the database";
        }

        [HttpGet("{id}")]
        public string GetStudent(int id)
        {
            return "Read data from the database with id: " + id;
        }

        [HttpGet("{id}/{name}")]
        public string GetClient(int id, [FromRoute] string name)
        {
            return $"Reading student by id: {id} and his name is: {name}";
        }

        //This runs with key value pairs, we pass the name value in the postman with the key field as name
        //and the value field as mithun.
        //OUTPUT: Creating student by id: 22502732, Name: mithun
        [HttpPost("{id}")]
        public string CreateStudent(int id, [FromQuery] string name)
        {
            return $"Creating student by id: {id}, Name: {name}";
        }

        [HttpPut("{id}")]
        public string UpdateStudent(int id, [FromHeader(Name = "stud_name")]string name)
        {
            return $"Updating the student from the databse with id: {id} and the name is: {name}";
        }
    }
}
