using System.ComponentModel.DataAnnotations;
using TechVault.Validations;

namespace TechVault.DTOs
{
    public class CouponDTO
    {
        public int CouponId { get; set; }
        public string Code { get; set; } = string.Empty;
        public decimal DiscountPercent { get; set; }
        public decimal MinOrderAmount { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public int UsageLimit { get; set; }
        public int TimesUsed { get; set; }
    }

    public class CouponCreateDTO
    {
        [Required(ErrorMessage = "Coupon code is required")]
        [StringLength(40, MinimumLength = 3)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [Range(1, 90, ErrorMessage = "Discount must be between 1% and 90%")]
        public decimal DiscountPercent { get; set; }

        [Range(0, 10000000)]
        public decimal MinOrderAmount { get; set; }

        [Required]
        [FutureDate(ErrorMessage = "Coupon expiry date must be in the future")]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; } = DateTime.UtcNow.AddMonths(3);

        public bool IsActive { get; set; } = true;

        [Range(1, 100000)]
        public int UsageLimit { get; set; } = 100;
    }

    public class AdminDashboardDTO
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int PhysicalProductCount { get; set; }
        public int DigitalProductCount { get; set; }
        public int LowStockPhysicalCount { get; set; }
        public int LowKeyPoolProductCount { get; set; }
        public int PendingShipmentsCount { get; set; }
        public int CompletedDigitalOrdersCount { get; set; }
        public List<ProductListDTO> LowStockProducts { get; set; } = new();
        public List<OrderDTO> RecentOrders { get; set; } = new();
    }
}