using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ReviewReactionConfiguration : IEntityTypeConfiguration<ReviewReaction>
{
    public void Configure(EntityTypeBuilder<ReviewReaction> builder)
    {
        builder.HasKey(r => r.ReviewReactionId);

        builder.Property(r => r.IsLike)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.HasOne(r => r.ProductReview)
            .WithMany(r => r.Reactions)
            .HasForeignKey(r => r.ProductReviewId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.User)
            .WithMany(u => u.ReviewReactions)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => new { r.ProductReviewId, r.UserId })
            .IsUnique();

        builder.HasIndex(r => new { r.ProductReviewId, r.IsLike });
    }
}