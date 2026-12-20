using Application.Interfaces.Advertisement;
using Application.Interfaces.Brand;
using Application.Interfaces.Cart;
using Application.Interfaces.Category;
using Application.Interfaces.Common;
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
using Domain.Exceptions;
using Infrastructure.Data;
using Infrastructure.Repositories.Advertisement;
using Infrastructure.Repositories.Brand;
using Infrastructure.Repositories.Cart;
using Infrastructure.Repositories.Category;
using Infrastructure.Repositories.FAQ;
using Infrastructure.Repositories.FavoriteProduct;
using Infrastructure.Repositories.FlashSale;
using Infrastructure.Repositories.Footer;
using Infrastructure.Repositories.Menu;
using Infrastructure.Repositories.OfferCode;
using Infrastructure.Repositories.Order;
using Infrastructure.Repositories.Payment;
using Infrastructure.Repositories.Product;
using Infrastructure.Repositories.ProductQuestionAndAnswer;
using Infrastructure.Repositories.ProductQuestionAndAnswerReaction;
using Infrastructure.Repositories.ReturnRequest;
using Infrastructure.Repositories.Review;
using Infrastructure.Repositories.SearchTerm;
using Infrastructure.Repositories.SupportChat;
using Infrastructure.Repositories.UserAndAuth;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Common
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IProductRepository? _products;
        private IProductImageRepository _productImages;
        private IProductSpecificationRepository?  _productSpecifications;
        private IProductVariantRepository? _productVariants;
        private IProductAttributeRepository? _productAttributes;
        private IProductAttributeValueRepository _productAttributeValues;
        private IProductTagRepository _productTags;
        private IProductTagSearchRepository? _productTagSearches;
        private IBrandRepository _brands;
        private IBrandGroupRepository? _brandGroups;
        private IBrandSearchRepository? _brandSearches;
        private ICategoryRepository _categories;
        private ICategorySearchRepository? _categorySearches;
        private IUserRepository _userRepository;
        private IUserAddressRepository _userAddresses;
        private IOtpVerificationRepository? _otpVerifications;
        private IEmailOtpVerificationRepository? _emailOtpVerifications;
        private IRefreshTokenRepository? _refreshTokens;
        private IReviewRepository? _reviews;
        private IReviewSearchRepository? _reviewSearches;
        private IReviewReportRepository? _reviewReports;
        private IReviewReactionRepository? _reviewReactions;
        private ICartRepository? _carts;
        private ICartItemRepository? _cartItems;
        private IOrderRepository? _orders;
        private IOrderSearchRepository? _orderSearches;
        private IPaymentRepository? _payments;
        private IOfferCodeRepository? _offerCodes;
        private IOfferCodeSearchRepository? _offerCodeSearches;
        private ISupportConversationRepository _supportConversations;
        private  ISupportMessageRepository _supportMessages;
        private IFlashSaleRepository? _flashSales;
        private IMenuRepository? _menus;
        private IMenuItemRepository? _menuItems;
        private IFooterSettingsRepository?  _footerSettings;
        private IFooterBadgeRepository? _footerBadges;
        private IFooterSocialLinkRepository? _footerSocialLinks;
        private IProductQuestionRepository? _productQuestions;
        private IQuestionSearchRepository? _questionSearches;
        private IProductQuestionAnswerRepository? _productQuestionAnswers;
        private IAnswerSearchRepository? _answerSearches;
        private IProductQuestionReactionRepository? _productQuestionReactions;
        private IProductQuestionAnswerReactionRepository? _productQuestionAnswerReactions;
        private IFavoriteProductRepository? _favoriteProducts;
        private ISearchTermRepository? _searchTerms;
        private IProductSearchRepository _productSearches;
        private IUserSearchRepository _userSearches;
        private IAdvertisementRepository? _advertisements;
        private IReturnRequestRepository? _returnRequests;
        private IReturnRequestSearchRepository? _returnRequestSearches;
        private IReturnRequestItemRepository? _returnRequestItems;
        private IReturnRequestImageRepository? _returnRequestImages;
        private IFaqCategoryRepository? _faqCategories;
        private IFaqRepository? _faqs;
        
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IProductRepository Products => _products ??= new ProductRepository(_context);
        public IProductImageRepository ProductImages => _productImages ??= new ProductImageRepository(_context);
        public IProductSpecificationRepository ProductSpecifications => _productSpecifications ??= new ProductSpecificationRepository(_context);
        public IProductAttributeRepository ProductAttributes => _productAttributes ??= new ProductAttributeRepository(_context);
        public IProductAttributeValueRepository ProductAttributeValues => _productAttributeValues ??= new ProductAttributeValueRepository(_context);
        public IProductVariantRepository ProductVariants => _productVariants ??= new ProductVariantRepository(_context);
        public IProductTagRepository ProductTags => _productTags ??= new ProductTagRepository(_context);
        public IProductTagSearchRepository ProductTagSearches => _productTagSearches ??= new ProductTagSearchRepository(_context);
        public IBrandRepository Brands => _brands ??= new BrandRepository(_context);
        public IBrandGroupRepository BrandGroups => _brandGroups ??= new BrandGroupRepository(_context);
        public IBrandSearchRepository BrandSearches => _brandSearches ??= new BrandSearchRepository(_context);
        public ICategoryRepository Categories =>_categories ??= new CategoryRepository(_context);
        public ICategorySearchRepository CategorySearches => _categorySearches ??= new CategorySearchRepository(_context);
        public IUserRepository Users => _userRepository ??= new UserRepository(_context);
        public IUserAddressRepository  UserAddresses => _userAddresses ??= new UserAddressRepository(_context);
        public IOtpVerificationRepository OtpVerifications => _otpVerifications ??= new OtpVerificationRepository(_context);
        public IEmailOtpVerificationRepository EmailOtpVerifications => _emailOtpVerifications ??= new EmailOtpVerificationRepository(_context);
        public IRefreshTokenRepository RefreshTokens => _refreshTokens ??= new RefreshTokenRepository(_context);
        public IReviewRepository Reviews => _reviews ??= new ReviewRepository(_context);
        public IReviewSearchRepository ReviewSearches => _reviewSearches ??= new ReviewSearchRepository(_context);
        public IReviewReportRepository ReviewReports => _reviewReports ??= new ReviewReportRepository(_context);
        public IReviewReactionRepository  ReviewReactions => _reviewReactions ??= new ReviewReactionRepository(_context);
        public ICartRepository Carts => _carts ??= new CartRepository(_context);
        public ICartItemRepository CartItems =>  _cartItems ??= new CartItemRepository(_context);
        public IOrderRepository Orders => _orders ??= new OrderRepository(_context);
        public IOrderSearchRepository OrderSearches => _orderSearches ??= new OrderSearchRepository(_context);
        public IPaymentRepository Payments => _payments ??= new PaymentRepository(_context);
        public  IOfferCodeRepository OfferCodes => _offerCodes ??= new OfferCodeRepository(_context);
        public IOfferCodeSearchRepository OfferCodeSearches => _offerCodeSearches ??= new OfferCodeSearchRepository(_context);
        public ISupportConversationRepository SupportConversations => _supportConversations ??= new SupportConversationRepository(_context);
        public ISupportMessageRepository SupportMessages => _supportMessages ??= new SupportMessageRepository(_context);
        public IFlashSaleRepository FlashSales => _flashSales ??= new FlashSaleRepository(_context);
        public IMenuRepository Menus => _menus ??= new MenuRepository(_context);
        public IMenuItemRepository MenuItems => _menuItems ??= new MenuItemRepository(_context);
        public IFooterSettingsRepository FooterSettings => _footerSettings ??= new FooterSettingsRepository(_context);
        public IFooterBadgeRepository FooterBadges => _footerBadges ??= new FooterBadgeRepository(_context);
        public IFooterSocialLinkRepository FooterSocialLinks => _footerSocialLinks ??= new FooterSocialLinkRepository(_context);
        public IProductQuestionRepository ProductQuestions => _productQuestions ??= new ProductQuestionRepository(_context);
        public IQuestionSearchRepository QuestionSearches => _questionSearches ??= new QuestionSearchRepository(_context);
        public IProductQuestionAnswerRepository ProductQuestionAnswers => _productQuestionAnswers ??= new ProductQuestionAnswerRepository(_context);
        public IAnswerSearchRepository AnswerSearches => _answerSearches ??= new AnswerSearchRepository(_context);
        public IProductQuestionReactionRepository ProductQuestionReactions => _productQuestionReactions ??= new ProductQuestionReactionRepository(_context);
        public IProductQuestionAnswerReactionRepository ProductQuestionAnswerReactions => _productQuestionAnswerReactions ??= new ProductQuestionAnswerReactionRepository(_context);
        public IFavoriteProductRepository FavoriteProducts => _favoriteProducts ??= new FavoriteProductRepository(_context);
        public ISearchTermRepository SearchTerms => _searchTerms ??= new SearchTermRepository(_context);
        public IProductSearchRepository ProductSearches => _productSearches ??= new ProductSearchRepository(_context);
        public IUserSearchRepository UserSearches => _userSearches ??= new UserSearchRepository(_context);
        public IAdvertisementRepository Advertisements => _advertisements ??= new AdvertisementRepository(_context);
        public IReturnRequestRepository ReturnRequests => _returnRequests ??= new ReturnRequestRepository(_context);
        public IReturnRequestSearchRepository ReturnRequestSearches => _returnRequestSearches ??= new ReturnRequestSearchRepository(_context);
        public IReturnRequestItemRepository ReturnRequestItems => _returnRequestItems ??= new ReturnRequestItemRepository(_context);
        public IReturnRequestImageRepository ReturnRequestImages => _returnRequestImages ??= new ReturnRequestImageRepository(_context);
        public IFaqCategoryRepository FaqCategories => _faqCategories ??= new FaqCategoryRepository(_context);
        public IFaqRepository Faqs => _faqs??= new FaqRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            try
            {
                return await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new ConcurrencyConflictException("A concurrency conflict occurred.", ex);
            }
        }     
        
        public void Dispose() => _context.Dispose();
    }
}