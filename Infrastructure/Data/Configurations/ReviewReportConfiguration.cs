using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ReviewReportConfiguration : IEntityTypeConfiguration<ReviewReport>
{
    public void Configure(EntityTypeBuilder<ReviewReport> builder)
    {
        builder.HasKey(r => r.ReviewReportId);

        builder.Property(r => r.Reason)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(r => r.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(r => r.Description)
            .HasMaxLength(500);

        builder.Property(r => r.ReportedReviewComment)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(r => r.CreatedAt)
            .IsRequired();
        
        builder.HasOne(r => r.ProductReview)
            .WithMany(r => r.Reports)
            .HasForeignKey(r => r.ProductReviewId)
            .OnDelete(DeleteBehavior.SetNull);
        
        builder.HasOne(r => r.ReporterUser)
            .WithMany()
            .HasForeignKey(r => r.ReporterUserId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(r => new
            {
                r.ProductReviewId,
                r.ReporterUserId
            })
            .IsUnique();
        
        builder.HasIndex(r => new
        {
            r.Status,
            r.CreatedAt
        });
    }
}