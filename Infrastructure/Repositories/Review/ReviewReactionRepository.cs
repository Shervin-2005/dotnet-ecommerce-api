using Application.DTOs.ReviewReaction;
using Application.Interfaces.ReviewReaction;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Review;

public class ReviewReactionRepository : GenericRepository<ReviewReaction>, IReviewReactionRepository
{
    public ReviewReactionRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<ReviewReaction?> GetByReviewAndUserAsync(int reviewId, int userId)
    {
        return await _dbSet.FirstOrDefaultAsync(r =>
            r.ProductReviewId == reviewId &&
            r.UserId == userId);
    }

    public async Task<List<ReviewReactionCountDto>> GetCountsByReviewIdsAsync(IReadOnlyCollection<int> reviewIds)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(r => reviewIds.Contains(r.ProductReviewId))
            .GroupBy(r => r.ProductReviewId)
            .Select(g => new ReviewReactionCountDto
            {
                ProductReviewId = g.Key,
                LikeCount = g.Sum(r => r.IsLike ? 1 : 0),
                DislikeCount = g.Sum(r => r.IsLike ? 0 : 1)
            })
            .ToListAsync();
    }
    
    public async Task<Dictionary<int, bool>> GetUserReactionsByReviewIdsAsync(IReadOnlyCollection<int> reviewIds, int userId)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(r =>
                reviewIds.Contains(r.ProductReviewId) &&
                r.UserId == userId)
            .ToDictionaryAsync(
                r => r.ProductReviewId,
                r => r.IsLike);
    }
}