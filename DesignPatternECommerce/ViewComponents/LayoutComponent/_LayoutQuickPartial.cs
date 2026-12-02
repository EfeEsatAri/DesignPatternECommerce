using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.ViewComponents.LayoutComponent
{
    public class _LayoutQuickPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
