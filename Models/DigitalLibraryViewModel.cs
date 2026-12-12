namespace TechVault.Models
{
    public class DigitalLibraryViewModel
    {
        public List<DigitalKeyEntryViewModel> LicenseKeys { get; set; } = new();
        public List<DigitalDownloadEntryViewModel> Downloads { get; set; } = new();
    }

    public class DigitalKeyEntryViewModel
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Platform { get; set; }
        public string? RegionLock { get; set; }
        public List<string> Keys { get; set; } = new();
    }

    public class DigitalDownloadEntryViewModel
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? FileFormat { get; set; }
        public decimal? FileSizeMB { get; set; }
        public string DownloadToken { get; set; } = string.Empty;
        public int DownloadCountUsed { get; set; }
        public int MaxDownloadCount { get; set; } = 5;
        public int RemainingDownloads => Math.Max(0, MaxDownloadCount - DownloadCountUsed);
    }
}