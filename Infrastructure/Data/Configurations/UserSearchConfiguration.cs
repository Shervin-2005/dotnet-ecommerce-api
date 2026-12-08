using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class UserSearchConfiguration : IEntityTypeConfiguration<UserSearch>
{
    public void Configure(EntityTypeBuilder<UserSearch> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Term)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.NormalizedTerm)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.SearchedAt)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.UserId, x.NormalizedTerm })
            .IsUnique();

        builder.HasIndex(x => new { x.UserId, x.SearchedAt });
    }
}