using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.Data.Entities;
using TechVault.DTOs;
using TechVault.Enums;
using TechVault.Filters;
using TechVault.Models;

namespace TechVault.Controllers
{
    public class AccountController : Controller
    {
        private readonly TechVaultDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AccountController(
            TechVaultDbContext context,
            IMapper mapper,
            IWebHostEnvironment env,
            IConfiguration configuration)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
            _configuration = configuration;
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new RegisterDTO());
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDTO model)
        {
            var normalizedUsername = model.Username?.Trim() ?? string.Empty;
            var normalizedEmail = model.Email?.Trim() ?? string.Empty;

            // Manual ModelState check for duplicate username (Lab 3 Task 5)
            if (!string.IsNullOrEmpty(normalizedUsername))
            {
                bool usernameExists = await _context.Users
                    .AnyAsync(u => u.Username.ToLower() == normalizedUsername.ToLower());

                if (usernameExists)
                {
                    ModelState.AddModelError(nameof(model.Username), "This username is already taken.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Username = normalizedUsername,
                Email = normalizedEmail,
                Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim(),
                DateOfBirth = model.DateOfBirth,
                Role = UserRole.Customer,
                Country = "Bangladesh",
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await SignInUserAsync(user, rememberMe: false);
            TempData["Success"] = $"Welcome to TechVault, {user.FullName}! Your account is ready.";

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginDTO());
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDTO model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var identifier = model.UsernameOrEmail.Trim().ToLower();
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Username.ToLower() == identifier || u.Email.ToLower() == identifier);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid username/email or password.");
                return View(model);
            }

            var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
            if (verification == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Invalid username/email or password.");
                return View(model);
            }

            await SignInUserAsync(user, model.RememberMe);
            TempData["Success"] = $"Welcome back, {user.FullName}!";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("TechVaultCookieAuth");
            HttpContext.Session.Clear();

            TempData["Success"] = "You have been logged out securely.";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // GET: /Account/Wishlist
        [CustomAuthorize]
        [HttpGet]
        public async Task<IActionResult> Wishlist()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var wishlistProducts = await _context.WishlistItems
                .AsNoTracking()
                .Include(w => w.Product)
                    .ThenInclude(p => p.Category)
                .Include(w => w.Product)
                    .ThenInclude(p => p.LicenseKeys)
                .Where(w => w.UserId == userId.Value && w.Product.IsActive)
                .OrderByDescending(w => w.AddedAt)
                .Select(w => w.Product)
                .ToListAsync();

            var productDtos = _mapper.Map<List<ProductListDTO>>(wishlistProducts);
            return View(productDtos);
        }

        // POST: /Account/ToggleWishlist
        [CustomAuthorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleWishlist(int productId, string? returnUrl = null)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction(nameof(Login), new { returnUrl });
            }

            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive);

            if (product == null)
            {
                TempData["Error"] = "The requested product could not be found.";
                return RedirectToAction("Index", "Catalog");
            }

            var existing = await _context.WishlistItems.FindAsync(userId.Value, productId);

            if (existing != null)
            {
                _context.WishlistItems.Remove(existing);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Removed \"{product.Name}\" from your wishlist.";
            }
            else
            {
                _context.WishlistItems.Add(new WishlistItem
                {
                    UserId = userId.Value,
                    ProductId = productId,
                    AddedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Saved \"{product.Name}\" to your wishlist.";
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Wishlist));
        }

        // GET: /Account/Orders
        [CustomAuthorize]
        [HttpGet]
        public async Task<IActionResult> Orders()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.AssignedKeys)
                .Where(o => o.UserId == userId.Value)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var orderDtos = _mapper.Map<List<OrderDTO>>(orders);
            return View(orderDtos);
        }

        // GET: /Account/DigitalLibrary
        [CustomAuthorize]
        [HttpGet]
        public async Task<IActionResult> DigitalLibrary()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var digitalOrderItems = await _context.OrderItems
                .AsNoTracking()
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .Include(oi => oi.AssignedKeys)
                .Where(oi => oi.Order.UserId == userId.Value
                             && oi.Order.Status != OrderStatus.Cancelled
                             && oi.ProductTypeSnapshot != ProductType.Physical)
                .OrderByDescending(oi => oi.Order.OrderDate)
                .ThenByDescending(oi => oi.OrderItemId)
                .ToListAsync();

            var vm = new DigitalLibraryViewModel();

            foreach (var item in digitalOrderItems)
            {
                if (item.ProductTypeSnapshot == ProductType.DigitalKey)
                {
                    vm.LicenseKeys.Add(new DigitalKeyEntryViewModel
                    {
                        OrderId = item.OrderId,
                        OrderNumber = item.Order.OrderNumber,
                        OrderDate = item.Order.OrderDate,
                        OrderItemId = item.OrderItemId,
                        ProductId = item.ProductId,
                        ProductName = item.ProductNameSnapshot,
                        Platform = item.Product?.Platform,
                        RegionLock = item.Product?.RegionLock,
                        Keys = item.AssignedKeys.Select(k => k.LicenseKey).ToList()
                    });
                }
                else if (item.ProductTypeSnapshot == ProductType.DigitalDownload && !string.IsNullOrWhiteSpace(item.DownloadToken))
                {
                    vm.Downloads.Add(new DigitalDownloadEntryViewModel
                    {
                        OrderId = item.OrderId,
                        OrderNumber = item.Order.OrderNumber,
                        OrderDate = item.Order.OrderDate,
                        OrderItemId = item.OrderItemId,
                        ProductId = item.ProductId,
                        ProductName = item.ProductNameSnapshot,
                        FileFormat = item.Product?.FileFormat,
                        FileSizeMB = item.Product?.FileSizeMB,
                        DownloadToken = item.DownloadToken,
                        DownloadCountUsed = item.DownloadCountUsed,
                        MaxDownloadCount = item.Product?.MaxDownloadCount ?? 5
                    });
                }
            }

            return View(vm);
        }

        // GET: /Account/Download/{token}
        [CustomAuthorize]
        [HttpGet("Account/Download/{token}")]
        public async Task<IActionResult> Download(string token)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction(nameof(Login), new { returnUrl = $"/Account/Download/{token}" });
            }

            if (string.IsNullOrWhiteSpace(token))
            {
                return NotFound();
            }

            var orderItem = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .FirstOrDefaultAsync(oi => oi.DownloadToken == token);

            if (orderItem == null || orderItem.ProductTypeSnapshot != ProductType.DigitalDownload)
            {
                return NotFound();
            }

            // Enforce ownership (only the purchasing user or Admin can download)
            bool isAdmin = User.IsInRole("Admin") ||
                           string.Equals(HttpContext.Session.GetString("UserRole"), "Admin", StringComparison.OrdinalIgnoreCase);

            if (orderItem.Order.UserId != userId.Value && !isAdmin)
            {
                return RedirectToAction(nameof(AccessDenied));
            }

            if (orderItem.Order.Status == OrderStatus.Cancelled)
            {
                TempData["Error"] = "Downloads are disabled for cancelled orders.";
                return RedirectToAction(nameof(DigitalLibrary));
            }

            int maxDownloads = orderItem.Product?.MaxDownloadCount ?? 5;
            if (orderItem.DownloadCountUsed >= maxDownloads)
            {
                TempData["Error"] = $"Download limit reached ({orderItem.DownloadCountUsed}/{maxDownloads}) for \"{orderItem.ProductNameSnapshot}\".";
                return RedirectToAction(nameof(DigitalLibrary));
            }

            var relativeFilePath = orderItem.Product?.DownloadFilePath;
            if (string.IsNullOrWhiteSpace(relativeFilePath))
            {
                TempData["Error"] = "No digital file is currently linked to this product. Please contact support.";
                return RedirectToAction(nameof(DigitalLibrary));
            }

            var configuredStoragePath = _configuration["DigitalAssets:StoragePath"] ?? "App_Data/DigitalAssets";
            var storageRoot = Path.GetFullPath(Path.Combine(_env.ContentRootPath, configuredStoragePath));
            var cleanedRelative = relativeFilePath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.GetFullPath(Path.Combine(storageRoot, cleanedRelative));

            // Prevent path traversal outside App_Data/DigitalAssets
            if (!fullPath.StartsWith(storageRoot, StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction(nameof(AccessDenied));
            }

            if (!System.IO.File.Exists(fullPath))
            {
                TempData["Error"] = $"The digital asset file \"{Path.GetFileName(fullPath)}\" is not yet uploaded to App_Data/DigitalAssets.";
                return RedirectToAction(nameof(DigitalLibrary));
            }

            // Increment usage counter in SQL Server before streaming
            orderItem.DownloadCountUsed += 1;
            await _context.SaveChangesAsync();

            var extension = Path.GetExtension(fullPath).ToLowerInvariant();
            var contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".zip" => "application/zip",
                ".stl" => "model/stl",
                ".txt" => "text/plain",
                _ => "application/octet-stream"
            };

            return PhysicalFile(fullPath, contentType, Path.GetFileName(fullPath));
        }

        private int? GetCurrentUserId()
        {
            var sessionId = HttpContext.Session.GetInt32("UserId");
            if (sessionId.HasValue)
            {
                return sessionId.Value;
            }

            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(claimId, out int parsedId))
            {
                HttpContext.Session.SetInt32("UserId", parsedId);
                return parsedId;
            }

            return null;
        }

        private async Task SignInUserAsync(User user, bool rememberMe)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.GivenName, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role.ToString())
            };

            var identity = new ClaimsIdentity(claims, "TechVaultCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = rememberMe
                    ? DateTimeOffset.UtcNow.AddDays(14)
                    : DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync("TechVaultCookieAuth", principal, authProperties);

            // Store essential user state in Session (Module 8 & Module 10)
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserRole", user.Role.ToString());
            HttpContext.Session.SetString("UserFullName", user.FullName);
        }
    }
}