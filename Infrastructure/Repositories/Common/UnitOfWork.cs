using Application.Interfaces.Advertisement;
using Application.Interfaces.Brand;
using Application.Interfaces.Cart;
using Application.Interfaces.Category;
using Application.Interfaces.Common;
using Application.Interfaces.FavoriteProduct;
using Application.Interfaces.FlashSale;
using Application.Interfaces.Menu;
using Application.Interfaces.OfferCode;
using Application.Interfaces.Order;
using Application.Interfaces.Payment;
using Application.Interfaces.Product;
using Application.Interfaces.ProductQuestionAndAnswer;
using Application.Interfaces.ProductQuestionAndAnswerReaction;
using Application.Interfaces.Review;
using Application.Interfaces.ReviewReaction;
using Application.Interfaces.ReviewReport;
using Application.Interfaces.SearchTerm;
using Application.Interfaces.SupportChat;
using Application.Interfaces.UserAndAuth;
using Infrastructure.Data;
using Infrastructure.Repositories.Advertisement;
using Infrastructure.Repositories.Brand;
using Infrastructure.Repositories.Cart;
using Infrastructure.Repositories.Category;
using Infrastructure.Repositories.FavoriteProduct;
using Infrastructure.Repositories.FlashSale;
using Infrastructure.Repositories.Menu;
using Infrastructure.Repositories.OfferCode;
using Infrastructure.Repositories.Order;
using Infrastructure.Repositories.Payment;
using Infrastructure.Repositories.Product;
using Infrastructure.Repositories.ProductQuestionAndAnswer;
using Infrastructure.Repositories.ProductQuestionAndAnswerReaction;
using Infrastructure.Repositories.Review;
using Infrastructure.Repositories.SearchTerm;
using Infrastructure.Repositories.SupportChat;
using Infrastructure.Repositories.UserAndAuth;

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
        private IBrandRepository _brands;
        private IBrandGroupRepository? _brandGroups;
        private ICategoryRepository _categories;
        private IUserRepository _userRepository;
        private IUserAddressRepository _userAddresses;
        private IOtpVerificationRepository? _otpVerifications;
        private IRefreshTokenRepository? _refreshTokens;
        private IReviewRepository? _reviews;
        private IReviewReportRepository? _reviewReports;
        private IReviewReactionRepository? _reviewReactions;
        private ICartRepository? _carts;
        private ICartItemRepository? _cartItems;
        private IOrderRepository? _orders;
        private IPaymentRepository? _payments;
        private IOfferCodeRepository? _offerCodes;
        private ISupportConversationRepository _supportConversations;
        private  ISupportMessageRepository _supportMessages;
        private IFlashSaleRepository? _flashSales;
        private IMenuRepository? _menus;
        private IMenuItemRepository? _menuItems;
        private IProductQuestionRepository? _productQuestions;
        private IProductQuestionAnswerRepository? _productQuestionAnswers;
        private IProductQuestionReactionRepository? _productQuestionReactions;
        private IProductQuestionAnswerReactionRepository? _productQuestionAnswerReactions;
        private IFavoriteProductRepository? _favoriteProducts;
        private ISearchTermRepository? _searchTerms;
        private IProductSearchRepository _productSearches;
        private IUserSearchRepository _userSearches;
        private IAdvertisementRepository? _advertisements;
        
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
        public IBrandRepository Brands => _brands ??= new BrandRepository(_context);
        public IBrandGroupRepository BrandGroups => _brandGroups ??= new BrandGroupRepository(_context);
        public ICategoryRepository Categories =>_categories ??= new CategoryRepository(_context);
        public IUserRepository Users => _userRepository ??= new UserRepository(_context);
        public IUserAddressRepository  UserAddresses => _userAddresses ??= new UserAddressRepository(_context);
        public IOtpVerificationRepository OtpVerifications => _otpVerifications ??= new OtpVerificationRepository(_context);
        public IRefreshTokenRepository RefreshTokens => _refreshTokens ??= new RefreshTokenRepository(_context);
        public IReviewRepository Reviews => _reviews ??= new ReviewRepository(_context);
        public IReviewReportRepository ReviewReports => _reviewReports ??= new ReviewReportRepository(_context);
        public IReviewReactionRepository  ReviewReactions => _reviewReactions ??= new ReviewReactionRepository(_context);
        public ICartRepository Carts => _carts ??= new CartRepository(_context);
        public ICartItemRepository CartItems =>  _cartItems ??= new CartItemRepository(_context);
        public IOrderRepository Orders => _orders ??= new OrderRepository(_context);
        public IPaymentRepository Payments => _payments ??= new PaymentRepository(_context);
        public  IOfferCodeRepository OfferCodes => _offerCodes ??= new OfferCodeRepository(_context);
        public ISupportConversationRepository SupportConversations => _supportConversations ??= new SupportConversationRepository(_context);
        public ISupportMessageRepository SupportMessages => _supportMessages ??= new SupportMessageRepository(_context);
        public IFlashSaleRepository FlashSales => _flashSales ??= new FlashSaleRepository(_context);
        public IMenuRepository Menus => _menus ??= new MenuRepository(_context);
        public IMenuItemRepository MenuItems => _menuItems ??= new MenuItemRepository(_context);
        public IProductQuestionRepository ProductQuestions => _productQuestions ??= new ProductQuestionRepository(_context);
        public IProductQuestionAnswerRepository ProductQuestionAnswers => _productQuestionAnswers ??= new ProductQuestionAnswerRepository(_context);
        public IProductQuestionReactionRepository ProductQuestionReactions => _productQuestionReactions ??= new ProductQuestionReactionRepository(_context);
        public IProductQuestionAnswerReactionRepository ProductQuestionAnswerReactions => _productQuestionAnswerReactions ??= new ProductQuestionAnswerReactionRepository(_context);
        public IFavoriteProductRepository FavoriteProducts => _favoriteProducts ??= new FavoriteProductRepository(_context);
        public ISearchTermRepository SearchTerms => _searchTerms ??= new SearchTermRepository(_context);
        public IProductSearchRepository ProductSearches => _productSearches ??= new ProductSearchRepository(_context);
        public IUserSearchRepository UserSearches => _userSearches ??= new UserSearchRepository(_context);
        public IAdvertisementRepository Advertisements => _advertisements ??= new AdvertisementRepository(_context);
        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
        public void Dispose() => _context.Dispose();
    }
}