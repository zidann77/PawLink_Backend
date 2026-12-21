using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.RescueTaskAssignments.
/// </summary>
public sealed class RescueTaskAssignment : BaseEntity<int>
{
    private RescueTaskAssignment()
    {
    }

    /// <summary>Maps to TaskID (int, required, FK_RescueTaskAssignments_RescueTasks).</summary>
    public int TaskId { get; private set; }

    /// <summary>Maps to VolunteerID (int, required, FK_RescueTaskAssignments_Users_Volunteer).</summary>
    public int VolunteerId { get; private set; }

    /// <summary>Maps to CompletedAt (datetime2(7), nullable).</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Maps to AssignedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime AssignedAt { get; private set; }

    /// <summary>Maps to RespondedAt (datetime2(7), nullable).</summary>
    public DateTime? RespondedAt { get; private set; }

    /// <summary>Maps to ApplicationID (int, required, unique, FK_RescueTaskAssignments_RescueTaskApplications).</summary>
    public int ApplicationId { get; private set; }

    /// <summary>Maps to AssignmentStatus (tinyint, required, default 1).</summary>
    public AssignmentStatus AssignmentStatus { get; private set; } = AssignmentStatus.Active;

    public RescueTask Task { get; private set; } = null!;

    public User Volunteer { get; private set; } = null!;

    public RescueTaskApplication Application { get; private set; } = null!;

    public ICollection<Expense> Expenses { get; private set; } = new List<Expense>();

    public ICollection<MedicalVisit> MedicalVisits { get; private set; } = new List<MedicalVisit>();
}
