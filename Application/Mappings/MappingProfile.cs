using Application.DTOs.Advertisement;
using Application.DTOs.Product;
using Application.DTOs.Category;
using Application.DTOs.Cart;
using Application.DTOs.Order;
using Application.DTOs.Review;
using Application.DTOs.Payment;
using Application.DTOs.UserAndAuth;
using Application.DTOs.Brand;
using Application.DTOs.FAQ;
using Application.DTOs.FavoriteProduct;
using Application.DTOs.FlashSale;
using Application.DTOs.Footer;
using Application.DTOs.Menu;
using Application.DTOs.OfferCode;
using Application.DTOs.ProductQuestionAndAnswer;
using Application.DTOs.ReturnRequest;
using Application.DTOs.ReviewReport;
using AutoMapper;
using Domain.Entities;
using Domain.Entities.Menu;

namespace Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Product
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.CategoryName : null))
                .ForMember(dest => dest.BrandName,
                    opt => opt.MapFrom(src => src.Brand != null ? src.Brand.BrandName : null));

            CreateMap<CreateProductDto, Product>()
                .ForMember(dest => dest.Images,
                 opt => opt.Ignore())
                .ForMember(dest => dest.ProductTags, opt => opt.Ignore());
            
            CreateMap<UpdateProductDto, Product>()
                .ForMember(dest => dest.ProductTags, opt => opt.Ignore());
            
            //Product Attribute
            CreateMap<ProductAttribute, ProductAttributeDto>();
            CreateMap<ProductAttributeValue, ProductAttributeValueDto>();

            //Product Variant
            CreateMap<ProductVariant, ProductVariantDto>();

            //ProductImage
            CreateMap<ProductImage, ProductImageDto>();
            CreateMap<ProductImage, ProductImageUploadDto>();
            
            //ProductSpecification
            CreateMap<ProductSpecification, ProductSpecificationDto>();
            
            //ProductTag
            CreateMap<ProductTag, ProductTagDto>();
            CreateMap<CreateProductTagDto, ProductTag>();

            // Brand
            CreateMap<Brand, BrandDto>();
            CreateMap<CreateBrandDto, Brand>();
            CreateMap<UpdateBrandDto, Brand>();
            
            //BrandGroup
            CreateMap<BrandGroup, BrandGroupDto>();
            CreateMap<CreateBrandGroupDto, BrandGroup>();

            // Category
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

            // User
            CreateMap<User, UserDto>();
            
            //User's Address
            CreateMap<UserAddress, UserAddressDto>();
            CreateMap<CreateUserAddressDto, UserAddress>();
            CreateMap<UpdateUserAddressDto, UserAddress>();
            
            // Review
            CreateMap<Review, ReviewDto>()
                .ForMember(
                    dest => dest.ReviewerName,
                    opt => opt.MapFrom(src =>
                        $"{src.User.FirstName} {src.User.LastName}".Trim())
                );
            
            //ReviewReport
            CreateMap<ReviewReport, ReviewReportDto>()
                .ForMember(
                    dest => dest.ReporterName,
                    opt => opt.MapFrom(src =>
                        $"{src.ReporterUser.FirstName} {src.ReporterUser.LastName}".Trim())
                );
            //Cart Item
            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.ProductVariantId,
                    opt => opt.MapFrom(src => src.ProductVariantId))
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.ProductName))
                .ForMember(dest => dest.UnitPrice,
                    opt => opt.MapFrom(src =>
                        src.ProductVariant != null
                            ? src.ProductVariant.SalePrice
                            : src.Product.SalePrice))
                .ForMember(dest => dest.LineTotal,
                    opt => opt.MapFrom(src =>
                        (src.ProductVariant != null
                            ? src.ProductVariant.SalePrice
                            : src.Product.SalePrice) * src.Quantity))
                .ForMember(dest => dest.ProductImageUrl,
                    opt => opt.MapFrom(src =>
                        src.Product.Images
                            .Where(i => i.IsMain)
                            .Select(i => i.ImageUrl)
                            .FirstOrDefault()));
            //Cart 
            CreateMap<Cart, CartDto>()
                .ForMember(dest => dest.TotalItems,
                    opt => opt.MapFrom(src =>
                        src.Items.Sum(i => i.Quantity)))
                .ForMember(dest => dest.TotalPrice,
                    opt => opt.MapFrom(src =>
                        src.Items.Sum(i =>
                            i.Quantity *
                            (i.ProductVariant != null
                                ? i.ProductVariant.SalePrice
                                : i.Product.SalePrice))));
            
            //Order Item
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.LineTotal,
                    opt => opt.MapFrom(src => src.UnitPrice * src.Quantity));
            
            //Order
            CreateMap<Order, OrderDto>();
            
            //Payment
            CreateMap<Payment, PaymentDto>();
            
            //OfferCode
            CreateMap<OfferCode, OfferCodeDto>();
            CreateMap<CreateOfferCodeDto, OfferCode>();
            CreateMap<UpdateOfferCodeDto, OfferCode>();
            
            //FlashSale
            CreateMap<CreateFlashSaleDto, FlashSale>();
            CreateMap<FlashSale, FlashSaleDto>();
            CreateMap<UpdateFlashSaleDto, FlashSale>();
            CreateMap<FlashSaleItem, FlashSaleItemDto>();
            
            //Menu
            CreateMap<CreateMenuDto, Menu>();
            CreateMap<Menu, MenuDto>();
            CreateMap<UpdateMenuDto, Menu>();
            
            //MenuItem
            CreateMap<CreateMenuItemDto, MenuItem>();
            CreateMap<MenuItem, MenuItemDto>();
            CreateMap<UpdateMenuItemDto, MenuItem>();
            
            //Product Question and Answer
            CreateMap<ProductQuestion, ProductQuestionDto>()
                .ForMember(
                    dest => dest.FirstName,
                    opt => opt.MapFrom(src => src.User.FirstName))
                .ForMember(
                    dest => dest.LastName,
                    opt => opt.MapFrom(src => src.User.LastName))
                .ForMember(
                    dest => dest.AnswerCount,
                    opt => opt.MapFrom(src => src.Answers.Count))
                .ForMember(
                    dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<ProductQuestionAnswer, ProductQuestionAnswerDto>()
                .ForMember(
                    dest => dest.FirstName,
                    opt => opt.MapFrom(src => src.User.FirstName))
                .ForMember(
                    dest => dest.LastName,
                    opt => opt.MapFrom(src => src.User.LastName))
                .ForMember(
                dest => dest.Status,
                opt => opt.MapFrom(src => src.Status.ToString()));
            
            //FavoriteProduct
            CreateMap<FavoriteProduct, FavoriteProductDto>();
            
            //Advertisement 
            CreateMap<Advertisement, AdvertisementDto>();
            CreateMap<CreateAdvertisementDto, Advertisement>();
            CreateMap<UpdateAdvertisementDto, Advertisement>();
            
            //ReturnRequest
            CreateMap<ReturnRequest, ReturnRequestDto>();
            CreateMap<ReturnRequestItem, ReturnRequestItemDto>()
                .ForMember(
                    dest => dest.Images,
                    opt => opt.MapFrom(src =>
                        src.Images.Select(image => image.ImageUrl)));
            
            // FAQ Category
            CreateMap<CreateFaqCategoryDto, FaqCategory>();
            CreateMap<UpdateFaqCategoryDto, FaqCategory>();
            CreateMap<FaqCategory, FaqCategoryDto>();

            // FAQ
            CreateMap<CreateFaqDto, Faq>()
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.MapFrom(_ => DateTime.UtcNow));
            CreateMap<UpdateFaqDto, Faq>()
                .ForMember(dest => dest.UpdatedAt,
                    opt => opt.MapFrom(_ => DateTime.UtcNow));
            CreateMap<Faq, FaqDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category.Name));
            
            //FooterSettings
            CreateMap<FooterSettings, FooterSettingsDto>();
            CreateMap<UpdateFooterSettingsDto, FooterSettings>();
            
            //FooterBadge
            CreateMap<FooterBadge, FooterBadgeDto>();
            CreateMap<CreateFooterBadgeDto, FooterBadge>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.ImageFolderId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore());
            CreateMap<UpdateFooterBadgeDto, FooterBadge>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.ImageFolderId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
            
            //FooterSocialLink
            CreateMap<FooterSocialLink, FooterSocialLinkDto>();
            CreateMap<CreateFooterSocialLinkDto, FooterSocialLink>();
            CreateMap<UpdateFooterSocialLinkDto, FooterSocialLink>();
        }
    }
}