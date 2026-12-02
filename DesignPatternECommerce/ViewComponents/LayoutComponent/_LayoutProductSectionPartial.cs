using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Dtos.ProductSectionDto;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.ViewComponents.LayoutComponent
{
    public class _LayoutProductSectionPartial : ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;
        public _LayoutProductSectionPartial(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var entities = await _unitOfWork.ProductSections.GetAllAsync();

            var values = entities.Select(x => new ResultProductSectionDto
            {
                ProductSectionId = x.ProductSectionId,
                Title = x.Title,
                Heading = x.Heading,
                Subheading = x.Subheading,
                Description = x.Description,
                ImageUrl = x.ImageUrl
            }).ToList();

            return View(values);
        }
    }
}