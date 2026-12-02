using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.Controllers
{
    public class LayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
