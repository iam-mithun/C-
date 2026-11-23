using Microsoft.AspNetCore.Mvc;
using TestReactASP2.Models;

namespace TestReactASP2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class CollegeApiController:ControllerBase
    {
        private readonly CollegeDbContext _context;

        public CollegeApiController(CollegeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetCollege()
        {
            return Ok(_context.Colleges.ToList());
        }
    }
}
