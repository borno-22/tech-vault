using TechVault.DTOs;
using TechVault.Enums;

namespace TechVault.Models
{
    public class AdminDigitalKeysViewModel
    {
        public int? SelectedProductId { get; set; }
        public LicenseKeyStatus? SelectedStatus { get; set; }

        public int TotalKeysCount { get; set; }
        public int AvailableKeysCount { get; set; }
        public int SoldKeysCount { get; set; }
        public int RevokedKeysCount { get; set; }

        public List<KeyPoolProductSummary> ProductSummaries { get; set; } = new();
        public List<DigitalKeyDTO> Keys { get; set; } = new();
        public BulkKeyImportDTO BulkImport { get; set; } = new();
    }

    public class KeyPoolProductSummary
    {
        public int ProductId { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string? Platform { get; set; }
        public string? RegionLock { get; set; }
        public int AvailableCount { get; set; }
        public int SoldCount { get; set; }
        public int RevokedCount { get; set; }
    }
}