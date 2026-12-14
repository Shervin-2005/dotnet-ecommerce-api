using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ReturnRequestImageConfiguration : IEntityTypeConfiguration<ReturnRequestImage>
{
    public void Configure(EntityTypeBuilder<ReturnRequestImage> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ImageUrl)
            .IsRequired()
            .HasMaxLength(1000);
        
        builder.Property(i => i.DisplayOrder)
            .IsRequired()
            .HasDefaultValue(0);
        
        builder.Property(x => x.UploadedAt)
            .IsRequired();

        builder.HasIndex(x => x.ReturnRequestItemId);
    }
}