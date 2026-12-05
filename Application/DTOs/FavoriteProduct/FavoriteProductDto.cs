using Application.DTOs.Product;

namespace Application.DTOs.FavoriteProduct;

public class FavoriteProductDto
{
    public DateTime CreatedAt { get; set; }

    public ProductDto Product { get; set; } = null!;
}