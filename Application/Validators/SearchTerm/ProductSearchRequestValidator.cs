using Application.DTOs.Product;
using Application.DTOs.SearchTerm;
using Application.Validators.Product;
using FluentValidation;

namespace Application.Validators.SearchTerm;

public class ProductSearchRequestValidator : AbstractValidator<ProductSearchRequest>
{
    public ProductSearchRequestValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(100)
            .When(x => x.Search is not null);

        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .When(x => x.CategoryId.HasValue);

        RuleFor(x => x.BrandId)
            .GreaterThan(0)
            .When(x => x.BrandId.HasValue);

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinPrice.HasValue);

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxPrice.HasValue);

        RuleFor(x => x)
            .Must(x =>
                !x.MinPrice.HasValue ||
                !x.MaxPrice.HasValue ||
                x.MinPrice.Value <= x.MaxPrice.Value)
            .WithMessage("Minimum price cannot exceed maximum price.");

        RuleFor(x => x.SortBy)
            .Must(value =>
                !string.IsNullOrWhiteSpace(value) &&
                new[] { "relevance", "name", "price" }
                    .Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortBy must be relevance, name, or price.");

        RuleFor(x => x.SortOrder)
            .Must(value =>
                !string.IsNullOrWhiteSpace(value) &&
                new[] { "asc", "desc" }
                    .Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortOrder must be asc or desc.");

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50);
        
        RuleFor(x => x.AttributeFilters)
            .NotNull()
            .Must(filters => filters.Count <= 10)
            .WithMessage("You cannot apply more than 10 attribute filters.");

        RuleForEach(x => x.AttributeFilters)
            .SetValidator(new ProductAttributeFilterRequestValidator());

        RuleFor(x => x.AttributeFilters)
            .Must(filters => filters == null ||
                             filters.Select(f => f.AttributeName.Trim())
                                 .Distinct(StringComparer.OrdinalIgnoreCase)
                                 .Count() == filters.Count)
            .WithMessage("Duplicate attribute filters are not allowed.");
        
        RuleFor(x => x.TagIds)
            .NotNull()
            .WithMessage("Tag IDs cannot be null.");

        RuleForEach(x => x.TagIds)
            .GreaterThan(0)
            .WithMessage("Each tag ID must be greater than zero.");

        RuleFor(x => x.TagIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Duplicate tag IDs are not allowed.");
    }
}