using Microsoft.AspNetCore.Mvc;

namespace dot_net_web_page.Controllers
{
    public class ViewController : Controller
    {

        
        public IActionResult ViewPage()
        {
            return Content("<h1>This is the view Page Action!</h1>", "text/html");
        }
    }
}
