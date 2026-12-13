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
    public class AdminOrdersController : Controller
    {
        private readonly TechVaultDbContext _context;
        private readonly IMapper _mapper;

        public AdminOrdersController(TechVaultDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: /AdminOrders
        [HttpGet]
        public async Task<IActionResult> Index(OrderStatus? status, string? orderType, string? keyword)
        {
            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
            }

            if (orderType == "physical")
            {
                query = query.Where(o => o.ContainsPhysicalItems && !o.ContainsDigitalItems);
            }
            else if (orderType == "digital")
            {
                query = query.Where(o => !o.ContainsPhysicalItems && o.ContainsDigitalItems);
            }
            else if (orderType == "hybrid")
            {
                query = query.Where(o => o.ContainsPhysicalItems && o.ContainsDigitalItems);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var term = keyword.Trim();
                query = query.Where(o =>
                    o.OrderNumber.Contains(term) ||
                    o.User.FullName.Contains(term) ||
                    o.User.Email.Contains(term));
            }

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            ViewBag.Status = status;
            ViewBag.OrderType = orderType;
            ViewBag.Keyword = keyword;

            var dtos = _mapper.Map<List<OrderDTO>>(orders);
            return View(dtos);
        }

        // GET: /AdminOrders/Details/{id}
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.AssignedKeys)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            var dto = _mapper.Map<OrderDTO>(order);
            return View(dto);
        }

        // POST: /AdminOrders/UpdateStatus/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, OrderStatus newStatus)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            var previousStatus = order.Status;
            if (newStatus == OrderStatus.Cancelled && !RoleHelper.IsManagerOrAdmin(User))
            {
                TempData["Error"] = "Only Managers and Administrators can cancel or refund orders.";
                return RedirectToAction("AccessDenied", "Account");
            }

            if (previousStatus == OrderStatus.Cancelled && newStatus != OrderStatus.Cancelled)
            {
                TempData["Error"] = $"Order {order.OrderNumber} is already Cancelled and refunded, so it cannot be reopened.";
                return RedirectToAction(nameof(Details), new { id = order.OrderId });
            }

            order.Status = newStatus;

            // Sync physical line-item fulfillment statuses while preserving digital statuses
            foreach (var item in order.OrderItems.Where(oi => oi.ProductTypeSnapshot == ProductType.Physical))
            {
                if (newStatus == OrderStatus.Processing || newStatus == OrderStatus.PartiallyFulfilled)
                {
                    item.FulfillmentStatus = FulfillmentStatus.Packed;
                }
                else if (newStatus == OrderStatus.Shipped)
                {
                    item.FulfillmentStatus = FulfillmentStatus.Shipped;
                }
                else if (newStatus == OrderStatus.Delivered || newStatus == OrderStatus.Completed)
                {
                    item.FulfillmentStatus = FulfillmentStatus.Delivered;
                }
                else if (newStatus == OrderStatus.Cancelled && previousStatus != OrderStatus.Cancelled)
                {
                    // Restore physical stock when cancelling a non-cancelled order
                    if (item.Product != null)
                    {
                        item.Product.StockQuantity = (item.Product.StockQuantity ?? 0) + item.Quantity;
                    }
                    item.FulfillmentStatus = FulfillmentStatus.Pending;
                }
            }

            if (newStatus == OrderStatus.Cancelled)
            {
                order.PaymentStatus = "Refunded";
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Order {order.OrderNumber} status updated from {previousStatus} to {newStatus}.";
            return RedirectToAction(nameof(Details), new { id = order.OrderId });
        }
    }
}