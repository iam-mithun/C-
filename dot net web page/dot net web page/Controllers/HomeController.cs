using Microsoft.AspNetCore.Mvc;

namespace dot_net_web_page.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Welcome()
        {
            return Content("<h1>Welcome action! from Home Controller!!!</h1>", "text/html");
        }

        [Route("Home/Custom/{name}")]
        public IActionResult Custom(string? name)
        {
            if(string.IsNullOrEmpty(name))
            {
                
                return Content("<h1>Welcome Guest</h1>");
            }
            else
            {
                return Content("<h1>Welcome!</h1>" + name, "text/html");
            }
        }

        public IActionResult Welcome(int id)
        {
            return Content("Welcome user: ", id.ToString());
        }
    }
}
