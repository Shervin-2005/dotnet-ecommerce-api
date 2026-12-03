using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductQuestionReactionConfiguration
    : IEntityTypeConfiguration<ProductQuestionReaction>
{
    public void Configure(EntityTypeBuilder<ProductQuestionReaction> builder)
    {
        builder.HasKey(r => r.ProductQuestionReactionId);

        builder.Property(r => r.IsLike)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.HasOne(r => r.ProductQuestion)
            .WithMany(q => q.Reactions)
            .HasForeignKey(r => r.ProductQuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => new { r.ProductQuestionId, r.UserId })
            .IsUnique();

        builder.HasIndex(r => new { r.ProductQuestionId, r.IsLike });
    }
}