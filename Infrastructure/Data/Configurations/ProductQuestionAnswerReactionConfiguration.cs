using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductQuestionAnswerReactionConfiguration
    : IEntityTypeConfiguration<ProductQuestionAnswerReaction>
{
    public void Configure(EntityTypeBuilder<ProductQuestionAnswerReaction> builder)
    {
        builder.HasKey(r => r.ProductQuestionAnswerReactionId);

        builder.Property(r => r.IsLike)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.HasOne(r => r.ProductQuestionAnswer)
            .WithMany(a => a.Reactions)
            .HasForeignKey(r => r.ProductQuestionAnswerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => new { r.ProductQuestionAnswerId, r.UserId })
            .IsUnique();

        builder.HasIndex(r => new { r.ProductQuestionAnswerId, r.IsLike });
    }
}