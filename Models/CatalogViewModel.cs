using TechVault.DTOs;
using TechVault.Enums;

namespace TechVault.Models
{
    public class CatalogViewModel
    {
        public string PageTitle { get; set; } = "All Products";
        public string? PageSubtitle { get; set; }

        /// <summary>
        /// "all", "hardware", "digital", or "search"
        /// </summary>
        public string SectionMode { get; set; } = "all";

        // Active filter values
        public string? CategorySlug { get; set; }
        public ProductType? ProductTypeFilter { get; set; }
        public string? Brand { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Keyword { get; set; }
        public string SortBy { get; set; } = "featured";

        // Paging
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 9;
        public int TotalCount { get; set; }
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;

        // Data collections
        public List<ProductListDTO> Products { get; set; } = new();
        public List<CategoryDTO> CategoryGroups { get; set; } = new();
        public List<string> AvailableBrands { get; set; } = new();
    }
}