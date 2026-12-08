using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class SearchTermConfiguration : IEntityTypeConfiguration<SearchTerm>
{
    public void Configure(EntityTypeBuilder<SearchTerm> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Term)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.NormalizedTerm)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.NormalizedTerm)
            .IsUnique();

        builder.Property(x => x.SearchCount)
            .HasDefaultValue(0L);

        builder.Property(x => x.LastSearchedAt)
            .IsRequired();
    }
}