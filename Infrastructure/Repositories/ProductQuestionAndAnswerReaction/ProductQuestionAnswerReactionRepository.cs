using Application.DTOs.ProductQuestionAndAnswerReaction;
using Application.Interfaces.ProductQuestionAndAnswerReaction;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ProductQuestionAndAnswerReaction;

public class ProductQuestionAnswerReactionRepository
    : GenericRepository<ProductQuestionAnswerReaction>,
        IProductQuestionAnswerReactionRepository
{
    private readonly AppDbContext _context;

    public ProductQuestionAnswerReactionRepository(AppDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<ProductQuestionAnswerReaction?>
        GetByAnswerAndUserAsync(
            int answerId,
            int userId)
    {
        return await _context.ProductQuestionAnswerReactions
            .FirstOrDefaultAsync(
                r => r.ProductQuestionAnswerId == answerId &&
                     r.UserId == userId);
    }

    public async Task<List<ProductQuestionAnswerReactionCountDto>>
        GetCountsByAnswerIdsAsync(
            IReadOnlyCollection<int> answerIds)
    {
        return await _context.ProductQuestionAnswerReactions
            .AsNoTracking()
            .Where(r => answerIds.Contains(r.ProductQuestionAnswerId))
            .GroupBy(r => r.ProductQuestionAnswerId)
            .Select(g => new ProductQuestionAnswerReactionCountDto
            {
                ProductQuestionAnswerId = g.Key,
                LikeCount = g.Sum(r => r.IsLike ? 1 : 0),
                DislikeCount = g.Sum(r => r.IsLike ? 0 : 1)
            })
            .ToListAsync();
    }
    
    public async Task<Dictionary<int, bool>> GetUserReactionsByAnswerIdsAsync(
        IReadOnlyCollection<int> answerIds,
        int userId)
    {
        if (answerIds.Count == 0)
            return new Dictionary<int, bool>();

        return await _context.ProductQuestionAnswerReactions
            .AsNoTracking()
            .Where(r => answerIds.Contains(r.ProductQuestionAnswerId) &&
                        r.UserId == userId)
            .ToDictionaryAsync(
                r => r.ProductQuestionAnswerId,
                r => r.IsLike);
    }
}