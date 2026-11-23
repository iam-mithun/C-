using Microsoft.AspNetCore.Mvc;

namespace SecondWebAPI.Controllers
{
    [ApiController]
    public class StudentsController:ControllerBase
    {
        [HttpPost]
        [Route("/students/create")]
        public string PostStudent()
        {
            return "Student was successfully created with the POST method. This method is similiar to Create Method in SQL";
        }

        [HttpGet]
        [Route("/students/read")]
        public string GetClients()
        {
            return "Reading students from the database. coz GET method is used to read data from the database.";
        }

        [HttpGet]
        [Route("/students/read/{id}")]
        public string GetStudents(int id)
        {
            return $"Read student with register No: {id}. This is run from the Get Method, coz it is used to read data from the database.";
        }


        [HttpPut]
        [Route("/students/update")]
        public string AddStudents()
        {
            return "This is the PUT method, which is used to update an elements in the database.";
        }

        [HttpPut]
        [Route("/students/update/{id}")]
        public string PutStudents(int id)
        {
            return $"This method is used to update a value in the database. here we use the unique id:{id} to identify a specific data to modify it.";
        }

        [HttpDelete]
        [Route("/students/delete/{id}")]
        public string DeleteStudents(int id)
        {
            return "This is the DELETE Method which allows to run the Delete operation in the CRUD Operations. here we are passing a unique id as the parameter to delete a data with its unique it";
        }
        

    }
}
