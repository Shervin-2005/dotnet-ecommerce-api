using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class EmailOtpVerificationConfiguration
        : IEntityTypeConfiguration<EmailOtpVerification>
    {
        public void Configure(EntityTypeBuilder<EmailOtpVerification> builder)
        {
            builder.HasKey(e => e.EmailOtpVerificationId);

            builder.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(254);

            builder.Property(e => e.CodeHash)
                .IsRequired()
                .HasMaxLength(64);

            builder.Property(e => e.Purpose)
                .IsRequired();

            builder.Property(e => e.ExpiresAt)
                .IsRequired();

            builder.Property(e => e.IsUsed)
                .IsRequired()
                .HasDefaultValue(false);
            
            builder.Property(e => e.FailedAttempts)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("NOW()");

            builder.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(e => new
            {
                e.UserId,
                e.Email,
                e.Purpose,
                e.CreatedAt
            });
        }
    }
}