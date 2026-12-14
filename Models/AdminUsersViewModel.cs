using System.ComponentModel.DataAnnotations;
using TechVault.Enums;

namespace TechVault.Models
{
    public class AdminUsersViewModel
    {
        public UserRole? RoleFilter { get; set; }
        public string? Keyword { get; set; }
        public bool IsAdmin { get; set; }
        public int CurrentUserId { get; set; }

        public int CustomerCount { get; set; }
        public int StaffCount { get; set; }
        public int ManagerCount { get; set; }
        public int AdminCount { get; set; }

        public List<AdminUserSummaryItem> Users { get; set; } = new();
        public CreateTeamUserDTO NewUser { get; set; } = new();
    }

    public class AdminUserSummaryItem
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public UserRole Role { get; set; }
        public int OrderCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateTeamUserDTO
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, MinimumLength = 3)]
        [RegularExpression(@"^[a-zA-Z0-9_.-]+$", ErrorMessage = "Username can only contain letters, numbers, underscores, dots, and hyphens")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Phone]
        [StringLength(25)]
        public string? Phone { get; set; }

        [Required]
        public UserRole Role { get; set; } = UserRole.Staff;
    }
}
