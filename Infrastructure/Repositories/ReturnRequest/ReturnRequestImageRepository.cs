using Application.Interfaces.ReturnRequest;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;

namespace Infrastructure.Repositories.ReturnRequest;

public class ReturnRequestImageRepository : GenericRepository<ReturnRequestImage>, IReturnRequestImageRepository
{
    public ReturnRequestImageRepository(AppDbContext context) : base(context)
    {
    }
}