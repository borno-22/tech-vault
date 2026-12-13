using TechVault.Enums;

namespace TechVault.Models
{
    public class ProductSpecsEditViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CategorySlug { get; set; } = string.Empty;
        public ProductType ProductType { get; set; }

        public List<ProductSpecRowViewModel> Specs { get; set; } = new();
    }

    public class ProductSpecRowViewModel
    {
        public int ProductSpecId { get; set; }
        public string? SpecKey { get; set; }
        public string? SpecValue { get; set; }
        public int DisplayOrder { get; set; }
    }
}