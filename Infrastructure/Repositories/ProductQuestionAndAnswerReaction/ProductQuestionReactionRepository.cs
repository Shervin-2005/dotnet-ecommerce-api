using Application.DTOs.ProductQuestionAndAnswerReaction;
using Application.Interfaces.ProductQuestionAndAnswerReaction;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ProductQuestionAndAnswerReaction;

public class ProductQuestionReactionRepository
    : GenericRepository<ProductQuestionReaction>,
        IProductQuestionReactionRepository
{
    private readonly AppDbContext _context;

    public ProductQuestionReactionRepository(AppDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<ProductQuestionReaction?> GetByQuestionAndUserAsync(
        int questionId,
        int userId)
    {
        return await _context.ProductQuestionReactions
            .FirstOrDefaultAsync(
                r => r.ProductQuestionId == questionId &&
                     r.UserId == userId);
    }

    public async Task<List<ProductQuestionReactionCountDto>>
        GetCountsByQuestionIdsAsync(
            IReadOnlyCollection<int> questionIds)
    {
        return await _context.ProductQuestionReactions
            .AsNoTracking()
            .Where(r => questionIds.Contains(r.ProductQuestionId))
            .GroupBy(r => r.ProductQuestionId)
            .Select(g => new ProductQuestionReactionCountDto
            {
                ProductQuestionId = g.Key,
                LikeCount = g.Sum(r => r.IsLike ? 1 : 0),
                DislikeCount = g.Sum(r => r.IsLike ? 0 : 1)
            })
            .ToListAsync();
    }
    
    public async Task<Dictionary<int, bool>> GetUserReactionsByQuestionIdsAsync(
        IReadOnlyCollection<int> questionIds,
        int userId)
    {
        if (questionIds.Count == 0)
            return new Dictionary<int, bool>();

        return await _context.ProductQuestionReactions
            .AsNoTracking()
            .Where(r => questionIds.Contains(r.ProductQuestionId) &&
                        r.UserId == userId)
            .ToDictionaryAsync(
                r => r.ProductQuestionId,
                r => r.IsLike);
    }
}