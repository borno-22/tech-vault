using System.ComponentModel.DataAnnotations;
using TechVault.Enums;
using TechVault.Validations;

namespace TechVault.DTOs
{
    public class SessionCartLine
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class CartItemDTO
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public ProductType ProductType { get; set; }
        public bool RequiresShipping { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
        public int? WeightGrams { get; set; }
        public int? WarrantyMonths { get; set; }
        public string? Platform { get; set; }
        public string? RegionLock { get; set; }
        public string? FileFormat { get; set; }
        public int? AvailableStock { get; set; }
    }

    public class CartSummaryDTO
    {
        public List<CartItemDTO> Items { get; set; } = new();
        public List<CartItemDTO> PhysicalItems => Items.Where(i => i.RequiresShipping).ToList();
        public List<CartItemDTO> DigitalItems => Items.Where(i => !i.RequiresShipping).ToList();
        public bool ContainsPhysicalItems => PhysicalItems.Count > 0;
        public bool ContainsDigitalItems => DigitalItems.Count > 0;
        public decimal SubTotal { get; set; }
        public decimal EstimatedShipping { get; set; }
        public decimal DiscountAmount { get; set; }
        public string? CouponCode { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public int TotalItemCount => Items.Sum(i => i.Quantity);
    }

    public class CheckoutDTO
    {
        public bool ContainsPhysicalItems { get; set; }

        [ConditionalRequired(nameof(ContainsPhysicalItems), true, ErrorMessage = "Recipient full name is required for physical delivery")]
        [StringLength(100)]
        public string? ShippingFullName { get; set; }

        [ConditionalRequired(nameof(ContainsPhysicalItems), true, ErrorMessage = "Shipping address is required for physical delivery")]
        [StringLength(300)]
        public string? ShippingAddress { get; set; }

        [ConditionalRequired(nameof(ContainsPhysicalItems), true, ErrorMessage = "City is required for physical delivery")]
        [StringLength(100)]
        public string? ShippingCity { get; set; }

        [ConditionalRequired(nameof(ContainsPhysicalItems), true, ErrorMessage = "Postal code is required for physical delivery")]
        [StringLength(20)]
        public string? ShippingPostalCode { get; set; }

        [ConditionalRequired(nameof(ContainsPhysicalItems), true, ErrorMessage = "Phone number is required for physical delivery")]
        [StringLength(25)]
        public string? ShippingPhone { get; set; }

        [Required(ErrorMessage = "Please select a payment method")]
        [StringLength(50)]
        public string PaymentMethod { get; set; } = "Card / bKash (Simulated)";

        [StringLength(40)]
        public string? CouponCode { get; set; }
    }
}