using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Dtos.TestimonialDto;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.ViewComponents.LayoutComponent
{
    public class _LayoutTestimonialPartial : ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;

        public _LayoutTestimonialPartial(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var entities = await _unitOfWork.Testimonials.GetAllAsync();

            var values = entities.Where(x => x.IsActive).Select(x => new ResultTestimonialDto
            {
                TestimonialId = x.TestimonialId,
                NameSurname = x.NameSurname,
                Title = x.Title,
                Comment = x.Comment,
                ImageUrl = x.ImageUrl
            }).ToList();

            return View(values);
        }
    }
}