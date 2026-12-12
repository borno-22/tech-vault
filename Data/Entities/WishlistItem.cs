using System.ComponentModel.DataAnnotations.Schema;

namespace TechVault.Data.Entities
{
    [Table("WishlistItem")]
    public class WishlistItem
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public DateTime AddedAt { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; } = null!;

        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; } = null!;
    }
}