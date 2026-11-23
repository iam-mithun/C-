using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;

namespace StudentManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolApiController : ControllerBase
    {
        private readonly SchoolDbContext _context;
        public SchoolApiController(SchoolDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetSchools()
        {
            return Ok(_context.Schools.ToList());
        }
    }
}
