using Application.Interfaces.Product;
using Infrastructure.Data;
using Domain.Entities;
using Infrastructure.Repositories.Common;

namespace Infrastructure.Repositories.Product;

public class ProductSpecificationRepository : GenericRepository<ProductSpecification>, IProductSpecificationRepository
{
    public ProductSpecificationRepository(AppDbContext context) : base(context)
    {
    }
}