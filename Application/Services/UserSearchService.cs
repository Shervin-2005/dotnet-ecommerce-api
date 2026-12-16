using Application.DTOs.Common;
using Application.DTOs.SearchTerm;
using Application.DTOs.UserAndAuth;
using Application.Interfaces.Common;
using Application.Interfaces.UserAndAuth;
using AutoMapper;
using Domain.Exceptions;

namespace Application.Services;

public class UserSearchService : IUserSearchService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UserSearchService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    
    public async Task<PagedResult<UserDto>> SearchAsync(
        UserSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.UserSearches.SearchAsync(
            request,
            cancellationToken);

        return new PagedResult<UserDto>
        {
            Items = _mapper.Map<IReadOnlyList<UserDto>>(result.Items),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task RecordSearchAsync(
        int userId,
        string term,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
            return;

        var normalizedTerm = NormalizeTerm(term);

        if (normalizedTerm.Length < 2 || normalizedTerm.Length > 100)
            return;

        await _unitOfWork.UserSearches.RecordSearchAsync(
            userId,
            term.Trim(),
            normalizedTerm,
            cancellationToken);
    }

    public async Task<IReadOnlyList<UserSearchDto>> GetRecentSearchesAsync(
        int userId,
        int count = 10,
        CancellationToken cancellationToken = default)
    {
        if (count < 1)
            throw new BadRequestException("Count must be greater than zero.");

        count = Math.Min(count, 50);

        var searches = await _unitOfWork.UserSearches.GetRecentSearchesAsync(
            userId,
            count,
            cancellationToken);

        return searches.Select(x => new UserSearchDto
        {
            Id = x.Id,
            Term = x.Term,
            SearchedAt = x.SearchedAt
        }).ToList();
    }

    public async Task<bool> DeleteSearchAsync(int userId, int searchId, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.UserSearches.DeleteSearchAsync(userId, searchId, cancellationToken);
    }

    public async Task DeleteAllSearchesAsync(int userId, CancellationToken cancellationToken = default)
    {
        await _unitOfWork.UserSearches.DeleteAllSearchesAsync(userId, cancellationToken);
    }

    private static string NormalizeTerm(string term)
    {
        return string.Join(' ', term.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).ToLowerInvariant();
    }
}