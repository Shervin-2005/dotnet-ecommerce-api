using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class FavoriteProductConfiguration : IEntityTypeConfiguration<FavoriteProduct>
{
    public void Configure(EntityTypeBuilder<FavoriteProduct> builder)
    {
        builder.HasKey(fp => fp.FavoriteProductId);

        builder.Property(fp => fp.CreatedAt)
            .IsRequired();

        builder.HasOne(fp => fp.User)
            .WithMany()
            .HasForeignKey(fp => fp.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(fp => fp.Product)
            .WithMany()
            .HasForeignKey(fp => fp.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(fp => new { fp.UserId, fp.ProductId })
            .IsUnique();

        builder.HasIndex(fp => new { fp.UserId, fp.CreatedAt });
    }
}