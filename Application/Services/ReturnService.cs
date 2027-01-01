using Application.DTOs.Common;
using Application.DTOs.ReturnRequest;
using Application.Interfaces.Common;
using Application.Interfaces.ReturnRequest;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ReturnService : IReturnService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IImageStorageService _imageStorageService;
    private readonly IMapper _mapper;
    private readonly ILogger<ReturnService> _logger;

    public ReturnService(
        IUnitOfWork unitOfWork,
        IImageStorageService imageStorageService,
        IMapper mapper,
        ILogger<ReturnService> logger)
    {
        _unitOfWork = unitOfWork;
        _imageStorageService = imageStorageService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ReturnRequestDto>> GetMyReturnsAsync(int userId)
    {
        var returns = await _unitOfWork.ReturnRequests.GetByUserIdAsync(userId);

        return _mapper.Map<IReadOnlyList<ReturnRequestDto>>(returns);
    }

    public async Task<ReturnRequestDto> GetMyReturnByIdAsync(int userId, int returnRequestId)
    {
        var returnRequest = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId);

        if (returnRequest is null || returnRequest.UserId != userId)
            throw new NotFoundException("Return request not found.");

        return _mapper.Map<ReturnRequestDto>(returnRequest);
    }

    public async Task<ReturnRequestDto> GetMyReturnByNumberAsync(int userId, string returnNumber)
    {
        var returnRequest = await _unitOfWork.ReturnRequests.GetByReturnNumberAsync(returnNumber);

        if (returnRequest is null || returnRequest.UserId != userId)
            throw new NotFoundException("Return request not found.");

        return _mapper.Map<ReturnRequestDto>(returnRequest);
    }

    public async Task<PagedResult<ReturnRequestDto>> GetAllAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.ReturnRequests.GetAllWithDetailsAsync(request, cancellationToken);

        var dtos = _mapper.Map<List<ReturnRequestDto>>(result.Items);

        return new PagedResult<ReturnRequestDto>
        {
            Items = dtos,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<ReturnRequestDto> GetByIdAsync(int returnRequestId)
    {
        var returnRequest = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId);

        if (returnRequest is null)
            throw new NotFoundException("Return request not found.");

        return _mapper.Map<ReturnRequestDto>(returnRequest);
    }

    public async Task ApproveAsync(int returnRequestId, string? adminNote)
    {
        var returnRequest = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId);

        if (returnRequest is null)
            throw new NotFoundException("Return request not found.");

        if (returnRequest.Status != ReturnStatus.Requested)
            throw new BadRequestException("Only pending return requests can be approved.");

        returnRequest.Status = ReturnStatus.Approved;
        returnRequest.ApprovedAt = DateTime.UtcNow;
        returnRequest.AdminNote = adminNote;

        _unitOfWork.ReturnRequests.Update(returnRequest);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RejectAsync(int returnRequestId, string adminNote)
    {
        var returnRequest = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId);

        if (returnRequest is null)
            throw new NotFoundException("Return request not found.");

        if (returnRequest.Status != ReturnStatus.Requested)
            throw new BadRequestException("Only pending return requests can be rejected.");

        if (string.IsNullOrWhiteSpace(adminNote))
            throw new BadRequestException("A rejection reason is required.");

        returnRequest.Status = ReturnStatus.Rejected;
        returnRequest.AdminNote = adminNote;

        _unitOfWork.ReturnRequests.Update(returnRequest);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CancelAsync(int userId, int returnRequestId)
    {
        var returnRequest = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId);

        if (returnRequest is null || returnRequest.UserId != userId)
            throw new NotFoundException("Return request not found.");

        if (returnRequest.Status != ReturnStatus.Requested)
            throw new BadRequestException("Only pending return requests can be cancelled.");

        returnRequest.Status = ReturnStatus.Cancelled;

        _unitOfWork.ReturnRequests.Update(returnRequest);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MarkAsInTransitAsync(int returnRequestId)
    {
        var returnRequest = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId);

        if (returnRequest is null) 
            throw new NotFoundException("Return request not found.");

        if (returnRequest.Status != ReturnStatus.Approved)
            throw new BadRequestException("Only approved return requests can be marked as in transit.");

        returnRequest.Status = ReturnStatus.InTransit;

        _unitOfWork.ReturnRequests.Update(returnRequest);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MarkAsReceivedAsync(int returnRequestId)
    {
        var returnRequest = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId);

        if (returnRequest is null)
            throw new NotFoundException("Return request not found.");

        if (returnRequest.Status != ReturnStatus.InTransit)
            throw new BadRequestException("Only return requests in transit can be marked as received.");

        returnRequest.Status = ReturnStatus.Received;
        returnRequest.ReceivedAt = DateTime.UtcNow;

        _unitOfWork.ReturnRequests.Update(returnRequest);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MarkAsRefundedAsync(int returnRequestId)
    {
        var returnRequest = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId);

        if (returnRequest is null)
            throw new NotFoundException("Return request not found.");

        if (returnRequest.Status != ReturnStatus.Inspected)
            throw new BadRequestException("Only inspected return requests can be marked as refunded.");

        var totalRefundAmount = returnRequest.Items.Sum(x => x.RefundAmount);

        if (totalRefundAmount <= 0)
            throw new BadRequestException("The total refund amount must be greater than zero.");

        returnRequest.Status = ReturnStatus.Refunded;

        _unitOfWork.ReturnRequests.Update(returnRequest);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CompleteInspectionAsync(int returnRequestId, List<InspectReturnItemDto> items, string? adminNote)
    {
        var returnRequest = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId);

        if (returnRequest is null)
            throw new NotFoundException("Return request not found.");

        if (returnRequest.Status != ReturnStatus.Received)
            throw new BadRequestException("Only received return requests can be inspected.");

        if (items is null || items.Count == 0)
            throw new BadRequestException("At least one inspection result is required.");

        if (items.Select(x => x.ReturnRequestItemId).Distinct().Count() != items.Count)
        {
            throw new BadRequestException("Duplicate return items are not allowed.");
        }

        if (items.Count != returnRequest.Items.Count ||
            returnRequest.Items.Any(
                x => !items.Any(i => i.ReturnRequestItemId == x.Id)))
        {
            throw new BadRequestException("Inspection results must be provided for every returned item.");
        }

        foreach (var inspection in items)
        {
            var returnItem = returnRequest.Items
                .First(x => x.Id == inspection.ReturnRequestItemId);

            if (inspection.RefundAmount < 0 || inspection.RefundAmount > returnItem.RefundAmount)
            {
                throw new BadRequestException($"Invalid refund amount for return item {returnItem.Id}.");
            }

            returnItem.RefundAmount = inspection.RefundAmount;
            returnItem.IsRestockable = inspection.IsRestockable;

            _unitOfWork.ReturnRequestItems.Update(returnItem);
        }

        returnRequest.Status = ReturnStatus.Inspected;
        returnRequest.AdminNote = adminNote;

        _unitOfWork.ReturnRequests.Update(returnRequest);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CompleteAsync(int returnRequestId)
    {
        var returnRequest = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId);

        if (returnRequest is null)
            throw new NotFoundException("Return request not found.");

        if (returnRequest.Status != ReturnStatus.Refunded)
            throw new BadRequestException("Only refunded return requests can be completed.");

        var products = new Dictionary<int, Product>();

        foreach (var returnItem in returnRequest.Items)
        {
            if (!returnItem.IsRestockable)
                continue;

            var orderItem = returnItem.OrderItem;

            if (!products.TryGetValue(orderItem.ProductId, out var product))
            {
                product = await _unitOfWork.Products.GetByIdWithVariantsAsync(orderItem.ProductId);

                if (product is null) 
                    throw new NotFoundException($"Product with ID {orderItem.ProductId} not found.");

                products.Add(product.ProductId, product);
            }

            if (orderItem.ProductVariantId.HasValue)
            {
                var variant = product.Variants.FirstOrDefault(x => x.ProductVariantId == orderItem.ProductVariantId.Value);
                if (variant is null)
                    throw new NotFoundException("Product variant not found.");

                variant.StockQuantity = checked(variant.StockQuantity + returnItem.Quantity);
            }
            else
            {
                product.StockQuantity = checked(product.StockQuantity + returnItem.Quantity);
            }
        }

        returnRequest.Status = ReturnStatus.Completed;
        returnRequest.CompletedAt = DateTime.UtcNow;

        _unitOfWork.ReturnRequests.Update(returnRequest);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<ReturnRequestDto> CreateAsync(int userId, CreateReturnRequestDto dto)
    {
        var order = await _unitOfWork.Orders.GetByIdWithItemsAsync(dto.OrderId);

        if (order is null || order.UserId != userId)
            throw new NotFoundException("Order not found.");

        if (order.Status != OrderStatus.Delivered)
            throw new BadRequestException("Only delivered orders can be returned.");

        var returnRequest = new ReturnRequest
        {
            ReturnNumber = $"RET-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            OrderId = order.OrderId,
            UserId = userId,
            Status = ReturnStatus.Requested,
            RequestedAt = DateTime.UtcNow, 
            ImageFolderId = Guid.NewGuid()
        };

        foreach (var itemDto in dto.Items)
        {
            var orderItem = order.Items
                .FirstOrDefault(x => x.OrderItemId == itemDto.OrderItemId);

            if (orderItem is null)
                throw new BadRequestException("One or more items do not belong to this order.");

            var alreadyReturned = await _unitOfWork.ReturnRequests.GetReservedOrReturnedQuantityAsync(orderItem.OrderItemId);

            var remainingQuantity = orderItem.Quantity - alreadyReturned;

            if (itemDto.Quantity > remainingQuantity)
            {
                throw new BadRequestException($"Only {remainingQuantity} units can be returned for {orderItem.ProductName}.");
            }

            returnRequest.Items.Add(new ReturnRequestItem
            {
                OrderItemId = orderItem.OrderItemId,
                Quantity = itemDto.Quantity,
                Reason = itemDto.Reason,
                Description = itemDto.Description,
                RefundAmount = orderItem.UnitPrice * itemDto.Quantity
            });
        }

        var uploadedImageUrls = new List<string>();
        var databaseSaved = false;

        try
        {
            foreach (var itemDto in dto.Items)
            {
                var requestItem = returnRequest.Items.First(x => x.OrderItemId == itemDto.OrderItemId);

                foreach (var image in itemDto.Images)
                {
                    var extension = Path.GetExtension(image.ImageName);

                    var fileName = $"image-{Guid.NewGuid():N}{extension}";

                    if (image.Image.CanSeek) 
                        image.Image.Position = 0;

                    var imageUrl = await _imageStorageService.UploadAsync(
                        image.Image,
                        $"ReturnRequests/{returnRequest.ImageFolderId}/{requestItem.OrderItemId}",
                        fileName,
                        image.ContentType);

                    uploadedImageUrls.Add(imageUrl);

                    requestItem.Images.Add(new ReturnRequestImage
                    {
                        ImageUrl = imageUrl,
                        UploadedAt = DateTime.UtcNow
                    });
                }
            }

            await _unitOfWork.ReturnRequests.AddAsync(returnRequest);
            await _unitOfWork.SaveChangesAsync();

            databaseSaved = true;

            var savedRequest = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequest.Id);

            return _mapper.Map<ReturnRequestDto>(savedRequest);
        }
        catch
        {
            // Only delete uploaded images if database persistence failed.
            if (!databaseSaved)
            {
                foreach (var imageUrl in uploadedImageUrls)
                {
                    await TryDeleteImageAsync(imageUrl);
                }
            }

            throw;
        }
    }

    private async Task TryDeleteImageAsync(string imageUrl)
    {
        try
        {
            await _imageStorageService.DeleteAsync(imageUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete return request image: {ImageUrl}", imageUrl);
        }
    }
}
