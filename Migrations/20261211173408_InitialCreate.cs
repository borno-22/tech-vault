using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechVault.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDigital = table.Column<bool>(type: "bit", nullable: false),
                    ParentCategoryId = table.Column<int>(type: "int", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.CategoryId);
                    table.ForeignKey(
                        name: "FK_Category_Category_ParentCategoryId",
                        column: x => x.ParentCategoryId,
                        principalTable: "Category",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Coupon",
                columns: table => new
                {
                    CouponId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    MinOrderAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UsageLimit = table.Column<int>(type: "int", nullable: false),
                    TimesUsed = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coupon", x => x.CouponId);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    DefaultShippingAddress = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SKU = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(220)", maxLength: 220, nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductType = table.Column<int>(type: "int", nullable: false),
                    RequiresShipping = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: true),
                    WarrantyMonths = table.Column<int>(type: "int", nullable: true),
                    WeightGrams = table.Column<int>(type: "int", nullable: true),
                    FlatShippingFee = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Platform = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RegionLock = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UsesKeyPool = table.Column<bool>(type: "bit", nullable: false),
                    DownloadFilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FileFormat = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    FileSizeMB = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    MaxDownloadCount = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Product_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Order",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ShippingCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CouponCodeApplied = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ContainsPhysicalItems = table.Column<bool>(type: "bit", nullable: false),
                    ContainsDigitalItems = table.Column<bool>(type: "bit", nullable: false),
                    ShippingFullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ShippingAddress = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ShippingCity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ShippingPostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ShippingPhone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PaymentStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Order_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductSpec",
                columns: table => new
                {
                    ProductSpecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    SpecKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SpecValue = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSpec", x => x.ProductSpecId);
                    table.ForeignKey(
                        name: "FK_ProductSpec_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WishlistItem",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WishlistItem", x => new { x.UserId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_WishlistItem_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WishlistItem_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItem",
                columns: table => new
                {
                    OrderItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductNameSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProductTypeSnapshot = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WarrantyMonthsSnapshot = table.Column<int>(type: "int", nullable: true),
                    FulfillmentStatus = table.Column<int>(type: "int", nullable: false),
                    DownloadToken = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DownloadCountUsed = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItem", x => x.OrderItemId);
                    table.ForeignKey(
                        name: "FK_OrderItem_Order_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Order",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItem_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DigitalLicenseKey",
                columns: table => new
                {
                    DigitalLicenseKeyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    LicenseKey = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    OrderItemId = table.Column<int>(type: "int", nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DigitalLicenseKey", x => x.DigitalLicenseKeyId);
                    table.ForeignKey(
                        name: "FK_DigitalLicenseKey_OrderItem_OrderItemId",
                        column: x => x.OrderItemId,
                        principalTable: "OrderItem",
                        principalColumn: "OrderItemId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_DigitalLicenseKey_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "CategoryId", "Description", "DisplayOrder", "IsDigital", "Name", "ParentCategoryId", "Slug" },
                values: new object[,]
                {
                    { 1, "Core desktop PC hardware components.", 1, false, "PC Components", null, "pc-components" },
                    { 2, "Raspberry Pi, microcontrollers, sensors, and maker kits.", 2, false, "Single-Board Computers & IoT", null, "sbc-iot" },
                    { 3, "Keyboards, mice, monitors, audio, and networking gear.", 3, false, "Peripherals & Accessories", null, "peripherals-accessories" },
                    { 4, "Instant activation keys, wallet codes, and DLCs.", 4, true, "Digital Game Keys & Gift Cards", null, "digital-game-keys" },
                    { 5, "Operating systems, productivity suites, security, and IDE licenses.", 5, true, "Software Licenses & OS Keys", null, "software-licenses" },
                    { 6, "E-Books, source code templates, firmware packages, and 3D print STL files.", 6, true, "Downloadable Assets, Guides & Firmware", null, "downloadable-assets" }
                });

            migrationBuilder.InsertData(
                table: "Coupon",
                columns: new[] { "CouponId", "Code", "DiscountPercent", "ExpiryDate", "IsActive", "MinOrderAmount", "TimesUsed", "UsageLimit" },
                values: new object[,]
                {
                    { 1, "TECH10", 10.00m, new DateTime(2028, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, 3000m, 0, 500 },
                    { 2, "DIGITAL15", 15.00m, new DateTime(2028, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), true, 1000m, 0, 500 }
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "UserId", "City", "Country", "CreatedAt", "DateOfBirth", "DefaultShippingAddress", "Email", "FullName", "PasswordHash", "Phone", "PostalCode", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Dhaka", "Bangladesh", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1995, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), "House 12, Road 4, Banani", "admin@techvault.local", "TechVault Administrator", "AQAAAAIAAYagAAAAEBEiM0RVZneImQCqu8zd7v9xrvcYfxXA3hj1mPYymRA7IMXZxnboNzL31IlZPB+XtA==", "+8801711000001", "1213", 3, "admin" },
                    { 2, "Dhaka", "Bangladesh", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2001, 8, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Apt 5B, Kuratoli Road, Kuril", "alex@techvault.local", "Alex Rahman", "AQAAAAIAAYagAAAAEP/u3cy7qgCZiHdmVUQzIhFgxDyENvFujDCez6UGaVku6P4bkL0eC+4oaJk4ahMWYw==", "+8801811000002", "1229", 1, "alexdev" }
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "CategoryId", "Description", "DisplayOrder", "IsDigital", "Name", "ParentCategoryId", "Slug" },
                values: new object[,]
                {
                    { 101, null, 1, false, "Processors (CPUs)", 1, "cpus" },
                    { 102, null, 2, false, "Motherboards", 1, "motherboards" },
                    { 103, null, 3, false, "Graphics Cards (GPUs)", 1, "gpus" },
                    { 104, null, 4, false, "Memory (RAM)", 1, "ram" },
                    { 105, null, 5, false, "Storage", 1, "storage" },
                    { 106, null, 6, false, "Power Supplies (PSUs) & Cooling", 1, "psus-cooling" },
                    { 107, null, 7, false, "PC Cases", 1, "pc-cases" },
                    { 108, null, 1, false, "Raspberry Pi & Boards", 2, "raspberry-pi-boards" },
                    { 109, null, 2, false, "Sensors & Modules", 2, "sensors-modules" },
                    { 110, null, 3, false, "SBC Accessories", 2, "sbc-accessories" },
                    { 111, null, 1, false, "Keyboards & Mice", 3, "keyboards-mice" },
                    { 112, null, 2, false, "Monitors & Audio", 3, "monitors-audio" },
                    { 113, null, 3, false, "Cables, Hubs & Networking", 3, "cables-hubs-networking" },
                    { 201, null, 1, true, "PC Game Keys", 4, "pc-game-keys" },
                    { 202, null, 2, true, "Console & Wallet Codes", 4, "console-wallet-codes" },
                    { 203, null, 3, true, "In-Game Currency & DLCs", 4, "in-game-currency-dlcs" },
                    { 204, null, 1, true, "Operating Systems", 5, "operating-systems" },
                    { 205, null, 2, true, "Productivity & Security", 5, "productivity-security" },
                    { 206, null, 3, true, "Developer Tools & IDE Licenses", 5, "developer-tools" },
                    { 207, null, 1, true, "E-Books & Technical Guides", 6, "ebooks-guides" },
                    { 208, null, 2, true, "Source Code & Templates", 6, "source-code-templates" },
                    { 209, null, 3, true, "3D Print Files (.STL)", 6, "3d-print-files" }
                });

            migrationBuilder.InsertData(
                table: "Product",
                columns: new[] { "ProductId", "Brand", "CategoryId", "CreatedAt", "Description", "DiscountPrice", "DownloadFilePath", "FileFormat", "FileSizeMB", "FlatShippingFee", "ImageUrl", "IsActive", "IsFeatured", "MaxDownloadCount", "Name", "Platform", "Price", "ProductType", "RegionLock", "RequiresShipping", "SKU", "ShortDescription", "Slug", "StockQuantity", "UsesKeyPool", "WarrantyMonths", "WeightGrams" },
                values: new object[,]
                {
                    { 1, "AMD", 101, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Built on Zen 5 architecture with 96MB L3 cache, the Ryzen 7 9800X3D delivers flagship gaming framerates and unlocked overclocking.", 59900m, null, null, null, null, "/images/products/cpu-ryzen.svg", true, true, null, "AMD Ryzen 7 9800X3D Desktop Processor", null, 62500m, 1, null, true, "CPU-AMD-9800X3D", "8-Core, 16-Thread AM5 Gaming CPU with 2nd Gen 3D V-Cache.", "amd-ryzen-7-9800x3d", 14, false, 36, 420 },
                    { 2, "ASUS", 102, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "12+2 teamed power stages, three M.2 slots with heatsinks, Intel 2.5G Ethernet, and BIOS FlashBack for Ryzen AM5 builds.", null, null, null, null, null, "/images/products/mb-asus.svg", true, false, null, "ASUS ROG STRIX B650E-F Gaming WiFi Motherboard", null, 34500m, 1, null, true, "MB-ASUS-B650EF", "ATX AM5 Motherboard with PCIe 5.0, DDR5 support, and Wi-Fi 6E.", "asus-rog-strix-b650e-f-wifi", 9, false, 36, 1850 },
                    { 3, "ASUS TUF", 103, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Powered by Ada Lovelace architecture with DLSS 3.5 Frame Generation, triple axial-tech cooling fans, and 16GB high-speed VRAM.", 132500m, null, null, null, null, "/images/products/gpu-rtx.svg", true, true, null, "NVIDIA GeForce RTX 4080 SUPER 16GB GDDR6X", null, 138000m, 1, null, true, "GPU-NV-4080S", "16GB GDDR6X 4K Gaming & AI Workstation Graphics Card.", "nvidia-rtx-4080-super-16gb", 4, false, 36, 2100 },
                    { 4, "Corsair", 104, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hand-sorted tightly screened memory chips with solid aluminum heatspreaders for stable high-frequency DDR5 operation.", null, null, null, null, null, "/images/products/ram-ddr5.svg", true, false, null, "Corsair Vengeance 32GB (2x16GB) DDR5-6000 CL30", null, 14800m, 1, null, true, "RAM-COR-32D5", "Low-latency 6000MHz DDR5 desktop memory kit with EXPO/XMP.", "corsair-vengeance-32gb-ddr5-6000", 22, false, 60, 180 },
                    { 5, "Samsung", 105, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Engineered for heavy gaming, 4K video editing, and .NET/SQL build workloads with nickel-coated thermal controller.", 21900m, null, null, null, null, "/images/products/ssd-nvme.svg", true, true, null, "Samsung 990 PRO 2TB PCIe 4.0 NVMe M.2 SSD", null, 23500m, 1, null, true, "SSD-SAM-990P2T", "Ultra-fast 7450 MB/s read NVMe M.2 internal solid-state drive.", "samsung-990-pro-2tb-nvme", 18, false, 60, 95 },
                    { 6, "Corsair", 106, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "100% Japanese 105C capacitors and a 140mm magnetic levitation fan with Zero RPM mode for silent low-load operation.", null, null, null, null, null, "/images/products/psu-gold.svg", true, false, null, "Corsair RM850x 850W 80+ Gold Fully Modular PSU", null, 18500m, 1, null, true, "PSU-COR-RM850X", "ATX 3.1 850W 80+ Gold PSU with native 12V-2x6 GPU cable.", "corsair-rm850x-850w-gold", 11, false, 60, 2900 },
                    { 7, "Arctic", 106, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Thick 38mm radiator paired with three P12 PWM PST fans and an AM5 offset mounting bracket for maximum thermal transfer.", null, null, null, null, null, "/images/products/cooler-aio.svg", true, false, null, "Arctic Liquid Freezer III 360 AIO CPU Cooler", null, 14200m, 1, null, true, "CLR-ARC-LF3360", "360mm All-in-One Liquid Cooler with integrated VRM fan.", "arctic-liquid-freezer-iii-360", 7, false, 36, 1950 },
                    { 8, "Fractal Design", 107, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Supports ATX, Micro-ATX, and Mini-ITX motherboards, GPUs up to 355mm, and includes two 140mm Aspect PWM fans.", null, null, null, null, null, "/images/products/case-tower.svg", true, false, null, "Fractal Design North Charcoal Mid-Tower Case", null, 19800m, 1, null, true, "CASE-FRAC-NORTH", "Airflow Mid-Tower PC Chassis with real walnut front slats.", "fractal-design-north-mid-tower", 5, false, 24, 7800 },
                    { 9, "Raspberry Pi", 108, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Features dual 4K micro-HDMI outputs, 40-pin GPIO header, real-time clock, and RP1 southbridge for edge computing and homelabs.", 10800m, null, null, null, null, "/images/products/sbc-rpi5.svg", true, true, null, "Raspberry Pi 5 (8GB LPDDR4X RAM)", null, 11500m, 1, null, true, "SBC-RPI5-8GB", "Quad-Core 2.4GHz Cortex-A76 Single-Board Computer with PCIe.", "raspberry-pi-5-8gb", 16, false, 12, 120 },
                    { 10, "Espressif", 108, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ideal for MQTT smart-home telemetry, BLE beacons, and embedded C++/MicroPython projects.", null, null, null, null, null, "/images/products/sbc-esp32.svg", true, false, null, "ESP32-S3-DevKitC-1 Dual-Core Wi-Fi + BLE Board", null, 1250m, 1, null, true, "SBC-ESP32-S3", "Dual-Core Xtensa LX7 IoT Dev Board with 8MB Flash & USB-C.", "esp32-s3-devkitc-1", 45, false, 6, 60 },
                    { 11, "TechVault Maker", 109, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Pre-tested sensor suite compatible with Raspberry Pi GPIO, Arduino Uno/Mega, and ESP32 boards.", null, null, null, null, null, "/images/products/iot-sensors.svg", true, false, null, "DHT22 + HC-SR04 + 0.96\" OLED IoT Sensor Starter Pack", null, 1850m, 1, null, true, "IOT-SENS-KIT01", "Essential IoT bundle: Temp/Humidity, Ultrasonic, 2-Ch Relay & OLED.", "iot-sensor-starter-pack", 30, false, 6, 210 },
                    { 12, "Raspberry Pi", 110, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Delivers full 27W power budget for high-current USB peripherals while keeping Raspberry Pi 5 SoC temperatures low.", null, null, null, null, null, "/images/products/sbc-acc.svg", true, false, null, "Official Raspberry Pi 5 27W USB-C PSU + Active Cooler", null, 3200m, 1, null, true, "SBC-ACC-RPI5KIT", "Official 5.1V/5A USB-C PD Adapter + PWM Aluminum Heatsink Fan.", "rpi5-27w-psu-active-cooler", 19, false, 12, 280 },
                    { 13, "Keychron", 111, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Double-gasket design, PBT keycaps, Bluetooth 5.1 + USB-C wired connectivity, and full QMK/VIA programmability.", 20900m, null, null, null, null, "/images/products/per-kbd.svg", true, true, null, "Keychron Q1 Pro QMK/VIA Wireless Mechanical Keyboard", null, 22500m, 1, null, true, "PER-KEY-Q1PRO", "75% CNC Aluminum Hot-Swappable Mechanical Keyboard (Red Switches).", "keychron-q1-pro-mechanical", 8, false, 12, 1750 },
                    { 14, "Logitech G", 111, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "LIGHTFORCE hybrid optical-mechanical switches, zero-additive PTFE feet, and up to 95 hours of battery life.", null, null, null, null, null, "/images/products/per-mouse.svg", true, false, null, "Logitech G Pro X Superlight 2 Wireless Gaming Mouse", null, 17900m, 1, null, true, "PER-MOU-GPX2", "60g Esports Mouse with HERO 2 32K DPI Sensor & 4000Hz Polling.", "logitech-g-pro-x-superlight-2", 3, false, 24, 260 },
                    { 15, "LG", 112, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "True blacks, HDR10, HDMI 2.1 & DisplayPort 1.4, NVIDIA G-SYNC Compatible, and anti-glare low-reflection coating.", null, null, null, null, null, "/images/products/mon-oled.svg", true, false, null, "LG UltraGear 27\" QHD 240Hz OLED Gaming Monitor", null, 94500m, 1, null, true, "MON-LG-27OLED", "2560x1440 OLED Display, 240Hz Refresh Rate, 0.03ms GTG.", "lg-ultragear-27-240hz-oled", 3, false, 36, 7400 },
                    { 16, "TP-Link", 113, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "320MHz 6GHz channels, Multi-Link Operation (MLO), EasyMesh compatibility, and built-in HomeShield network security.", null, null, null, null, null, "/images/products/net-router.svg", true, false, null, "TP-Link Archer BE550 Wi-Fi 7 Tri-Band 2.5G Router", null, 28900m, 1, null, true, "NET-TPL-BE550", "BE9300 Tri-Band Wi-Fi 7 Router with 5x 2.5Gbps Ports.", "tp-link-archer-be550-wifi7", 6, false, 24, 1350 },
                    { 17, "CD PROJEKT RED", 201, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Instant digital delivery from our verified key pool. Redeem directly on Steam with zero shipping fees.", 4450m, null, null, null, null, "/images/products/dig-game.svg", true, true, null, "Cyberpunk 2077: Ultimate Edition (PC Steam Key)", "Steam", 5400m, 2, "Global", false, "DIG-GAME-CP77", "Base Game + Phantom Liberty Expansion — Global Steam Activation.", "cyberpunk-2077-ultimate-steam", null, true, null, null },
                    { 18, "Microsoft", 202, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Instant 25-character digital code delivered directly to your TechVault Digital Library upon checkout.", null, null, null, null, null, "/images/products/dig-xbox.svg", true, false, null, "Xbox Game Pass Ultimate — 3 Month Digital Code", "Xbox / PC", 4200m, 2, "Global", false, "DIG-WAL-XGP3M", "3 Months of PC + Console Game Pass, EA Play, and Cloud Gaming.", "xbox-game-pass-ultimate-3m", null, true, null, null },
                    { 19, "Bandai Namco", 203, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Explore the Land of Shadow with new bosses, weapons, and storylines. Requires base game on Steam.", null, null, null, null, null, "/images/products/dig-dlc.svg", true, false, null, "Elden Ring: Shadow of the Erdtree DLC (Steam Key)", "Steam", 4800m, 2, "Global", false, "DIG-DLC-ERSOTE", "Official Expansion DLC Key for Elden Ring on Steam.", "elden-ring-shadow-erdtree-dlc", null, true, null, null },
                    { 20, "Microsoft", 204, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Lifetime retail activation key transferable between builds. Delivered instantly with setup instructions.", 2400m, null, null, null, null, "/images/products/dig-win11.svg", true, true, null, "Windows 11 Pro Retail Activation Key (1 PC)", "Windows 11", 2850m, 2, "Global", false, "DIG-OS-WIN11P", "Genuine Retail 64-bit License with BitLocker, Hyper-V & RDP.", "windows-11-pro-retail-key", null, true, null, null },
                    { 21, "Microsoft", 205, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "No recurring subscription required. Compatible with Windows 11 and macOS.", null, null, null, null, null, "/images/products/dig-office.svg", true, false, null, "Microsoft Office 2024 Home & Business Digital Key", "Windows / macOS", 8900m, 2, "Global", false, "DIG-SW-OFF24", "One-time purchase: Word, Excel, PowerPoint, Outlook & OneNote.", "microsoft-office-2024-hb", null, true, null, null },
                    { 22, "JetBrains", 206, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Supercharge ASP.NET Core MVC, EF Core, and SQL Server 2022 productivity with instant JetBrains voucher activation.", null, null, null, null, null, "/images/products/dig-jetbrains.svg", true, false, null, "JetBrains Rider + DataGrip 1-Year Developer License", "Cross-Platform IDE", 16500m, 2, "Global", false, "DIG-DEV-JBALL", "12-Month Cross-Platform .NET IDE & SQL Server Database Suite.", "jetbrains-rider-datagrip-1yr", null, true, null, null },
                    { 23, "TechVault Press", 207, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Unlimited digital inventory. Instant secure download link (up to 5 downloads) with full architecture diagrams and SQL scripts.", 950m, "guides/dotnet8-architecture-guide.pdf", "PDF", 18.50m, null, "/images/products/dl-ebook.svg", true, true, 5, "Mastering .NET 8 ASP.NET Core MVC Architecture (PDF Guide)", "PDF / E-Book", 1200m, 3, "Global", false, "DL-EBOOK-NET8", "420-page practical manual covering EF Core 8, Razor Views & Auth.", "mastering-dotnet8-architecture-pdf", null, false, null, null },
                    { 24, "TechVault Maker", 208, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ready-to-flash ESP32-S3 source code for DHT22, relay control, OTA updates, and MQTT telemetry.", null, "firmware/esp32-smarthome-starter.zip", "ZIP", 24.00m, null, "/images/products/dl-zip.svg", true, false, 5, "ESP32 Smart Home MQTT Firmware & Dashboard Starter (.ZIP)", "PlatformIO / C++", 1500m, 3, "Global", false, "DL-FW-ESP32SH", "Complete PlatformIO C++ firmware + responsive Web dashboard.", "esp32-smarthome-mqtt-firmware-zip", null, false, null, null },
                    { 25, "TechVault 3D Lab", 209, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tested on PLA and PETG with 0.2mm layer height, snap-fit tolerances, Active Cooler clearance, and GPIO slot cutout.", null, "stl/rpi5-enclosure-pack.stl", "STL", 12.40m, null, "/images/products/dl-stl.svg", true, false, 10, "Custom Raspberry Pi 5 Vented Enclosure + Cable Combs (.STL Pack)", "3D Printer / CAD", 650m, 3, "Global", false, "DL-STL-RPI5BOX", "8 Print-ready .STL files for Raspberry Pi 5 cases & PC PSU combs.", "rpi5-enclosure-cable-combs-stl", null, false, null, null }
                });

            migrationBuilder.InsertData(
                table: "DigitalLicenseKey",
                columns: new[] { "DigitalLicenseKeyId", "AssignedAt", "CreatedAt", "LicenseKey", "OrderItemId", "ProductId", "Status" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "STEAM-CP77-ULTI-1701-9K71", null, 17, 1 },
                    { 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "STEAM-CP77-ULTI-1702-9K72", null, 17, 1 },
                    { 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "STEAM-CP77-ULTI-1703-9K73", null, 17, 1 },
                    { 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "STEAM-CP77-ULTI-1704-9K74", null, 17, 1 },
                    { 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "STEAM-CP77-ULTI-1705-9K75", null, 17, 1 },
                    { 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "XBOX-GPU3M-CODE-1801-9K71", null, 18, 1 },
                    { 7, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "XBOX-GPU3M-CODE-1802-9K72", null, 18, 1 },
                    { 8, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "XBOX-GPU3M-CODE-1803-9K73", null, 18, 1 },
                    { 9, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "XBOX-GPU3M-CODE-1804-9K74", null, 18, 1 },
                    { 10, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "XBOX-GPU3M-CODE-1805-9K75", null, 18, 1 },
                    { 11, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "STEAM-ELDR-SOTE-1901-9K71", null, 19, 1 },
                    { 12, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "STEAM-ELDR-SOTE-1902-9K72", null, 19, 1 },
                    { 13, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "STEAM-ELDR-SOTE-1903-9K73", null, 19, 1 },
                    { 14, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "STEAM-ELDR-SOTE-1904-9K74", null, 19, 1 },
                    { 15, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "STEAM-ELDR-SOTE-1905-9K75", null, 19, 1 },
                    { 16, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "WIN11-PROX-RETL-2001-9K71", null, 20, 1 },
                    { 17, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "WIN11-PROX-RETL-2002-9K72", null, 20, 1 },
                    { 18, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "WIN11-PROX-RETL-2003-9K73", null, 20, 1 },
                    { 19, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "WIN11-PROX-RETL-2004-9K74", null, 20, 1 },
                    { 20, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "WIN11-PROX-RETL-2005-9K75", null, 20, 1 },
                    { 21, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "MSOF-2024-HNBZ-2101-9K71", null, 21, 1 },
                    { 22, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "MSOF-2024-HNBZ-2102-9K72", null, 21, 1 },
                    { 23, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "MSOF-2024-HNBZ-2103-9K73", null, 21, 1 },
                    { 24, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "MSOF-2024-HNBZ-2104-9K74", null, 21, 1 },
                    { 25, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "MSOF-2024-HNBZ-2105-9K75", null, 21, 1 },
                    { 26, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "JTBR-RDRG-1YRV-2201-9K71", null, 22, 1 },
                    { 27, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "JTBR-RDRG-1YRV-2202-9K72", null, 22, 1 },
                    { 28, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "JTBR-RDRG-1YRV-2203-9K73", null, 22, 1 },
                    { 29, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "JTBR-RDRG-1YRV-2204-9K74", null, 22, 1 },
                    { 30, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "JTBR-RDRG-1YRV-2205-9K75", null, 22, 1 }
                });

            migrationBuilder.InsertData(
                table: "ProductSpec",
                columns: new[] { "ProductSpecId", "DisplayOrder", "ProductId", "SpecKey", "SpecValue" },
                values: new object[,]
                {
                    { 1, 1, 1, "Socket Type", "AM5" },
                    { 2, 2, 1, "Cores / Threads", "8C / 16T" },
                    { 3, 3, 1, "Base / Boost Clock", "4.7 GHz / 5.2 GHz" },
                    { 4, 4, 1, "TDP", "120W" },
                    { 5, 5, 1, "L3 Cache", "96MB 3D V-Cache" },
                    { 6, 1, 2, "Form Factor", "ATX" },
                    { 7, 2, 2, "Chipset", "AMD B650E" },
                    { 8, 3, 2, "CPU Socket", "AM5" },
                    { 9, 4, 2, "Memory Slots", "4x DDR5 (up to 192GB)" },
                    { 10, 5, 2, "M.2 Slots", "3x M.2 (1x PCIe 5.0)" },
                    { 11, 1, 3, "VRAM", "16GB GDDR6X" },
                    { 12, 2, 3, "Memory Bus", "256-bit" },
                    { 13, 3, 3, "Power Connector", "16-pin 12VHPWR" },
                    { 14, 4, 3, "Recommended PSU", "750W" },
                    { 15, 1, 4, "Capacity", "32GB (2x16GB)" },
                    { 16, 2, 4, "Type", "DDR5" },
                    { 17, 3, 4, "Speed", "6000 MHz" },
                    { 18, 4, 4, "CAS Latency", "CL30" },
                    { 19, 1, 5, "Capacity", "2TB" },
                    { 20, 2, 5, "Interface", "PCIe 4.0 x4 NVMe M.2 2280" },
                    { 21, 3, 5, "Sequential Read", "7450 MB/s" },
                    { 22, 4, 5, "Sequential Write", "6900 MB/s" },
                    { 23, 1, 6, "Wattage", "850W" },
                    { 24, 2, 6, "Efficiency Rating", "80+ Gold" },
                    { 25, 3, 6, "Modularity", "Fully Modular" },
                    { 26, 4, 6, "Fan Size", "140mm Zero RPM" },
                    { 27, 1, 7, "Cooler Type", "360mm AIO Liquid" },
                    { 28, 2, 7, "Included Fans", "3x 120mm PWM" },
                    { 29, 3, 7, "Socket Support", "AM5 / AM4 / LGA1700 / LGA1851" },
                    { 30, 1, 8, "Form Factor Support", "ATX / Micro-ATX / Mini-ITX" },
                    { 31, 2, 8, "Included Fans", "2x 140mm Aspect PWM" },
                    { 32, 3, 8, "Max GPU Length", "355mm" },
                    { 33, 1, 9, "SoC", "Broadcom BCM2712 Quad-Core 2.4GHz" },
                    { 34, 2, 9, "RAM", "8GB LPDDR4X-4267" },
                    { 35, 3, 9, "GPIO", "40-Pin Header" },
                    { 36, 4, 9, "PCIe", "1x PCIe 2.0 FFC" },
                    { 37, 1, 10, "MCU", "Dual-Core Xtensa LX7 240MHz" },
                    { 38, 2, 10, "Wireless", "Wi-Fi 802.11 b/g/n + BLE 5.0" },
                    { 39, 3, 10, "Flash / PSRAM", "8MB Flash / 2MB PSRAM" },
                    { 40, 1, 11, "Sensors Included", "DHT22 Temp/Humidity, HC-SR04 Ultrasonic" },
                    { 41, 2, 11, "Display", "0.96\" I2C OLED (128x64)" },
                    { 42, 3, 11, "Actuator", "2-Channel 5V Relay Module" },
                    { 43, 1, 12, "Power Output", "5.1V / 5A (27W USB-C PD)" },
                    { 44, 2, 12, "Cooling", "Anodized Aluminum Heatsink + PWM Blower" },
                    { 45, 3, 12, "Compatibility", "Raspberry Pi 5" },
                    { 46, 1, 13, "Switch Type", "Gateron Jupiter Red (Hot-Swap)" },
                    { 47, 2, 13, "Layout Size", "75% Compact TKL" },
                    { 48, 3, 13, "Connectivity", "Bluetooth 5.1 / USB-C Wired" },
                    { 49, 1, 14, "Max DPI", "32,000 DPI (HERO 2)" },
                    { 50, 2, 14, "Polling Rate", "4000 Hz Wireless" },
                    { 51, 3, 14, "Weight", "60g Ultra-Lightweight" },
                    { 52, 1, 15, "Resolution", "2560 x 1440 (QHD)" },
                    { 53, 2, 15, "Refresh Rate", "240Hz" },
                    { 54, 3, 15, "Panel Type", "OLED (0.03ms GTG)" },
                    { 55, 4, 15, "Ports", "2x HDMI 2.1, 1x DisplayPort 1.4" },
                    { 56, 1, 16, "Wi-Fi Standard", "Wi-Fi 7 (802.11be) Tri-Band" },
                    { 57, 2, 16, "Ethernet Ports", "5x 2.5Gbps" },
                    { 58, 3, 16, "Max Speed", "BE9300 (9.3 Gbps)" },
                    { 59, 1, 17, "Platform", "Steam" },
                    { 60, 2, 17, "Region Lock", "Global" },
                    { 61, 3, 17, "Delivery Method", "Instant License Key" },
                    { 62, 1, 18, "Platform", "Xbox & Windows PC" },
                    { 63, 2, 18, "Duration", "3 Months" },
                    { 64, 3, 18, "Region Lock", "Global" },
                    { 65, 1, 19, "Platform", "Steam" },
                    { 66, 2, 19, "Content Type", "Expansion DLC" },
                    { 67, 3, 19, "Region Lock", "Global" },
                    { 68, 1, 20, "OS Edition", "Windows 11 Pro (Retail)" },
                    { 69, 2, 20, "Activation", "1 PC Lifetime" },
                    { 70, 3, 20, "Region Lock", "Global" },
                    { 71, 1, 21, "Suite", "Office 2024 Home & Business" },
                    { 72, 2, 21, "Platform", "Windows 11 & macOS" },
                    { 73, 3, 21, "Region Lock", "Global" },
                    { 74, 1, 22, "Tools Included", "JetBrains Rider + DataGrip" },
                    { 75, 2, 22, "Duration", "1 Year Subscription Voucher" },
                    { 76, 3, 22, "Platform", "Windows / macOS / Linux" },
                    { 77, 1, 23, "File Format", "PDF (420 Pages)" },
                    { 78, 2, 23, "File Size", "18.5 MB" },
                    { 79, 3, 23, "Max Downloads", "5 Secure Downloads" },
                    { 80, 1, 24, "File Format", "ZIP Archive (C++ / PlatformIO)" },
                    { 81, 2, 24, "File Size", "24.0 MB" },
                    { 82, 3, 24, "Max Downloads", "5 Secure Downloads" },
                    { 83, 1, 25, "File Format", "STL Pack (8 3D Models)" },
                    { 84, 2, 25, "File Size", "12.4 MB" },
                    { 85, 3, 25, "Recommended Filament", "PLA / PETG (0.2mm layer)" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Category_ParentCategoryId",
                table: "Category",
                column: "ParentCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Category_Slug",
                table: "Category",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Coupon_Code",
                table: "Coupon",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DigitalLicenseKey_LicenseKey",
                table: "DigitalLicenseKey",
                column: "LicenseKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DigitalLicenseKey_OrderItemId",
                table: "DigitalLicenseKey",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_DigitalLicenseKey_ProductId",
                table: "DigitalLicenseKey",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Order_OrderNumber",
                table: "Order",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Order_UserId",
                table: "Order",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_OrderId",
                table: "OrderItem",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_ProductId",
                table: "OrderItem",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_CategoryId",
                table: "Product",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_SKU",
                table: "Product",
                column: "SKU",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_Slug",
                table: "Product",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductSpec_ProductId",
                table: "ProductSpec",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_Username",
                table: "User",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WishlistItem_ProductId",
                table: "WishlistItem",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Coupon");

            migrationBuilder.DropTable(
                name: "DigitalLicenseKey");

            migrationBuilder.DropTable(
                name: "ProductSpec");

            migrationBuilder.DropTable(
                name: "WishlistItem");

            migrationBuilder.DropTable(
                name: "OrderItem");

            migrationBuilder.DropTable(
                name: "Order");

            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Category");
        }
    }
}
