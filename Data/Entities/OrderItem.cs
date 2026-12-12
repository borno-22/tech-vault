using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechVault.Enums;

namespace TechVault.Data.Entities
{
    [Table("OrderItem")]
    public class OrderItem
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }
        public int ProductId { get; set; }

        [Required]
        [StringLength(200)]
        public string ProductNameSnapshot { get; set; } = string.Empty;

        public ProductType ProductTypeSnapshot { get; set; }
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LineTotal { get; set; }

        public int? WarrantyMonthsSnapshot { get; set; }
        public FulfillmentStatus FulfillmentStatus { get; set; }

        [StringLength(100)]
        public string? DownloadToken { get; set; }

        public int DownloadCountUsed { get; set; }

        // Navigation properties
        [ForeignKey(nameof(OrderId))]
        public virtual Order Order { get; set; } = null!;

        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; } = null!;

        public virtual List<DigitalLicenseKey> AssignedKeys { get; set; } = new();
    }
}