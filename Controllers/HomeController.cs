using System.Diagnostics;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.DTOs;
using TechVault.Enums;
using TechVault.Models;

namespace TechVault.Controllers
{
    public class HomeController : Controller
    {
        private readonly TechVaultDbContext _context;
        private readonly IMapper _mapper;

        public HomeController(TechVaultDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var physicalEntities = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.ProductType == ProductType.Physical)
                .OrderByDescending(p => p.IsFeatured)
                .ThenBy(p => p.ProductId)
                .Take(4)
                .ToListAsync();

            var digitalEntities = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.LicenseKeys)
                .Where(p => p.IsActive && p.ProductType != ProductType.Physical)
                .OrderByDescending(p => p.IsFeatured)
                .ThenBy(p => p.ProductId)
                .Take(4)
                .ToListAsync();

            var parentCategories = await _context.Categories
                .AsNoTracking()
                .Include(c => c.SubCategories)
                .Where(c => c.ParentCategoryId == null)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            var allGroupDtos = _mapper.Map<List<CategoryDTO>>(parentCategories);

            var allActiveProducts = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.LicenseKeys)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.IsFeatured)
                .ThenByDescending(p => p.DiscountPrice.HasValue)
                .ThenBy(p => p.ProductId)
                .ToListAsync();

            var allActiveDtos = _mapper.Map<List<ProductListDTO>>(allActiveProducts);

            var viewModel = new HomeViewModel
            {
                FeaturedPhysical = _mapper.Map<List<ProductListDTO>>(physicalEntities),
                FeaturedDigital = _mapper.Map<List<ProductListDTO>>(digitalEntities),
                TopRatedProducts = allActiveDtos.Where(p => p.ProductType == ProductType.Physical).Take(5).ToList(),
                FeaturedShowcase = allActiveDtos.Skip(2).Take(6).ToList(),
                TrendingAll = allActiveDtos.Take(5).ToList(),
                TrendingPhysical = allActiveDtos.Where(p => p.ProductType == ProductType.Physical).Take(5).ToList(),
                TrendingDigitalKeys = allActiveDtos.Where(p => p.ProductType == ProductType.DigitalKey).Take(5).ToList(),
                TrendingDownloads = allActiveDtos.Where(p => p.ProductType == ProductType.DigitalDownload).Take(5).ToList(),
                RecentlyAdded = allActiveDtos.OrderByDescending(p => p.ProductId).Take(8).ToList(),
                TopBrands = allActiveProducts.Where(p => !string.IsNullOrWhiteSpace(p.Brand)).Select(p => p.Brand!).Distinct().Take(6).ToList(),
                PhysicalGroups = allGroupDtos.Where(c => !c.IsDigital).ToList(),
                DigitalGroups = allGroupDtos.Where(c => c.IsDigital).ToList(),
                TotalPhysicalProducts = allActiveProducts.Count(p => p.ProductType == ProductType.Physical),
                TotalDigitalProducts = allActiveProducts.Count(p => p.ProductType != ProductType.Physical)
            };

            ViewBag.WishlistedIds = await CartHelper.GetWishlistedProductIdsAsync(_context, User);
            return View(viewModel);
        }

        // Persistent Theme Cookie Toggle (Module 8)
        [HttpPost]
        public IActionResult ToggleTheme(string? returnUrl)
        {
            var current = Request.Cookies["TechVault.Theme"] ?? "light";
            var next = current == "dark" ? "light" : "dark";

            Response.Cookies.Append("TechVault.Theme", next, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}