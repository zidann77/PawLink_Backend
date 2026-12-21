using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.ReportTypes.
/// </summary>
public sealed class ReportType : BaseEntity<int>
{
    private ReportType()
    {
    }

    /// <summary>Maps to TypeName (nvarchar(100), required, unique).</summary>
    public string TypeName { get; private set; } = string.Empty;

    /// <summary>Maps to SeverityLevel (tinyint, required, CHECK 1-5).</summary>
    public byte SeverityLevel { get; private set; }

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;

    public ICollection<RescueReport> RescueReports { get; private set; } = new List<RescueReport>();
}
