using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Dtos.SaleSectionDto;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.ViewComponents.LayoutComponent
{
    public class _LayoutSaleSectionPartial : ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;

        public _LayoutSaleSectionPartial(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var entities = await _unitOfWork.SaleSections.GetAllAsync();
            var activeSale = entities.FirstOrDefault(x => x.IsActive);

            if (activeSale == null)
            {
                return View(new ResultSaleSectionDto());
            }

            var value = new ResultSaleSectionDto
            {
                SaleSectionId = activeSale.SaleSectionId,
                SubTitle = activeSale.SubTitle,
                Title = activeSale.Title,
                Description = activeSale.Description,
                EndDate = activeSale.EndDate,
                ImageUrl = activeSale.ImageUrl,
                BackgroundImageUrl = activeSale.BackgroundImageUrl
            };

            return View(value);
        }
    }
}