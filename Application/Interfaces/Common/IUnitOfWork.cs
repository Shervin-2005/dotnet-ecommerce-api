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

namespace Application.Interfaces.Common
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IProductImageRepository ProductImages { get; }
        IProductSpecificationRepository ProductSpecifications { get; }
        IProductVariantRepository ProductVariants { get; }
        IProductAttributeRepository ProductAttributes { get; }
        IProductAttributeValueRepository ProductAttributeValues { get; }
        IProductTagRepository ProductTags { get; }
        IProductTagSearchRepository ProductTagSearches { get; }
        IProductSearchRepository ProductSearches { get; }
        IBrandRepository Brands { get; }
        IBrandGroupRepository BrandGroups { get; }
        IBrandSearchRepository BrandSearches { get; }
        ICategoryRepository Categories { get; }
        ICategorySearchRepository CategorySearches { get; }
        IUserRepository Users {  get; }
        IUserAddressRepository UserAddresses { get; }
        IOtpVerificationRepository OtpVerifications { get; }
        IEmailOtpVerificationRepository EmailOtpVerifications { get; }
        IRefreshTokenRepository RefreshTokens {  get; }
        IReviewRepository Reviews { get; }
        IReviewSearchRepository ReviewSearches { get; }
        IReviewReportRepository ReviewReports { get; }
        IReviewReactionRepository ReviewReactions { get; }
        ICartRepository Carts { get; }
        ICartItemRepository CartItems { get; }
        IOrderRepository Orders { get; }
        IOrderSearchRepository OrderSearches { get; }
        IPaymentRepository Payments { get; }
        IOfferCodeRepository OfferCodes { get; }
        IOfferCodeSearchRepository OfferCodeSearches { get; }
        ISupportConversationRepository SupportConversations { get; }
        ISupportMessageRepository SupportMessages { get; }
        IFlashSaleRepository FlashSales { get; }
        IMenuRepository Menus { get; }
        IMenuItemRepository MenuItems { get; }
        IFooterSettingsRepository FooterSettings { get; }
        IFooterBadgeRepository FooterBadges { get; }
        IFooterSocialLinkRepository FooterSocialLinks { get; }
        IProductQuestionRepository ProductQuestions { get; }
        IQuestionSearchRepository QuestionSearches { get; }
        IProductQuestionAnswerRepository ProductQuestionAnswers { get; }
        IAnswerSearchRepository AnswerSearches { get; }
        IProductQuestionReactionRepository  ProductQuestionReactions { get; }
        IProductQuestionAnswerReactionRepository ProductQuestionAnswerReactions { get; }
        IFavoriteProductRepository FavoriteProducts { get; }
        ISearchTermRepository SearchTerms { get; }
        IUserSearchRepository UserSearches { get; }
        IAdvertisementRepository Advertisements { get; }
        IReturnRequestRepository ReturnRequests { get; }
        IReturnRequestSearchRepository ReturnRequestSearches { get; }
        IReturnRequestItemRepository ReturnRequestItems { get; }
        IReturnRequestImageRepository ReturnRequestImages { get; }
        IFaqCategoryRepository FaqCategories { get; }
        IFaqRepository Faqs { get; }
        
        Task<int> SaveChangesAsync();
    }
}