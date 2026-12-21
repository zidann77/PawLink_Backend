using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Vendors.
/// </summary>
public sealed class Vendor : BaseEntity<int>
{
    private Vendor()
    {
    }

    /// <summary>Maps to VendorName (nvarchar(150), required).</summary>
    public string VendorName { get; private set; } = string.Empty;

    /// <summary>Maps to PhoneNumber (nvarchar(20), nullable).</summary>
    public string? PhoneNumber { get; private set; }

    /// <summary>Maps to Email (nvarchar(150), nullable).</summary>
    public string? Email { get; private set; }

    /// <summary>Maps to Address (nvarchar(300), nullable).</summary>
    public string? Address { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public ICollection<Expense> Expenses { get; private set; } = new List<Expense>();
}
