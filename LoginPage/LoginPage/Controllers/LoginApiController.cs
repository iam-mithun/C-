using LoginPage.Data;
using Microsoft.AspNetCore.Mvc;

namespace LoginPage.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginApiController : ControllerBase
    {
        private readonly LoginDbContext _context;

        public LoginApiController(LoginDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetLoginDetails()
        {
            return Ok(_context.Login.ToList());
        }

    }
}
