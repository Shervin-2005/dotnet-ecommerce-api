using Application.DTOs.SearchTerm;
using Application.Interfaces.Common;
using Application.Interfaces.SearchTerm;
using Domain.Exceptions;

namespace Application.Services;

public class SearchTermService : ISearchTermService
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchTermService(IUnitOfWork unitOfWork)
    {
      _unitOfWork =  unitOfWork;   
    }

    public async Task RecordSearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
            return;

        term = string.Join(' ', term.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        if (term.Length < 2 || term.Length > 100)
            return;

        var normalizedTerm = term.ToLowerInvariant();

        await _unitOfWork.SearchTerms.RecordSearchAsync(term, normalizedTerm, cancellationToken);
    }
    
    public async Task<IReadOnlyList<SearchTermDto>> GetPopularSearchesAsync(int count, CancellationToken cancellationToken = default)
    {
        if (count < 1)
            throw new BadRequestException("Count must be greater than zero.");
            
        count = Math.Min(count, 50);

        var searchTerms = await _unitOfWork.SearchTerms.GetPopularSearchesAsync(count, cancellationToken);

        return searchTerms.Select(x => new SearchTermDto
        {
            Term = x.Term,
            SearchCount = x.SearchCount
        }).ToList();
    }
}