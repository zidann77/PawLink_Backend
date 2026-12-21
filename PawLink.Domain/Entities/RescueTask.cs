using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.RescueTasks.
/// </summary>
public sealed class RescueTask : BaseEntity<int>
{
    private RescueTask()
    {
    }

    /// <summary>Maps to ReportID (int, required, FK_RescueTasks_RescueReports).</summary>
    public int ReportId { get; private set; }

    /// <summary>Maps to TaskTitle (nvarchar(100), required).</summary>
    public string TaskTitle { get; private set; } = string.Empty;

    /// <summary>Maps to TaskStatus (tinyint, required, default 0).</summary>
    public RescueTaskStatus TaskStatus { get; private set; } = RescueTaskStatus.Open;

    /// <summary>Maps to CreatedBy (int, required, FK_RescueTasks_Users).</summary>
    public int CreatedBy { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Maps to CompletedAt (datetime2(7), nullable).</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public RescueReport Report { get; private set; } = null!;

    public User CreatedByUser { get; private set; } = null!;

    public ICollection<RescueTaskApplication> Applications { get; private set; } = new List<RescueTaskApplication>();

    public ICollection<RescueTaskAssignment> Assignments { get; private set; } = new List<RescueTaskAssignment>();
}
