using karnel_travel_guide.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace karnel_travel_guide.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            // Featured destinations for homepage
            var featuredDestinations = _context.Destination
                .Where(d => d.Status == "Active" && d.IsFeatured)
                .OrderByDescending(d => d.CreatedAt)
                .Take(3)  // show 3 featured cards
                .ToList();

            // Normal destinations
            var destinations = _context.Destination
                .Where(d => d.Status == "Active")
                .OrderByDescending(d => d.CreatedAt)
                .Take(6)
                .ToList();

            ViewBag.FeaturedDestinations = featuredDestinations;
            ViewBag.Destinations = destinations;

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Blog()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(Messages message)
        {
            if (ModelState.IsValid)
            {
                message.CreatedAt = DateTime.Now;
                message.IsReplied = false;
                _context.Contact.Add(message);
                _context.SaveChanges();
                TempData["success"] = "Message sent successfully!";
                return RedirectToAction("Contact");
            }
            return View(message);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}