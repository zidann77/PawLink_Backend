using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.MedicalVisit.
/// </summary>
public sealed class MedicalVisit : BaseEntity<long>
{
    private MedicalVisit()
    {
    }

    /// <summary>Maps to PetID (int, required, FK_MedicalVisit_Pets).</summary>
    public int PetId { get; private set; }

    /// <summary>Maps to ClinicID (int, required, FK_MedicalVisit_Clinics).</summary>
    public int ClinicId { get; private set; }

    /// <summary>Maps to AssignmentID (int, nullable, FK_MedicalVisit_Assignments).</summary>
    public int? AssignmentId { get; private set; }

    /// <summary>Maps to VisitDate (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime VisitDate { get; private set; }

    /// <summary>Maps to VisitStatus (tinyint, required, default 0).</summary>
    public VisitStatus VisitStatus { get; private set; } = VisitStatus.Scheduled;

    /// <summary>Maps to Diagnosis (nvarchar(max), nullable).</summary>
    public string? Diagnosis { get; private set; }

    /// <summary>Maps to Notes (nvarchar(max), nullable).</summary>
    public string? Notes { get; private set; }

    /// <summary>Maps to CreatedBy (int, required, FK_MedicalVisit_Users).</summary>
    public int CreatedBy { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    public Pet Pet { get; private set; } = null!;

    public Clinic Clinic { get; private set; } = null!;

    public RescueTaskAssignment? Assignment { get; private set; }

    public User CreatedByUser { get; private set; } = null!;

    public ICollection<MedicalTreatment> Treatments { get; private set; } = new List<MedicalTreatment>();

    public ICollection<Expense> Expenses { get; private set; } = new List<Expense>();
}
