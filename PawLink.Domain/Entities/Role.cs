using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Roles.
/// </summary>
public sealed class Role : BaseEntity<int>
{
    private Role()
    {
    }

    /// <summary>Maps to RoleName (nvarchar(50), required, unique).</summary>
    public string RoleName { get; private set; } = string.Empty;

    /// <summary>Maps to Description (nvarchar(100), nullable).</summary>
    public string? Description { get; private set; }

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;

    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();
}
