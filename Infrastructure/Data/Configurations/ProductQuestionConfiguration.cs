using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductQuestionConfiguration : IEntityTypeConfiguration<ProductQuestion>
{
    public void Configure(EntityTypeBuilder<ProductQuestion> builder)
    {
        builder.HasKey(q => q.ProductQuestionId);

        builder.Property(q => q.Question)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(q => q.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(q => q.CreatedAt)
            .IsRequired();

        builder.HasOne(q => q.Product)
            .WithMany()
            .HasForeignKey(q => q.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(q => q.User)
            .WithMany()
            .HasForeignKey(q => q.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(q => new { q.ProductId, Status = q.Status, q.CreatedAt });
    }
}