using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.ViewComponents.LayoutComponent
{
    public class _LayoutFooterParrtial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
