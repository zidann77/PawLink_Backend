namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.UserRoles. Composite primary key (UserID, RoleID); no single-column Id.
/// </summary>
public sealed class UserRole
{
    private UserRole()
    {
    }

    /// <summary>Maps to UserID (int, PK part, FK_UserRoles_Users).</summary>
    public int UserId { get; private set; }

    /// <summary>Maps to RoleID (int, PK part, FK_UserRoles_Roles).</summary>
    public int RoleId { get; private set; }

    public User User { get; private set; } = null!;

    public Role Role { get; private set; } = null!;
}
