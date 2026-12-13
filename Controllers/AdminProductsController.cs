using System.Text.RegularExpressions;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.Data.Entities;
using TechVault.DTOs;
using TechVault.Enums;
using TechVault.Filters;
using TechVault.Models;

namespace TechVault.Controllers
{
    [CustomAuthorize("Admin", "Manager", "Staff")]
    public class AdminProductsController : Controller
    {
        private readonly TechVaultDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg" };
        private static readonly string[] AllowedDigitalExtensions = { ".pdf", ".zip", ".stl", ".bin", ".txt" };

        public AdminProductsController(
            TechVaultDbContext context,
            IMapper mapper,
            IWebHostEnvironment env,
            IConfiguration configuration)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
            _configuration = configuration;
        }

        // GET: /AdminProducts
        [HttpGet]
        public async Task<IActionResult> Index(string? keyword, ProductType? productType, bool? showInactive)
        {
            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.LicenseKeys)
                .AsQueryable();

            if (showInactive != true)
            {
                query = query.Where(p => p.IsActive);
            }

            if (productType.HasValue)
            {
                query = query.Where(p => p.ProductType == productType.Value);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var term = keyword.Trim();
                query = query.Where(p =>
                    p.Name.Contains(term) ||
                    p.SKU.Contains(term) ||
                    p.Brand.Contains(term) ||
                    p.Category.Name.Contains(term));
            }

            var entities = await query
                .OrderByDescending(p => p.ProductId)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            ViewBag.ProductType = productType;
            ViewBag.ShowInactive = showInactive ?? false;

            var dtos = _mapper.Map<List<ProductListDTO>>(entities);
            return View(dtos);
        }

        // GET: /AdminProducts/Create
        [HttpGet]
        [CustomAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Create()
        {
            await PopulateCategorySelectListAsync();
            return View(new ProductCreateDTO
            {
                ProductType = ProductType.Physical,
                ImageUrl = "/images/placeholder-tech.svg",
                IsActive = true,
                StockQuantity = 10,
                WarrantyMonths = 12,
                WeightGrams = 500,
                RegionLock = "Global",
                UsesKeyPool = true,
                MaxDownloadCount = 5
            });
        }

        // POST: /AdminProducts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Create(
            ProductCreateDTO model,
            IFormFile? productImageFile,
            IFormFile? digitalAssetFile)
        {
            // Allow blank ImageUrl when uploading a photo or falling back to default placeholder
            if ((productImageFile != null && productImageFile.Length > 0) || string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                ModelState.Remove(nameof(model.ImageUrl));
            }

            NormalizeHybridFields(model, digitalAssetFile);
            await ValidateProductRulesAsync(model, excludeProductId: null, productImageFile, digitalAssetFile);

            if (!ModelState.IsValid)
            {
                await PopulateCategorySelectListAsync(model.CategoryId);
                return View(model);
            }

            if (productImageFile != null && productImageFile.Length > 0)
            {
                model.ImageUrl = await SaveProductImageFileAsync(productImageFile, model.SKU);
            }

            if (model.ProductType == ProductType.DigitalDownload && digitalAssetFile != null && digitalAssetFile.Length > 0)
            {
                var uploadResult = await SaveDigitalAssetFileAsync(digitalAssetFile, model.SKU);
                model.DownloadFilePath = uploadResult.RelativePath;
                model.FileSizeMB = uploadResult.SizeMB;
                if (string.IsNullOrWhiteSpace(model.FileFormat))
                {
                    model.FileFormat = uploadResult.Format;
                }
            }

            var product = _mapper.Map<Product>(model);
            product.SKU = model.SKU.Trim().ToUpperInvariant();
            product.Slug = await EnsureUniqueSlugAsync(model.Slug, model.Name, excludeProductId: null);
            product.RequiresShipping = model.ProductType == ProductType.Physical;
            product.CreatedAt = DateTime.UtcNow;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Product \"{product.Name}\" ({product.SKU}) created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /AdminProducts/Edit/{id}
        [HttpGet]
        [CustomAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            var model = _mapper.Map<ProductUpdateDTO>(product);
            await PopulateCategorySelectListAsync(model.CategoryId);
            return View(model);
        }

        // POST: /AdminProducts/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Edit(
            int id,
            ProductUpdateDTO model,
            IFormFile? productImageFile,
            IFormFile? digitalAssetFile)
        {
            if (id != model.ProductId)
            {
                return BadRequest();
            }

            var existingProduct = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            // Preserve existing ImageUrl if no new image is uploaded and the text box was left blank
            if ((productImageFile == null || productImageFile.Length == 0) && string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                model.ImageUrl = existingProduct.ImageUrl;
                ModelState.Remove(nameof(model.ImageUrl));
            }
            else if (productImageFile != null && productImageFile.Length > 0)
            {
                ModelState.Remove(nameof(model.ImageUrl));
            }

            // Preserve existing DownloadFilePath if admin edits without uploading a replacement file
            if (model.ProductType == ProductType.DigitalDownload &&
                string.IsNullOrWhiteSpace(model.DownloadFilePath) &&
                (digitalAssetFile == null || digitalAssetFile.Length == 0))
            {
                model.DownloadFilePath = existingProduct.DownloadFilePath;
            }

            NormalizeHybridFields(model, digitalAssetFile);
            await ValidateProductRulesAsync(model, excludeProductId: id, productImageFile, digitalAssetFile);

            if (!ModelState.IsValid)
            {
                await PopulateCategorySelectListAsync(model.CategoryId);
                return View(model);
            }

            if (productImageFile != null && productImageFile.Length > 0)
            {
                model.ImageUrl = await SaveProductImageFileAsync(productImageFile, model.SKU);
            }

            if (model.ProductType == ProductType.DigitalDownload && digitalAssetFile != null && digitalAssetFile.Length > 0)
            {
                var uploadResult = await SaveDigitalAssetFileAsync(digitalAssetFile, model.SKU);
                model.DownloadFilePath = uploadResult.RelativePath;
                model.FileSizeMB = uploadResult.SizeMB;
                if (string.IsNullOrWhiteSpace(model.FileFormat))
                {
                    model.FileFormat = uploadResult.Format;
                }
            }

            _mapper.Map(model, existingProduct);
            existingProduct.SKU = model.SKU.Trim().ToUpperInvariant();
            existingProduct.Slug = await EnsureUniqueSlugAsync(model.Slug, model.Name, excludeProductId: id);
            existingProduct.RequiresShipping = model.ProductType == ProductType.Physical;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Product \"{existingProduct.Name}\" updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /AdminProducts/ToggleActive/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Admin", "Manager")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            product.IsActive = !product.IsActive;
            await _context.SaveChangesAsync();

            TempData["Success"] = product.IsActive
                ? $"Product \"{product.Name}\" is now Active on the storefront."
                : $"Product \"{product.Name}\" has been hidden (Inactive).";

            return RedirectToAction(nameof(Index), new { showInactive = true });
        }

        // POST: /AdminProducts/UpdateStock/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Admin", "Manager", "Staff")]
        public async Task<IActionResult> UpdateStock(int id, int stockQuantity, string? returnUrl = null)
        {
            if (stockQuantity < 0 || stockQuantity > 100000)
            {
                TempData["Error"] = "Stock quantity must be between 0 and 100,000 units.";
                return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                    ? LocalRedirect(returnUrl)
                    : RedirectToAction(nameof(Index));
            }

            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            if (product.ProductType != ProductType.Physical)
            {
                TempData["Error"] = $"\"{product.Name}\" is a digital product and does not use physical unit stock.";
                return RedirectToAction(nameof(Index));
            }

            int previousStock = product.StockQuantity ?? 0;
            product.StockQuantity = stockQuantity;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Updated stock for \"{product.Name}\" ({product.SKU}) from {previousStock} to {stockQuantity} unit(s).";

            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction(nameof(Index));
        }

        // POST: /AdminProducts/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(p => p.OrderItems)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            if (product.OrderItems.Count > 0)
            {
                product.IsActive = false;
                await _context.SaveChangesAsync();
                TempData["Error"] = $"\"{product.Name}\" is linked to existing orders, so it was deactivated instead of deleted.";
                return RedirectToAction(nameof(Index), new { showInactive = true });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Product \"{product.Name}\" permanently deleted.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /AdminProducts/Specs/{id}
        [HttpGet]
        public async Task<IActionResult> Specs(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Specs)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            var vm = new ProductSpecsEditViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.Name,
                SKU = product.SKU,
                Brand = product.Brand,
                CategoryName = product.Category?.Name ?? string.Empty,
                CategorySlug = product.Category?.Slug ?? string.Empty,
                ProductType = product.ProductType,
                Specs = product.Specs
                    .OrderBy(s => s.DisplayOrder)
                    .ThenBy(s => s.ProductSpecId)
                    .Select(s => new ProductSpecRowViewModel
                    {
                        ProductSpecId = s.ProductSpecId,
                        SpecKey = s.SpecKey,
                        SpecValue = s.SpecValue,
                        DisplayOrder = s.DisplayOrder
                    })
                    .ToList()
            };

            return View(vm);
        }

        // POST: /AdminProducts/Specs/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Specs(int id, ProductSpecsEditViewModel model)
        {
            if (id != model.ProductId)
            {
                return BadRequest();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Specs)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            model.Specs ??= new List<ProductSpecRowViewModel>();

            var validRows = new List<(string Key, string Value, int Order)>();
            for (int i = 0; i < model.Specs.Count; i++)
            {
                var row = model.Specs[i];
                var key = row.SpecKey?.Trim() ?? string.Empty;
                var val = row.SpecValue?.Trim() ?? string.Empty;

                if (string.IsNullOrEmpty(key) && string.IsNullOrEmpty(val))
                {
                    continue;
                }

                if (string.IsNullOrEmpty(key))
                {
                    ModelState.AddModelError($"Specs[{i}].SpecKey", $"Row #{i + 1}: Specification key is required when a value is entered.");
                }
                else if (key.Length > 100)
                {
                    ModelState.AddModelError($"Specs[{i}].SpecKey", $"Row #{i + 1}: Specification key cannot exceed 100 characters.");
                }

                if (string.IsNullOrEmpty(val))
                {
                    ModelState.AddModelError($"Specs[{i}].SpecValue", $"Row #{i + 1}: Specification value is required for \"{key}\".");
                }
                else if (val.Length > 250)
                {
                    ModelState.AddModelError($"Specs[{i}].SpecValue", $"Row #{i + 1}: Specification value cannot exceed 250 characters.");
                }

                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(val))
                {
                    int order = row.DisplayOrder > 0 ? row.DisplayOrder : i + 1;
                    validRows.Add((key, val, order));
                }
            }

            if (!ModelState.IsValid)
            {
                model.ProductName = product.Name;
                model.SKU = product.SKU;
                model.Brand = product.Brand;
                model.CategoryName = product.Category?.Name ?? string.Empty;
                model.CategorySlug = product.Category?.Slug ?? string.Empty;
                model.ProductType = product.ProductType;
                return View(model);
            }

            _context.ProductSpecs.RemoveRange(product.Specs);

            int displayOrder = 1;
            foreach (var item in validRows.OrderBy(r => r.Order))
            {
                _context.ProductSpecs.Add(new ProductSpec
                {
                    ProductId = product.ProductId,
                    SpecKey = item.Key,
                    SpecValue = item.Value,
                    DisplayOrder = displayOrder++
                });
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Saved {validRows.Count} technical specification(s) for \"{product.Name}\".";
            return RedirectToAction(nameof(Specs), new { id = product.ProductId });
        }

        private async Task PopulateCategorySelectListAsync(int? selectedCategoryId = null)
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .Include(c => c.ParentCategory)
                .Where(c => c.ParentCategoryId != null)
                .OrderBy(c => c.IsDigital)
                .ThenBy(c => c.ParentCategory!.DisplayOrder)
                .ThenBy(c => c.DisplayOrder)
                .Select(c => new
                {
                    c.CategoryId,
                    Label = $"{(c.IsDigital ? "[Digital]" : "[Physical]")} {c.ParentCategory!.Name} > {c.Name}"
                })
                .ToListAsync();

            ViewBag.CategoryList = new SelectList(categories, "CategoryId", "Label", selectedCategoryId);
        }

        private void NormalizeHybridFields(ProductCreateDTO model, IFormFile? digitalAssetFile)
        {
            if (string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                model.ImageUrl = "/images/placeholder-tech.svg";
            }

            if (model.ProductType == ProductType.Physical)
            {
                model.Platform = null;
                model.RegionLock = null;
                model.UsesKeyPool = false;
                model.DownloadFilePath = null;
                model.FileFormat = null;
                model.FileSizeMB = null;
                model.MaxDownloadCount = null;
            }
            else if (model.ProductType == ProductType.DigitalKey)
            {
                model.StockQuantity = null;
                model.WarrantyMonths = null;
                model.WeightGrams = null;
                model.FlatShippingFee = null;
                model.UsesKeyPool = true;
                model.DownloadFilePath = null;
                model.FileFormat = null;
                model.FileSizeMB = null;
                model.MaxDownloadCount = null;
            }
            else // ProductType.DigitalDownload
            {
                model.StockQuantity = null;
                model.WarrantyMonths = null;
                model.WeightGrams = null;
                model.FlatShippingFee = null;
                model.UsesKeyPool = false;

                if (string.IsNullOrWhiteSpace(model.RegionLock))
                {
                    model.RegionLock = "Global";
                }

                if (string.IsNullOrWhiteSpace(model.FileFormat) && digitalAssetFile != null && digitalAssetFile.Length > 0)
                {
                    model.FileFormat = Path.GetExtension(digitalAssetFile.FileName).TrimStart('.').ToUpperInvariant();
                }

                if (!model.MaxDownloadCount.HasValue || model.MaxDownloadCount.Value < 1)
                {
                    model.MaxDownloadCount = 5;
                }
            }
        }

        private async Task ValidateProductRulesAsync(
            ProductCreateDTO model,
            int? excludeProductId,
            IFormFile? productImageFile,
            IFormFile? digitalAssetFile)
        {
            var normalizedSku = model.SKU?.Trim().ToUpperInvariant() ?? string.Empty;

            if (!string.IsNullOrEmpty(normalizedSku))
            {
                bool skuExists = await _context.Products.AnyAsync(p =>
                    p.SKU.ToUpper() == normalizedSku &&
                    (!excludeProductId.HasValue || p.ProductId != excludeProductId.Value));

                if (skuExists)
                {
                    ModelState.AddModelError(nameof(model.SKU), $"SKU \"{normalizedSku}\" already exists. Please use a unique SKU.");
                }
            }

            if (model.DiscountPrice.HasValue && model.DiscountPrice.Value >= model.Price)
            {
                ModelState.AddModelError(nameof(model.DiscountPrice), "Discount price must be lower than the regular price.");
            }

            // Validate uploaded product image extension & size (max 5 MB)
            if (productImageFile != null && productImageFile.Length > 0)
            {
                var imgExt = Path.GetExtension(productImageFile.FileName).ToLowerInvariant();
                if (!AllowedImageExtensions.Contains(imgExt))
                {
                    ModelState.AddModelError(
                        nameof(model.ImageUrl),
                        $"Unsupported image format ({imgExt}). Allowed formats: {string.Join(", ", AllowedImageExtensions)}.");
                }

                const long maxImageBytes = 5L * 1024L * 1024L;
                if (productImageFile.Length > maxImageBytes)
                {
                    ModelState.AddModelError(nameof(model.ImageUrl), "Product photo cannot exceed 5 MB.");
                }
            }

            // Validate Category matches Physical vs Digital type
            var category = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.CategoryId == model.CategoryId);
            if (category == null)
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Please select a valid category.");
            }
            else
            {
                bool isDigitalProduct = model.ProductType != ProductType.Physical;
                if (category.IsDigital != isDigitalProduct)
                {
                    ModelState.AddModelError(
                        nameof(model.CategoryId),
                        isDigitalProduct
                            ? "Digital products must be assigned to a [Digital] category."
                            : "Physical products must be assigned to a [Physical] category.");
                }
            }

            // Validate uploaded digital asset extension & size
            if (model.ProductType == ProductType.DigitalDownload)
            {
                if (digitalAssetFile != null && digitalAssetFile.Length > 0)
                {
                    var ext = Path.GetExtension(digitalAssetFile.FileName).ToLowerInvariant();
                    if (!AllowedDigitalExtensions.Contains(ext))
                    {
                        ModelState.AddModelError(
                            nameof(model.DownloadFilePath),
                            $"Unsupported file type ({ext}). Allowed formats: {string.Join(", ", AllowedDigitalExtensions)}.");
                    }

                    const long maxBytes = 50L * 1024L * 1024L;
                    if (digitalAssetFile.Length > maxBytes)
                    {
                        ModelState.AddModelError(nameof(model.DownloadFilePath), "Uploaded digital asset cannot exceed 50 MB.");
                    }
                }
                else if (string.IsNullOrWhiteSpace(model.DownloadFilePath))
                {
                    ModelState.AddModelError(
                        nameof(model.DownloadFilePath),
                        "Upload a digital asset file or specify an existing relative file path under App_Data/DigitalAssets.");
                }
            }
        }

        private async Task<string> SaveProductImageFileAsync(IFormFile file, string sku)
        {
            var imagesFolder = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(imagesFolder);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var safeSku = Regex.Replace(sku.Trim().ToLowerInvariant(), @"[^a-z0-9\-]", "-");
            if (string.IsNullOrWhiteSpace(safeSku))
            {
                safeSku = "product";
            }

            var safeFileName = $"{safeSku}-{DateTime.UtcNow:yyyyMMddHHmmss}{ext}";
            var fullPath = Path.Combine(imagesFolder, safeFileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/images/products/{safeFileName}";
        }

        private async Task<(string RelativePath, decimal SizeMB, string Format)> SaveDigitalAssetFileAsync(IFormFile file, string sku)
        {
            var configuredPath = _configuration["DigitalAssets:StoragePath"] ?? "App_Data/DigitalAssets";
            var uploadsFolder = Path.Combine(_env.ContentRootPath, configuredPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var safeSku = Regex.Replace(sku.Trim().ToLowerInvariant(), @"[^a-z0-9\-]", "-");
            var safeFileName = $"{safeSku}-{DateTime.UtcNow:yyyyMMddHHmmss}{ext}";
            var fullPath = Path.Combine(uploadsFolder, safeFileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var sizeMb = Math.Max(0.01m, Math.Round((decimal)file.Length / (1024m * 1024m), 2));
            return ($"uploads/{safeFileName}", sizeMb, ext.TrimStart('.').ToUpperInvariant());
        }

        private async Task<string> EnsureUniqueSlugAsync(string? requestedSlug, string productName, int? excludeProductId)
        {
            var raw = string.IsNullOrWhiteSpace(requestedSlug) ? productName : requestedSlug;
            var baseSlug = Regex.Replace(raw.Trim().ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
            if (string.IsNullOrEmpty(baseSlug))
            {
                baseSlug = $"product-{Guid.NewGuid().ToString("N")[..6]}";
            }

            var candidate = baseSlug;
            int suffix = 2;

            while (await _context.Products.AnyAsync(p =>
                       p.Slug == candidate &&
                       (!excludeProductId.HasValue || p.ProductId != excludeProductId.Value)))
            {
                candidate = $"{baseSlug}-{suffix++}";
            }

            return candidate;
        }
    }
}