using Microsoft.AspNetCore.Mvc;

namespace Learning1.Controllers
{
    public class ItemController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string name, string regno)
        {
            ViewBag.Name = name;
            ViewBag.RegNo = regno;
            return View();
        }
    }
}
