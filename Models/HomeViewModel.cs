using TechVault.DTOs;

namespace TechVault.Models
{
    public class HomeViewModel
    {
        public List<ProductListDTO> FeaturedPhysical { get; set; } = new();
        public List<ProductListDTO> FeaturedDigital { get; set; } = new();
        public List<ProductListDTO> TopRatedProducts { get; set; } = new();
        public List<ProductListDTO> FeaturedShowcase { get; set; } = new();
        public List<ProductListDTO> TrendingAll { get; set; } = new();
        public List<ProductListDTO> TrendingPhysical { get; set; } = new();
        public List<ProductListDTO> TrendingDigitalKeys { get; set; } = new();
        public List<ProductListDTO> TrendingDownloads { get; set; } = new();
        public List<ProductListDTO> RecentlyAdded { get; set; } = new();
        public List<string> TopBrands { get; set; } = new();
        public List<CategoryDTO> PhysicalGroups { get; set; } = new();
        public List<CategoryDTO> DigitalGroups { get; set; } = new();
        public int TotalPhysicalProducts { get; set; }
        public int TotalDigitalProducts { get; set; }
    }
}