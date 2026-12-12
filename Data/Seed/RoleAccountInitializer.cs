using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechVault.Data.Entities;
using TechVault.Enums;

namespace TechVault.Data.Seed
{
    public static class RoleAccountInitializer
    {
        public static async Task EnsureDefaultTeamAccountsAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TechVaultDbContext>();
            var hasher = new PasswordHasher<User>();

            var defaults = new[]
            {
                new
                {
                    Username = "manager",
                    Email = "manager@techvault.local",
                    FullName = "Store Operations Manager",
                    Phone = "+8801711000003",
                    Role = UserRole.Manager,
                    PlainPassword = "Manager@123",
                    City = "Dhaka",
                    Address = "Suite 4B, TechVault HQ, Banani",
                    PostalCode = "1213"
                },
                new
                {
                    Username = "staff",
                    Email = "staff@techvault.local",
                    FullName = "Fulfillment Associate",
                    Phone = "+8801711000004",
                    Role = UserRole.Staff,
                    PlainPassword = "Staff@123",
                    City = "Dhaka",
                    Address = "Warehouse Bay 2, Tejgaon",
                    PostalCode = "1208"
                }
            };

            bool anyAdded = false;
            foreach (var acct in defaults)
            {
                bool exists = await context.Users.AnyAsync(u =>
                    u.Username.ToLower() == acct.Username ||
                    u.Email.ToLower() == acct.Email);

                if (exists)
                {
                    continue;
                }

                var user = new User
                {
                    FullName = acct.FullName,
                    Username = acct.Username,
                    Email = acct.Email,
                    Phone = acct.Phone,
                    DateOfBirth = new DateTime(1998, 3, 10, 0, 0, 0, DateTimeKind.Utc),
                    Role = acct.Role,
                    DefaultShippingAddress = acct.Address,
                    City = acct.City,
                    PostalCode = acct.PostalCode,
                    Country = "Bangladesh",
                    CreatedAt = DateTime.UtcNow
                };

                user.PasswordHash = hasher.HashPassword(user, acct.PlainPassword);
                context.Users.Add(user);
                anyAdded = true;
            }

            if (anyAdded)
            {
                await context.SaveChangesAsync();
            }
        }
    }
}
