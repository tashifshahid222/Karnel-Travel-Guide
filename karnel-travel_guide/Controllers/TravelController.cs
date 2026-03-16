using Microsoft.AspNetCore.Mvc;

namespace karnel_travel_guide.Controllers
{
    public class TravelController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
