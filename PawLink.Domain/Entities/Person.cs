using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.People.
/// </summary>
public sealed class Person : BaseEntity<int>
{
    private Person()
    {
    }

    /// <summary>Maps to FirstName (nvarchar(100), required).</summary>
    public string FirstName { get; private set; } = string.Empty;

    /// <summary>Maps to LastName (nvarchar(100), required).</summary>
    public string LastName { get; private set; } = string.Empty;

    /// <summary>Maps to Email (nvarchar(150), required, unique).</summary>
    public string Email { get; private set; } = string.Empty;

    /// <summary>Maps to Phone (nvarchar(20), nullable).</summary>
    public string? Phone { get; private set; }

    /// <summary>Maps to CountryID (int, nullable, FK_People_Countries).</summary>
    public int? CountryId { get; private set; }

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public Country? Country { get; private set; }

    /// <summary>
    /// One-to-one with User (UQ_Users_PersonID). A person may exist before a user account.
    /// </summary>
    public User? User { get; private set; }
}
