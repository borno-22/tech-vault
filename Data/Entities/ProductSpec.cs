using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechVault.Data.Entities
{
    [Table("ProductSpec")]
    public class ProductSpec
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductSpecId { get; set; }

        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string SpecKey { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string SpecValue { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; } = null!;
    }
}