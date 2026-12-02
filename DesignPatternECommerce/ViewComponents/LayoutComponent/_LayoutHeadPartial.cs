using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.ViewComponents.LayoutComponent
{
    public class _LayoutHeadPartial:ViewComponent
    {   
        public IViewComponentResult Invoke()
            {
                return View();
        }
    }
}
