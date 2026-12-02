using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.Controllers
{
    public class AdminCategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminCategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            return View(categories.OrderBy(c => c.CategoryId).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Category());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                ModelState.AddModelError(nameof(category.CategoryName), "Kategori adı zorunludur.");
            }

            category.Description ??= string.Empty;

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"\"{category.CategoryName}\" kategorisi başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
            {
                TempData["ErrorMessage"] = "Kategori bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                ModelState.AddModelError(nameof(category.CategoryName), "Kategori adı zorunludur.");
            }

            category.Description ??= string.Empty;

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            var existing = await _unitOfWork.Categories.GetByIdAsync(category.CategoryId);
            if (existing == null)
            {
                TempData["ErrorMessage"] = "Güncellenecek kategori bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            existing.CategoryName = category.CategoryName.Trim();
            existing.Description = category.Description.Trim();

            _unitOfWork.Categories.Update(existing);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"\"{existing.CategoryName}\" kategorisi güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
            {
                TempData["ErrorMessage"] = "Silinecek kategori bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Bu kategoriye bağlı ürün varsa silme sırasında FK hatası önleme
            var allProducts = await _unitOfWork.Products.GetAllAsync();
            bool hasProducts = allProducts.Any(p => p.CategoryId == id);
            if (hasProducts)
            {
                TempData["ErrorMessage"] = $"\"{category.CategoryName}\" kategorisine bağlı ürünler bulunduğu için silinemez. Önce ürünlerin kategorisini değiştirin.";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.Categories.Delete(category);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"\"{category.CategoryName}\" kategorisi silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}