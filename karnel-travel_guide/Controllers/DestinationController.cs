using karnel_travel_guide.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace karnel_travel_guide.Controllers
{
    public class DestinationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DestinationController> _logger;

        public DestinationController(AppDbContext context, ILogger<DestinationController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            int pageSize = 9;
            try
            {
                // ✅ Sirf Active aur Pending fetch karo — Inactive hide
                var query = _context.Destination
                    .Where(d => d.Status == "Active" || d.Status == "Pending")
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var q = search.Trim().ToLower();
                    query = query.Where(d =>
                        d.Destination_Name.ToLower().Contains(q) ||
                        d.Location.ToLower().Contains(q) ||
                        d.Province.ToLower().Contains(q));
                }

                int totalItems = await query.CountAsync();
                int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

                var destinations = await query
                    .OrderByDescending(d => d.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.Search = search;

                return View(destinations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving destinations");
                return View(new List<Destination>());
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            try
            {
                // ✅ Inactive destination ka details page nahi khulega
                var destination = await _context.Destination
                    .FirstOrDefaultAsync(d => d.Id == id &&
                        (d.Status == "Active" || d.Status == "Pending"));

                if (destination == null) return RedirectToAction("Index");

                // Same province se similar destinations
                var similarDestinations = await _context.Destination
                    .Where(d => d.Id != id &&
                           d.Province == destination.Province &&
                           (d.Status == "Active" || d.Status == "Pending")) // ✅ yahan bhi filter
                    .Take(4)
                    .ToListAsync();

                if (similarDestinations.Count < 4)
                {
                    var existingIds = similarDestinations.Select(d => d.Id).ToList();
                    existingIds.Add(id.Value);

                    var remaining = await _context.Destination
                        .Where(d => !existingIds.Contains(d.Id) &&
                               (d.Status == "Active" || d.Status == "Pending")) // ✅ yahan bhi filter
                        .Take(4 - similarDestinations.Count)
                        .ToListAsync();

                    similarDestinations.AddRange(remaining);
                }

                ViewBag.SimilarDestinations = similarDestinations;
                return View(destination);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving destination details");
                return RedirectToAction("Index");
            }
        }
    }
}