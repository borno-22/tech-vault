using System.Text.RegularExpressions;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.Data.Entities;
using TechVault.DTOs;
using TechVault.Filters;

namespace TechVault.Controllers
{
    [CustomAuthorize("Admin", "Manager")]
    public class AdminCategoriesController : Controller
    {
        private readonly TechVaultDbContext _context;
        private readonly IMapper _mapper;

        public AdminCategoriesController(TechVaultDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: /AdminCategories
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var parents = await _context.Categories
                .AsNoTracking()
                .Include(c => c.SubCategories)
                .Where(c => c.ParentCategoryId == null)
                .OrderBy(c => c.IsDigital)
                .ThenBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();

            var productCounts = await _context.Products
                .AsNoTracking()
                .GroupBy(p => p.CategoryId)
                .Select(g => new { CategoryId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CategoryId, x => x.Count);

            ViewBag.ProductCounts = productCounts;
            var dtos = _mapper.Map<List<CategoryDTO>>(parents);
            return View(dtos);
        }

        // GET: /AdminCategories/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateParentCategoriesAsync();
            return View(new CategoryCreateDTO { DisplayOrder = 1 });
        }

        // POST: /AdminCategories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateDTO model)
        {
            await ValidateCategoryRulesAsync(model, excludeCategoryId: null);

            if (!ModelState.IsValid)
            {
                await PopulateParentCategoriesAsync(model.ParentCategoryId);
                return View(model);
            }

            var entity = _mapper.Map<Category>(model);
            entity.Name = model.Name.Trim();
            entity.Slug = NormalizeSlug(model.Slug, model.Name);
            entity.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

            _context.Categories.Add(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Category \"{entity.Name}\" created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /AdminCategories/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            var model = _mapper.Map<CategoryUpdateDTO>(category);
            await PopulateParentCategoriesAsync(model.ParentCategoryId, excludeCategoryId: id);
            return View(model);
        }

        // POST: /AdminCategories/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryUpdateDTO model)
        {
            if (id != model.CategoryId)
            {
                return BadRequest();
            }

            var existing = await _context.Categories
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (existing == null)
            {
                return NotFound();
            }

            if (model.ParentCategoryId.HasValue && existing.SubCategories.Count > 0)
            {
                ModelState.AddModelError(
                    nameof(model.ParentCategoryId),
                    "Cannot nest a parent group that already has subcategories.");
            }

            await ValidateCategoryRulesAsync(model, excludeCategoryId: id);

            if (!ModelState.IsValid)
            {
                await PopulateParentCategoriesAsync(model.ParentCategoryId, excludeCategoryId: id);
                return View(model);
            }

            existing.Name = model.Name.Trim();
            existing.Slug = NormalizeSlug(model.Slug, model.Name);
            existing.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
            existing.IsDigital = model.IsDigital;
            existing.ParentCategoryId = model.ParentCategoryId;
            existing.DisplayOrder = model.DisplayOrder;

            // Keep child subcategories aligned with parent Physical/Digital classification
            if (existing.SubCategories.Count > 0)
            {
                foreach (var sub in existing.SubCategories)
                {
                    sub.IsDigital = existing.IsDigital;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Category \"{existing.Name}\" updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /AdminCategories/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            if (category.SubCategories.Count > 0)
            {
                TempData["Error"] = $"Cannot delete \"{category.Name}\" because it has {category.SubCategories.Count} subcategory(ies).";
                return RedirectToAction(nameof(Index));
            }

            if (category.Products.Count > 0)
            {
                TempData["Error"] = $"Cannot delete \"{category.Name}\" because {category.Products.Count} product(s) are assigned to it.";
                return RedirectToAction(nameof(Index));
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Category \"{category.Name}\" deleted.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateParentCategoriesAsync(int? selectedParentId = null, int? excludeCategoryId = null)
        {
            var query = _context.Categories
                .AsNoTracking()
                .Where(c => c.ParentCategoryId == null);

            if (excludeCategoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId != excludeCategoryId.Value);
            }

            var parents = await query
                .OrderBy(c => c.IsDigital)
                .ThenBy(c => c.DisplayOrder)
                .Select(c => new
                {
                    c.CategoryId,
                    Label = $"{(c.IsDigital ? "[Digital]" : "[Physical]")} {c.Name}"
                })
                .ToListAsync();

            ViewBag.ParentCategoryList = new SelectList(parents, "CategoryId", "Label", selectedParentId);
        }

        private async Task ValidateCategoryRulesAsync(CategoryCreateDTO model, int? excludeCategoryId)
        {
            if (model.ParentCategoryId.HasValue)
            {
                if (excludeCategoryId.HasValue && model.ParentCategoryId.Value == excludeCategoryId.Value)
                {
                    ModelState.AddModelError(nameof(model.ParentCategoryId), "A category cannot be its own parent.");
                }
                else
                {
                    var parent = await _context.Categories
                        .AsNoTracking()
                        .FirstOrDefaultAsync(c => c.CategoryId == model.ParentCategoryId.Value && c.ParentCategoryId == null);

                    if (parent == null)
                    {
                        ModelState.AddModelError(nameof(model.ParentCategoryId), "Selected parent category is invalid.");
                    }
                    else
                    {
                        // Sync subcategory type to its parent group
                        model.IsDigital = parent.IsDigital;
                    }
                }
            }

            var slug = NormalizeSlug(model.Slug, model.Name);
            bool slugExists = await _context.Categories.AnyAsync(c =>
                c.Slug.ToLower() == slug.ToLower() &&
                (!excludeCategoryId.HasValue || c.CategoryId != excludeCategoryId.Value));

            if (slugExists)
            {
                ModelState.AddModelError(nameof(model.Slug), $"Slug \"{slug}\" is already in use. Please enter a unique slug.");
            }
        }

        private static string NormalizeSlug(string? requestedSlug, string name)
        {
            var raw = string.IsNullOrWhiteSpace(requestedSlug) ? name : requestedSlug;
            var slug = Regex.Replace(raw.Trim().ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
            return string.IsNullOrEmpty(slug) ? $"cat-{Guid.NewGuid().ToString("N")[..6]}" : slug;
        }
    }
}