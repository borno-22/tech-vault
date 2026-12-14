using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.Data.Entities;
using TechVault.Enums;
using TechVault.Filters;
using TechVault.Models;

namespace TechVault.Controllers
{
    [CustomAuthorize("Admin", "Manager")]
    public class AdminUsersController : Controller
    {
        private readonly TechVaultDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AdminUsersController(TechVaultDbContext context)
        {
            _context = context;
        }

        // GET: /AdminUsers
        [HttpGet]
        public async Task<IActionResult> Index(UserRole? role, string? keyword)
        {
            var vm = await BuildViewModelAsync(role, keyword, new CreateTeamUserDTO { Role = UserRole.Staff });
            return View(vm);
        }

        // POST: /AdminUsers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind(Prefix = "NewUser")] CreateTeamUserDTO model,
            UserRole? roleFilter,
            string? keyword)
        {
            bool isAdmin = RoleHelper.IsAdminOnly(User);

            // Managers may only create Customer or Staff accounts
            if (!isAdmin && (model.Role == UserRole.Admin || model.Role == UserRole.Manager))
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var normalizedUsername = model.Username?.Trim() ?? string.Empty;
            var normalizedEmail = model.Email?.Trim() ?? string.Empty;

            if (!string.IsNullOrEmpty(normalizedUsername))
            {
                bool usernameExists = await _context.Users.AnyAsync(u => u.Username.ToLower() == normalizedUsername.ToLower());
                if (usernameExists)
                {
                    ModelState.AddModelError("NewUser.Username", $"Username \"{normalizedUsername}\" is already taken.");
                }
            }

            if (!string.IsNullOrEmpty(normalizedEmail))
            {
                bool emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail.ToLower());
                if (emailExists)
                {
                    ModelState.AddModelError("NewUser.Email", $"Email \"{normalizedEmail}\" is already registered.");
                }
            }

            if (!ModelState.IsValid)
            {
                var vm = await BuildViewModelAsync(roleFilter, keyword, model);
                return View("Index", vm);
            }

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Username = normalizedUsername,
                Email = normalizedEmail,
                Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim(),
                DateOfBirth = new DateTime(1998, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Role = model.Role,
                Country = "Bangladesh",
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Created {model.Role} account for \"{user.FullName}\" ({user.Username}).";
            return RedirectToAction(nameof(Index), new { role = roleFilter, keyword });
        }

        // POST: /AdminUsers/ChangeRole/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(int id, UserRole newRole, UserRole? roleFilter, string? keyword)
        {
            var targetUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
            if (targetUser == null)
            {
                return NotFound();
            }

            bool isAdmin = RoleHelper.IsAdminOnly(User);
            int currentUserId = GetCurrentUserId();

            if (targetUser.UserId == currentUserId)
            {
                TempData["Error"] = "You cannot change the role of your own currently signed-in account.";
                return RedirectToAction(nameof(Index), new { role = roleFilter, keyword });
            }

            // Managers can only transition users between Customer and Staff
            if (!isAdmin)
            {
                bool targetIsPrivileged = targetUser.Role == UserRole.Admin || targetUser.Role == UserRole.Manager;
                bool desiredIsPrivileged = newRole == UserRole.Admin || newRole == UserRole.Manager;
                if (targetIsPrivileged || desiredIsPrivileged)
                {
                    return RedirectToAction("AccessDenied", "Account");
                }
            }

            if (targetUser.Role == UserRole.Admin && newRole != UserRole.Admin)
            {
                int adminCount = await _context.Users.CountAsync(u => u.Role == UserRole.Admin);
                if (adminCount <= 1)
                {
                    TempData["Error"] = "Cannot demote the last remaining Administrator account.";
                    return RedirectToAction(nameof(Index), new { role = roleFilter, keyword });
                }
            }

            var previousRole = targetUser.Role;
            targetUser.Role = newRole;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Updated role for \"{targetUser.Username}\" from {previousRole} to {newRole}.";
            return RedirectToAction(nameof(Index), new { role = roleFilter, keyword });
        }

        private async Task<AdminUsersViewModel> BuildViewModelAsync(
            UserRole? roleFilter,
            string? keyword,
            CreateTeamUserDTO newUser)
        {
            var allUsers = await _context.Users
                .AsNoTracking()
                .Include(u => u.Orders)
                .OrderByDescending(u => u.Role == UserRole.Admin)
                .ThenByDescending(u => u.Role == UserRole.Manager)
                .ThenByDescending(u => u.Role == UserRole.Staff)
                .ThenBy(u => u.UserId)
                .ToListAsync();

            var filtered = allUsers.AsEnumerable();
            if (roleFilter.HasValue)
            {
                filtered = filtered.Where(u => u.Role == roleFilter.Value);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var term = keyword.Trim();
                filtered = filtered.Where(u =>
                    u.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    u.Username.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            return new AdminUsersViewModel
            {
                RoleFilter = roleFilter,
                Keyword = keyword,
                IsAdmin = RoleHelper.IsAdminOnly(User),
                CurrentUserId = GetCurrentUserId(),
                CustomerCount = allUsers.Count(u => u.Role == UserRole.Customer),
                StaffCount = allUsers.Count(u => u.Role == UserRole.Staff),
                ManagerCount = allUsers.Count(u => u.Role == UserRole.Manager),
                AdminCount = allUsers.Count(u => u.Role == UserRole.Admin),
                NewUser = newUser,
                Users = filtered.Select(u => new AdminUserSummaryItem
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Username = u.Username,
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role,
                    OrderCount = u.Orders.Count,
                    CreatedAt = u.CreatedAt
                }).ToList()
            };
        }

        private int GetCurrentUserId()
        {
            var sessionId = HttpContext.Session.GetInt32("UserId");
            if (sessionId.HasValue) return sessionId.Value;

            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claimId, out int parsed) ? parsed : 0;
        }
    }
}
