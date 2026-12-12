using System.ComponentModel.DataAnnotations;
using TechVault.Enums;

namespace TechVault.DTOs
{
    public class DigitalKeyDTO
    {
        public int DigitalLicenseKeyId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string MaskedKey { get; set; } = string.Empty;
        public LicenseKeyStatus Status { get; set; }
        public int? OrderItemId { get; set; }
        public DateTime? AssignedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BulkKeyImportDTO
    {
        [Required(ErrorMessage = "Please select a digital key product")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid product")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Enter at least one license key (one per line)")]
        public string KeysMultiline { get; set; } = string.Empty;
    }
}