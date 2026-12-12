using TechVault.Enums;

namespace TechVault.DTOs
{
    public class OrderItemDTO
    {
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductNameSnapshot { get; set; } = string.Empty;
        public ProductType ProductTypeSnapshot { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public int? WarrantyMonthsSnapshot { get; set; }
        public FulfillmentStatus FulfillmentStatus { get; set; }
        public List<string> DeliveredLicenseKeys { get; set; } = new();
        public string? DownloadToken { get; set; }
        public int DownloadCountUsed { get; set; }
        public int? MaxDownloadCount { get; set; }
        public string? Platform { get; set; }
        public string? RegionLock { get; set; }
        public string? FileFormat { get; set; }
        public decimal? FileSizeMB { get; set; }
    }

    public class OrderDTO
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? CouponCodeApplied { get; set; }
        public bool ContainsPhysicalItems { get; set; }
        public bool ContainsDigitalItems { get; set; }
        public string? ShippingFullName { get; set; }
        public string? ShippingAddress { get; set; }
        public string? ShippingCity { get; set; }
        public string? ShippingPostalCode { get; set; }
        public string? ShippingPhone { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public List<OrderItemDTO> Items { get; set; } = new();
    }
}