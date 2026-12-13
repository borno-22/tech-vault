using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.DTOs;
using TechVault.Enums;
using TechVault.Models;

namespace TechVault.Controllers
{
    public class CatalogController : Controller
    {
        private readonly TechVaultDbContext _context;
        private readonly IMapper _mapper;

        public CatalogController(TechVaultDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Attribute Route: /catalog
        [HttpGet("catalog")]
        public async Task<IActionResult> Index(
            string? categorySlug,
            ProductType? productType,
            string? brand,
            decimal? minPrice,
            decimal? maxPrice,
            string? keyword,
            string sortBy = "featured",
            int page = 1)
        {
            var vm = await BuildCatalogViewModelAsync(
                sectionMode: "all",
                categorySlug: categorySlug,
                productType: productType,
                brand: brand,
                minPrice: minPrice,
                maxPrice: maxPrice,
                keyword: keyword,
                sortBy: sortBy,
                page: page);

            return View("Index", vm);
        }

        // Attribute Route: /hardware and /hardware/{categorySlug}
        [HttpGet("hardware/{categorySlug?}")]
        public async Task<IActionResult> Hardware(
            string? categorySlug,
            string? brand,
            decimal? minPrice,
            decimal? maxPrice,
            string? keyword,
            string sortBy = "featured",
            int page = 1)
        {
            var vm = await BuildCatalogViewModelAsync(
                sectionMode: "hardware",
                categorySlug: categorySlug,
                productType: ProductType.Physical,
                brand: brand,
                minPrice: minPrice,
                maxPrice: maxPrice,
                keyword: keyword,
                sortBy: sortBy,
                page: page);

            return View("Index", vm);
        }

        // Attribute Route: /digital and /digital/{categorySlug}
        [HttpGet("digital/{categorySlug?}")]
        public async Task<IActionResult> Digital(
            string? categorySlug,
            ProductType? productType,
            string? brand,
            decimal? minPrice,
            decimal? maxPrice,
            string? keyword,
            string sortBy = "featured",
            int page = 1)
        {
            // Keep productType constrained to digital types if provided
            if (productType == ProductType.Physical)
            {
                productType = null;
            }

            var vm = await BuildCatalogViewModelAsync(
                sectionMode: "digital",
                categorySlug: categorySlug,
                productType: productType,
                brand: brand,
                minPrice: minPrice,
                maxPrice: maxPrice,
                keyword: keyword,
                sortBy: sortBy,
                page: page);

            return View("Index", vm);
        }

        // Attribute Route: /search?keyword=ryzen
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            string? keyword,
            ProductType? productType,
            string? brand,
            decimal? minPrice,
            decimal? maxPrice,
            string sortBy = "featured",
            int page = 1)
        {
            var vm = await BuildCatalogViewModelAsync(
                sectionMode: "search",
                categorySlug: null,
                productType: productType,
                brand: brand,
                minPrice: minPrice,
                maxPrice: maxPrice,
                keyword: keyword,
                sortBy: sortBy,
                page: page);

            return View("Index", vm);
        }

        // Conventional Route (Program.cs): /products/{categorySlug}/{id:int}
        // Also reachable via default route: /Catalog/Details/{id}
        [HttpGet]
        public async Task<IActionResult> Details(string? categorySlug, int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                    .ThenInclude(c => c.ParentCategory)
                .Include(p => p.Specs)
                .Include(p => p.LicenseKeys)
                .FirstOrDefaultAsync(p => p.ProductId == id && p.IsActive);

            if (product == null)
            {
                return NotFound();
            }

            var dto = _mapper.Map<ProductDetailDTO>(product);

            // Related products from same category
            var relatedEntities = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.LicenseKeys)
                .Where(p => p.IsActive && p.CategoryId == product.CategoryId && p.ProductId != product.ProductId)
                .Take(4)
                .ToListAsync();

            ViewBag.RelatedProducts = _mapper.Map<List<ProductListDTO>>(relatedEntities);

            // Check Wishlist status if user is authenticated
            bool isInWishlist = false;
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdClaim, out int userId))
            {
                isInWishlist = await _context.WishlistItems
                    .AsNoTracking()
                    .AnyAsync(w => w.UserId == userId && w.ProductId == id);
            }

            ViewBag.WishlistedIds = await CartHelper.GetWishlistedProductIdsAsync(_context, User);
            ViewBag.IsInWishlist = isInWishlist;
            return View("Details", dto);
        }

        // Attribute Route with constraint: /product/{id:int:min(1)}
        [HttpGet("product/{id:int:min(1)}")]
        public Task<IActionResult> ProductById(int id)
        {
            return Details(null, id);
        }

        private async Task<CatalogViewModel> BuildCatalogViewModelAsync(
            string sectionMode,
            string? categorySlug,
            ProductType? productType,
            string? brand,
            decimal? minPrice,
            decimal? maxPrice,
            string? keyword,
            string sortBy,
            int page)
        {
            const int pageSize = 9;
            if (page < 1) page = 1;

            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.LicenseKeys)
                .Where(p => p.IsActive)
                .AsQueryable();

            string pageTitle = sectionMode switch
            {
                "hardware" => "Physical Hardware & Components",
                "digital" => "Digital Keys, Licenses & Downloads",
                "search" => string.IsNullOrWhiteSpace(keyword) ? "Search Catalog" : $"Search Results for \"{keyword.Trim()}\"",
                _ => "All TechVault Products"
            };

            string? pageSubtitle = sectionMode switch
            {
                "hardware" => "Tracked stock, official warranty, and full technical specifications.",
                "digital" => "Zero shipping fees — instant license keys and secure digital downloads.",
                _ => "Browse both physical hardware and instant digital products."
            };

            // Section filtering
            if (sectionMode == "hardware")
            {
                query = query.Where(p => p.ProductType == ProductType.Physical);
            }
            else if (sectionMode == "digital")
            {
                query = query.Where(p => p.ProductType != ProductType.Physical);
            }

            // Specific ProductType filter
            if (productType.HasValue)
            {
                query = query.Where(p => p.ProductType == productType.Value);
            }

            // Category filter (supports both parent group slugs and leaf subcategory slugs)
            if (!string.IsNullOrWhiteSpace(categorySlug))
            {
                var normalizedSlug = categorySlug.Trim().ToLower();
                var matchedCategory = await _context.Categories
                    .AsNoTracking()
                    .Include(c => c.SubCategories)
                    .FirstOrDefaultAsync(c => c.Slug.ToLower() == normalizedSlug);

                if (matchedCategory != null)
                {
                    var categoryIds = new List<int> { matchedCategory.CategoryId };
                    categoryIds.AddRange(matchedCategory.SubCategories.Select(sc => sc.CategoryId));

                    query = query.Where(p => categoryIds.Contains(p.CategoryId));
                    pageTitle = matchedCategory.Name;
                    pageSubtitle = matchedCategory.Description ?? (matchedCategory.IsDigital
                        ? "Instant digital delivery with zero shipping cost."
                        : "Physical tech item with stock tracking and warranty.");
                }
                else
                {
                    // Unknown category slug yields empty product list gracefully
                    query = query.Where(p => false);
                    pageTitle = $"Category: {categorySlug}";
                }
            }

            // Brand filter
            if (!string.IsNullOrWhiteSpace(brand))
            {
                var trimmedBrand = brand.Trim();
                query = query.Where(p => p.Brand == trimmedBrand);
            }

            // Price range filter (using effective price)
            if (minPrice.HasValue)
            {
                query = query.Where(p => (p.DiscountPrice ?? p.Price) >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => (p.DiscountPrice ?? p.Price) <= maxPrice.Value);
            }

            // Keyword search (Name, Brand, SKU, ShortDescription, Platform, SpecKey/SpecValue)
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var term = keyword.Trim();
                query = query.Where(p =>
                    p.Name.Contains(term) ||
                    p.Brand.Contains(term) ||
                    p.SKU.Contains(term) ||
                    p.ShortDescription.Contains(term) ||
                    (p.Platform != null && p.Platform.Contains(term)) ||
                    (p.FileFormat != null && p.FileFormat.Contains(term)) ||
                    p.Specs.Any(s => s.SpecKey.Contains(term) || s.SpecValue.Contains(term)));
            }

            // Sorting
            query = sortBy switch
            {
                "price_asc" => query.OrderBy(p => p.DiscountPrice ?? p.Price),
                "price_desc" => query.OrderByDescending(p => p.DiscountPrice ?? p.Price),
                "newest" => query.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.ProductId),
                _ => query.OrderByDescending(p => p.IsFeatured).ThenBy(p => p.Name)
            };

            int totalCount = await query.CountAsync();
            var pagedProducts = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Sidebar categories
            var catQuery = _context.Categories
                .AsNoTracking()
                .Include(c => c.SubCategories)
                .Where(c => c.ParentCategoryId == null);

            if (sectionMode == "hardware")
            {
                catQuery = catQuery.Where(c => !c.IsDigital);
            }
            else if (sectionMode == "digital")
            {
                catQuery = catQuery.Where(c => c.IsDigital);
            }

            var categoryGroups = await catQuery.OrderBy(c => c.DisplayOrder).ToListAsync();

            // Available brands for filter dropdown
            var brandQuery = _context.Products.AsNoTracking().Where(p => p.IsActive);
            if (sectionMode == "hardware")
            {
                brandQuery = brandQuery.Where(p => p.ProductType == ProductType.Physical);
            }
            else if (sectionMode == "digital")
            {
                brandQuery = brandQuery.Where(p => p.ProductType != ProductType.Physical);
            }

            var brands = await brandQuery
                .Select(p => p.Brand)
                .Distinct()
                .OrderBy(b => b)
                .ToListAsync();

            ViewBag.WishlistedIds = await CartHelper.GetWishlistedProductIdsAsync(_context, User);

            return new CatalogViewModel
            {
                PageTitle = pageTitle,
                PageSubtitle = pageSubtitle,
                SectionMode = sectionMode,
                CategorySlug = categorySlug,
                ProductTypeFilter = productType,
                Brand = brand,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Keyword = keyword,
                SortBy = sortBy,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Products = _mapper.Map<List<ProductListDTO>>(pagedProducts),
                CategoryGroups = _mapper.Map<List<CategoryDTO>>(categoryGroups),
                AvailableBrands = brands
            };
        }
    }
}