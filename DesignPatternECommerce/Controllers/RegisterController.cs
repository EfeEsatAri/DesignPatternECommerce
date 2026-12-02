using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.Controllers
{
    public class RegisterController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public RegisterController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(AppUser appUser)
        {
            if (ModelState.IsValid)
            {
                // Kullanıcıyı veritabanına ekliyoruz
                await _unitOfWork.GetRepository<AppUser>().AddAsync(appUser);
                await _unitOfWork.SaveAsync();

                TempData["SuccessMessage"] = "Aboneliğiniz başarıyla oluşturuldu! Yeni ürünlerden ilk siz haberdar olacaksınız.";
                return RedirectToAction("Index", "Layout");
            }

            TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu. Lütfen bilgilerinizi kontrol edin.";
            return RedirectToAction("Index", "Layout");
        }
    }
}