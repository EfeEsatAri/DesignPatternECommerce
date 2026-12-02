using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Dtos.InstagramSectionDto;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.ViewComponents.LayoutComponent
{
    public class _LayoutInstagramPartial : ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;

        public _LayoutInstagramPartial(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var entities = await _unitOfWork.InstagramSections.GetAllAsync();

            var values = entities.Where(x => x.IsActive).Select(x => new ResultInstagramSectionDto
            {
                InstagramSectionId = x.InstagramSectionId,
                ImageUrl = x.ImageUrl,
                PostUrl = x.PostUrl
            }).ToList();

            return View(values);
        }
    }
}