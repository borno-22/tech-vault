using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechVault.Enums;

namespace TechVault.Data.Entities
{
    [Table("User")]
    public class User
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(25)]
        public string? Phone { get; set; }

        public DateTime DateOfBirth { get; set; }
        public UserRole Role { get; set; } = UserRole.Customer;

        [StringLength(300)]
        public string? DefaultShippingAddress { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(20)]
        public string? PostalCode { get; set; }

        [StringLength(100)]
        public string? Country { get; set; } = "Bangladesh";

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual List<Order> Orders { get; set; } = new();
        public virtual List<WishlistItem> WishlistItems { get; set; } = new();
    }
}