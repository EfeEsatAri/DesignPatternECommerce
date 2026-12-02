using DesignPatternECommerce.Context;
using DesignPatternECommerce.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesignPatternECommerce.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(AppUser user)
        {
            if (ModelState.IsValid)
            {
                await _context.AppUsers.AddAsync(user);
                await _context.SaveChangesAsync();

                // Kayıt sonrası doğrudan oturum açmak istersen:
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserFullName", user.FullName ?? string.Empty);

                return RedirectToAction("Index", "Layout");
            }
            return View(user);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.ErrorMessage = "E-posta ve şifre alanları zorunludur.";
                return View();
            }

            var user = await _context.AppUsers
                .FirstOrDefaultAsync(x => x.Email == email && x.Password == password);

            if (user == null)
            {
                ViewBag.ErrorMessage = "E-posta veya şifre hatalı.";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserFullName", user.FullName ?? string.Empty);

            return RedirectToAction("Index", "Layout");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserId");
            HttpContext.Session.Remove("UserFullName");
            return RedirectToAction("Index", "Layout");
        }
    }
}