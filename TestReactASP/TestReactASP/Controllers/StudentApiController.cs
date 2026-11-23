using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestReactASP.Controllers;
using TestReactASP.Models;

namespace TestReactASP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentApiController : ControllerBase
    {
        private readonly StudentDbContext _context;

        public StudentApiController(StudentDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Students.ToList());
        }

        [HttpPost]
        public  IActionResult GetStudents([FromBody] Student s)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Students.Add(s);
            _context.SaveChanges();
            return Ok(s);
        }
    }
}

//StudentApiController: ControllerBase

//private readonly StudentDbContext _context;

//public StudentApiController(StudentDbContext context)
//{
//    _context = context;
//}

//Ok(_context.Students.ToList());