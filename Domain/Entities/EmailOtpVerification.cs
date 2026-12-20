using Domain.Enums;

namespace Domain.Entities
{
    public class EmailOtpVerification
    {
        public int EmailOtpVerificationId { get; set; }
        public string Email { get; set; } = null!;
        public string CodeHash { get; set; } = null!;
        public OtpPurpose Purpose { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
        public int FailedAttempts { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}