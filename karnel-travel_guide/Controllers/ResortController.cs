using karnel_travel_guide.Models;
using Microsoft.AspNetCore.Mvc;

namespace karnel_travel_guide.Controllers
{
    public class ResortController : Controller
    {
        private readonly AppDbContext _context;

        public ResortController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? search, int page = 1)
        {
            int pageSize = 9;
            var query = _context.Resorts.AsQueryable();

            // ✅ Sirf Active resorts show karo
            query = query.Where(r => r.Status == "Active");

            if (!string.IsNullOrWhiteSpace(search))
            {
                var q = search.Trim().ToLower();
                query = query.Where(r =>
                    r.Resort_Name.ToLower().Contains(q) ||
                    r.Location.ToLower().Contains(q) ||
                    r.Category.ToLower().Contains(q));
            }
            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            var resorts = query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;
            return View(resorts);
        }

        public IActionResult Details(int id)
        {
            var resort = _context.Resorts.Find(id);
            if (resort == null)
            {
                TempData["error"] = "Resort not found";
                return RedirectToAction("Index");
            }

            // Same category se similar resorts fetch karo
            var similarResorts = _context.Resorts
                .Where(r => r.Id != id && r.Category == resort.Category)
                .Take(3)
                .ToList();

            // Agar 3 se kam mila toh baaki fill karo
            if (similarResorts.Count < 3)
            {
                var existingIds = similarResorts.Select(r => r.Id).ToList();
                existingIds.Add(id);

                var remaining = _context.Resorts
                    .Where(r => !existingIds.Contains(r.Id))
                    .Take(3 - similarResorts.Count)
                    .ToList();

                similarResorts.AddRange(remaining);
            }

            ViewBag.SimilarResorts = similarResorts;
            return View(resort);
        }
    }
}