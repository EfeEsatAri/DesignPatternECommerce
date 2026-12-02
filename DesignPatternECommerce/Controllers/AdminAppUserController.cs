using DesignPatternECommerce.Context;
using DesignPatternECommerce.DesignPatterns.UnitOfWork;
using DesignPatternECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesignPatternECommerce.Controllers
{
    public class AdminAppUserController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IUnitOfWork _unitOfWork;

        public AdminAppUserController(AppDbContext context, IUnitOfWork unitOfWork)
        {
            _context = context;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            // Şifre alanını hiç seçmeden kullanıcıları çek
            var users = await _context.AppUsers
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Email
                })
                .ToListAsync();

            var allOrders = (await _unitOfWork.Orders.GetAllAsync())
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            var allOrderItems = (await _unitOfWork.OrderItems.GetAllAsync()).ToList();

            var itemsByOrderId = allOrderItems
                .GroupBy(i => i.OrderId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var ordersByUserId = allOrders
                .GroupBy(o => o.AppUserId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var model = users.Select(u =>
            {
                ordersByUserId.TryGetValue(u.Id, out var userOrders);
                userOrders ??= new List<Entities.Order>();

                var orderVms = userOrders.Select(o =>
                {
                    itemsByOrderId.TryGetValue(o.OrderId, out var oItems);
                    oItems ??= new List<Entities.OrderItem>();

                    return new AdminUserOrderVm
                    {
                        OrderId = o.OrderId,
                        OrderDate = o.OrderDate,
                        RawTotal = o.RawTotal,
                        FinalTotal = o.FinalTotal,
                        Items = oItems.Select(i => new AdminUserOrderItemVm
                        {
                            ProductName = i.ProductName,
                            Unit = i.Unit,
                            Quantity = i.Quantity,
                            UnitPrice = i.UnitPrice,
                            DiscountedUnitPrice = i.DiscountedUnitPrice,
                            LineTotal = i.LineTotal
                        }).ToList()
                    };
                }).ToList();

                return new AdminUserOrderViewModel
                {
                    UserId = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Orders = orderVms
                };
            }).ToList();

            return View(model);
        }
    }
}