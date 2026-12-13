using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.DTOs;

namespace TechVault.ViewComponents
{
    public class CategoryNavViewComponent : ViewComponent
    {
        private readonly TechVaultDbContext _context;
        private readonly IMapper _mapper;

        public CategoryNavViewComponent(TechVaultDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync(bool isDigital)
        {
            var parentCategories = await _context.Categories
                .AsNoTracking()
                .Include(c => c.SubCategories)
                .Where(c => c.ParentCategoryId == null && c.IsDigital == isDigital)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            var categoryDtos = _mapper.Map<List<CategoryDTO>>(parentCategories);
            ViewBag.IsDigital = isDigital;

            return View(categoryDtos);
        }
    }
}