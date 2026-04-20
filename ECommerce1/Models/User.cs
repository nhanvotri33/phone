
namespace ECommerce1.Models
{
    public class User
    {
        public Guid Id { get; set; }

        // Identity
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        // Authorization
        public string Role { get; set; } // "Admin", "User", ...

        // Account state
        public bool IsActive { get; set; } = true;
        public bool IsEmailVerified { get; set; } = false;

        // Security
        public int FailedLoginCount { get; set; } = 0;
        public DateTime? LockoutEnd { get; set; }

        // Audit
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }

        // Navigation
        public ICollection<RefreshToken>? RefreshTokens { get; set; }
    }
}
