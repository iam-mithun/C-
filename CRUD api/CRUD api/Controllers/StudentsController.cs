using CRUD_api.Data;
using CRUD_api.Models;
using CRUD_api.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public StudentsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllStudents()
        {
            var allStudents = dbContext.Students.ToList();

            return Ok(allStudents);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetStudentByID(Guid id)
        {
            var student = dbContext.Students.Find(id);

            if(student is null)
            {
                return NotFound();
            }

            return Ok(student);

        }

        [HttpPost]
        public IActionResult AddStudents(AddStudentDto addStudentDto)
        {
            var studentEntity = new Student()
            {
                Name = addStudentDto.Name,
                Email = addStudentDto.Email,
                Phone = addStudentDto.Phone,
                Salary = addStudentDto.Salary
            };

            dbContext.Students.Add(studentEntity);

            dbContext.SaveChanges();

            return Ok(studentEntity);

        }


        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateStudent(Guid id, UpdateStudentDto updateStudentDto)
        {
            var student = dbContext.Students.Find(id);

            if(student is null)
            {
                return NotFound();
            }

            student.Name = updateStudentDto.Name;
            student.Email = updateStudentDto.Email;
            student.Phone = updateStudentDto.Phone;
            student.Salary = (decimal)updateStudentDto.Salary;

            dbContext.SaveChanges();

            return Ok(student);

        }

        [HttpDelete]
        [Route("{id : guid}")]
        public IActionResult DeleteStudent(Guid id)
        {
            var student = dbContext.Students.Find(id);

            if(student is null)
            {
                return NotFound();
            }

            dbContext.Students.Remove(student);
            dbContext.SaveChanges();

            return Ok(student);
        }

    }
}
