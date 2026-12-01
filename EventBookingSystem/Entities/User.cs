using EventBookingSystem.Entities.Enums;

namespace EventBookingSystem.Entities
{
    public class User : BaseEntity
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public required UserRole Role { get; set; }
        public AccountStatus Status { get; set; } = AccountStatus.Pending;
    }
}

