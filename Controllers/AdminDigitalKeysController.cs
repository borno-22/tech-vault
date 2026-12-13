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
    public class AdminDigitalKeysController : Controller
    {
        private readonly TechVaultDbContext _context;
        private readonly IMapper _mapper;

        public AdminDigitalKeysController(TechVaultDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: /AdminDigitalKeys
        [HttpGet]
        public async Task<IActionResult> Index(int? productId, LicenseKeyStatus? status)
        {
            var vm = await BuildViewModelAsync(productId, status, new BulkKeyImportDTO
            {
                ProductId = productId ?? 0
            });

            return View(vm);
        }

        // POST: /AdminDigitalKeys/BulkImport
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Admin", "Manager")]
        public async Task<IActionResult> BulkImport(
            [Bind(Prefix = "BulkImport")] BulkKeyImportDTO model,
            int? filterProductId,
            LicenseKeyStatus? filterStatus)
        {
            var targetProduct = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == model.ProductId && p.ProductType == ProductType.DigitalKey);

            if (targetProduct == null)
            {
                ModelState.AddModelError("BulkImport.ProductId", "Please select a valid Digital Key product.");
            }

            var parsedKeys = (model.KeysMultiline ?? string.Empty)
                .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(k => k.Trim())
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .ToList();

            if (parsedKeys.Count == 0)
            {
                ModelState.AddModelError("BulkImport.KeysMultiline", "Enter at least one non-empty license key (one per line).");
            }
            else if (parsedKeys.Any(k => k.Length < 5 || k.Length > 150))
            {
                ModelState.AddModelError("BulkImport.KeysMultiline", "Each license key must be between 5 and 150 characters long.");
            }

            if (!ModelState.IsValid)
            {
                var vm = await BuildViewModelAsync(filterProductId ?? (model.ProductId > 0 ? model.ProductId : null), filterStatus, model);
                return View("Index", vm);
            }

            // Deduplicate within submitted batch (case-insensitive)
            var uniqueBatch = new List<string>();
            var seenInBatch = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int batchDuplicateCount = 0;

            foreach (var key in parsedKeys)
            {
                if (seenInBatch.Add(key))
                {
                    uniqueBatch.Add(key);
                }
                else
                {
                    batchDuplicateCount++;
                }
            }

            // Check against existing keys in SQL Server (unique constraint on LicenseKey)
            var normalizedLookup = uniqueBatch.Select(k => k.ToUpperInvariant()).ToList();
            var existingKeys = await _context.DigitalLicenseKeys
                .AsNoTracking()
                .Where(k => normalizedLookup.Contains(k.LicenseKey.ToUpper()))
                .Select(k => k.LicenseKey)
                .ToListAsync();

            var existingSet = new HashSet<string>(existingKeys, StringComparer.OrdinalIgnoreCase);
            var keysToInsert = uniqueBatch.Where(k => !existingSet.Contains(k)).ToList();
            int dbDuplicateCount = uniqueBatch.Count - keysToInsert.Count;

            if (keysToInsert.Count == 0)
            {
                ModelState.AddModelError(
                    "BulkImport.KeysMultiline",
                    "All entered keys already exist in the database. No new keys were imported.");
                var vm = await BuildViewModelAsync(filterProductId ?? model.ProductId, filterStatus, model);
                return View("Index", vm);
            }

            var now = DateTime.UtcNow;
            var newEntities = keysToInsert.Select(key => new DigitalLicenseKey
            {
                ProductId = model.ProductId,
                LicenseKey = key,
                Status = LicenseKeyStatus.Available,
                CreatedAt = now
            }).ToList();

            _context.DigitalLicenseKeys.AddRange(newEntities);
            await _context.SaveChangesAsync();

            int totalSkipped = batchDuplicateCount + dbDuplicateCount;
            TempData["Success"] = totalSkipped > 0
                ? $"Imported {newEntities.Count} new license key(s) for \"{targetProduct!.Name}\". Skipped {totalSkipped} duplicate key(s)."
                : $"Successfully imported {newEntities.Count} new license key(s) for \"{targetProduct!.Name}\".";

            return RedirectToAction(nameof(Index), new { productId = model.ProductId });
        }

        // POST: /AdminDigitalKeys/Revoke/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Revoke(int id, int? productId, LicenseKeyStatus? status)
        {
            var key = await _context.DigitalLicenseKeys.FirstOrDefaultAsync(k => k.DigitalLicenseKeyId == id);
            if (key == null)
            {
                return NotFound();
            }

            if (key.Status == LicenseKeyStatus.Sold || key.OrderItemId.HasValue)
            {
                TempData["Error"] = "Sold keys assigned to customer orders cannot be revoked.";
                return RedirectToAction(nameof(Index), new { productId, status });
            }

            key.Status = LicenseKeyStatus.Revoked;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Unused license key has been revoked and removed from the active pool.";
            return RedirectToAction(nameof(Index), new { productId, status });
        }

        // POST: /AdminDigitalKeys/Restore/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Restore(int id, int? productId, LicenseKeyStatus? status)
        {
            var key = await _context.DigitalLicenseKeys.FirstOrDefaultAsync(k => k.DigitalLicenseKeyId == id);
            if (key == null)
            {
                return NotFound();
            }

            if (key.Status != LicenseKeyStatus.Revoked || key.OrderItemId.HasValue)
            {
                TempData["Error"] = "Only unassigned revoked keys can be restored to Available.";
                return RedirectToAction(nameof(Index), new { productId, status });
            }

            key.Status = LicenseKeyStatus.Available;
            await _context.SaveChangesAsync();

            TempData["Success"] = "License key restored to Available pool.";
            return RedirectToAction(nameof(Index), new { productId, status });
        }

        // POST: /AdminDigitalKeys/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Admin")]
        public async Task<IActionResult> Delete(int id, int? productId, LicenseKeyStatus? status)
        {
            var key = await _context.DigitalLicenseKeys.FirstOrDefaultAsync(k => k.DigitalLicenseKeyId == id);
            if (key == null)
            {
                return NotFound();
            }

            if (key.Status == LicenseKeyStatus.Sold || key.OrderItemId.HasValue)
            {
                TempData["Error"] = "Cannot delete a sold license key linked to a customer order.";
                return RedirectToAction(nameof(Index), new { productId, status });
            }

            _context.DigitalLicenseKeys.Remove(key);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Unused license key permanently deleted from pool.";
            return RedirectToAction(nameof(Index), new { productId, status });
        }

        private async Task<AdminDigitalKeysViewModel> BuildViewModelAsync(
            int? productId,
            LicenseKeyStatus? status,
            BulkKeyImportDTO bulkImport)
        {
            var keyProducts = await _context.Products
                .AsNoTracking()
                .Include(p => p.LicenseKeys)
                .Where(p => p.ProductType == ProductType.DigitalKey)
                .OrderBy(p => p.Name)
                .ToListAsync();

            var selectItems = keyProducts.Select(p => new
            {
                p.ProductId,
                Label = $"{p.Name} ({p.SKU}) — {p.LicenseKeys.Count(k => k.Status == LicenseKeyStatus.Available)} Available"
            }).ToList();

            ViewBag.FilterProductList = new SelectList(selectItems, "ProductId", "Label", productId);
            ViewBag.ImportProductList = new SelectList(selectItems, "ProductId", "Label", bulkImport.ProductId > 0 ? bulkImport.ProductId : productId);

            var productSummaries = keyProducts.Select(p => new KeyPoolProductSummary
            {
                ProductId = p.ProductId,
                SKU = p.SKU,
                ProductName = p.Name,
                Platform = p.Platform,
                RegionLock = p.RegionLock,
                AvailableCount = p.LicenseKeys.Count(k => k.Status == LicenseKeyStatus.Available),
                SoldCount = p.LicenseKeys.Count(k => k.Status == LicenseKeyStatus.Sold),
                RevokedCount = p.LicenseKeys.Count(k => k.Status == LicenseKeyStatus.Revoked)
            }).ToList();

            var query = _context.DigitalLicenseKeys
                .AsNoTracking()
                .Include(k => k.Product)
                .AsQueryable();

            if (productId.HasValue && productId.Value > 0)
            {
                query = query.Where(k => k.ProductId == productId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(k => k.Status == status.Value);
            }

            var keyEntities = await query
                .OrderBy(k => k.Status)
                .ThenByDescending(k => k.DigitalLicenseKeyId)
                .ToListAsync();

            return new AdminDigitalKeysViewModel
            {
                SelectedProductId = productId,
                SelectedStatus = status,
                TotalKeysCount = productSummaries.Sum(s => s.AvailableCount + s.SoldCount + s.RevokedCount),
                AvailableKeysCount = productSummaries.Sum(s => s.AvailableCount),
                SoldKeysCount = productSummaries.Sum(s => s.SoldCount),
                RevokedKeysCount = productSummaries.Sum(s => s.RevokedCount),
                ProductSummaries = productSummaries,
                Keys = _mapper.Map<List<DigitalKeyDTO>>(keyEntities),
                BulkImport = bulkImport
            };
        }
    }
}