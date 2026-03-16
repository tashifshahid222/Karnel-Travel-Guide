using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using karnel_travel_guide.Models;

namespace karnel_travel_guide.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly AppDbContext _context;

        public RestaurantController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? search, int page = 1)
        {
            int pageSize = 9;

            // ✅ Active + Pending dono fetch karo
            var query = _context.Restaurants
                .Where(r => r.Status == "Active" || r.Status == "Pending")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var q = search.Trim().ToLower();
                query = query.Where(r =>
                    r.Restaurant_Name.ToLower().Contains(q) ||
                    r.CuisineType.ToLower().Contains(q) ||
                    r.Location.ToLower().Contains(q));
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var restaurants = query
                .OrderByDescending(r => r.RestaurantId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;

            return View(restaurants);
        }

        public IActionResult Details(int id)
        {
            // ✅ Pending restaurant ka details bhi open ho
            var restaurant = _context.Restaurants
                .Include(r => r.MenuCategories)
                    .ThenInclude(c => c.MenuItems)
                .FirstOrDefault(r => r.RestaurantId == id &&
                    (r.Status == "Active" || r.Status == "Pending"));

            if (restaurant == null)
                return NotFound();

            return View(restaurant);
        }
    }
}