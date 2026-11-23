using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;

namespace StudentManagementSystem.Controllers
{
    [Route("api/[controller]")]
    public class StaffApiController : ControllerBase
    {
        private readonly SchoolDbContext _context;

        public StaffApiController(SchoolDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetStaff()
        {
            return Ok(_context.Staffs.ToList());
        }
    }
}
