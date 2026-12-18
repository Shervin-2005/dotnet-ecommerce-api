using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(r => r.ProductReviewId);
 
            builder.Property(r => r.Comment)
                .IsRequired()
                .HasMaxLength(2000);
            
            builder.HasIndex(r => new { r.ProductId, r.UserId })
                .IsUnique();
            
            builder.Property(r => r.Rating)
                .IsRequired(false);

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_ProductReview_Rating_Range",
                "\"Rating\" IS NULL OR (\"Rating\" >= 1 AND \"Rating\" <= 5)"
            )); 
            
            builder.HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
 
            builder.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}

