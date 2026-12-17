namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// User
/// </summary>
public class User : AppEntity
{
    #region Social Network IDs (used for authentication)
    public string? GoogleUserId { get; set; }
    public string? LinkedinUserId { get; set; }
    public string? FacebookUserId { get; set; }
    public long? BaleUserId { get; set; }
    #endregion

    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime CreatedAt { get; set; }

    public string? Email { get; set; }
    public bool IsEmailVerified { get; set; }

    /// <summary>
    /// Mobile number in E.164 standard format
    /// </summary>
    public string? MobileNumber { get; set; }

    /// <summary>
    /// User avatar object key in public bucket
    /// </summary>
    public string? AvatarObjectKey { get; set; }

    public int? LastOtp { get; set; }
    public DateTime? OtpExpireDate { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public bool IsLockedOut { get; set; }
    public DateTime? LockoutEnd { get; set; }
    public int AccessFailedCount { get; set; }

    #region Navigations
    public List<Role> Roles { get; set; } = new();
    #endregion

    public string DisplayName => $"{FirstName} {LastName}";

    public User()
    {
    }

    public User(string mobileNumber, string? firstName, string? lastName = default)
    {
        CreatedAt = DateTime.UtcNow;
        MobileNumber = mobileNumber;
        FirstName = firstName;
        LastName = lastName;
    }

    public bool IsInRole(Role role)
    {
        return Roles.Any(r => r.Code == role.Code);
    }
}
