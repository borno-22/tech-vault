using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechVault.Enums;

namespace TechVault.Data.Entities
{
    [Table("DigitalLicenseKey")]
    public class DigitalLicenseKey
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DigitalLicenseKeyId { get; set; }

        public int ProductId { get; set; }

        [Required]
        [StringLength(200)]
        public string LicenseKey { get; set; } = string.Empty;

        public LicenseKeyStatus Status { get; set; } = LicenseKeyStatus.Available;

        public int? OrderItemId { get; set; }
        public DateTime? AssignedAt { get; set; }
        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; } = null!;

        [ForeignKey(nameof(OrderItemId))]
        public virtual OrderItem? OrderItem { get; set; }
    }
}