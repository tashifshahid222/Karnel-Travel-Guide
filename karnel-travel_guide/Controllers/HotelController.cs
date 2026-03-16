using karnel_travel_guide.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace karnel_travel_guide.Controllers
{
    public class HotelController : Controller
    {
        private readonly AppDbContext _context;

        public HotelController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? search, int page = 1)
        {
            int pageSize = 9;

            // ✅ Sirf Active aur Pending show karo — Inactive bilkul hide
            var query = _context.Hotels
                .Where(h => h.Status != "Inactive")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var q = search.Trim().ToLower();
                query = query.Where(h =>
                    h.Hotel_Name.ToLower().Contains(q) ||
                    h.Location.ToLower().Contains(q));
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var hotels = query
                .OrderByDescending(h => h.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;

            return View(hotels);
        }

        public IActionResult Details(int id)
        {
            var hotel = _context.Hotels
                .Include(h => h.RoomTypes)
                .FirstOrDefault(h => h.Id == id);

            if (hotel == null)
            {
                TempData["error"] = "Hotel not found";
                return RedirectToAction("Index");
            }

            return View(hotel);
        }
    }
}