using Learning.Models;
using Microsoft.AspNetCore.Mvc;

namespace Learning.Controllers
{
    public class MobilesController : Controller
    {
        public IActionResult Overview()
        {
            var mobile = new Mobile() { Name = "Mouse" };
            return View(mobile);
        }
    }
}
