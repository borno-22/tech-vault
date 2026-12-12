using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechVault.Enums;

namespace TechVault.Data.Entities
{
    [Table("Product")]
    public class Product
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Required]
        [StringLength(50)]
        public string SKU { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(220)]
        public string Slug { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Brand { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string ShortDescription { get; set; } = string.Empty;

        [Required]
        [StringLength(4000)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountPrice { get; set; }

        [StringLength(500)]
        public string ImageUrl { get; set; } = "/images/placeholder-tech.svg";

        public ProductType ProductType { get; set; }
        public bool RequiresShipping { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; }
        public DateTime CreatedAt { get; set; }

        // Foreign Key
        public int CategoryId { get; set; }

        // Physical-Specific Fields
        public int? StockQuantity { get; set; }
        public int? WarrantyMonths { get; set; }
        public int? WeightGrams { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? FlatShippingFee { get; set; }

        // Digital-Specific Fields
        [StringLength(100)]
        public string? Platform { get; set; }

        [StringLength(50)]
        public string? RegionLock { get; set; }

        public bool UsesKeyPool { get; set; }

        [StringLength(500)]
        public string? DownloadFilePath { get; set; }

        [StringLength(30)]
        public string? FileFormat { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? FileSizeMB { get; set; }

        public int? MaxDownloadCount { get; set; }

        // Navigation properties
        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; } = null!;

        public virtual List<ProductSpec> Specs { get; set; } = new();
        public virtual List<DigitalLicenseKey> LicenseKeys { get; set; } = new();

        public virtual List<OrderItem> OrderItems { get; set; } = new();
        public virtual List<WishlistItem> WishlistItems { get; set; } = new();
    }
}