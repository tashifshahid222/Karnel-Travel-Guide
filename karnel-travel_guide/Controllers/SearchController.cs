using karnel_travel_guide.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace karnel_travel_guide.Controllers
{
    public class SearchController : Controller
    {
        private readonly AppDbContext _context;

        public SearchController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Search/Index
        public IActionResult Index()
        {
            return View(new SearchResultsViewModel());
        }

        // GET: /Search/Go?query=lahore&filter=all
        [HttpGet]
        public async Task<IActionResult> Go(string query, string filter = "all")
        {
            if (string.IsNullOrWhiteSpace(query))
                return RedirectToAction("Index");

            var q = query.Trim().ToLower();

            var vm = new SearchResultsViewModel
            {
                Query = query,
                ActiveFilter = filter,
                SearchPerformed = true
            };

            if (filter == "all" || filter == "destinations")
            {
                vm.Destinations = await _context.Destination
                    .Where(d => d.Status != "Inactive" && (
                        d.Destination_Name.ToLower().Contains(q) ||
                        d.Location.ToLower().Contains(q) ||
                        d.Province.ToLower().Contains(q)))
                    .Take(9)
                    .ToListAsync();
            }

            if (filter == "all" || filter == "hotels")
            {
                vm.Hotels = await _context.Hotels
                    .Where(h => h.Status != "Inactive" && (
                        h.Hotel_Name.ToLower().Contains(q) ||
                        h.Location.ToLower().Contains(q)))
                    .Take(9)
                    .ToListAsync();
            }

            if (filter == "all" || filter == "restaurants")
            {
                vm.Restaurants = await _context.Restaurants
                    .Where(r => r.Status != "Inactive" && (
                        r.Restaurant_Name.ToLower().Contains(q) ||
                        r.CuisineType.ToLower().Contains(q) ||
                        r.Location.ToLower().Contains(q)))
                    .Take(9)
                    .ToListAsync();
            }

            if (filter == "all" || filter == "resorts")
            {
                vm.Resorts = await _context.Resorts
                    .Where(r =>
                        r.Resort_Name.ToLower().Contains(q) ||
                        r.Location.ToLower().Contains(q) ||
                        r.Category.ToLower().Contains(q))
                    .Take(9)
                    .ToListAsync();
            }

            return View("Index", vm);
        }
    }
}