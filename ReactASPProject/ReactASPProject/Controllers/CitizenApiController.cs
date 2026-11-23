using Microsoft.AspNetCore.Mvc;
using ReactASPProject.Models;

namespace ReactASPProject.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CitizenApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CitizenApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Citizens.ToList());
        }

        [HttpPost]
        public IActionResult AddCitizen([FromBody] Citizen c) 
        {
            _context.Citizens.Add(c);
            _context.SaveChanges();
            return Ok(c);
        }

    }
}
