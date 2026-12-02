using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.Controllers
{
    public class AdminTestimonialController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminTestimonialController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var testimonials = await _unitOfWork.Testimonials.GetAllAsync();
            return View(testimonials.OrderByDescending(t => t.TestimonialId).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Testimonial
            {
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Testimonial testimonial)
        {
            if (string.IsNullOrWhiteSpace(testimonial.NameSurname))
            {
                ModelState.AddModelError(nameof(testimonial.NameSurname), "Ad soyad zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(testimonial.Comment))
            {
                ModelState.AddModelError(nameof(testimonial.Comment), "Yorum metni zorunludur.");
            }

            testimonial.Title ??= string.Empty;
            testimonial.ImageUrl ??= string.Empty;

            if (!ModelState.IsValid)
            {
                return View(testimonial);
            }

            testimonial.NameSurname = testimonial.NameSurname.Trim();
            testimonial.Title = testimonial.Title.Trim();
            testimonial.Comment = testimonial.Comment.Trim();
            testimonial.ImageUrl = testimonial.ImageUrl.Trim();

            await _unitOfWork.Testimonials.AddAsync(testimonial);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"\"{testimonial.NameSurname}\" adına yorum eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var testimonial = await _unitOfWork.Testimonials.GetByIdAsync(id);
            if (testimonial == null)
            {
                TempData["ErrorMessage"] = "Yorum kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View(testimonial);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Testimonial testimonial)
        {
            if (string.IsNullOrWhiteSpace(testimonial.NameSurname))
            {
                ModelState.AddModelError(nameof(testimonial.NameSurname), "Ad soyad zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(testimonial.Comment))
            {
                ModelState.AddModelError(nameof(testimonial.Comment), "Yorum metni zorunludur.");
            }

            testimonial.Title ??= string.Empty;
            testimonial.ImageUrl ??= string.Empty;

            if (!ModelState.IsValid)
            {
                return View(testimonial);
            }

            var existing = await _unitOfWork.Testimonials.GetByIdAsync(testimonial.TestimonialId);
            if (existing == null)
            {
                TempData["ErrorMessage"] = "Güncellenecek yorum kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            existing.NameSurname = testimonial.NameSurname.Trim();
            existing.Title = testimonial.Title.Trim();
            existing.Comment = testimonial.Comment.Trim();
            existing.ImageUrl = testimonial.ImageUrl.Trim();
            existing.IsActive = testimonial.IsActive;

            _unitOfWork.Testimonials.Update(existing);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"\"{existing.NameSurname}\" yorumu güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MakePassive(int id)
        {
            var testimonial = await _unitOfWork.Testimonials.GetByIdAsync(id);
            if (testimonial == null)
            {
                TempData["ErrorMessage"] = "Yorum kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (!testimonial.IsActive)
            {
                TempData["SuccessMessage"] = $"\"{testimonial.NameSurname}\" yorumu zaten pasif durumda.";
                return RedirectToAction(nameof(Index));
            }

            testimonial.IsActive = false;
            _unitOfWork.Testimonials.Update(testimonial);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"\"{testimonial.NameSurname}\" yorumu pasif hale getirildi.";
            return RedirectToAction(nameof(Index));
        }
    }
}