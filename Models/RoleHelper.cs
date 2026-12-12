using System.Security.Claims;
using TechVault.Enums;

namespace TechVault.Models
{
    public static class RoleHelper
    {
        public const string Customer = nameof(UserRole.Customer);
        public const string Staff = nameof(UserRole.Staff);
        public const string Manager = nameof(UserRole.Manager);
        public const string Admin = nameof(UserRole.Admin);

        public static bool IsOperationsTeam(ClaimsPrincipal user) =>
            user.IsInRole(Admin) || user.IsInRole(Manager) || user.IsInRole(Staff);

        public static bool IsManagerOrAdmin(ClaimsPrincipal user) =>
            user.IsInRole(Admin) || user.IsInRole(Manager);

        public static bool IsAdminOnly(ClaimsPrincipal user) =>
            user.IsInRole(Admin);

        public static string GetPrimaryRoleName(ClaimsPrincipal user)
        {
            if (user.IsInRole(Admin)) return Admin;
            if (user.IsInRole(Manager)) return Manager;
            if (user.IsInRole(Staff)) return Staff;
            return Customer;
        }
    }
}
