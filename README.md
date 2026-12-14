# TechVault

TechVault is an ASP.NET Core 8 MVC hybrid e-commerce platform supporting both **physical PC hardware** (tracked unit stock, warranty coverage, weight-based shipping) and **digital goods** (license key pool assignment and protected downloadable packages) with a dual Light/Dark Gizmos-inspired storefront theme and 4-role RBAC operations console.

## Tech Stack

- **Framework**: ASP.NET Core 8 MVC (`net8.0`)
- **Database & ORM**: SQL Server + Entity Framework Core 8 (`Microsoft.EntityFrameworkCore.SqlServer`)
- **Object Mapping**: AutoMapper 13
- **Auth & State**: Cookie Authentication (`TechVaultCookieAuth`) + Session state (`TechVault.Session`) + `PasswordHasher<User>`
- **Frontend**: Razor Views, Bootstrap 5.1, Bootstrap Icons, custom CSS design tokens (`wwwroot/css/site.css`), and vanilla JS (`wwwroot/js/site.js`)

## Core Features

- **Dual-Theme Storefront**: Cookie-backed Light and Dark theme toggle (`TechVault.Theme`) across home, catalog, product details, cart, checkout, account, and admin pages.
- **Hybrid Catalog & Search**: Browse `/catalog`, `/hardware/{categorySlug?}`, `/digital/{categorySlug?}`, or `/search` with keyword search, category icon strip, brand/price/type filters, sorting, and pagination.
- **Hybrid Cart, Coupons & Checkout**:
  - Separate handling for physical hardware (stock checks, weight/flat shipping calculation) and digital items (zero shipping fee).
  - Promo coupon validation (`FutureDateAttribute`, minimum order subtotal, active state, usage limits).
  - Transactional order placement with automatic atomic license key allocation (`DigitalLicenseKey`), download token generation (`Account/Download/{token}`), and order receipts.
- **4-Role RBAC (`Customer`, `Staff`, `Manager`, `Admin`)**:
  - **Customer**: Storefront shopping, wishlist, order tracking, and Digital Vault (license keys & protected file downloads).
  - **Staff**: Operations dashboard (revenue hidden), order fulfillment progression, inline physical stock adjustments (`UpdateStock`), product spec editing, and read-only license key pool inspection.
  - **Manager**: Full store revenue KPIs, product/category/coupon creation & editing, bulk license key import/revoke/restore, order cancellations/refunds, and Staff/Customer onboarding.
  - **Admin**: Full access including permanent deletions and `Manager`/`Admin` role management via `/AdminUsers`.

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server instance (configured in `appsettings.Development.json` under `ConnectionStrings:TechVaultDbContext`)

### Run Locally

```powershell
dotnet restore
dotnet build
dotnet run
```

On startup:
- [DigitalAssetInitializer.cs](Data/Seed/DigitalAssetInitializer.cs) ensures sample digital download files exist under `App_Data/DigitalAssets`.
- [RoleAccountInitializer.cs](Data/Seed/RoleAccountInitializer.cs) ensures default `manager` and `staff` team accounts exist if missing.

### Seeded Accounts (Development)

| Role | Username | Password |
|---|---|---|
| Admin | `admin` | `Admin@123` |
| Manager | `manager` | `Manager@123` |
| Staff | `staff` | `Staff@123` |
| Customer | `alexdev` | `Customer@123` |

## Project Structure

- `Controllers/` — Public storefront (`Home`, `Catalog`, `Cart`, `Checkout`, `Account`) and role-protected operations (`AdminDashboard`, `AdminOrders`, `AdminProducts`, `AdminCategories`, `AdminCoupons`, `AdminDigitalKeys`, `AdminUsers`)
- `Data/` — `TechVaultDbContext`, EF Core entities, and initializers/seeders
- `DTOs/` & `Mapping/` — Data transfer objects and `MappingProfile`
- `Enums/` & `Models/` — Domain enums, ViewModels, `CartHelper`, and `RoleHelper`
- `Filters/` & `Validations/` — `CustomAuthorizeAttribute` and custom validation attributes (`ConditionalRequired`, `FutureDate`, `MinimumAge`, `UniqueEmail`)
- `Views/` & `wwwroot/` — Razor views, ViewComponents (`CartSummary`, `CategoryNav`), CSS, JS, and product SVG assets

## License

Licensed under the [MIT License](LICENSE).
