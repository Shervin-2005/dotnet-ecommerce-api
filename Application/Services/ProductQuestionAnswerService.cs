using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Domain.Enums;
using Application.Interfaces.Common;
using Application.Interfaces.ProductQuestionAndAnswer;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services;

public class ProductQuestionAnswerService : IProductQuestionAnswerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductQuestionAnswerService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductQuestionAnswerDto>> GetByQuestionAsync(
        int questionId,
        PaginationRequest request,
        CancellationToken cancellationToken = default,
        int? userId = null)
    {
        var question = await _unitOfWork.ProductQuestions.GetByIdAsync(questionId);

        if (question is null || question.Status != ProductQuestionAndAnswerStatus.Approved)
            throw new NotFoundException("Question not found.");
        

        var result = await _unitOfWork.ProductQuestionAnswers
            .GetByQuestionPagedAsync(questionId, request, cancellationToken);

        var answers = _mapper.Map<List<ProductQuestionAnswerDto>>(result.Items);

        await EnrichWithReactionsAsync(answers, userId);

        return new PagedResult<ProductQuestionAnswerDto>
        {
            Items = answers,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<ProductQuestionAnswerDto> CreateAsync(
        int questionId,
        int userId,
        bool isAdmin,
        CreateProductQuestionAnswerDto dto)
    {
        var question = await _unitOfWork.ProductQuestions.GetByIdAsync(questionId);

        if (question is null || question.Status != ProductQuestionAndAnswerStatus.Approved)
            throw new NotFoundException("Question not found.");
        

        var answer = new ProductQuestionAnswer
        {
            ProductQuestionId = questionId,
            UserId = userId,
            Answer = dto.Answer.Trim(),
            Status = ProductQuestionAndAnswerStatus.Pending,
            IsOfficial = isAdmin,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.ProductQuestionAnswers.AddAsync(answer);
        await _unitOfWork.SaveChangesAsync();

        var createdAnswer = await _unitOfWork.ProductQuestionAnswers
            .GetByIdWithDetailsAsync(answer.ProductQuestionAnswerId);

        return _mapper.Map<ProductQuestionAnswerDto>(createdAnswer);
    }

    public async Task<ProductQuestionAndAnswerActionResult> UpdateAsync(
        int answerId,
        int userId,
        UpdateProductQuestionAnswerDto dto)
    {
        var answer = await _unitOfWork.ProductQuestionAnswers.GetByIdForUserAsync(answerId, userId);

        if (answer is null)
        {
            var existingAnswer = await _unitOfWork.ProductQuestionAnswers
                .GetByIdWithDetailsAsync(answerId);

            return existingAnswer is null
                ? ProductQuestionAndAnswerActionResult.NotFound
                : ProductQuestionAndAnswerActionResult.Forbidden;
        }

        answer.Answer = dto.Answer.Trim();
        answer.Status = ProductQuestionAndAnswerStatus.Pending;
        answer.UpdatedAt = DateTime.UtcNow;
        
        await _unitOfWork.SaveChangesAsync();

        return ProductQuestionAndAnswerActionResult.Success;
    }

    public async Task<ProductQuestionAndAnswerActionResult> DeleteAsync(int answerId, int userId)
    {
        var answer = await _unitOfWork.ProductQuestionAnswers.GetByIdForUserAsync(answerId, userId);

        if (answer is null)
        {
            var existingAnswer = await _unitOfWork.ProductQuestionAnswers
                .GetByIdWithDetailsAsync(answerId);

            return existingAnswer is null
                ? ProductQuestionAndAnswerActionResult.NotFound
                : ProductQuestionAndAnswerActionResult.Forbidden;
        }

        _unitOfWork.ProductQuestionAnswers.Delete(answer);

        await _unitOfWork.SaveChangesAsync();

        return ProductQuestionAndAnswerActionResult.Success;
    }

    public async Task<ProductQuestionAndAnswerActionResult> AdminDeleteAsync(int answerId)
    {
        var answer = await _unitOfWork.ProductQuestionAnswers.GetByIdAsync(answerId);

        if (answer is null)
            return ProductQuestionAndAnswerActionResult.NotFound;

        _unitOfWork.ProductQuestionAnswers.Delete(answer);

        await _unitOfWork.SaveChangesAsync();

        return ProductQuestionAndAnswerActionResult.Success;
    }

    public async Task<ProductQuestionAndAnswerActionResult> ApproveAsync(int answerId)
    {
        var answer = await _unitOfWork.ProductQuestionAnswers.GetByIdAsync(answerId);

        if (answer is null)
            return ProductQuestionAndAnswerActionResult.NotFound;

        if (answer.Status != ProductQuestionAndAnswerStatus.Pending)
            return ProductQuestionAndAnswerActionResult.Conflict;

        answer.Status = ProductQuestionAndAnswerStatus.Approved;
        answer.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();

        return ProductQuestionAndAnswerActionResult.Success;
    }

    public async Task<ProductQuestionAndAnswerActionResult> RejectAsync(int answerId)
    {
        var answer = await _unitOfWork.ProductQuestionAnswers.GetByIdAsync(answerId);

        if (answer is null)
            return ProductQuestionAndAnswerActionResult.NotFound;

        if (answer.Status != ProductQuestionAndAnswerStatus.Pending)
            return ProductQuestionAndAnswerActionResult.Conflict;

        answer.Status = ProductQuestionAndAnswerStatus.Rejected;
        answer.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();

        return ProductQuestionAndAnswerActionResult.Success;
    }

    public async Task<PagedResult<ProductQuestionAnswerDto>> GetByStatusAsync(
        ProductQuestionAndAnswerStatus status,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.ProductQuestionAnswers
            .GetByStatusPagedAsync(status, request, cancellationToken);

        var answers = _mapper.Map<List<ProductQuestionAnswerDto>>(result.Items);

        await EnrichWithReactionsAsync(answers, null);

        return new PagedResult<ProductQuestionAnswerDto>
        {
            Items = answers,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    private async Task EnrichWithReactionsAsync(List<ProductQuestionAnswerDto> answers, int? userId)
    {
        if (answers.Count == 0)
            return;

        var answerIds = answers
            .Select(a => a.ProductQuestionAnswerId)
            .ToList();

        var counts = await _unitOfWork.ProductQuestionAnswerReactions
            .GetCountsByAnswerIdsAsync(answerIds);

        var countsDictionary = counts.ToDictionary(
            r => r.ProductQuestionAnswerId);

        Dictionary<int, bool> userReactions = new();

        if (userId.HasValue)
        {
            userReactions = await _unitOfWork.ProductQuestionAnswerReactions
                .GetUserReactionsByAnswerIdsAsync(
                    answerIds,
                    userId.Value);
        }

        foreach (var answer in answers)
        {
            if (countsDictionary.TryGetValue(
                    answer.ProductQuestionAnswerId,
                    out var count))
            {
                answer.LikeCount = count.LikeCount;
                answer.DislikeCount = count.DislikeCount;
            }

            if (userReactions.TryGetValue(
                    answer.ProductQuestionAnswerId,
                    out var isLike))
            {
                answer.CurrentUserReaction = isLike;
            }
        }
    }
}