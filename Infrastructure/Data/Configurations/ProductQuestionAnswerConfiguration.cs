using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductQuestionAnswerConfiguration : IEntityTypeConfiguration<ProductQuestionAnswer>
{
    public void Configure(EntityTypeBuilder<ProductQuestionAnswer> builder)
    {
        builder.HasKey(a => a.ProductQuestionAnswerId);

        builder.Property(a => a.Answer)
            .IsRequired()
            .HasMaxLength(2000);
        
        builder.Property(q => q.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(a => a.IsOfficial)
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.HasOne(a => a.ProductQuestion)
            .WithMany(q => q.Answers)
            .HasForeignKey(a => a.ProductQuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => new { a.ProductQuestionId, a.CreatedAt });
        
        builder.HasIndex(a => new
        {
            a.ProductQuestionId,
            a.Status,
            a.CreatedAt
        });
    }
}