using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Dtos.BlogSectionDto;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.ViewComponents.LayoutComponent
{
    public class _LayoutBlogSectionPartial : ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;

        public _LayoutBlogSectionPartial(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var entities = await _unitOfWork.BlogSections.GetAllAsync();

            var values = entities.Select(x => new ResultBlogSectionDto
            {
                BlogSectionId = x.BlogSectionId,
                Title = x.Title,
                SubTitle = x.SubTitle,
                Description = x.Description,
                ImageUrl = x.ImageUrl,
                Author = x.Author,
                CreatedDate = x.CreatedDate,
                CommentCount = x.CommentCount
            }).ToList();

            return View(values);
        }
    }
}