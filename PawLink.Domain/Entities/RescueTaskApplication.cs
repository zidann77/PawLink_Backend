using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.RescueTaskApplications.
/// </summary>
public sealed class RescueTaskApplication : BaseEntity<int>
{
    private RescueTaskApplication()
    {
    }

    /// <summary>Maps to ApplicationDate (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime ApplicationDate { get; private set; }

    /// <summary>Maps to ApplicantID (int, required, FK_RescueTaskApplications_Applicant).</summary>
    public int ApplicantId { get; private set; }

    /// <summary>Maps to TaskID (int, required, FK_RescueTaskApplications_RescueTasks).</summary>
    public int TaskId { get; private set; }

    /// <summary>Maps to ApplicationStatus (tinyint, required, default 0).</summary>
    public ApplicationStatus ApplicationStatus { get; private set; } = ApplicationStatus.Pending;

    /// <summary>Maps to ReviewedBy (int, nullable, FK_RescueTaskApplications_ReviewedBy).</summary>
    public int? ReviewedBy { get; private set; }

    public RescueTask Task { get; private set; } = null!;

    public User Applicant { get; private set; } = null!;

    public User? ReviewedByUser { get; private set; }

    /// <summary>
    /// One-to-one with RescueTaskAssignment (UQ_RescueTaskAssignments_ApplicationID).
    /// </summary>
    public RescueTaskAssignment? Assignment { get; private set; }
}
