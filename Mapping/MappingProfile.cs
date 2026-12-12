using AutoMapper;
using TechVault.Data.Entities;
using TechVault.DTOs;
using TechVault.Enums;

namespace TechVault.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Category mappings
            CreateMap<Category, CategoryDTO>()
                .ForMember(dest => dest.ParentCategoryName,
                    opt => opt.MapFrom(src => src.ParentCategory != null ? src.ParentCategory.Name : null))
                .ForMember(dest => dest.SubCategories,
                    opt => opt.MapFrom(src => src.SubCategories.OrderBy(c => c.DisplayOrder).ToList()));

            CreateMap<CategoryCreateDTO, Category>();
            CreateMap<CategoryUpdateDTO, Category>();
            CreateMap<Category, CategoryUpdateDTO>();

            // ProductSpec mappings
            CreateMap<ProductSpec, ProductSpecDTO>().ReverseMap();

            // Product read mappings
            CreateMap<Product, ProductListDTO>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.CategorySlug,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Slug : string.Empty))
                .ForMember(dest => dest.AvailableStock,
                    opt => opt.MapFrom(src => ResolveAvailableStock(src)));

            CreateMap<Product, ProductDetailDTO>()
                .IncludeBase<Product, ProductListDTO>()
                .ForMember(dest => dest.Specs,
                    opt => opt.MapFrom(src => src.Specs.OrderBy(s => s.DisplayOrder).ToList()));

            // Product write mappings
            CreateMap<ProductCreateDTO, Product>()
                .ForMember(dest => dest.RequiresShipping,
                    opt => opt.MapFrom(src => src.ProductType == ProductType.Physical))
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.Specs, opt => opt.Ignore());

            CreateMap<ProductUpdateDTO, Product>()
                .ForMember(dest => dest.RequiresShipping,
                    opt => opt.MapFrom(src => src.ProductType == ProductType.Physical))
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Specs, opt => opt.Ignore())
                .ForMember(dest => dest.LicenseKeys, opt => opt.Ignore());

            CreateMap<Product, ProductUpdateDTO>();

            // DigitalLicenseKey mappings (masked for admin list)
            CreateMap<DigitalLicenseKey, DigitalKeyDTO>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : string.Empty))
                .ForMember(dest => dest.MaskedKey,
                    opt => opt.MapFrom(src => MaskLicenseKey(src.LicenseKey)));

            // User mappings (never exposes PasswordHash)
            CreateMap<User, UserProfileDTO>();

            // Order & OrderItem mappings
            CreateMap<Order, OrderDTO>()
                .ForMember(dest => dest.CustomerName,
                    opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.CustomerEmail,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Email : string.Empty))
                .ForMember(dest => dest.Items,
                    opt => opt.MapFrom(src => src.OrderItems));

            CreateMap<OrderItem, OrderItemDTO>()
                .ForMember(dest => dest.DeliveredLicenseKeys,
                    opt => opt.MapFrom(src => src.AssignedKeys.Select(k => k.LicenseKey).ToList()))
                .ForMember(dest => dest.MaxDownloadCount,
                    opt => opt.MapFrom(src => src.Product != null ? src.Product.MaxDownloadCount : null))
                .ForMember(dest => dest.Platform,
                    opt => opt.MapFrom(src => src.Product != null ? src.Product.Platform : null))
                .ForMember(dest => dest.RegionLock,
                    opt => opt.MapFrom(src => src.Product != null ? src.Product.RegionLock : null))
                .ForMember(dest => dest.FileFormat,
                    opt => opt.MapFrom(src => src.Product != null ? src.Product.FileFormat : null))
                .ForMember(dest => dest.FileSizeMB,
                    opt => opt.MapFrom(src => src.Product != null ? src.Product.FileSizeMB : null));

            // Coupon mappings
            CreateMap<Coupon, CouponDTO>();
            CreateMap<CouponCreateDTO, Coupon>()
                .ForMember(dest => dest.Code,
                    opt => opt.MapFrom(src => src.Code.Trim().ToUpperInvariant()));
        }

        private static int? ResolveAvailableStock(Product product)
        {
            if (product.ProductType == ProductType.Physical)
            {
                return product.StockQuantity ?? 0;
            }

            if (product.ProductType == ProductType.DigitalKey && product.UsesKeyPool)
            {
                return product.LicenseKeys.Count(k => k.Status == LicenseKeyStatus.Available);
            }

            return null; // Unlimited digital download
        }

        private static string MaskLicenseKey(string rawKey)
        {
            if (string.IsNullOrEmpty(rawKey) || rawKey.Length <= 4)
            {
                return "****";
            }

            return $"****-****-{rawKey[^4..]}";
        }
    }
}