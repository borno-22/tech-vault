using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.Data.Entities;
using TechVault.DTOs;
using TechVault.Enums;
using TechVault.Filters;
using TechVault.Models;

namespace TechVault.Controllers
{
    [CustomAuthorize]
    public class CheckoutController : Controller
    {
        private readonly TechVaultDbContext _context;
        private readonly IMapper _mapper;

        public CheckoutController(TechVaultDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: /Checkout
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cart = await CartHelper.BuildCartSummaryAsync(_context, HttpContext.Session);
            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "Your cart is empty. Add products before proceeding to checkout.";
                return RedirectToAction("Index", "Cart");
            }

            var userId = GetCurrentUserId();
            var user = userId.HasValue
                ? await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId.Value)
                : null;

            var model = new CheckoutDTO
            {
                ContainsPhysicalItems = cart.ContainsPhysicalItems,
                CouponCode = cart.CouponCode,
                PaymentMethod = "Card / bKash (Simulated)"
            };

            // Pre-fill saved shipping profile only when physical items exist
            if (cart.ContainsPhysicalItems && user != null)
            {
                model.ShippingFullName = user.FullName;
                model.ShippingAddress = user.DefaultShippingAddress;
                model.ShippingCity = user.City;
                model.ShippingPostalCode = user.PostalCode;
                model.ShippingPhone = user.Phone;
            }

            ViewBag.Cart = cart;
            return View(model);
        }

        // POST: /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutDTO model)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Checkout" });
            }

            var cart = await CartHelper.BuildCartSummaryAsync(_context, HttpContext.Session);
            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "Your cart is empty or its items are no longer available.";
                return RedirectToAction("Index", "Cart");
            }

            // Enforce authoritative ContainsPhysicalItems flag server-side so ConditionalRequired cannot be bypassed
            if (model.ContainsPhysicalItems != cart.ContainsPhysicalItems)
            {
                model.ContainsPhysicalItems = cart.ContainsPhysicalItems;
                ModelState.Clear();
                TryValidateModel(model);
            }

            if (!cart.ContainsPhysicalItems)
            {
                // Digital-only order: ignore shipping inputs completely
                model.ShippingFullName = null;
                model.ShippingAddress = null;
                model.ShippingCity = null;
                model.ShippingPostalCode = null;
                model.ShippingPhone = null;
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Cart = cart;
                return View("Index", model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId.Value);
                if (user == null)
                {
                    await transaction.RollbackAsync();
                    return RedirectToAction("Login", "Account");
                }

                // Re-validate and increment Coupon usage inside transaction
                string? appliedCouponCode = null;
                if (!string.IsNullOrWhiteSpace(cart.CouponCode))
                {
                    var normalizedCode = cart.CouponCode.Trim().ToUpperInvariant();
                    var coupon = await _context.Coupons
                        .FirstOrDefaultAsync(c => c.Code.ToUpper() == normalizedCode);

                    if (coupon == null
                        || !coupon.IsActive
                        || coupon.ExpiryDate <= DateTime.UtcNow
                        || coupon.TimesUsed >= coupon.UsageLimit
                        || cart.SubTotal < coupon.MinOrderAmount)
                    {
                        await transaction.RollbackAsync();
                        HttpContext.Session.Remove(CartHelper.CouponSessionKey);
                        TempData["Error"] = "Your applied coupon is no longer valid. Please review your cart.";
                        return RedirectToAction("Index", "Cart");
                    }

                    coupon.TimesUsed += 1;
                    appliedCouponCode = coupon.Code;
                }

                // Determine Hybrid Order Status
                OrderStatus initialStatus = (cart.ContainsPhysicalItems, cart.ContainsDigitalItems) switch
                {
                    (false, true) => OrderStatus.Completed,          // Digital-only: fulfilled immediately
                    (true, true) => OrderStatus.PartiallyFulfilled,  // Hybrid: digital fulfilled, physical pending shipping
                    _ => OrderStatus.Processing                      // Physical-only: awaiting dispatch
                };

                var order = new Order
                {
                    OrderNumber = $"TV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                    UserId = user.UserId,
                    OrderDate = DateTime.UtcNow,
                    Status = initialStatus,
                    SubTotal = cart.SubTotal,
                    DiscountAmount = cart.DiscountAmount,
                    ShippingCost = cart.EstimatedShipping,
                    TaxAmount = cart.TaxAmount,
                    TotalAmount = cart.GrandTotal,
                    CouponCodeApplied = appliedCouponCode,
                    ContainsPhysicalItems = cart.ContainsPhysicalItems,
                    ContainsDigitalItems = cart.ContainsDigitalItems,
                    ShippingFullName = cart.ContainsPhysicalItems ? model.ShippingFullName?.Trim() : null,
                    ShippingAddress = cart.ContainsPhysicalItems ? model.ShippingAddress?.Trim() : null,
                    ShippingCity = cart.ContainsPhysicalItems ? model.ShippingCity?.Trim() : null,
                    ShippingPostalCode = cart.ContainsPhysicalItems ? model.ShippingPostalCode?.Trim() : null,
                    ShippingPhone = cart.ContainsPhysicalItems ? model.ShippingPhone?.Trim() : null,
                    PaymentMethod = model.PaymentMethod.Trim(),
                    PaymentStatus = "Paid"
                };

                var claimedKeyAssignments = new List<(OrderItem Item, List<DigitalLicenseKey> Keys)>();

                foreach (var cartItem in cart.Items)
                {
                    var product = await _context.Products
                        .FirstOrDefaultAsync(p => p.ProductId == cartItem.ProductId && p.IsActive);

                    if (product == null)
                    {
                        await transaction.RollbackAsync();
                        TempData["Error"] = $"\"{cartItem.Name}\" is no longer available.";
                        return RedirectToAction("Index", "Cart");
                    }

                    decimal currentDbPrice = product.DiscountPrice ?? product.Price;
                    if (currentDbPrice != cartItem.UnitPrice)
                    {
                        await transaction.RollbackAsync();
                        TempData["Error"] = $"Price for \"{product.Name}\" was recently updated. Please review your updated cart before placing the order.";
                        return RedirectToAction("Index", "Cart");
                    }

                    var orderItem = new OrderItem
                    {
                        ProductId = product.ProductId,
                        ProductNameSnapshot = product.Name,
                        ProductTypeSnapshot = product.ProductType,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.UnitPrice,
                        LineTotal = cartItem.LineTotal,
                        WarrantyMonthsSnapshot = product.ProductType == ProductType.Physical
                            ? product.WarrantyMonths
                            : null,
                        DownloadCountUsed = 0
                    };

                    if (product.ProductType == ProductType.Physical)
                    {
                        int currentStock = product.StockQuantity ?? 0;
                        if (currentStock < cartItem.Quantity)
                        {
                            await transaction.RollbackAsync();
                            TempData["Error"] = $"Insufficient stock for \"{product.Name}\". Only {currentStock} unit(s) remain.";
                            return RedirectToAction("Index", "Cart");
                        }

                        product.StockQuantity = currentStock - cartItem.Quantity;
                        orderItem.FulfillmentStatus = FulfillmentStatus.Pending;
                    }
                    else if (product.ProductType == ProductType.DigitalKey)
                    {
                        var availableKeys = await _context.DigitalLicenseKeys
                            .Where(k => k.ProductId == product.ProductId && k.Status == LicenseKeyStatus.Available)
                            .OrderBy(k => k.DigitalLicenseKeyId)
                            .Take(cartItem.Quantity)
                            .ToListAsync();

                        if (availableKeys.Count < cartItem.Quantity)
                        {
                            await transaction.RollbackAsync();
                            TempData["Error"] = $"Only {availableKeys.Count} license key(s) remain for \"{product.Name}\".";
                            return RedirectToAction("Index", "Cart");
                        }

                        orderItem.FulfillmentStatus = FulfillmentStatus.KeyDelivered;
                        claimedKeyAssignments.Add((orderItem, availableKeys));
                    }
                    else // ProductType.DigitalDownload (unlimited stock)
                    {
                        orderItem.FulfillmentStatus = FulfillmentStatus.DownloadReady;
                        orderItem.DownloadToken = Guid.NewGuid().ToString("N");
                    }

                    order.OrderItems.Add(orderItem);
                }

                // Save Order + OrderItems first so OrderItemIds are generated
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Assign claimed DigitalLicenseKeys to their persisted OrderItems
                foreach (var (orderItem, keys) in claimedKeyAssignments)
                {
                    foreach (var key in keys)
                    {
                        key.Status = LicenseKeyStatus.Sold;
                        key.OrderItemId = orderItem.OrderItemId;
                        key.AssignedAt = DateTime.UtcNow;
                    }
                }

                // Save user's default shipping details if previously blank
                if (cart.ContainsPhysicalItems && string.IsNullOrWhiteSpace(user.DefaultShippingAddress))
                {
                    user.DefaultShippingAddress = order.ShippingAddress;
                    user.City = order.ShippingCity;
                    user.PostalCode = order.ShippingPostalCode;
                    if (string.IsNullOrWhiteSpace(user.Phone))
                    {
                        user.Phone = order.ShippingPhone;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Clear Session cart after successful commit
                CartHelper.ClearCart(HttpContext.Session);
                TempData["Success"] = $"Order {order.OrderNumber} confirmed! Thank you for shopping at TechVault.";

                return RedirectToAction(nameof(Confirmation), new { id = order.OrderId });
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Checkout failed due to an unexpected error. No stock or keys were deducted. Please try again.";
                return RedirectToAction("Index", "Cart");
            }
        }

        // GET: /Checkout/Confirmation/{id}
        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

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

            bool isAdmin = User.IsInRole("Admin") ||
                           string.Equals(HttpContext.Session.GetString("UserRole"), "Admin", StringComparison.OrdinalIgnoreCase);

            if (order.UserId != userId.Value && !isAdmin)
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var orderDto = _mapper.Map<OrderDTO>(order);
            return View(orderDto);
        }

        private int? GetCurrentUserId()
        {
            var sessionId = HttpContext.Session.GetInt32("UserId");
            if (sessionId.HasValue)
            {
                return sessionId.Value;
            }

            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(claimId, out int parsedId))
            {
                HttpContext.Session.SetInt32("UserId", parsedId);
                return parsedId;
            }

            return null;
        }
    }
}