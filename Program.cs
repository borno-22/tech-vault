using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.Mapping;
using TechVault.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

// EF Core SQL Server DbContext (Module 7)
var cs = builder.Configuration.GetConnectionString("TechVaultDbContext");
builder.Services.AddDbContext<TechVaultDbContext>(opt => opt.UseSqlServer(cs));

// AutoMapper (Module 9)
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Session (Module 8)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(45);
    options.Cookie.Name = "TechVault.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Cookie Authentication (Module 10)
builder.Services.AddAuthentication("TechVaultCookieAuth")
    .AddCookie("TechVaultCookieAuth", options =>
    {
        options.Cookie.Name = "TechVault.AuthCookie";
        options.Cookie.HttpOnly = true;
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Specific conventional route with :int constraint registered ABOVE default (Module 2 / Lab 2)
app.MapControllerRoute(
    name: "product-category-id",
    pattern: "products/{categorySlug}/{id:int}",
    defaults: new { controller = "Catalog", action = "Details" });

// Default conventional route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

await DigitalAssetInitializer.EnsureSampleAssetsAsync(app.Services);
await RoleAccountInitializer.EnsureDefaultTeamAccountsAsync(app.Services);

//app.Run();

app.Run();