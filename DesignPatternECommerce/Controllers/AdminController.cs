using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult AdminLayout()
        {
            return View();
        }
    }
}
