using Application.Interfaces.Advertisement;
using Application.Interfaces.Brand;
using Application.Interfaces.Cart;
using Application.Interfaces.Category;
using Application.Interfaces.FAQ;
using Application.Interfaces.FavoriteProduct;
using Application.Interfaces.FlashSale;
using Application.Interfaces.Footer;
using Application.Interfaces.Menu;
using Application.Interfaces.OfferCode;
using Application.Interfaces.Order;
using Application.Interfaces.Payment;
using Application.Interfaces.Product;
using Application.Interfaces.ProductQuestionAndAnswer;
using Application.Interfaces.ProductQuestionAndAnswerReaction;
using Application.Interfaces.ReturnRequest;
using Application.Interfaces.Review;
using Application.Interfaces.ReviewReaction;
using Application.Interfaces.ReviewReport;
using Application.Interfaces.SearchTerm;
using Application.Interfaces.SupportChat;
using Application.Interfaces.UserAndAuth;
using Application.Jobs;
using Application.Services;
using Application.Settings;

namespace dotnet_ecommerce_api.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductVariantService, ProductVariantService>();
        services.AddScoped<IProductTagService, ProductTagService>();
        services.AddScoped<IProductTagSearchService, ProductTagSearchService>();
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<IBrandGroupService, BrandGroupService>();
        services.AddScoped<IBrandSearchService, BrandSearchService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICategorySearchService, CategorySearchService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailVerificationService, EmailVerificationService>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped<IOtpCleanupJob, OtpCleanupJob>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IUserAddressService, UserAddressService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IReviewSearchService, ReviewSearchService>();
        services.AddScoped<IReviewReportService, ReviewReportService>();
        services.AddScoped<IReviewReactionService, ReviewReactionService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderSearchService, OrderSearchService>();
        services.AddScoped<IOrderCleanupJob, OrderCleanupJob>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IOfferCodeService, OfferCodeService>();
        services.AddScoped<IOfferCodeSearchService, OfferCodeSearchService>();  
        services.AddScoped<ISupportChatService, SupportChatService>();
        services.AddScoped<ISupportChatCleanupJob, SupportChatCleanupJob>();
        services.AddScoped<IFlashSaleService,  FlashSaleService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IFooterSettingsService, FooterSettingsService>();
        services.AddScoped<IFooterBadgeService, FooterBadgeService>();
        services.AddScoped<IFooterSocialLinkService, FooterSocialLinkService>();
        services.AddScoped<IProductQuestionAnswerService,  ProductQuestionAnswerService>();
        services.AddScoped<IProductQuestionService,  ProductQuestionService>();
        services.AddScoped<IQuestionSearchService, QuestionSearchService>();
        services.AddScoped<IProductQuestionAnswerReactionService, ProductQuestionAnswerReactionService>();
        services.AddScoped<IAnswerSearchService, AnswerSearchService>();
        services.AddScoped<IProductQuestionReactionService, ProductQuestionReactionService>();
        services.AddScoped<IFavoriteProductService, FavoriteProductService>();
        services.AddScoped<ISearchTermService, SearchTermService>();
        services.AddScoped<IProductSearchService, ProductSearchService>();
        services.AddScoped<IUserSearchService, UserSearchService>();
        services.AddScoped<IAdvertisementService, AdvertisementService>();
        services.AddScoped<IReturnService, ReturnService>();
        services.AddScoped<IReturnRequestSearchService, ReturnRequestSearchService>();
        services.AddScoped<IFaqCategoryService, FaqCategoryService>();
        services.AddScoped<IFaqService, FaqService>();
        
        services.AddOptions<DefaultImagesOptions>().BindConfiguration("DefaultImages")
            .Validate(options => Uri.TryCreate(
                                     options.Profile,
                                     UriKind.Absolute,
                                     out var uri) &&
                                 uri.Scheme == Uri.UriSchemeHttps,
                "The default profile image URL must be a valid HTTPS URL.")
            .ValidateOnStart();
        
        return services;
    }
}