using System.ComponentModel.DataAnnotations;
using TechVault.Enums;
using TechVault.Validations;

namespace TechVault.DTOs
{
    public class ProductSpecDTO
    {
        public int ProductSpecId { get; set; }

        [Required(ErrorMessage = "Spec key is required")]
        [StringLength(100)]
        public string SpecKey { get; set; } = string.Empty;

        [Required(ErrorMessage = "Spec value is required")]
        [StringLength(250)]
        public string SpecValue { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }
    }

    public class ProductListDTO
    {
        public int ProductId { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal EffectivePrice => DiscountPrice ?? Price;
        public string ImageUrl { get; set; } = string.Empty;
        public ProductType ProductType { get; set; }
        public bool RequiresShipping { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategorySlug { get; set; } = string.Empty;
        public int? AvailableStock { get; set; }
        public int? WarrantyMonths { get; set; }
        public string? Platform { get; set; }
        public string? RegionLock { get; set; }
        public string? FileFormat { get; set; }
        public bool UsesKeyPool { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
    }

    public class ProductDetailDTO : ProductListDTO
    {
        public string Description { get; set; } = string.Empty;
        public int? WeightGrams { get; set; }
        public decimal? FlatShippingFee { get; set; }
        public string? DownloadFilePath { get; set; }
        public decimal? FileSizeMB { get; set; }
        public int? MaxDownloadCount { get; set; }
        public List<ProductSpecDTO> Specs { get; set; } = new();
    }

    public class ProductCreateDTO
    {
        [Required(ErrorMessage = "SKU is required")]
        [StringLength(50, MinimumLength = 3)]
        public string SKU { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(200, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [StringLength(220)]
        public string? Slug { get; set; }

        [Required(ErrorMessage = "Brand is required")]
        [StringLength(100)]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Short description is required")]
        [StringLength(300)]
        public string ShortDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(4000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(1, 10000000, ErrorMessage = "Price must be between BDT 1 and 10,000,000")]
        public decimal Price { get; set; }

        [Range(1, 10000000)]
        public decimal? DiscountPrice { get; set; }

        [StringLength(500)]
        public string ImageUrl { get; set; } = "/images/placeholder-tech.svg";

        [Required(ErrorMessage = "Please select a product type")]
        public ProductType ProductType { get; set; } = ProductType.Physical;

        [Required(ErrorMessage = "Please select a category")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a category")]
        public int CategoryId { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; }

        // Physical-Specific Fields
        [ConditionalRequired(nameof(ProductType), ProductType.Physical, ErrorMessage = "Stock quantity is required for physical items")]
        [Range(0, 100000)]
        public int? StockQuantity { get; set; }

        [ConditionalRequired(nameof(ProductType), ProductType.Physical, ErrorMessage = "Warranty months is required for physical items")]
        [Range(0, 120)]
        public int? WarrantyMonths { get; set; }

        [ConditionalRequired(nameof(ProductType), ProductType.Physical, ErrorMessage = "Weight (grams) is required for physical items")]
        [Range(1, 100000)]
        public int? WeightGrams { get; set; }

        [Range(0, 50000)]
        public decimal? FlatShippingFee { get; set; }

        // Digital-Specific Fields
        [ConditionalRequired(nameof(ProductType), ProductType.DigitalKey, ErrorMessage = "Platform is required for digital keys")]
        [StringLength(100)]
        public string? Platform { get; set; }

        [ConditionalRequired(nameof(ProductType), ProductType.DigitalKey, ErrorMessage = "Region lock is required for digital keys")]
        [StringLength(50)]
        public string? RegionLock { get; set; }

        public bool UsesKeyPool { get; set; }

        [StringLength(500)]
        public string? DownloadFilePath { get; set; }

        [ConditionalRequired(nameof(ProductType), ProductType.DigitalDownload, ErrorMessage = "File format (PDF/ZIP/STL) is required for downloadable assets")]
        [StringLength(30)]
        public string? FileFormat { get; set; }

        [Range(0.01, 50000)]
        public decimal? FileSizeMB { get; set; }

        [Range(1, 100)]
        public int? MaxDownloadCount { get; set; } = 5;

        public List<ProductSpecDTO> Specs { get; set; } = new();
    }

    public class ProductUpdateDTO : ProductCreateDTO
    {
        [Required]
        public int ProductId { get; set; }
    }
}