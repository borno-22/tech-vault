using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.Data.Entities;
using TechVault.DTOs;
using TechVault.Enums;
using TechVault.ViewComponents;

namespace TechVault.Models
{
    public static class CartHelper
    {
        public const string CartSessionKey = CartSummaryViewComponent.CartSessionKey;
        public const string CouponSessionKey = "TechVault_Coupon";
        public const decimal VatRate = 0.05m; // 5% VAT

        public static List<SessionCartLine> GetCartLines(ISession session)
        {
            var json = session.GetString(CartSessionKey);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<SessionCartLine>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<SessionCartLine>>(json) ?? new List<SessionCartLine>();
            }
            catch
            {
                return new List<SessionCartLine>();
            }
        }

        public static void SaveCartLines(ISession session, List<SessionCartLine> lines)
        {
            if (lines.Count == 0)
            {
                session.Remove(CartSessionKey);
                session.Remove(CouponSessionKey);
                return;
            }

            var json = JsonSerializer.Serialize(lines);
            session.SetString(CartSessionKey, json);
        }

        public static void ClearCart(ISession session)
        {
            session.Remove(CartSessionKey);
            session.Remove(CouponSessionKey);
        }

        public static int? GetAvailableStock(Product product)
        {
            if (product.ProductType == ProductType.Physical)
            {
                return product.StockQuantity ?? 0;
            }

            if (product.ProductType == ProductType.DigitalKey && product.UsesKeyPool)
            {
                return product.LicenseKeys.Count(k => k.Status == LicenseKeyStatus.Available);
            }

            return null; // Unlimited digital download
        }

        public static async Task<CartSummaryDTO> BuildCartSummaryAsync(TechVaultDbContext context, ISession session)
        {
            var summary = new CartSummaryDTO();
            var lines = GetCartLines(session);

            if (lines.Count == 0)
            {
                return summary;
            }

            var productIds = lines.Select(l => l.ProductId).Distinct().ToList();
            var products = await context.Products
                .AsNoTracking()
                .Include(p => p.LicenseKeys)
                .Where(p => productIds.Contains(p.ProductId) && p.IsActive)
                .ToDictionaryAsync(p => p.ProductId);

            bool sessionModified = false;
            var validLines = new List<SessionCartLine>();
            decimal flatShippingTotal = 0m;
            int totalWeightGrams = 0;

            foreach (var line in lines)
            {
                if (!products.TryGetValue(line.ProductId, out var product) || line.Quantity <= 0)
                {
                    sessionModified = true;
                    continue;
                }

                var availableStock = GetAvailableStock(product);
                int effectiveQty = line.Quantity;

                if (availableStock.HasValue && availableStock.Value <= 0)
                {
                    sessionModified = true;
                    continue;
                }

                if (availableStock.HasValue && effectiveQty > availableStock.Value)
                {
                    effectiveQty = availableStock.Value;
                    sessionModified = true;
                }

                validLines.Add(new SessionCartLine { ProductId = line.ProductId, Quantity = effectiveQty });

                var unitPrice = product.DiscountPrice ?? product.Price;
                bool requiresShipping = product.ProductType == ProductType.Physical;

                summary.Items.Add(new CartItemDTO
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    Slug = product.Slug,
                    ImageUrl = product.ImageUrl,
                    ProductType = product.ProductType,
                    RequiresShipping = requiresShipping,
                    UnitPrice = unitPrice,
                    Quantity = effectiveQty,
                    WeightGrams = product.WeightGrams,
                    WarrantyMonths = product.WarrantyMonths,
                    Platform = product.Platform,
                    RegionLock = product.RegionLock,
                    FileFormat = product.FileFormat,
                    AvailableStock = availableStock
                });

                if (requiresShipping)
                {
                    if (product.FlatShippingFee.HasValue)
                    {
                        flatShippingTotal += product.FlatShippingFee.Value * effectiveQty;
                    }
                    else
                    {
                        totalWeightGrams += (product.WeightGrams ?? 500) * effectiveQty;
                    }
                }
            }

            if (sessionModified)
            {
                SaveCartLines(session, validLines);
            }

            summary.SubTotal = summary.Items.Sum(i => i.LineTotal);

            // Hybrid Shipping Rule: BDT 0.00 for Digital-Only carts; weight-based for Physical items
            if (!summary.ContainsPhysicalItems)
            {
                summary.EstimatedShipping = 0m;
            }
            else
            {
                decimal weightShipping = 0m;
                if (totalWeightGrams > 0)
                {
                    // BDT 120 base for first 1 kg + BDT 60 per additional kg (or fraction)
                    int extraKgs = Math.Max(0, (int)Math.Ceiling((totalWeightGrams - 1000m) / 1000m));
                    weightShipping = 120m + (extraKgs * 60m);
                }

                summary.EstimatedShipping = flatShippingTotal + weightShipping;
            }

            // Re-validate Coupon stored in Session
            var savedCouponCode = session.GetString(CouponSessionKey);
            if (!string.IsNullOrWhiteSpace(savedCouponCode))
            {
                var normalized = savedCouponCode.Trim().ToUpperInvariant();
                var coupon = await context.Coupons
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Code.ToUpper() == normalized);

                bool isCouponValid = coupon != null
                    && coupon.IsActive
                    && coupon.ExpiryDate > DateTime.UtcNow
                    && coupon.TimesUsed < coupon.UsageLimit
                    && summary.SubTotal >= coupon.MinOrderAmount;

                if (isCouponValid && coupon != null)
                {
                    summary.CouponCode = coupon.Code;
                    summary.DiscountAmount = Math.Round(summary.SubTotal * (coupon.DiscountPercent / 100m), 2);
                }
                else
                {
                    session.Remove(CouponSessionKey);
                }
            }

            decimal discountedSubTotal = Math.Max(0m, summary.SubTotal - summary.DiscountAmount);
            summary.TaxAmount = Math.Round(discountedSubTotal * VatRate, 2);
            summary.GrandTotal = discountedSubTotal + summary.EstimatedShipping + summary.TaxAmount;

            return summary;
        }

        public static async Task<HashSet<int>> GetWishlistedProductIdsAsync(
            TechVaultDbContext context,
            ClaimsPrincipal user)
        {
            var claimId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(claimId, out int userId))
            {
                return new HashSet<int>();
            }

            var ids = await context.WishlistItems
                .AsNoTracking()
                .Where(w => w.UserId == userId)
                .Select(w => w.ProductId)
                .ToListAsync();

            return ids.ToHashSet();
        }
    }
}