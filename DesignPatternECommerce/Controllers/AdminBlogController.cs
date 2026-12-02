using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.Controllers
{
    public class AdminBlogController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminBlogController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var blogs = await _unitOfWork.BlogSections.GetAllAsync();
            return View(blogs.OrderByDescending(b => b.CreatedDate).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new BlogSection
            {
                CreatedDate = DateTime.Now,
                CommentCount = 0,
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BlogSection blog)
        {
            if (string.IsNullOrWhiteSpace(blog.Title))
            {
                ModelState.AddModelError(nameof(blog.Title), "Blog başlığı zorunludur.");
            }

            blog.SubTitle ??= string.Empty;
            blog.Description ??= string.Empty;
            blog.ImageUrl ??= string.Empty;
            blog.Author ??= "Organik Çiftlik";

            if (blog.CreatedDate == default)
            {
                blog.CreatedDate = DateTime.Now;
            }

            if (blog.CommentCount < 0)
            {
                blog.CommentCount = 0;
            }

            if (!ModelState.IsValid)
            {
                return View(blog);
            }

            await _unitOfWork.BlogSections.AddAsync(blog);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"\"{blog.Title}\" blog yazısı eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var blog = await _unitOfWork.BlogSections.GetByIdAsync(id);
            if (blog == null)
            {
                TempData["ErrorMessage"] = "Blog yazısı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View(blog);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BlogSection blog)
        {
            if (string.IsNullOrWhiteSpace(blog.Title))
            {
                ModelState.AddModelError(nameof(blog.Title), "Blog başlığı zorunludur.");
            }

            blog.SubTitle ??= string.Empty;
            blog.Description ??= string.Empty;
            blog.ImageUrl ??= string.Empty;
            blog.Author ??= "Organik Çiftlik";

            if (blog.CommentCount < 0)
            {
                blog.CommentCount = 0;
            }

            if (!ModelState.IsValid)
            {
                return View(blog);
            }

            var existing = await _unitOfWork.BlogSections.GetByIdAsync(blog.BlogSectionId);
            if (existing == null)
            {
                TempData["ErrorMessage"] = "Güncellenecek blog yazısı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            existing.Title = blog.Title.Trim();
            existing.SubTitle = blog.SubTitle.Trim();
            existing.Description = blog.Description.Trim();
            existing.ImageUrl = blog.ImageUrl.Trim();
            existing.Author = blog.Author.Trim();
            existing.CreatedDate = blog.CreatedDate == default ? existing.CreatedDate : blog.CreatedDate;
            existing.CommentCount = blog.CommentCount;
            existing.IsActive = blog.IsActive;

            _unitOfWork.BlogSections.Update(existing);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"\"{existing.Title}\" blog yazısı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var blog = await _unitOfWork.BlogSections.GetByIdAsync(id);
            if (blog == null)
            {
                TempData["ErrorMessage"] = "Silinecek blog yazısı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.BlogSections.Delete(blog);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"\"{blog.Title}\" blog yazısı silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}