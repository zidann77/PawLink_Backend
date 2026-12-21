using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.RescueReports.
/// </summary>
public sealed class RescueReport : BaseEntity<int>
{
    private RescueReport()
    {
    }

    /// <summary>Maps to ReportTypeID (int, required, FK_RescueReports_ReportTypes).</summary>
    public int ReportTypeId { get; private set; }

    /// <summary>Maps to ReportStatus (tinyint, required, default 0).</summary>
    public ReportStatus ReportStatus { get; private set; } = ReportStatus.New;

    /// <summary>Maps to PetID (int, required, FK_RescueReports_Pets).</summary>
    public int PetId { get; private set; }

    /// <summary>Maps to ReviewedBy (int, nullable, FK_RescueReports_ReviewedBy).</summary>
    public int? ReviewedBy { get; private set; }

    /// <summary>Maps to ReviewedAt (datetime2(7), nullable).</summary>
    public DateTime? ReviewedAt { get; private set; }

    /// <summary>Maps to ReviewNotes (nvarchar(250), nullable).</summary>
    public string? ReviewNotes { get; private set; }

    /// <summary>Maps to ReportedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime ReportedAt { get; private set; }

    /// <summary>Maps to ReportedBy (int, required, FK_RescueReports_ReportedBy).</summary>
    public int ReportedBy { get; private set; }

    /// <summary>Maps to Description (nvarchar(max), nullable).</summary>
    public string? Description { get; private set; }

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public ReportType ReportType { get; private set; } = null!;

    public Pet Pet { get; private set; } = null!;

    public User ReportedByUser { get; private set; } = null!;

    public User? ReviewedByUser { get; private set; }

    public ICollection<RescueTask> Tasks { get; private set; } = new List<RescueTask>();
}
