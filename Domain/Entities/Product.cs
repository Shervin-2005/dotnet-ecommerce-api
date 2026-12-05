namespace Domain.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal OriginalPrice { get; set; }
        public decimal SalePrice { get; set; }
        public DateTime? SaleStartAt { get; set; }
        public DateTime? SaleEndAt { get; set; }
        public string Description { get; set; } = null!;
        public int StockQuantity { get; set; }
        public int SoldQuantity { get; set; }
        public Guid ImageFolderId { get; set; }
        public long ViewCount { get; set; } = 0;

        public int CategoryId { get; set; }
        public int BrandId { get; set; }

        public Category? Category { get; set; }
        public Brand? Brand { get; set; }
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<ProductQuestion> Questions { get; set; } = new List<ProductQuestion>();
        public ICollection<ProductSpecification> Specifications { get; set; } = new List<ProductSpecification>();
        public ICollection<ProductAttribute> Attributes { get; set; } = new List<ProductAttribute>();
        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
        public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
    }
}