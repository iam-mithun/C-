using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string productName, string category)
        {
            ViewBag.ProductName = productName;
            ViewBag.Category = category;
            return View();
        }
    }
}
