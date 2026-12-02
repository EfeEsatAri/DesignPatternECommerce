using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DesignPatternECommerce.Controllers
{
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private int? GetCurrentUserId()
        {
            var sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (sessionUserId.HasValue && sessionUserId.Value > 0)
                return sessionUserId.Value;

            var claimValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(claimValue, out int claimUserId) && claimUserId > 0)
                return claimUserId;

            return null;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                TempData["LoginRequired"] = "Sepet işlemlerini kullanabilmek için önce giriş yapmalısınız.";
                return RedirectToAction("Login", "Account");
            }

            var allCartItems = await _unitOfWork.CartItems.GetAllAsync();
            var userCartItems = allCartItems.Where(x => x.AppUserId == userId.Value).ToList();

            var products = await _unitOfWork.Products.GetAllAsync();
            var productDict = products.ToDictionary(p => p.ProductId);

            foreach (var item in userCartItems)
            {
                if (productDict.TryGetValue(item.ProductId, out var prod))
                {
                    item.Product = prod;
                }
            }

            return View(userCartItems);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                TempData["LoginRequired"] = "Sepete ürün eklemek için giriş yapmalısınız.";
                return RedirectToAction("Login", "Account");
            }

            if (quantity < 1)
                quantity = 1;

            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null)
                return NotFound();

            if (product.Stock <= 0)
            {
                TempData["CartError"] = $"{product.ProductName} şu anda stokta yok.";
                return RedirectToAction("Index", "Product");
            }

            var allCartItems = await _unitOfWork.CartItems.GetAllAsync();
            var existingItem = allCartItems.FirstOrDefault(x => x.AppUserId == userId.Value && x.ProductId == productId);

            int targetQuantity = (existingItem?.Quantity ?? 0) + quantity;
            if (targetQuantity > product.Stock)
            {
                TempData["CartError"] = $"{product.ProductName} için en fazla {product.Stock} {product.Unit} ekleyebilirsiniz.";
                return RedirectToAction("Index", "Product");
            }

            if (existingItem != null)
            {
                existingItem.Quantity = targetQuantity;
                _unitOfWork.CartItems.Update(existingItem);
            }
            else
            {
                var newCartItem = new CartItem
                {
                    AppUserId = userId.Value,
                    ProductId = productId,
                    Quantity = quantity
                };
                await _unitOfWork.CartItems.AddAsync(newCartItem);
            }

            await _unitOfWork.SaveAsync();
            TempData["SuccessMessage"] = $"{quantity} {product.Unit} {product.ProductName} sepete eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                TempData["LoginRequired"] = "Sepet işlemlerini kullanabilmek için önce giriş yapmalısınız.";
                return RedirectToAction("Login", "Account");
            }

            var item = await _unitOfWork.CartItems.GetByIdAsync(cartItemId);
            if (item != null && item.AppUserId == userId.Value)
            {
                _unitOfWork.CartItems.Delete(item);
                await _unitOfWork.SaveAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteOrder()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                TempData["LoginRequired"] = "Siparişi tamamlamak için önce giriş yapmalısınız.";
                return RedirectToAction("Login", "Account");
            }

            var allCartItems = await _unitOfWork.CartItems.GetAllAsync();
            var userCartItems = allCartItems.Where(x => x.AppUserId == userId.Value).ToList();

            if (!userCartItems.Any())
            {
                TempData["CartError"] = "Sepetinizde tamamlanacak ürün bulunmuyor.";
                return RedirectToAction(nameof(Index));
            }

            var products = await _unitOfWork.Products.GetAllAsync();
            var productDict = products.ToDictionary(p => p.ProductId);

            // 1. Önce tüm kalemler için tam sayı stok ve geçerlilik kontrolü
            foreach (var item in userCartItems)
            {
                if (!productDict.TryGetValue(item.ProductId, out var product) || product == null)
                {
                    TempData["CartError"] = "Sepetinizdeki ürünlerden biri artık sistemde bulunmuyor.";
                    return RedirectToAction(nameof(Index));
                }

                if (item.Quantity <= 0 || product.Stock < item.Quantity)
                {
                    TempData["CartError"] = $"{product.ProductName} için yeterli stok yok! (Mevcut stok: {product.Stock} {product.Unit}, Sepet: {item.Quantity} {product.Unit})";
                    return RedirectToAction(nameof(Index));
                }
            }

            // 2. Sipariş başlığı ve kalemlerini hazırla, stokları düş ve sepeti temizle
            var order = new Order
            {
                AppUserId = userId.Value,
                OrderDate = DateTime.Now,
                RawTotal = 0m,
                FinalTotal = 0m
            };

            foreach (var item in userCartItems)
            {
                var product = productDict[item.ProductId];
                int qty = item.Quantity;

                decimal lineRaw = product.Price * qty;
                decimal discountedUnitPrice = product.Price;

                if (product.IsOrganic)
                {
                    discountedUnitPrice *= 0.85m; // %15 organik indirim
                }

                if (qty >= 50)
                {
                    discountedUnitPrice *= 0.80m; // %20 stok/miktar indirimi (50 ve üzeri)
                }

                decimal lineFinal = discountedUnitPrice * qty;

                order.RawTotal += lineRaw;
                order.FinalTotal += lineFinal;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Unit = product.Unit,
                    Quantity = qty,
                    UnitPrice = product.Price,
                    DiscountedUnitPrice = discountedUnitPrice,
                    LineTotal = lineFinal
                });

                // Tam sayı stok düşümü
                product.Stock -= qty;
                _unitOfWork.Products.Update(product);

                // Sepet kalemini kaldır
                _unitOfWork.CartItems.Delete(item);
            }

            // 3. Sipariş, kalemler, stok düşümü ve sepet silme işlemini tek transaction ile kaydet
            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"Siparişiniz (#{order.OrderId}) başarıyla tamamlandı ve stoklar güncellendi! Ödenen tutar: {order.FinalTotal:C2}.";
            return RedirectToAction("Index", "Order");
        }
    }
}