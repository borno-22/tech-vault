using System.ComponentModel.DataAnnotations;

namespace TechVault.DTOs
{
    public class CategoryDTO
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsDigital { get; set; }
        public int? ParentCategoryId { get; set; }
        public string? ParentCategoryName { get; set; }
        public int DisplayOrder { get; set; }
        public List<CategoryDTO> SubCategories { get; set; } = new();

        public string DisplayName => string.IsNullOrEmpty(ParentCategoryName)
            ? Name
            : $"{ParentCategoryName} > {Name}";
    }

    public class CategoryCreateDTO
    {
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(120)]
        public string? Slug { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsDigital { get; set; }
        public int? ParentCategoryId { get; set; }

        [Range(0, 999)]
        public int DisplayOrder { get; set; }
    }

    public class CategoryUpdateDTO : CategoryCreateDTO
    {
        [Required]
        public int CategoryId { get; set; }
    }
}