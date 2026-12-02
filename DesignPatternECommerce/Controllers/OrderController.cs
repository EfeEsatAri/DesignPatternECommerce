using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DesignPatternECommerce.Controllers
{
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderController(IUnitOfWork unitOfWork)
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
                TempData["LoginRequired"] = "Geçmiş siparişlerinizi görmek için önce giriş yapmalısınız.";
                return RedirectToAction("Login", "Account");
            }

            var allOrders = await _unitOfWork.Orders.GetAllAsync();
            var userOrders = allOrders
                .Where(o => o.AppUserId == userId.Value)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            var allOrderItems = await _unitOfWork.OrderItems.GetAllAsync();
            var itemsByOrderId = allOrderItems
                .GroupBy(i => i.OrderId)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var order in userOrders)
            {
                if (itemsByOrderId.TryGetValue(order.OrderId, out var orderItems))
                {
                    order.OrderItems = orderItems;
                }
            }

            return View(userOrders);
        }
    }
}