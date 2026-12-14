using Application.Interfaces.ReturnRequest;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;

namespace Infrastructure.Repositories.ReturnRequest;

public class ReturnRequestItemRepository : GenericRepository<ReturnRequestItem>, IReturnRequestItemRepository
{
    public ReturnRequestItemRepository(AppDbContext context) : base(context)
    {
    }
}