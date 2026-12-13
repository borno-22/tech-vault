using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.DTOs;
using TechVault.Enums;
using TechVault.Models;

namespace TechVault.Controllers
{
    public class CartController : Controller
    {
        private readonly TechVaultDbContext _context;

        public CartController(TechVaultDbContext context)
        {
            _context = context;
        }

        // GET: /Cart
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var summary = await CartHelper.BuildCartSummaryAsync(_context, HttpContext.Session);
            return View(summary);
        }

        // POST: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null)
        {
            if (quantity < 1)
            {
                quantity = 1;
            }

            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.LicenseKeys)
                .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive);

            if (product == null)
            {
                TempData["Error"] = "This product is no longer available.";
                return RedirectToLocalOrCart(returnUrl);
            }

            var availableStock = CartHelper.GetAvailableStock(product);
            if (availableStock.HasValue && availableStock.Value <= 0)
            {
                TempData["Error"] = product.ProductType == ProductType.DigitalKey
                    ? $"\"{product.Name}\" has no available license keys in the pool right now."
                    : $"\"{product.Name}\" is currently out of stock.";
                return RedirectToLocalOrCart(returnUrl);
            }

            var lines = CartHelper.GetCartLines(HttpContext.Session);
            var existing = lines.FirstOrDefault(l => l.ProductId == productId);
            int currentQty = existing?.Quantity ?? 0;

            if (currentQty >= 20)
            {
                TempData["Error"] = $"Maximum limit of 20 units reached in your cart for \"{product.Name}\".";
                return RedirectToLocalOrCart(returnUrl);
            }

            int requestedTotal = currentQty + quantity;

            if (availableStock.HasValue && requestedTotal > availableStock.Value)
            {
                TempData["Error"] = $"Only {availableStock.Value} {(product.ProductType == ProductType.DigitalKey ? "license key(s)" : "unit(s)")} available for \"{product.Name}\".";
                return RedirectToLocalOrCart(returnUrl);
            }

            int targetQty = Math.Min(requestedTotal, 20);
            int addedQty = targetQty - currentQty;

            if (existing != null)
            {
                existing.Quantity = targetQty;
            }
            else
            {
                lines.Add(new SessionCartLine { ProductId = productId, Quantity = targetQty });
            }

            CartHelper.SaveCartLines(HttpContext.Session, lines);
            TempData["Success"] = requestedTotal > 20
                ? $"Added {addedQty} of \"{product.Name}\" (capped at 20 units max per item)."
                : $"Added \"{product.Name}\" (Qty: {addedQty}) to your cart.";
            TempData["ShowCartLink"] = "true";

            return RedirectToLocalOrCart(returnUrl);
        }

        // POST: /Cart/UpdateQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            var lines = CartHelper.GetCartLines(HttpContext.Session);
            var line = lines.FirstOrDefault(l => l.ProductId == productId);

            if (line == null)
            {
                return RedirectToAction(nameof(Index));
            }

            if (quantity <= 0)
            {
                lines.Remove(line);
                CartHelper.SaveCartLines(HttpContext.Session, lines);
                TempData["Success"] = "Item removed from your cart.";
                return RedirectToAction(nameof(Index));
            }

            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.LicenseKeys)
                .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive);

            if (product == null)
            {
                lines.Remove(line);
                CartHelper.SaveCartLines(HttpContext.Session, lines);
                TempData["Error"] = "This product is no longer available and was removed.";
                return RedirectToAction(nameof(Index));
            }

            var availableStock = CartHelper.GetAvailableStock(product);
            if (availableStock.HasValue && quantity > availableStock.Value)
            {
                line.Quantity = Math.Max(1, availableStock.Value);
                CartHelper.SaveCartLines(HttpContext.Session, lines);
                TempData["Error"] = $"Quantity capped at {availableStock.Value} based on current availability for \"{product.Name}\".";
                return RedirectToAction(nameof(Index));
            }

            line.Quantity = Math.Min(quantity, 20);
            CartHelper.SaveCartLines(HttpContext.Session, lines);
            TempData["Success"] = $"Updated quantity for \"{product.Name}\".";

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var lines = CartHelper.GetCartLines(HttpContext.Session);
            var removed = lines.RemoveAll(l => l.ProductId == productId);

            if (removed > 0)
            {
                CartHelper.SaveCartLines(HttpContext.Session, lines);
                TempData["Success"] = "Item removed from your cart.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            CartHelper.ClearCart(HttpContext.Session);
            TempData["Success"] = "Your shopping cart has been cleared.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/ApplyCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyCoupon(string? couponCode)
        {
            var code = couponCode?.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(code))
            {
                TempData["Error"] = "Please enter a coupon code.";
                return RedirectToAction(nameof(Index));
            }

            var summary = await CartHelper.BuildCartSummaryAsync(_context, HttpContext.Session);
            if (summary.Items.Count == 0)
            {
                TempData["Error"] = "Add items to your cart before applying a coupon.";
                return RedirectToAction(nameof(Index));
            }

            var coupon = await _context.Coupons
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Code.ToUpper() == code);

            if (coupon == null || !coupon.IsActive)
            {
                TempData["Error"] = $"Coupon code \"{code}\" is invalid or inactive.";
                return RedirectToAction(nameof(Index));
            }

            if (coupon.ExpiryDate <= DateTime.UtcNow)
            {
                TempData["Error"] = $"Coupon \"{coupon.Code}\" has expired.";
                return RedirectToAction(nameof(Index));
            }

            if (coupon.TimesUsed >= coupon.UsageLimit)
            {
                TempData["Error"] = $"Coupon \"{coupon.Code}\" has reached its maximum usage limit.";
                return RedirectToAction(nameof(Index));
            }

            if (summary.SubTotal < coupon.MinOrderAmount)
            {
                TempData["Error"] = $"Coupon \"{coupon.Code}\" requires a minimum subtotal of BDT {coupon.MinOrderAmount:N0}.";
                return RedirectToAction(nameof(Index));
            }

            HttpContext.Session.SetString(CartHelper.CouponSessionKey, coupon.Code);
            TempData["Success"] = $"Coupon \"{coupon.Code}\" ({coupon.DiscountPercent:0.##}% off) applied!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/RemoveCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveCoupon()
        {
            HttpContext.Session.Remove(CartHelper.CouponSessionKey);
            TempData["Success"] = "Coupon removed.";
            return RedirectToAction(nameof(Index));
        }

        private IActionResult RedirectToLocalOrCart(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}