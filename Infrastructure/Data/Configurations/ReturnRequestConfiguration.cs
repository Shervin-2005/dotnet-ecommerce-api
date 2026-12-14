using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ReturnRequestConfiguration : IEntityTypeConfiguration<ReturnRequest>
{
    public void Configure(EntityTypeBuilder<ReturnRequest> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReturnNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(x => x.ReturnNumber)
            .IsUnique();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.AdminNote)
            .HasMaxLength(1000);

        builder.Property(x => x.RequestedAt)
            .IsRequired();

        builder.HasOne(x => x.Order)
            .WithMany()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Property(p => p.ImageFolderId)
            .IsRequired();

        builder.HasMany(x => x.Items)
            .WithOne(x => x.ReturnRequest)
            .HasForeignKey(x => x.ReturnRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.UserId, x.RequestedAt });

        builder.HasIndex(x => new { x.Status, x.RequestedAt });
    }
}