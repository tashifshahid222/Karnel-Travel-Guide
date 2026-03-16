using karnel_travel_guide.Filters;
using karnel_travel_guide.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace karnel_travel_guide.Controllers
{
    [AdminAuthorize]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<AdminController> _logger;
        private readonly IConfiguration _config;

        public AdminController(AppDbContext context, IWebHostEnvironment webHostEnvironment,
            ILogger<AdminController> logger, IConfiguration config)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
            _config = config;
        }

        // ═══════════════════════════════════════════════════════
        // DASHBOARD
        // ═══════════════════════════════════════════════════════
        public async Task<IActionResult> Index()
        {
            ViewBag.DestinationCount = await _context.Destination.CountAsync();
            ViewBag.HotelCount = await _context.Hotels.CountAsync();
            ViewBag.ResortCount = await _context.Resorts.CountAsync();
            ViewBag.RestaurantCount = await _context.Restaurants.CountAsync();
            ViewBag.UserCount = await _context.Users.CountAsync();
            ViewBag.MessageCount = await _context.Contact.CountAsync();
            return View();
        }

        // ═══════════════════════════════════════════════════════
        // DESTINATION CRUD
        // ═══════════════════════════════════════════════════════

        public IActionResult Destination() => View();

        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 1048576000)]
        [RequestSizeLimit(1048576000)]
        public async Task<IActionResult> Destination(Destination model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Destination_Name))
                    ModelState.AddModelError("Destination_Name", "Destination name is required");

                if (model.Price <= 0)
                    ModelState.AddModelError("Price", "Price must be greater than 0");

                if (!ModelState.IsValid) return View(model);

                var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "admin_images", "destinations_images");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

                model.MainImage_Url = string.Empty;
                if (model.MainImage != null && model.MainImage.Length > 0)
                {
                    var ext = Path.GetExtension(model.MainImage.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext)) { ModelState.AddModelError("MainImage", $"File type '{ext}' not allowed."); return View(model); }
                    var fileName = Guid.NewGuid() + "_" + Path.GetFileName(model.MainImage.FileName);
                    using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create))
                        await model.MainImage.CopyToAsync(stream);
                    model.MainImage_Url = "/admin_images/destinations_images/" + fileName;
                }

                model.Destination_Images_Urls = string.Empty;
                if (model.Destination_Images != null && model.Destination_Images.Count > 0)
                {
                    var paths = new List<string>();
                    foreach (var file in model.Destination_Images)
                    {
                        if (file.Length <= 0) continue;
                        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                        if (!allowedExtensions.Contains(ext)) { ModelState.AddModelError("Destination_Images", $"File type '{ext}' not allowed."); return View(model); }
                        var fileName = Guid.NewGuid() + "_" + Path.GetFileName(file.FileName);
                        using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create))
                            await file.CopyToAsync(stream);
                        paths.Add("/admin_images/destinations_images/" + fileName);
                    }
                    if (paths.Count > 0) model.Destination_Images_Urls = string.Join(",", paths);
                }

                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;
                model.Description = model.Description ?? string.Empty;
                model.Location = model.Location ?? string.Empty;
                model.Province = model.Province ?? string.Empty;
                model.Duration = model.Duration ?? string.Empty;
                model.GroupSize = model.GroupSize ?? string.Empty;
                model.Language = model.Language ?? string.Empty;
                model.Transport = model.Transport ?? string.Empty;

                _context.Destination.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Destination_List");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving destination");
                ModelState.AddModelError("", "Error: " + ex.Message);
                return View(model);
            }
        }

        public IActionResult Destination_List()
        {
            var destinations = _context.Destination.OrderByDescending(d => d.CreatedAt).ToList();
            return View(destinations);
        }

        public IActionResult Destination_Edit(int id)
        {
            var destination = _context.Destination.Find(id);
            if (destination == null) { TempData["error"] = "Destination not found"; return RedirectToAction("Destination_List"); }
            return View(destination);
        }

        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 1048576000)]
        [RequestSizeLimit(1048576000)]
        public async Task<IActionResult> Destination_Edit(int id, Destination model)
        {
            if (id != model.Id) { TempData["error"] = "Invalid ID"; return RedirectToAction("Destination_List"); }
            try
            {
                var destination = _context.Destination.Find(id);
                if (destination == null) { TempData["error"] = "Not found"; return RedirectToAction("Destination_List"); }

                destination.Destination_Name = model.Destination_Name ?? destination.Destination_Name;
                destination.Description = model.Description ?? string.Empty;
                destination.Location = model.Location ?? string.Empty;
                destination.Province = model.Province ?? string.Empty;
                destination.Duration = model.Duration ?? string.Empty;
                destination.GroupSize = model.GroupSize ?? string.Empty;
                destination.Language = model.Language ?? string.Empty;
                destination.Transport = model.Transport ?? string.Empty;
                destination.Price = model.Price;
                destination.Days = model.Days;
                destination.Status = model.Status ?? destination.Status;
                destination.IsFeatured = model.IsFeatured;
                destination.UpdatedAt = DateTime.Now;

                var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "admin_images", "destinations_images");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

                if (model.MainImage != null && model.MainImage.Length > 0)
                {
                    var ext = Path.GetExtension(model.MainImage.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext)) { TempData["error"] = $"File type '{ext}' not allowed."; return RedirectToAction("Destination_Edit", new { id }); }
                    if (!string.IsNullOrEmpty(destination.MainImage_Url)) { var old = Path.Combine(_webHostEnvironment.WebRootPath, destination.MainImage_Url.TrimStart('/')); if (System.IO.File.Exists(old)) System.IO.File.Delete(old); }
                    var fileName = Guid.NewGuid() + "_" + Path.GetFileName(model.MainImage.FileName);
                    using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await model.MainImage.CopyToAsync(stream);
                    destination.MainImage_Url = "/admin_images/destinations_images/" + fileName;
                }

                if (model.Destination_Images != null && model.Destination_Images.Count > 0)
                {
                    var paths = new List<string>();
                    foreach (var file in model.Destination_Images)
                    {
                        if (file.Length <= 0) continue;
                        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                        if (!allowedExtensions.Contains(ext)) { TempData["error"] = $"File type '{ext}' not allowed."; return RedirectToAction("Destination_Edit", new { id }); }
                        var fileName = Guid.NewGuid() + "_" + Path.GetFileName(file.FileName);
                        using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await file.CopyToAsync(stream);
                        paths.Add("/admin_images/destinations_images/" + fileName);
                    }
                    if (paths.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(destination.Destination_Images_Urls))
                            foreach (var old in destination.Destination_Images_Urls.Split(',')) { var p = Path.Combine(_webHostEnvironment.WebRootPath, old.Trim().TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }
                        destination.Destination_Images_Urls = string.Join(",", paths);
                    }
                }

                _context.Destination.Update(destination);
                await _context.SaveChangesAsync();
                return RedirectToAction("Destination_List");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating destination");
                TempData["error"] = "Error: " + ex.Message;
                return RedirectToAction("Destination_Edit", new { id });
            }
        }

        public IActionResult Destination_Delete(int id)
        {
            var destination = _context.Destination.Find(id);
            if (destination == null) { TempData["error"] = "Not found"; return RedirectToAction("Destination_List"); }
            return View(destination);
        }

        [HttpPost, ActionName("Destination_Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var destination = _context.Destination.Find(id);
                if (destination == null) { TempData["error"] = "Not found"; return RedirectToAction("Destination_List"); }

                if (!string.IsNullOrEmpty(destination.MainImage_Url)) { var p = Path.Combine(_webHostEnvironment.WebRootPath, destination.MainImage_Url.TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }
                if (!string.IsNullOrEmpty(destination.Destination_Images_Urls))
                    foreach (var img in destination.Destination_Images_Urls.Split(',')) { var p = Path.Combine(_webHostEnvironment.WebRootPath, img.Trim().TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }

                _context.Destination.Remove(destination);
                await _context.SaveChangesAsync();
                return RedirectToAction("Destination_List");
            }
            catch (Exception ex) { _logger.LogError(ex, "Error deleting destination"); TempData["error"] = "Error: " + ex.Message; return RedirectToAction("Destination_List"); }
        }

        public IActionResult Destination_Detail(int id)
        {
            var destination = _context.Destination.Find(id);
            if (destination == null) { TempData["error"] = "Not found"; return RedirectToAction("Destination_List"); }
            return View(destination);
        }

        // ═══════════════════════════════════════════════════════
        // HOTEL CRUD
        // ═══════════════════════════════════════════════════════

        public IActionResult Hotel() => View();

        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 1048576000)]
        [RequestSizeLimit(1048576000)]
        public async Task<IActionResult> Hotel(Hotel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Hotel_Name)) ModelState.AddModelError("Hotel_Name", "Hotel name is required");
                if (!ModelState.IsValid) return View(model);

                var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "admin_images", "hotel_images");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

                model.MainImage_Url = string.Empty;
                if (model.MainImage != null && model.MainImage.Length > 0)
                {
                    var ext = Path.GetExtension(model.MainImage.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext)) { ModelState.AddModelError("MainImage", $"File type '{ext}' not allowed."); return View(model); }
                    var fileName = Guid.NewGuid() + "_" + Path.GetFileName(model.MainImage.FileName);
                    using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await model.MainImage.CopyToAsync(stream);
                    model.MainImage_Url = "/admin_images/hotel_images/" + fileName;
                }

                model.Hotel_Images_Urls = string.Empty;
                if (model.Hotel_Images != null && model.Hotel_Images.Count > 0)
                {
                    var paths = new List<string>();
                    foreach (var file in model.Hotel_Images)
                    {
                        if (file.Length <= 0) continue;
                        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                        if (!allowedExtensions.Contains(ext)) { ModelState.AddModelError("Hotel_Images", $"File type '{ext}' not allowed."); return View(model); }
                        var fileName = Guid.NewGuid() + "_" + Path.GetFileName(file.FileName);
                        using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await file.CopyToAsync(stream);
                        paths.Add("/admin_images/hotel_images/" + fileName);
                    }
                    if (paths.Count > 0) model.Hotel_Images_Urls = string.Join(",", paths);
                }

                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;
                model.Location = model.Location ?? string.Empty;
                model.Hotel_Description = model.Hotel_Description ?? string.Empty;
                model.Status = model.Status ?? "Active";

                _context.Hotels.Add(model);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Hotel added successfully!";
                return RedirectToAction("Hotel_List");
            }
            catch (Exception ex) { _logger.LogError(ex, "Error saving hotel"); ModelState.AddModelError("", "Error: " + ex.Message); return View(model); }
        }

        public IActionResult Hotel_List()
        {
            var hotels = _context.Hotels
                .Include(h => h.RoomTypes)   // ← yeh add karo
                .OrderByDescending(h => h.CreatedAt)
                .ToList();
            return View(hotels);
        }

        public IActionResult Hotel_Detail(int id)
        {
            var hotel = _context.Hotels.Find(id);
            if (hotel == null) { TempData["error"] = "Hotel not found"; return RedirectToAction("Hotel_List"); }
            return View(hotel);
        }

        public IActionResult Hotel_Edit(int id)
        {
            var hotel = _context.Hotels.Find(id);
            if (hotel == null) { TempData["error"] = "Hotel not found"; return RedirectToAction("Hotel_List"); }
            return View(hotel);
        }

        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 1048576000)]
        [RequestSizeLimit(1048576000)]
        public async Task<IActionResult> Hotel_Edit(int id, Hotel model)
        {
            if (id != model.Id) return RedirectToAction("Hotel_List");
            try
            {
                var hotel = _context.Hotels.Find(id);
                if (hotel == null) { TempData["error"] = "Hotel not found"; return RedirectToAction("Hotel_List"); }

                hotel.Hotel_Name = model.Hotel_Name ?? hotel.Hotel_Name;
                hotel.Location = model.Location ?? string.Empty;
                hotel.Rating = model.Rating;
                hotel.Hotel_Description = model.Hotel_Description ?? string.Empty;
                hotel.CheckInTime = model.CheckInTime;
                hotel.CheckOutTime = model.CheckOutTime;
                hotel.Status = model.Status ?? hotel.Status;
                hotel.UpdatedAt = DateTime.Now;

                var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "admin_images", "hotel_images");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

                if (model.MainImage != null && model.MainImage.Length > 0)
                {
                    var ext = Path.GetExtension(model.MainImage.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext)) { TempData["error"] = $"File type '{ext}' not allowed."; return RedirectToAction("Hotel_Edit", new { id }); }
                    if (!string.IsNullOrEmpty(hotel.MainImage_Url)) { var old = Path.Combine(_webHostEnvironment.WebRootPath, hotel.MainImage_Url.TrimStart('/')); if (System.IO.File.Exists(old)) System.IO.File.Delete(old); }
                    var fileName = Guid.NewGuid() + "_" + Path.GetFileName(model.MainImage.FileName);
                    using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await model.MainImage.CopyToAsync(stream);
                    hotel.MainImage_Url = "/admin_images/hotel_images/" + fileName;
                }

                if (model.Hotel_Images != null && model.Hotel_Images.Count > 0)
                {
                    var paths = new List<string>();
                    foreach (var file in model.Hotel_Images)
                    {
                        if (file.Length <= 0) continue;
                        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                        if (!allowedExtensions.Contains(ext)) { TempData["error"] = $"File type '{ext}' not allowed."; return RedirectToAction("Hotel_Edit", new { id }); }
                        var fileName = Guid.NewGuid() + "_" + Path.GetFileName(file.FileName);
                        using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await file.CopyToAsync(stream);
                        paths.Add("/admin_images/hotel_images/" + fileName);
                    }
                    if (paths.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(hotel.Hotel_Images_Urls))
                            foreach (var old in hotel.Hotel_Images_Urls.Split(',')) { var p = Path.Combine(_webHostEnvironment.WebRootPath, old.Trim().TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }
                        hotel.Hotel_Images_Urls = string.Join(",", paths);
                    }
                }

                _context.Hotels.Update(hotel);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Hotel updated successfully!";
                return RedirectToAction("Hotel_List");
            }
            catch (Exception ex) { _logger.LogError(ex, "Error updating hotel"); TempData["error"] = "Error: " + ex.Message; return RedirectToAction("Hotel_Edit", new { id }); }
        }

        public IActionResult Hotel_Delete(int id)
        {
            var hotel = _context.Hotels.Find(id);
            if (hotel == null) { TempData["error"] = "Hotel not found"; return RedirectToAction("Hotel_List"); }
            return View(hotel);
        }

        // ✅ SINGLE Hotel_DeleteConfirmed — duplicate remove kiya, RoomTypes bhi delete karta hai
        [HttpPost, ActionName("Hotel_Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hotel_DeleteConfirmed(int id)
        {
            try
            {
                var hotel = _context.Hotels
                    .Include(h => h.RoomTypes)
                    .FirstOrDefault(h => h.Id == id);

                if (hotel == null) { TempData["error"] = "Hotel not found"; return RedirectToAction("Hotel_List"); }

                // RoomType images + records delete karo
                foreach (var room in hotel.RoomTypes)
                {
                    if (!string.IsNullOrEmpty(room.RoomImage_Url))
                    { var p = Path.Combine(_webHostEnvironment.WebRootPath, room.RoomImage_Url.TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }
                }
                _context.RoomTypes.RemoveRange(hotel.RoomTypes);

                // Gallery images delete karo
                if (!string.IsNullOrEmpty(hotel.Hotel_Images_Urls))
                    foreach (var img in hotel.Hotel_Images_Urls.Split(',')) { var p = Path.Combine(_webHostEnvironment.WebRootPath, img.Trim().TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }

                // Main image delete karo
                if (!string.IsNullOrEmpty(hotel.MainImage_Url))
                { var p = Path.Combine(_webHostEnvironment.WebRootPath, hotel.MainImage_Url.TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }

                _context.Hotels.Remove(hotel);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Hotel deleted successfully!";
                return RedirectToAction("Hotel_List");
            }
            catch (Exception ex) { _logger.LogError(ex, "Error deleting hotel"); TempData["error"] = "Error: " + ex.Message; return RedirectToAction("Hotel_List"); }
        }

        // ═══════════════════════════════════════════════════════
        // ROOMTYPE CRUD  ✅ RoomTypes → RoomType (model class naam fix)
        // ═══════════════════════════════════════════════════════

        public IActionResult RoomType(int hotelId)
        {
            ViewBag.HotelId = hotelId;
            ViewBag.HotelName = _context.Hotels.Find(hotelId)?.Hotel_Name;
            return View();
        }

        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 1048576000)]
        [RequestSizeLimit(1048576000)]
        public async Task<IActionResult> RoomType(RoomType model)   // ✅ RoomTypes → RoomType
        {
            try
            {
                if (!ModelState.IsValid) { ViewBag.HotelId = model.HotelId; return View(model); }

                if (model.RoomImage != null && model.RoomImage.Length > 0)
                {
                    var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "admin_images", "room_images");
                    if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    var ext = Path.GetExtension(model.RoomImage.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext)) { ModelState.AddModelError("RoomImage", $"File type '{ext}' not allowed."); ViewBag.HotelId = model.HotelId; return View(model); }
                    var fileName = Guid.NewGuid() + "_" + Path.GetFileName(model.RoomImage.FileName);
                    using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await model.RoomImage.CopyToAsync(stream);
                    model.RoomImage_Url = "/admin_images/room_images/" + fileName;
                }

                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;
                _context.RoomTypes.Add(model);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Room type added successfully!";
                return RedirectToAction("RoomType_List", new { hotelId = model.HotelId });
            }
            catch (Exception ex) { _logger.LogError(ex, "Error saving room type"); ModelState.AddModelError("", "Error: " + ex.Message); ViewBag.HotelId = model.HotelId; return View(model); }
        }

        public IActionResult RoomType_List(int hotelId)
        {
            var hotel = _context.Hotels.Find(hotelId);
            if (hotel == null) return RedirectToAction("Hotel_List");
            ViewBag.HotelId = hotelId;
            ViewBag.HotelName = hotel.Hotel_Name;
            var rooms = _context.RoomTypes
                .Where(r => r.HotelId == hotelId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
            return View(rooms);
        }
        public IActionResult RoomType_Detail(int id)
        {
            var room = _context.RoomTypes.Include(r => r.Hotel).FirstOrDefault(r => r.Id == id);
            if (room == null) { TempData["error"] = "Room not found"; return RedirectToAction("Hotel_List"); }
            return View(room);
        }
        public IActionResult RoomType_Edit(int id)
        {
            var room = _context.RoomTypes.Find(id);
            if (room == null) { TempData["error"] = "Room not found"; return RedirectToAction("Hotel_List"); }
            ViewBag.HotelId = room.HotelId;
            return View(room);
        }

        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 1048576000)]
        [RequestSizeLimit(1048576000)]
        public async Task<IActionResult> RoomType_Edit(int id, RoomType model)   // ✅ RoomTypes → RoomType
        {
            try
            {
                var room = _context.RoomTypes.Find(id);
                if (room == null) { TempData["error"] = "Room not found"; return RedirectToAction("Hotel_List"); }

                room.RoomName = model.RoomName;
                room.Description = model.Description ?? string.Empty;
                room.PricePerNight = model.PricePerNight;
                room.MaxGuests = model.MaxGuests;
                room.RoomSizeM2 = model.RoomSizeM2;
                room.TotalRooms = model.TotalRooms;
                room.BedType = model.BedType ?? string.Empty;
                room.HasWifi = model.HasWifi;
                room.HasAC = model.HasAC;
                room.HasTV = model.HasTV;
                room.HasBalcony = model.HasBalcony;
                room.HasJacuzzi = model.HasJacuzzi;
                room.HasKitchenette = model.HasKitchenette;
                room.HasCityView = model.HasCityView;
                room.HasBreakfast = model.HasBreakfast;
                room.Status = model.Status ?? room.Status;
                room.UpdatedAt = DateTime.Now;

                if (model.RoomImage != null && model.RoomImage.Length > 0)
                {
                    var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "admin_images", "room_images");
                    if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    var ext = Path.GetExtension(model.RoomImage.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext)) { TempData["error"] = $"File type '{ext}' not allowed."; return RedirectToAction("RoomType_Edit", new { id }); }
                    if (!string.IsNullOrEmpty(room.RoomImage_Url)) { var old = Path.Combine(_webHostEnvironment.WebRootPath, room.RoomImage_Url.TrimStart('/')); if (System.IO.File.Exists(old)) System.IO.File.Delete(old); }
                    var fileName = Guid.NewGuid() + "_" + Path.GetFileName(model.RoomImage.FileName);
                    using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await model.RoomImage.CopyToAsync(stream);
                    room.RoomImage_Url = "/admin_images/room_images/" + fileName;
                }

                _context.RoomTypes.Update(room);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Room updated successfully!";
                return RedirectToAction("RoomType_List", new { hotelId = room.HotelId });
            }
            catch (Exception ex) { _logger.LogError(ex, "Error updating room"); TempData["error"] = "Error: " + ex.Message; return RedirectToAction("RoomType_Edit", new { id }); }
        }

        [HttpPost]
        public async Task<IActionResult> RoomType_Delete(int id)
        {
            var room = _context.RoomTypes.Find(id);
            if (room == null) return RedirectToAction("Hotel_List");
            int hotelId = room.HotelId;
            if (!string.IsNullOrEmpty(room.RoomImage_Url)) { var p = Path.Combine(_webHostEnvironment.WebRootPath, room.RoomImage_Url.TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }
            _context.RoomTypes.Remove(room);
            await _context.SaveChangesAsync();
            //TempData["success"] = "Room deleted!";
            return RedirectToAction("RoomType_List", new { hotelId });
        }

        // ═══════════════════════════════════════════════════════
        // RESORT CRUD
        // ═══════════════════════════════════════════════════════

        public IActionResult Resort() => View();

        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 1048576000)]
        [RequestSizeLimit(1048576000)]
        public async Task<IActionResult> Resort(Resort model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Resort_Name)) ModelState.AddModelError("Resort_Name", "Resort name is required");
                if (model.Price <= 0) ModelState.AddModelError("Price", "Price must be greater than 0");
                if (!ModelState.IsValid) return View(model);

                var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "admin_images", "resort_images");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

                // ✅ MainImage save
                model.MainImage_Url = string.Empty;
                if (model.MainImage != null && model.MainImage.Length > 0)
                {
                    var ext = Path.GetExtension(model.MainImage.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext)) { ModelState.AddModelError("MainImage", $"File type '{ext}' not allowed."); return View(model); }
                    var fileName = Guid.NewGuid() + "_" + Path.GetFileName(model.MainImage.FileName);
                    using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await model.MainImage.CopyToAsync(stream);
                    model.MainImage_Url = "/admin_images/resort_images/" + fileName;
                }

                // ✅ Gallery Images save
                model.Resort_Images_Urls = string.Empty;
                if (model.Resort_Images != null && model.Resort_Images.Count > 0)
                {
                    var paths = new List<string>();
                    foreach (var file in model.Resort_Images)
                    {
                        if (file.Length <= 0) continue;
                        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                        if (!allowedExtensions.Contains(ext)) { ModelState.AddModelError("Resort_Images", $"File type '{ext}' not allowed."); return View(model); }
                        var fileName = Guid.NewGuid() + "_" + Path.GetFileName(file.FileName);
                        using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await file.CopyToAsync(stream);
                        paths.Add("/admin_images/resort_images/" + fileName);
                    }
                    if (paths.Count > 0) model.Resort_Images_Urls = string.Join(",", paths);
                }

                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;
                model.Location = model.Location ?? string.Empty;
                model.Category = model.Category ?? string.Empty;
                model.Resort_Description = model.Resort_Description ?? string.Empty;
                model.Status = model.Status ?? "Active"; // ✅ Status

                _context.Resorts.Add(model);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Resort added successfully!";
                return RedirectToAction("Resort_List");
            }
            catch (Exception ex) { _logger.LogError(ex, "Error saving resort"); ModelState.AddModelError("", "Error: " + ex.Message); return View(model); }
        }

        public IActionResult Resort_List()
        {
            var resorts = _context.Resorts.OrderByDescending(r => r.CreatedAt).ToList();
            return View(resorts);
        }

        public IActionResult Resort_Detail(int id)
        {
            var resort = _context.Resorts.Find(id);
            if (resort == null) { TempData["error"] = "Resort not found"; return RedirectToAction("Resort_List"); }
            return View(resort);
        }

        public IActionResult Resort_Edit(int id)
        {
            var resort = _context.Resorts.Find(id);
            if (resort == null) { TempData["error"] = "Resort not found"; return RedirectToAction("Resort_List"); }
            return View(resort);
        }

        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 1048576000)]
        [RequestSizeLimit(1048576000)]
        public async Task<IActionResult> Resort_Edit(int id, Resort model)
        {
            if (id != model.Id) return RedirectToAction("Resort_List");
            try
            {
                var resort = _context.Resorts.Find(id);
                if (resort == null) { TempData["error"] = "Resort not found"; return RedirectToAction("Resort_List"); }

                resort.Resort_Name = model.Resort_Name ?? resort.Resort_Name;
                resort.Location = model.Location ?? string.Empty;
                resort.Category = model.Category ?? string.Empty;
                resort.Rating = model.Rating;
                resort.Resort_Description = model.Resort_Description ?? string.Empty;
                resort.Price = model.Price;
                resort.RoomType = model.RoomType ?? string.Empty;
                resort.MaxGuests = model.MaxGuests;
                resort.BedType = model.BedType ?? string.Empty;
                resort.RoomSizeM2 = model.RoomSizeM2;
                resort.Status = model.Status ?? resort.Status; // ✅ Status
                resort.UpdatedAt = DateTime.Now;

                var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "admin_images", "resort_images");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

                // ✅ MainImage update
                if (model.MainImage != null && model.MainImage.Length > 0)
                {
                    var ext = Path.GetExtension(model.MainImage.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext)) { TempData["error"] = $"File type '{ext}' not allowed."; return RedirectToAction("Resort_Edit", new { id }); }
                    if (!string.IsNullOrEmpty(resort.MainImage_Url)) { var old = Path.Combine(_webHostEnvironment.WebRootPath, resort.MainImage_Url.TrimStart('/')); if (System.IO.File.Exists(old)) System.IO.File.Delete(old); }
                    var fileName = Guid.NewGuid() + "_" + Path.GetFileName(model.MainImage.FileName);
                    using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await model.MainImage.CopyToAsync(stream);
                    resort.MainImage_Url = "/admin_images/resort_images/" + fileName;
                }

                // ✅ Gallery Images update
                if (model.Resort_Images != null && model.Resort_Images.Count > 0)
                {
                    var paths = new List<string>();
                    foreach (var file in model.Resort_Images)
                    {
                        if (file.Length <= 0) continue;
                        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                        if (!allowedExtensions.Contains(ext)) { TempData["error"] = $"File type '{ext}' not allowed."; return RedirectToAction("Resort_Edit", new { id }); }
                        var fileName = Guid.NewGuid() + "_" + Path.GetFileName(file.FileName);
                        using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await file.CopyToAsync(stream);
                        paths.Add("/admin_images/resort_images/" + fileName);
                    }
                    if (paths.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(resort.Resort_Images_Urls))
                            foreach (var old in resort.Resort_Images_Urls.Split(',')) { var p = Path.Combine(_webHostEnvironment.WebRootPath, old.Trim().TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }
                        resort.Resort_Images_Urls = string.Join(",", paths);
                    }
                }

                _context.Resorts.Update(resort);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Resort updated successfully!";
                return RedirectToAction("Resort_List");
            }
            catch (Exception ex) { _logger.LogError(ex, "Error updating resort"); TempData["error"] = "Error: " + ex.Message; return RedirectToAction("Resort_Edit", new { id }); }
        }

        public IActionResult Resort_Delete(int id)
        {
            var resort = _context.Resorts.Find(id);
            if (resort == null) { TempData["error"] = "Resort not found"; return RedirectToAction("Resort_List"); }
            return View(resort);
        }

        [HttpPost, ActionName("Resort_Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resort_DeleteConfirmed(int id)
        {
            try
            {
                var resort = _context.Resorts.Find(id);
                if (resort == null) { TempData["error"] = "Resort not found"; return RedirectToAction("Resort_List"); }

                // ✅ MainImage delete
                if (!string.IsNullOrEmpty(resort.MainImage_Url))
                { var p = Path.Combine(_webHostEnvironment.WebRootPath, resort.MainImage_Url.TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }

                // ✅ Gallery Images delete
                if (!string.IsNullOrEmpty(resort.Resort_Images_Urls))
                    foreach (var img in resort.Resort_Images_Urls.Split(',')) { var p = Path.Combine(_webHostEnvironment.WebRootPath, img.Trim().TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }

                _context.Resorts.Remove(resort);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Resort deleted successfully!";
                return RedirectToAction("Resort_List");
            }
            catch (Exception ex) { _logger.LogError(ex, "Error deleting resort"); TempData["error"] = "Error: " + ex.Message; return RedirectToAction("Resort_List"); }
        }

        // ═══════════════════════════════════════════════════════
        // USER CRUD
        // ═══════════════════════════════════════════════════════

        public IActionResult User_List()
        {
            var users = _context.Users.OrderByDescending(u => u.CreatedAt).ToList();
            return View(users);
        }

        public IActionResult User_Edit(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) { TempData["error"] = "User not found"; return RedirectToAction("User_List"); }
            return View(user);
        }

        [HttpPost]
        public IActionResult User_Edit(int id, User model)
        {
            try
            {
                var user = _context.Users.Find(id);
                if (user == null) { TempData["error"] = "User not found"; return RedirectToAction("User_List"); }
                user.Username = model.Username ?? user.Username;
                user.Email = model.Email ?? user.Email;
                user.User_Type = model.User_Type ?? user.User_Type;
                user.UpdatedAt = DateTime.Now;
                _context.Users.Update(user);
                _context.SaveChanges();
                //TempData["success"] = "User updated successfully!";
                return RedirectToAction("User_List");
            }
            catch (Exception ex) { TempData["error"] = "Error: " + ex.Message; return RedirectToAction("User_Edit", new { id }); }
        }

        [HttpPost]
        public IActionResult User_Delete(int id)
        {
            try
            {
                var user = _context.Users.Find(id);
                if (user == null) { TempData["error"] = "User not found"; return RedirectToAction("User_List"); }
                _context.Users.Remove(user);
                _context.SaveChanges();
                //TempData["success"] = "User deleted successfully!";
                return RedirectToAction("User_List");
            }
            catch (Exception ex) { TempData["error"] = "Error: " + ex.Message; return RedirectToAction("User_List"); }
        }

        // ═══════════════════════════════════════════════════════
        // RESTAURANT CRUD
        // ═══════════════════════════════════════════════════════

        public IActionResult Restaurant() => View();

        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 1048576000)]
        [RequestSizeLimit(1048576000)]
        public async Task<IActionResult> Restaurant(Restaurant model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Restaurant_Name)) ModelState.AddModelError("Restaurant_Name", "Restaurant name is required");
                if (model.Rating <= 0) ModelState.AddModelError("Rating", "Rating must be greater than 0");
                if (!ModelState.IsValid) return View(model);

                model.Restaurant_Image_Url = string.Empty;
                if (model.Restaurant_Image != null && model.Restaurant_Image.Length > 0)
                {
                    var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "admin_images", "restaurant_images");
                    if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    var ext = Path.GetExtension(model.Restaurant_Image.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext)) { ModelState.AddModelError("Restaurant_Image", $"File type '{ext}' not allowed."); return View(model); }
                    var fileName = Guid.NewGuid() + "_" + Path.GetFileName(model.Restaurant_Image.FileName);
                    using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await model.Restaurant_Image.CopyToAsync(stream);
                    model.Restaurant_Image_Url = "/admin_images/restaurant_images/" + fileName;
                }
                model.Location = model.Location ?? string.Empty;
                model.CuisineType = model.CuisineType ?? string.Empty;
                model.OpeningTime = model.OpeningTime ?? string.Empty;
                model.ClosingTime = model.ClosingTime ?? string.Empty;
                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;
                _context.Restaurants.Add(model);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Restaurant added! Now add a category and menu item.";
                return RedirectToAction("Restaurant_List", new { restaurantId = model.RestaurantId });
            }
            catch (Exception ex) { _logger.LogError(ex, "Error saving restaurant"); ModelState.AddModelError("", "Error: " + ex.Message); return View(model); }
        }

        public IActionResult Restaurant_List()
        {
            var restaurants = _context.Restaurants
                .Include(r => r.MenuCategories).ThenInclude(c => c.MenuItems)
                .OrderByDescending(r => r.RestaurantId).ToList();
            return View(restaurants);
        }

        public IActionResult Restaurant_Detail(int id)
        {
            var restaurant = _context.Restaurants
                .Include(r => r.MenuCategories).ThenInclude(c => c.MenuItems)
                .FirstOrDefault(r => r.RestaurantId == id);
            if (restaurant == null) { TempData["error"] = "Restaurant not found"; return RedirectToAction("Restaurant_List"); }
            return View(restaurant);
        }

        public IActionResult Restaurant_Delete(int id)
        {
            var restaurant = _context.Restaurants.Find(id);
            if (restaurant == null) { TempData["error"] = "Restaurant not found"; return RedirectToAction("Restaurant_List"); }
            return View(restaurant);
        }

        [HttpPost, ActionName("Restaurant_Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restaurant_DeleteConfirmed(int id)
        {
            try
            {
                var restaurant = _context.Restaurants
                    .Include(r => r.MenuCategories).ThenInclude(c => c.MenuItems)
                    .FirstOrDefault(r => r.RestaurantId == id);
                if (restaurant == null) { TempData["error"] = "Restaurant not found"; return RedirectToAction("Restaurant_List"); }
                foreach (var category in restaurant.MenuCategories) _context.MenuItems.RemoveRange(category.MenuItems);
                _context.MenuCategories.RemoveRange(restaurant.MenuCategories);
                if (!string.IsNullOrEmpty(restaurant.Restaurant_Image_Url)) { var p = Path.Combine(_webHostEnvironment.WebRootPath, restaurant.Restaurant_Image_Url.TrimStart('/')); if (System.IO.File.Exists(p)) System.IO.File.Delete(p); }
                _context.Restaurants.Remove(restaurant);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Restaurant deleted successfully!";
                return RedirectToAction("Restaurant_List");
            }
            catch (Exception ex) { _logger.LogError(ex, "Error deleting restaurant"); TempData["error"] = "Error: " + ex.Message; return RedirectToAction("Restaurant_List"); }
        }

        public IActionResult Restaurant_Edit(int id)
        {
            var restaurant = _context.Restaurants
                .Include(r => r.MenuCategories).ThenInclude(c => c.MenuItems)
                .FirstOrDefault(r => r.RestaurantId == id);
            if (restaurant == null) { TempData["error"] = "Restaurant not found"; return RedirectToAction("Restaurant_List"); }
            return View(restaurant);
        }

        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 1048576000)]
        [RequestSizeLimit(1048576000)]
        public async Task<IActionResult> Restaurant_Edit(int id, Restaurant model)
        {
            if (id != model.RestaurantId) return RedirectToAction("Restaurant_List");
            try
            {
                var restaurant = _context.Restaurants.Find(id);
                if (restaurant == null) { TempData["error"] = "Restaurant not found"; return RedirectToAction("Restaurant_List"); }
                restaurant.Restaurant_Name = model.Restaurant_Name ?? restaurant.Restaurant_Name;
                restaurant.CuisineType = model.CuisineType ?? string.Empty;
                restaurant.Location = model.Location ?? string.Empty;
                restaurant.OpeningTime = model.OpeningTime ?? string.Empty;
                restaurant.ClosingTime = model.ClosingTime ?? string.Empty;
                restaurant.Status = model.Status ?? restaurant.Status;
                restaurant.Rating = model.Rating;
                restaurant.UpdatedAt = DateTime.Now;
                if (model.Restaurant_Image != null && model.Restaurant_Image.Length > 0)
                {
                    var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "admin_images", "restaurant_images");
                    if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    var ext = Path.GetExtension(model.Restaurant_Image.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext)) { TempData["error"] = $"File type '{ext}' not allowed."; return RedirectToAction("Restaurant_Edit", new { id }); }
                    if (!string.IsNullOrEmpty(restaurant.Restaurant_Image_Url)) { var old = Path.Combine(_webHostEnvironment.WebRootPath, restaurant.Restaurant_Image_Url.TrimStart('/')); if (System.IO.File.Exists(old)) System.IO.File.Delete(old); }
                    var fileName = Guid.NewGuid() + "_" + Path.GetFileName(model.Restaurant_Image.FileName);
                    using (var stream = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create)) await model.Restaurant_Image.CopyToAsync(stream);
                    restaurant.Restaurant_Image_Url = "/admin_images/restaurant_images/" + fileName;
                }
                _context.Restaurants.Update(restaurant);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Restaurant updated!";
                return RedirectToAction("Restaurant_List", new { restaurantId = id });
            }
            catch (Exception ex) { _logger.LogError(ex, "Error updating restaurant"); TempData["error"] = "Error: " + ex.Message; return RedirectToAction("Restaurant_Edit", new { id }); }
        }

        // ═══════════════════════════════════════════════════════
        // MENU CATEGORY + ITEM
        // ═══════════════════════════════════════════════════════

        public IActionResult AddMenuCategoryAndItem(int restaurantId)
        {
            var restaurant = _context.Restaurants.Find(restaurantId);
            if (restaurant == null) { TempData["error"] = "Restaurant not found"; return RedirectToAction("MenuCategoryAndItem_List"); }
            ViewBag.ExistingCategories = _context.MenuCategories.Select(c => c.CategoryName).Distinct().ToList();
            var vm = new MenuCategoryWithItemViewModel { RestaurantId = restaurantId, RestaurantName = restaurant.Restaurant_Name, IsAvailable = true };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> AddMenuCategoryAndItem(MenuCategoryWithItemViewModel vm)
        {
            if (!ModelState.IsValid) { var rest = _context.Restaurants.Find(vm.RestaurantId); vm.RestaurantName = rest?.Restaurant_Name ?? string.Empty; return View(vm); }
            try
            {
                var category = new MenuCategory { CategoryName = vm.CategoryName, RestaurantId = vm.RestaurantId };
                _context.MenuCategories.Add(category);
                await _context.SaveChangesAsync();
                var item = new MenuItem { Name = vm.Item_Name, Description = vm.Item_Description ?? string.Empty, Price = vm.Item_Price, IsVegetarian = vm.IsVegetarian, IsChefSpecial = vm.IsChefSpecial, IsMostOrdered = vm.IsMostOrdered, IsAvailable = vm.IsAvailable, SpiceLevel = vm.SpiceLevel ?? string.Empty, MenuCategoryId = category.MenuCategoryId };
                _context.MenuItems.Add(item);
                await _context.SaveChangesAsync();
                //TempData["success"] = "Category and menu item added successfully!";
                return RedirectToAction("MenuCategoryAndItem_List", new { restaurantId = vm.RestaurantId });
            }
            catch (Exception ex) { _logger.LogError(ex, "Error saving category/item"); ModelState.AddModelError("", "Error: " + ex.Message); var rest = _context.Restaurants.Find(vm.RestaurantId); vm.RestaurantName = rest?.Restaurant_Name ?? string.Empty; return View(vm); }
        }

        public IActionResult MenuCategoryAndItem_List(int? restaurantId)
        {
            var query = _context.Restaurants.Include(r => r.MenuCategories).ThenInclude(c => c.MenuItems).AsQueryable();
            if (restaurantId.HasValue) query = query.Where(r => r.RestaurantId == restaurantId.Value);
            return View(query.OrderByDescending(r => r.RestaurantId).ToList());
        }

        public IActionResult MenuCategoryAndItem_Detail(int id)
        {
            var restaurant = _context.Restaurants
                .Include(r => r.MenuCategories)
                .ThenInclude(c => c.MenuItems)
                .FirstOrDefault(r => r.RestaurantId == id);

            if (restaurant == null)
            {
                TempData["error"] = "Restaurant not found";
                return RedirectToAction("MenuCategoryAndItem_List");
            }

            return View(restaurant);
        }

        public IActionResult EditMenuCategoryAndItem(int restaurantId, int? menuItemId)
        {
            var restaurant = _context.Restaurants.Include(r => r.MenuCategories).ThenInclude(c => c.MenuItems).FirstOrDefault(r => r.RestaurantId == restaurantId);
            if (restaurant == null) { TempData["error"] = "Restaurant not found"; return RedirectToAction("MenuCategoryAndItem_List"); }
            ViewBag.RestaurantId = restaurantId;
            ViewBag.RestaurantName = restaurant.Restaurant_Name;
            ViewBag.MenuItemId = menuItemId;
            ViewBag.ExistingCategories = _context.MenuCategories.Select(c => c.CategoryName).Distinct().ToList();
            return View(restaurant);
        }

        [HttpPost]
        public async Task<IActionResult> EditMenuCategoryAndItem(int restaurantId, IFormCollection form)
        {
            try
            {
                var categories = _context.MenuCategories.Include(c => c.MenuItems).Where(c => c.RestaurantId == restaurantId).ToList();
                foreach (var category in categories)
                {
                    var newCatName = form[$"CategoryName_{category.MenuCategoryId}"].ToString();
                    if (!string.IsNullOrWhiteSpace(newCatName)) { category.CategoryName = newCatName; _context.MenuCategories.Update(category); }
                    foreach (var item in category.MenuItems)
                    {
                        var itemNameKey = $"ItemName_{item.MenuItemId}";
                        if (!form.ContainsKey(itemNameKey)) continue;
                        var name = form[itemNameKey].ToString();
                        if (!string.IsNullOrWhiteSpace(name)) item.Name = name;
                        item.Description = form[$"ItemDesc_{item.MenuItemId}"].ToString();
                        item.SpiceLevel = form[$"SpiceLevel_{item.MenuItemId}"].ToString();
                        if (decimal.TryParse(form[$"ItemPrice_{item.MenuItemId}"], out var price)) item.Price = price;
                        item.IsVegetarian = form.ContainsKey($"IsVegetarian_{item.MenuItemId}");
                        item.IsChefSpecial = form.ContainsKey($"IsChefSpecial_{item.MenuItemId}");
                        item.IsMostOrdered = form.ContainsKey($"IsMostOrdered_{item.MenuItemId}");
                        item.IsAvailable = form.ContainsKey($"IsAvailable_{item.MenuItemId}");
                        _context.MenuItems.Update(item);
                    }
                }
                await _context.SaveChangesAsync();
                //TempData["success"] = "Menu updated successfully!";
                return RedirectToAction("MenuCategoryAndItem_List", new { restaurantId });
            }
            catch (Exception ex) { _logger.LogError(ex, "Error updating menu"); TempData["error"] = "Error: " + ex.Message; return RedirectToAction("EditMenuCategoryAndItem", new { restaurantId }); }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMenuItem(int itemId, int categoryId)
        {
            try
            {
                var item = await _context.MenuItems.FindAsync(itemId);
                if (item != null) { _context.MenuItems.Remove(item); await _context.SaveChangesAsync(); }
                var category = await _context.MenuCategories.FindAsync(categoryId);
                int? restaurantId = category?.RestaurantId;
                if (category != null) { _context.MenuCategories.Remove(category); await _context.SaveChangesAsync(); }
                //TempData["success"] = "Item and category deleted!";
                return RedirectToAction("MenuCategoryAndItem_List", new { restaurantId });
            }
            catch (Exception ex) { _logger.LogError(ex, "Error deleting item"); TempData["error"] = "Error: " + ex.Message; return RedirectToAction("Restaurant_List"); }
        }

        // ═══════════════════════════════════════════════════════
        // MESSAGES
        // ═══════════════════════════════════════════════════════

        public IActionResult Message_List()
        {
            var messages = _context.Contact.OrderByDescending(m => m.CreatedAt).ToList();
            return View(messages);
        }

        public IActionResult Message_Detail(int id)
        {
            var message = _context.Contact.Find(id);
            if (message == null) return NotFound();
            return View(message);
        }

        [HttpPost]
        public IActionResult Message_Delete(int id)
        {
            var message = _context.Contact.Find(id);
            if (message == null) return NotFound();
            _context.Contact.Remove(message);
            _context.SaveChanges();
            //TempData["success"] = "Message deleted successfully!";
            return RedirectToAction("Message_List");
        }

        public IActionResult Message_Reply(int id)
        {
            var message = _context.Contact.Find(id);
            if (message == null) return NotFound();
            return View(message);
        }

        [HttpPost]
        public IActionResult Message_Reply(int Id, string ReplyText)
        {
            var message = _context.Contact.Find(Id);
            if (message == null) return NotFound();
            try
            {
                string fromEmail = _config["EmailSettings:FromEmail"] ?? "";
                string password = _config["EmailSettings:Password"] ?? "";
                string smtpHost = _config["EmailSettings:SmtpHost"] ?? "smtp.gmail.com";
                int smtpPort = _config.GetValue<int>("EmailSettings:SmtpPort", 587);

                var emailMessage = new MimeMessage();
                emailMessage.From.Add(new MailboxAddress("Karnel Travel", fromEmail));
                emailMessage.To.Add(new MailboxAddress(message.Name, message.Email));
                emailMessage.Subject = "Re: " + message.Subject;
                emailMessage.Body = new TextPart("html")
                {
                    Text = $@"<p>Dear <strong>{message.Name}</strong>,</p><p>{ReplyText}</p><br/><hr/>
                              <p style='color:gray;font-size:12px;'><strong>Your Original Message:</strong><br/>{message.MessageText}</p>
                              <br/><p>Best Regards,<br/><strong>Karnel Travel Team</strong></p>"
                };
                using var smtp = new SmtpClient();
                smtp.Connect(smtpHost, smtpPort, SecureSocketOptions.StartTls);
                smtp.Authenticate(fromEmail, password);
                smtp.Send(emailMessage);
                smtp.Disconnect(true);

                message.ReplyText = ReplyText;
                message.IsReplied = true;
                _context.SaveChanges();
                //TempData["success"] = "Reply sent successfully!";
            }
            catch (Exception ex) { TempData["error"] = "Error: " + ex.Message; }
            return RedirectToAction("Message_List");
        }
    }
}