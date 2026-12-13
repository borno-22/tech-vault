using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.DTOs;
using TechVault.Enums;
using TechVault.Filters;
using TechVault.Models;

namespace TechVault.Controllers
{
    [CustomAuthorize("Admin", "Manager", "Staff")]
    public class AdminDashboardController : Controller
    {
        private readonly TechVaultDbContext _context;
        private readonly IMapper _mapper;

        public AdminDashboardController(TechVaultDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: /AdminDashboard
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var activeProducts = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.LicenseKeys)
                .Where(p => p.IsActive)
                .ToListAsync();

            var productDtos = _mapper.Map<List<ProductListDTO>>(activeProducts);

            var lowStockPhysical = productDtos
                .Where(p => p.ProductType == ProductType.Physical && (p.AvailableStock ?? 0) <= 5)
                .ToList();

            var lowKeyPoolDigital = productDtos
                .Where(p => p.ProductType == ProductType.DigitalKey && p.UsesKeyPool && (p.AvailableStock ?? 0) <= 3)
                .ToList();

            var combinedLowStock = lowStockPhysical
                .Concat(lowKeyPoolDigital)
                .OrderBy(p => p.AvailableStock ?? 0)
                .ThenBy(p => p.Name)
                .ToList();

            var totalRevenue = await _context.Orders
                .AsNoTracking()
                .Where(o => o.Status != OrderStatus.Cancelled)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

            var totalOrders = await _context.Orders.AsNoTracking().CountAsync();

            var pendingShipmentsCount = await _context.Orders
                .AsNoTracking()
                .CountAsync(o => o.ContainsPhysicalItems &&
                                 (o.Status == OrderStatus.Pending ||
                                  o.Status == OrderStatus.Paid ||
                                  o.Status == OrderStatus.Processing ||
                                  o.Status == OrderStatus.PartiallyFulfilled));

            var completedDigitalOrdersCount = await _context.Orders
                .AsNoTracking()
                .CountAsync(o => !o.ContainsPhysicalItems &&
                                 o.ContainsDigitalItems &&
                                 o.Status == OrderStatus.Completed);

            var recentOrderEntities = await _context.Orders
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .Take(8)
                .ToListAsync();

            bool canViewRevenue = RoleHelper.IsManagerOrAdmin(User);
            ViewBag.CanViewRevenue = canViewRevenue;
            ViewBag.CurrentRoleName = RoleHelper.GetPrimaryRoleName(User);

            var vm = new AdminDashboardDTO
            {
                TotalRevenue = canViewRevenue ? totalRevenue : 0m,
                TotalOrders = totalOrders,
                PhysicalProductCount = productDtos.Count(p => p.ProductType == ProductType.Physical),
                DigitalProductCount = productDtos.Count(p => p.ProductType != ProductType.Physical),
                LowStockPhysicalCount = lowStockPhysical.Count,
                LowKeyPoolProductCount = lowKeyPoolDigital.Count,
                PendingShipmentsCount = pendingShipmentsCount,
                CompletedDigitalOrdersCount = completedDigitalOrdersCount,
                LowStockProducts = combinedLowStock,
                RecentOrders = _mapper.Map<List<OrderDTO>>(recentOrderEntities)
            };

            return View(vm);
        }
    }
}