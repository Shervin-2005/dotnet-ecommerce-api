using Application.DTOs.Common;
using Application.DTOs.UserAndAuth;
using Application.Interfaces.UserAndAuth;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.SearchTerm;

public class UserSearchRepository : IUserSearchRepository
{
    private readonly AppDbContext _context;

    public UserSearchRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<PagedResult<User>> SearchAsync(
        UserSearchRequest request, 
        CancellationToken cancellationToken = default) 
    { 
        var query = _context.Users
            .IgnoreQueryFilters()
            .AsNoTracking();
        
        if (request.IsDeleted.HasValue) 
        {
            query = query.Where(u =>
                u.IsDeleted == request.IsDeleted.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = $"%{request.Search.Trim()}%";

            query = query.Where(u =>
                EF.Functions.ILike(u.FirstName ?? "", search) ||
                EF.Functions.ILike(u.LastName ?? "", search) ||
                EF.Functions.ILike(
                    (u.FirstName ?? "") + " " + (u.LastName ?? ""),
                    search) ||
                EF.Functions.ILike(u.PhoneNumber, search) ||
                _context.UserAddresses.Any(a =>
                    a.UserId == u.UserId &&
                    (
                        EF.Functions.ILike(a.Province, search) ||
                        EF.Functions.ILike(a.City, search) ||
                        EF.Functions.ILike(a.AddressLine, search) ||
                        EF.Functions.ILike(a.PostalCode, search)
                    )));
        }

        if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
        {
            var phone = $"%{request.PhoneNumber.Trim()}%";

            query = query.Where(u =>
                EF.Functions.ILike(u.PhoneNumber, phone));
        }

        if (!string.IsNullOrWhiteSpace(request.Province))
        {
            var province = $"%{request.Province.Trim()}%";

            query = query.Where(u =>
                _context.UserAddresses.Any(a =>
                    a.UserId == u.UserId &&
                    EF.Functions.ILike(a.Province, province)));
        }

        if (!string.IsNullOrWhiteSpace(request.City))
        {
            var city = $"%{request.City.Trim()}%";

            query = query.Where(u =>
                _context.UserAddresses.Any(a =>
                    a.UserId == u.UserId &&
                    EF.Functions.ILike(a.City, city)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var users = await query
            .OrderBy(u => u.UserId)
            .Skip(skip)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<User>
        {
            Items = users,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        }; 
    }
    public async Task RecordSearchAsync(
        int userId,
        string term,
        string normalizedTerm,
        CancellationToken cancellationToken = default)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO "UserSearches"
                ("UserId", "Term", "NormalizedTerm", "SearchedAt")
            VALUES
                ({userId}, {term}, {normalizedTerm}, CURRENT_TIMESTAMP)
            ON CONFLICT ("UserId", "NormalizedTerm")
            DO UPDATE SET
                "Term" = EXCLUDED."Term",
                "SearchedAt" = CURRENT_TIMESTAMP;
            """,
            cancellationToken);
    }

    public async Task<IReadOnlyList<UserSearch>> GetRecentSearchesAsync(
        int userId,
        int count,
        CancellationToken cancellationToken = default)
    {
        return await _context.UserSearches
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.SearchedAt)
            .ThenByDescending(x => x.Id)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> DeleteSearchAsync(
        int userId,
        int searchId,
        CancellationToken cancellationToken = default)
    {
        var affectedRows = await _context.UserSearches
            .Where(x => x.UserId == userId && x.Id == searchId)
            .ExecuteDeleteAsync(cancellationToken);

        return affectedRows > 0;
    }

    public async Task DeleteAllSearchesAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        await _context.UserSearches
            .Where(x => x.UserId == userId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}