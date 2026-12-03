using Application.DTOs.Common;
using Application.DTOs.ProductQuestionAndAnswer;
using Domain.Enums;
using Application.Interfaces.Common;
using Application.Interfaces.ProductQuestionAndAnswer;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services;

public class ProductQuestionService : IProductQuestionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductQuestionService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductQuestionDto>> GetByProductAsync(
        int productId,
        PaginationRequest request,
        CancellationToken cancellationToken = default,
        int? userId = null)
    {
        var result = await _unitOfWork.ProductQuestions.GetByProductPagedAsync(productId, request, cancellationToken);

        var questions = _mapper.Map<List<ProductQuestionDto>>(result.Items);

        await EnrichWithReactionsAsync(questions, userId);

        return new PagedResult<ProductQuestionDto>
        {
            Items = questions,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<PagedResult<ProductQuestionDto>> GetByStatusAsync(
        ProductQuestionAndAnswerStatus andAnswerStatus,
        PaginationRequest request,
        CancellationToken cancellationToken = default,
        int? userId = null)
    {
        var result = await _unitOfWork.ProductQuestions
            .GetByStatusPagedAsync(andAnswerStatus, request, cancellationToken);

        var questions = _mapper.Map<List<ProductQuestionDto>>(result.Items);

        await EnrichWithReactionsAsync(questions, userId);

        return new PagedResult<ProductQuestionDto>
        {
            Items = questions,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<ProductQuestionDto> GetByIdAsync(
        int questionId,
        CancellationToken cancellationToken = default,
        int? userId = null)
    {
        var question = await _unitOfWork.ProductQuestions
            .GetByIdWithDetailsAsync(questionId, cancellationToken);

        if (question is null || question.Status != ProductQuestionAndAnswerStatus.Approved)
            throw new NotFoundException("Question not found.");
        

        var dto = _mapper.Map<ProductQuestionDto>(question);

        await EnrichWithReactionsAsync(new List<ProductQuestionDto> { dto }, userId);

        return dto;
    }

    public async Task<ProductQuestionDto> CreateAsync(
        int productId,
        int userId,
        CreateProductQuestionDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId);

        if (product is null)
            throw new NotFoundException("Product not found.");

        var question = new ProductQuestion
        {
            ProductId = productId,
            UserId = userId,
            Question = dto.Question.Trim(),
            Status = ProductQuestionAndAnswerStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.ProductQuestions.AddAsync(question);
        await _unitOfWork.SaveChangesAsync();

        var createdQuestion = await _unitOfWork.ProductQuestions
            .GetByIdWithDetailsAsync(question.ProductQuestionId);

        return _mapper.Map<ProductQuestionDto>(createdQuestion);
    }

    public async Task<ProductQuestionAndAnswerActionResult> UpdateAsync(
        int questionId,
        int userId,
        UpdateProductQuestionDto dto)
    {
        var question = await _unitOfWork.ProductQuestions.GetByIdForUserAsync(questionId, userId);

        if (question is null)
        {
            var existingQuestion = await _unitOfWork.ProductQuestions
                .GetByIdWithDetailsAsync(questionId);

            return existingQuestion is null
                ? ProductQuestionAndAnswerActionResult.NotFound
                : ProductQuestionAndAnswerActionResult.Forbidden;
        }

        question.Question = dto.Question.Trim();

        // Edited questions must be reviewed again.
        question.Status = ProductQuestionAndAnswerStatus.Pending;
        question.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();

        return ProductQuestionAndAnswerActionResult.Success;
    }

    public async Task<ProductQuestionAndAnswerActionResult> DeleteAsync(int questionId, int userId)
    {
        var question = await _unitOfWork.ProductQuestions.GetByIdForUserAsync(questionId, userId);

        if (question is null)
        {
            var existingQuestion = await _unitOfWork.ProductQuestions
                .GetByIdWithDetailsAsync(questionId);

            return existingQuestion is null
                ? ProductQuestionAndAnswerActionResult.NotFound
                : ProductQuestionAndAnswerActionResult.Forbidden;
        }

        _unitOfWork.ProductQuestions.Delete(question);

        await _unitOfWork.SaveChangesAsync();

        return ProductQuestionAndAnswerActionResult.Success;
    }

    public async Task<ProductQuestionAndAnswerActionResult> AdminDeleteAsync(int questionId)
    {
        var question = await _unitOfWork.ProductQuestions.GetByIdAsync(questionId);

        if (question is null)
            return ProductQuestionAndAnswerActionResult.NotFound;

        _unitOfWork.ProductQuestions.Delete(question);

        await _unitOfWork.SaveChangesAsync();

        return ProductQuestionAndAnswerActionResult.Success;
    }

    public async Task<ProductQuestionAndAnswerActionResult> ApproveAsync(int questionId)
    {
        var question = await _unitOfWork.ProductQuestions.GetByIdAsync(questionId);

        if (question is null)
            return ProductQuestionAndAnswerActionResult.NotFound;

        if (question.Status != ProductQuestionAndAnswerStatus.Pending)
            return ProductQuestionAndAnswerActionResult.Conflict;

        question.Status = ProductQuestionAndAnswerStatus.Approved;
        question.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();

        return ProductQuestionAndAnswerActionResult.Success;
    }

    public async Task<ProductQuestionAndAnswerActionResult> RejectAsync(int questionId)
    {
        var question = await _unitOfWork.ProductQuestions.GetByIdAsync(questionId);

        if (question is null)
            return ProductQuestionAndAnswerActionResult.NotFound;

        if (question.Status != ProductQuestionAndAnswerStatus.Pending)
            return ProductQuestionAndAnswerActionResult.Conflict;

        question.Status = ProductQuestionAndAnswerStatus.Rejected;
        question.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();

        return ProductQuestionAndAnswerActionResult.Success;
    }
    
    private async Task EnrichWithReactionsAsync(List<ProductQuestionDto> questions, int? userId)
    {
        if (questions.Count == 0)
            return;

        var questionIds = questions
            .Select(q => q.ProductQuestionId)
            .ToList();

        var counts = await _unitOfWork.ProductQuestionReactions
            .GetCountsByQuestionIdsAsync(questionIds);

        var countsDictionary = counts.ToDictionary(r => r.ProductQuestionId);

        Dictionary<int, bool> userReactions = new();

        if (userId.HasValue)
        {
            userReactions = await _unitOfWork.ProductQuestionReactions
                .GetUserReactionsByQuestionIdsAsync(questionIds, userId.Value);
        }

        foreach (var question in questions)
        {
            if (countsDictionary.TryGetValue(question.ProductQuestionId, out var count))
            {
                question.LikeCount = count.LikeCount;
                question.DislikeCount = count.DislikeCount;
            }

            if (userReactions.TryGetValue(question.ProductQuestionId, out var isLike))
            {
                question.CurrentUserReaction = isLike;
            }
        }
    }
}