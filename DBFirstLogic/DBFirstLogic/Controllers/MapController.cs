using Microsoft.AspNetCore.Mvc;

namespace DBFirstLogic.Controllers
{
    public class MapController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Lat = 11.0168;
            ViewBag.Lng = 76.9558;
            ViewBag.Place = "Coimbatore";
            return View();
        }
    }
}
