using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.AuditLog.
/// </summary>
public sealed class AuditLog : BaseEntity<long>
{
    private AuditLog()
    {
    }

    /// <summary>Maps to UserID (int, nullable, FK_AuditLog_Users).</summary>
    public int? UserId { get; private set; }

    /// <summary>Maps to TableName (nvarchar(100), required).</summary>
    public string TableName { get; private set; } = string.Empty;

    /// <summary>Maps to RecordID (bigint, required).</summary>
    public long RecordId { get; private set; }

    /// <summary>
    /// Maps to Action (nvarchar(20), required, CHECK INSERT/UPDATE/DELETE/RESTORE).
    /// Kept as string because no confirmed AuditAction enum values were supplied.
    /// </summary>
    public string Action { get; private set; } = string.Empty;

    /// <summary>Maps to OldValues (nvarchar(max), nullable).</summary>
    public string? OldValues { get; private set; }

    /// <summary>Maps to NewValues (nvarchar(max), nullable).</summary>
    public string? NewValues { get; private set; }

    /// <summary>Maps to IPAddress (nvarchar(45), nullable).</summary>
    public string? IpAddress { get; private set; }

    /// <summary>Maps to UserAgent (nvarchar(500), nullable).</summary>
    public string? UserAgent { get; private set; }

    /// <summary>Maps to PerformedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime PerformedAt { get; private set; }

    public User? User { get; private set; }
}
