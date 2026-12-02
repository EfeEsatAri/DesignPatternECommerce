using DesignPatternECommerce.DesignPatterns.Strategy;
using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.Controllers
{
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index(int? categoryId, bool? onlyOrganic, string? search)
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var categories = await _unitOfWork.Categories.GetAllAsync();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                products = products.Where(x => x.CategoryId == categoryId.Value).ToList();
            }

            if (onlyOrganic == true)
            {
                products = products.Where(x => x.IsOrganic).ToList();
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                products = products
                    .Where(x => x.ProductName.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.Categories = categories;
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.OnlyOrganic = onlyOrganic ?? false;
            ViewBag.Search = search;

            return View(products);
        }
    }
}