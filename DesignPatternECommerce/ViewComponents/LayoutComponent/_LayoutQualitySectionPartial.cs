using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Dtos.QualitySectionDto;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.ViewComponents.LayoutComponent
{
    public class _LayoutQualitySectionPartial : ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;

        public _LayoutQualitySectionPartial(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var entities = await _unitOfWork.QualitySections.GetAllAsync();

            var values = entities.Select(x => new ResultQualitySectionDto
            {
                QualitySectionId = x.QualitySectionId,
                Title = x.Title,
                Description = x.Description,
                IconUrl = x.IconUrl,
                Position = x.Position
            }).ToList();

            return View(values);
        }
    }
}