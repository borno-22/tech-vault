using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.Data.Entities;
using TechVault.DTOs;
using TechVault.Filters;

namespace TechVault.Controllers
{
    [CustomAuthorize("Admin", "Manager")]
    public class AdminCouponsController : Controller
    {
        private readonly TechVaultDbContext _context;
        private readonly IMapper _mapper;

        public AdminCouponsController(TechVaultDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: /AdminCoupons
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var coupons = await _context.Coupons
                .AsNoTracking()
                .OrderByDescending(c => c.IsActive)
                .ThenByDescending(c => c.ExpiryDate)
                .ToListAsync();

            var dtos = _mapper.Map<List<CouponDTO>>(coupons);
            return View(dtos);
        }

        // GET: /AdminCoupons/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CouponCreateDTO
            {
                DiscountPercent = 10,
                MinOrderAmount = 2000,
                ExpiryDate = DateTime.UtcNow.AddMonths(3).Date,
                IsActive = true,
                UsageLimit = 100
            });
        }

        // POST: /AdminCoupons/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CouponCreateDTO model)
        {
            var normalizedCode = model.Code?.Trim().ToUpperInvariant() ?? string.Empty;

            if (!string.IsNullOrEmpty(normalizedCode))
            {
                bool exists = await _context.Coupons
                    .AnyAsync(c => c.Code.ToUpper() == normalizedCode);

                if (exists)
                {
                    ModelState.AddModelError(nameof(model.Code), $"Coupon code \"{normalizedCode}\" already exists.");
                }
            }

            // FutureDateAttribute on CouponCreateDTO.ExpiryDate automatically rejects past/current dates
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var coupon = _mapper.Map<Coupon>(model);
            coupon.Code = normalizedCode;
            coupon.TimesUsed = 0;

            _context.Coupons.Add(coupon);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Coupon \"{coupon.Code}\" ({coupon.DiscountPercent:0.##}% off) created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /AdminCoupons/ToggleActive/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.CouponId == id);
            if (coupon == null)
            {
                return NotFound();
            }

            coupon.IsActive = !coupon.IsActive;
            await _context.SaveChangesAsync();

            TempData["Success"] = coupon.IsActive
                ? $"Coupon \"{coupon.Code}\" is now Active."
                : $"Coupon \"{coupon.Code}\" has been Deactivated.";

            return RedirectToAction(nameof(Index));
        }

        // POST: /AdminCoupons/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.CouponId == id);
            if (coupon == null)
            {
                return NotFound();
            }

            _context.Coupons.Remove(coupon);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Coupon \"{coupon.Code}\" deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}