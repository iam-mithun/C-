using CRUD_React.js.Data;
using CRUD_React.js.Models.DTOs;
using CRUD_React.js.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_React.js.Controllers { 
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        public readonly ApplicationDbContext dbContext;

        public StudentsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        //CREATE
        [HttpPost]
        public IActionResult AddStudent(AddStudentDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Department = dto.Department
            };

            dbContext.Students.Add(student);
            dbContext.SaveChanges();

            return Ok(student);
        }


        //READ  -  ALL STUDENTS
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(dbContext.Students.ToList());
        }


        //READ - PARTICULAR STUDENT WITH ID
        [HttpGet("{id:int}")]
        public IActionResult GetStudentByID(int id)
        {
            var student = dbContext.Students.Find(id);
            if(student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }


        //UPDATE  STUDENT WITH ID
        [HttpPut("{id:int}")]
        public IActionResult UpdateStudent(UpdateStudentDto dto, int id)
        {
            var student = dbContext.Students.Find(id);
            if (student == null) return NotFound();

            student.Name = dto.Name;
            student.Email = dto.Email;
            student.Phone = dto.Phone;
            student.Department = dto.Department;

            dbContext.SaveChanges();

            return Ok(student);
        }


        //DELETE - STUDENT WITH ID
        [HttpDelete("{id:int}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = dbContext.Students.Find(id);

            if (student == null) return NotFound();

            dbContext.Students.Remove(student);

            dbContext.SaveChanges();

            return Ok(student);
        }

    }
}
