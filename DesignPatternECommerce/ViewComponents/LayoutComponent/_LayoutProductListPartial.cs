using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Dtos.ProductDto;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.ViewComponents.LayoutComponent
{
    public class _LayoutProductListPartial : ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;

        public _LayoutProductListPartial(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var entities = await _unitOfWork.Products.GetAllAsync();

            var values = entities.TakeLast(4).Select(x => new ResultProductDto
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Price = x.Price,
                Stock = x.Stock,
                Unit = x.Unit,
                IsOrganic = x.IsOrganic,
                ImageUrl = x.ImageUrl,
                CategoryId = x.CategoryId,
                CategoryName = x.Category != null ? x.Category.CategoryName : "Genel"
            }).ToList();

            return View(values);
        }
    }
}