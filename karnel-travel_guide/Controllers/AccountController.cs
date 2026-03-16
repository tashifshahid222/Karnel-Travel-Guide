using karnel_travel_guide.Models;
using Microsoft.AspNetCore.Mvc;

namespace karnel_travel_guide.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        // Constructor Injection
        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // Register Page
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            var existingUser = _context.Users
                .FirstOrDefault(u => u.Email == user.Email);

            if (existingUser != null)
            {
                ViewBag.Error = "Email already exists";
                return View(user);
            }

            if (user.Password != user.Confirm_Password)
            {
                ViewBag.Error = "Password does not match";
                return View(user);
            }

            user.User_Type = "user";

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            // Step 1: Email check karo
            var user = _context.Users
                .FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                ViewBag.Error = "Invalid Email";
                return View();
            }

            // Step 2: Password check karo
            if (user.Password != password)
            {
                ViewBag.Error = "Invalid Password";
                return View();
            }

            // Step 3: Session set karo
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserType", user.User_Type);
            HttpContext.Session.SetString("UserName", user.Username);

            // Step 4: Role check
            if (user.User_Type == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public IActionResult Logout()
        {
            // Session ko clear karo
            HttpContext.Session.Clear();

            // User ko login page par redirect karo
            return RedirectToAction("Index", "Home");
        }
    }
}