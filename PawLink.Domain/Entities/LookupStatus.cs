using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.LookupStatuses, the reference table that maps numeric status
/// values to display names per table and column.
/// </summary>
public sealed class LookupStatus : BaseEntity<int>
{
    private LookupStatus()
    {
    }

    /// <summary>Maps to TableName (nvarchar(100), required, part of unique key).</summary>
    public string TableName { get; private set; } = string.Empty;

    /// <summary>Maps to ColumnName (nvarchar(100), required, part of unique key).</summary>
    public string ColumnName { get; private set; } = string.Empty;

    /// <summary>
    /// Maps to StatusValue (tinyint, required). Kept as byte because the table
    /// stores values for many unrelated columns.
    /// </summary>
    public byte StatusValue { get; private set; }

    /// <summary>Maps to StatusName (nvarchar(50), required).</summary>
    public string StatusName { get; private set; } = string.Empty;

    /// <summary>Maps to Description (nvarchar(200), nullable).</summary>
    public string? Description { get; private set; }

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;
}
