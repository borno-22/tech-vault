using Microsoft.EntityFrameworkCore;
using TechVault.Data.Entities;
using TechVault.Enums;

namespace TechVault.Data.Seed
{
    public static class TechVaultSeedData
    {
        private static readonly DateTime SeedTimestamp = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public static void Apply(ModelBuilder modelBuilder)
        {
            SeedCategories(modelBuilder);
            SeedUsers(modelBuilder);
            SeedCoupons(modelBuilder);
        }

        private static void SeedCategories(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                // === PHYSICAL TECH PARENT GROUPS ===
                new Category { CategoryId = 1, Name = "PC Components", Slug = "pc-components", Description = "Core desktop PC hardware components.", IsDigital = false, DisplayOrder = 1 },
                new Category { CategoryId = 2, Name = "Single-Board Computers & IoT", Slug = "sbc-iot", Description = "Raspberry Pi, microcontrollers, sensors, and maker kits.", IsDigital = false, DisplayOrder = 2 },
                new Category { CategoryId = 3, Name = "Peripherals & Accessories", Slug = "peripherals-accessories", Description = "Keyboards, mice, monitors, audio, and networking gear.", IsDigital = false, DisplayOrder = 3 },

                // === DIGITAL TECH PARENT GROUPS ===
                new Category { CategoryId = 4, Name = "Digital Game Keys & Gift Cards", Slug = "digital-game-keys", Description = "Instant activation keys, wallet codes, and DLCs.", IsDigital = true, DisplayOrder = 4 },
                new Category { CategoryId = 5, Name = "Software Licenses & OS Keys", Slug = "software-licenses", Description = "Operating systems, productivity suites, security, and IDE licenses.", IsDigital = true, DisplayOrder = 5 },
                new Category { CategoryId = 6, Name = "Downloadable Assets, Guides & Firmware", Slug = "downloadable-assets", Description = "E-Books, source code templates, firmware packages, and 3D print STL files.", IsDigital = true, DisplayOrder = 6 },

                // === PHYSICAL SUBCATEGORIES (13) ===
                new Category { CategoryId = 101, Name = "Processors (CPUs)", Slug = "cpus", IsDigital = false, ParentCategoryId = 1, DisplayOrder = 1 },
                new Category { CategoryId = 102, Name = "Motherboards", Slug = "motherboards", IsDigital = false, ParentCategoryId = 1, DisplayOrder = 2 },
                new Category { CategoryId = 103, Name = "Graphics Cards (GPUs)", Slug = "gpus", IsDigital = false, ParentCategoryId = 1, DisplayOrder = 3 },
                new Category { CategoryId = 104, Name = "Memory (RAM)", Slug = "ram", IsDigital = false, ParentCategoryId = 1, DisplayOrder = 4 },
                new Category { CategoryId = 105, Name = "Storage", Slug = "storage", IsDigital = false, ParentCategoryId = 1, DisplayOrder = 5 },
                new Category { CategoryId = 106, Name = "Power Supplies (PSUs) & Cooling", Slug = "psus-cooling", IsDigital = false, ParentCategoryId = 1, DisplayOrder = 6 },
                new Category { CategoryId = 107, Name = "PC Cases", Slug = "pc-cases", IsDigital = false, ParentCategoryId = 1, DisplayOrder = 7 },

                new Category { CategoryId = 108, Name = "Raspberry Pi & Boards", Slug = "raspberry-pi-boards", IsDigital = false, ParentCategoryId = 2, DisplayOrder = 1 },
                new Category { CategoryId = 109, Name = "Sensors & Modules", Slug = "sensors-modules", IsDigital = false, ParentCategoryId = 2, DisplayOrder = 2 },
                new Category { CategoryId = 110, Name = "SBC Accessories", Slug = "sbc-accessories", IsDigital = false, ParentCategoryId = 2, DisplayOrder = 3 },

                new Category { CategoryId = 111, Name = "Keyboards & Mice", Slug = "keyboards-mice", IsDigital = false, ParentCategoryId = 3, DisplayOrder = 1 },
                new Category { CategoryId = 112, Name = "Monitors & Audio", Slug = "monitors-audio", IsDigital = false, ParentCategoryId = 3, DisplayOrder = 2 },
                new Category { CategoryId = 113, Name = "Cables, Hubs & Networking", Slug = "cables-hubs-networking", IsDigital = false, ParentCategoryId = 3, DisplayOrder = 3 },

                // === DIGITAL SUBCATEGORIES (9) ===
                new Category { CategoryId = 201, Name = "PC Game Keys", Slug = "pc-game-keys", IsDigital = true, ParentCategoryId = 4, DisplayOrder = 1 },
                new Category { CategoryId = 202, Name = "Console & Wallet Codes", Slug = "console-wallet-codes", IsDigital = true, ParentCategoryId = 4, DisplayOrder = 2 },
                new Category { CategoryId = 203, Name = "In-Game Currency & DLCs", Slug = "in-game-currency-dlcs", IsDigital = true, ParentCategoryId = 4, DisplayOrder = 3 },

                new Category { CategoryId = 204, Name = "Operating Systems", Slug = "operating-systems", IsDigital = true, ParentCategoryId = 5, DisplayOrder = 1 },
                new Category { CategoryId = 205, Name = "Productivity & Security", Slug = "productivity-security", IsDigital = true, ParentCategoryId = 5, DisplayOrder = 2 },
                new Category { CategoryId = 206, Name = "Developer Tools & IDE Licenses", Slug = "developer-tools", IsDigital = true, ParentCategoryId = 5, DisplayOrder = 3 },

                new Category { CategoryId = 207, Name = "E-Books & Technical Guides", Slug = "ebooks-guides", IsDigital = true, ParentCategoryId = 6, DisplayOrder = 1 },
                new Category { CategoryId = 208, Name = "Source Code & Templates", Slug = "source-code-templates", IsDigital = true, ParentCategoryId = 6, DisplayOrder = 2 },
                new Category { CategoryId = 209, Name = "3D Print Files (.STL)", Slug = "3d-print-files", IsDigital = true, ParentCategoryId = 6, DisplayOrder = 3 }
            );
        }

        private static void SeedUsers(ModelBuilder modelBuilder)
        {
            // Seeded credentials:
            // Admin:    admin   / Admin@123
            // Customer: alexdev / Customer@123
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FullName = "TechVault Administrator",
                    Username = "admin",
                    Email = "admin@techvault.local",
                    PasswordHash = "AQAAAAIAAYagAAAAEBEiM0RVZneImQCqu8zd7v9xrvcYfxXA3hj1mPYymRA7IMXZxnboNzL31IlZPB+XtA==",
                    Phone = "+8801711000001",
                    DateOfBirth = new DateTime(1995, 5, 15, 0, 0, 0, DateTimeKind.Utc),
                    Role = UserRole.Admin,
                    DefaultShippingAddress = "House 12, Road 4, Banani",
                    City = "Dhaka",
                    PostalCode = "1213",
                    Country = "Bangladesh",
                    CreatedAt = SeedTimestamp
                },
                new User
                {
                    UserId = 2,
                    FullName = "Alex Rahman",
                    Username = "alexdev",
                    Email = "alex@techvault.local",
                    PasswordHash = "AQAAAAIAAYagAAAAEP/u3cy7qgCZiHdmVUQzIhFgxDyENvFujDCez6UGaVku6P4bkL0eC+4oaJk4ahMWYw==",
                    Phone = "+8801811000002",
                    DateOfBirth = new DateTime(2001, 8, 20, 0, 0, 0, DateTimeKind.Utc),
                    Role = UserRole.Customer,
                    DefaultShippingAddress = "Apt 5B, Kuratoli Road, Kuril",
                    City = "Dhaka",
                    PostalCode = "1229",
                    Country = "Bangladesh",
                    CreatedAt = SeedTimestamp
                }
            );
        }

        private static void SeedCoupons(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Coupon>().HasData(
                new Coupon
                {
                    CouponId = 1,
                    Code = "TECH10",
                    DiscountPercent = 10.00m,
                    MinOrderAmount = 3000m,
                    ExpiryDate = new DateTime(2028, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    IsActive = true,
                    UsageLimit = 500,
                    TimesUsed = 0
                },
                new Coupon
                {
                    CouponId = 2,
                    Code = "DIGITAL15",
                    DiscountPercent = 15.00m,
                    MinOrderAmount = 1000m,
                    ExpiryDate = new DateTime(2028, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    IsActive = true,
                    UsageLimit = 500,
                    TimesUsed = 0
                }
            );
        }
    }
}
