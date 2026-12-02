using DesignPatternECommerce.DesignPatterns.ChainOfResponsibility;
using DesignPatternECommerce.DesignPatterns.Observer;
using DesignPatternECommerce.DesignPatterns.Strategy;
using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternECommerce.Controllers
{
    public class AdminProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceScopeFactory _scopeFactory;

        // 2. Constructor'a IServiceProvider enjekte ettik
        public AdminProductController(IUnitOfWork unitOfWork, IServiceScopeFactory scopeFactory) 
        {
            _unitOfWork = unitOfWork;
            _scopeFactory = scopeFactory;
        }

        // 1. ÜRÜN LİSTELEME & STRATEJİ İLE İNDİRİM UYGULAMA
        public async Task<IActionResult> Index(string discountType = "None")
        {
            var products = await _unitOfWork.Products.GetAllAsync();

            IDiscountStrategy strategy = discountType switch
            {
                "Organic" => new OrganicDiscountStrategy(),
                "Bulk" => new BulkStockDiscountStrategy(),
                _ => new NoDiscountStrategy()
            };

            var context = new DiscountContext(strategy);

            ViewBag.SelectedStrategy = strategy.StrategyName;
            ViewBag.DiscountType = discountType;

            return View(products);
        }

        // 2. YENİ ÜRÜN EKLEME (GET)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _unitOfWork.Categories.GetAllAsync();
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            // A) Chain of Responsibility ile Validation
            var (isValid, errorMessage) = ProductValidationChain.BuildAndValidate(product);

            if (!isValid)
            {
                ModelState.AddModelError(string.Empty, errorMessage);
                ViewBag.Categories = await _unitOfWork.Categories.GetAllAsync();
                return View(product);
            }

            // B) ImageUrl Kontrolü
            if (string.IsNullOrWhiteSpace(product.ImageUrl))
            {
                product.ImageUrl = "https://images.unsplash.com/photo-1610832958506-aa56368176cf?q=80&w=500&auto=format&fit=crop";
            }

            // C) Repository + Unit of Work ile Ekleme
            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveAsync();

            // D) Observer Pattern ile Bildirim
            var subject = new ProductSubject();
            subject.RegisterObserver(new LogProductObserver());

            // 3. EmailProductObserver'a _serviceProvider parametresini geçiyoruz:
            subject.RegisterObserver(new EmailProductObserver(_scopeFactory));

            subject.NotifyObservers(product, "Yeni Ürün Eklendi");

            TempData["SuccessMessage"] = $"{product.ProductName} başarıyla eklendi!";
            return RedirectToAction(nameof(Index));
        }

        // 4. SİLME İŞLEMİ
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product != null)
            {
                _unitOfWork.Products.Delete(product);
                await _unitOfWork.SaveAsync();

                var subject = new ProductSubject();
                subject.RegisterObserver(new LogProductObserver());

                // Silme işleminde de Observer'a ilettik (isteğe bağlı):
                subject.RegisterObserver(new EmailProductObserver(_scopeFactory));

                subject.NotifyObservers(product, "Ürün Silindi");
            }

            return RedirectToAction(nameof(Index));
        }
        // 3. ÜRÜN GÜNCELLEME (GET)
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = await _unitOfWork.Categories.GetAllAsync();
            return View(product);
        }

        // POST: AdminProduct/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Product product)
        {
            // A) Chain of Responsibility ile Validation
            var (isValid, errorMessage) = ProductValidationChain.BuildAndValidate(product);

            if (!isValid)
            {
                ModelState.AddModelError(string.Empty, errorMessage);
                ViewBag.Categories = await _unitOfWork.Categories.GetAllAsync();
                return View(product);
            }

            var existingProduct = await _unitOfWork.Products.GetByIdAsync(product.ProductId);
            if (existingProduct == null)
            {
                return NotFound();
            }

            // B) ImageUrl Kontrolü
            if (string.IsNullOrWhiteSpace(product.ImageUrl))
            {
                product.ImageUrl = "https://images.unsplash.com/photo-1610832958506-aa56368176cf?q=80&w=500&auto=format&fit=crop";
            }

            // C) Alanların Güncellenmesi + Repository + Unit of Work
            existingProduct.ProductName = product.ProductName;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.Unit = product.Unit;
            existingProduct.IsOrganic = product.IsOrganic;
            existingProduct.ImageUrl = product.ImageUrl;
            existingProduct.CategoryId = product.CategoryId;

            _unitOfWork.Products.Update(existingProduct);
            await _unitOfWork.SaveAsync();

            // D) Observer Pattern ile Bildirim
            var subject = new ProductSubject();
            subject.RegisterObserver(new LogProductObserver());
            subject.RegisterObserver(new EmailProductObserver(_scopeFactory));
            subject.NotifyObservers(existingProduct, "Ürün Güncellendi");

            TempData["SuccessMessage"] = $"{existingProduct.ProductName} başarıyla güncellendi!";
            return RedirectToAction(nameof(Index));
        }
    }
}
