using Microsoft.AspNetCore.Identity;

namespace GymManagementSystemG02.Entities
{
    /// <summary>
    /// Session 07 - Identity.
    /// The account that signs in to the system. It is a staff account (front desk, admin),
    /// not a gym member: members are the Member entity and never log in.
    /// IdentityUser already brings Id, UserName, NormalizedUserName, Email, NormalizedEmail,
    /// EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber,
    /// PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled and AccessFailedCount.
    /// We only add what the gym needs on top of that.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
