using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using TestReactASP2.Models;

namespace TestReactASP2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentApiController:ControllerBase
    {
        private readonly CollegeDbContext _context;

        public StudentApiController(CollegeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(_context.Students.ToList());
        }
    }
}
