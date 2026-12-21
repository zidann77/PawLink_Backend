using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Clinics.
/// </summary>
public sealed class Clinic : BaseEntity<int>
{
    private Clinic()
    {
    }

    /// <summary>Maps to ClinicName (nvarchar(150), required).</summary>
    public string ClinicName { get; private set; } = string.Empty;

    /// <summary>Maps to LicenseNumber (nvarchar(50), nullable, unique when not null).</summary>
    public string? LicenseNumber { get; private set; }

    /// <summary>Maps to PhoneNumber (nvarchar(20), required).</summary>
    public string PhoneNumber { get; private set; } = string.Empty;

    /// <summary>Maps to Email (nvarchar(150), nullable).</summary>
    public string? Email { get; private set; }

    /// <summary>Maps to Address (nvarchar(300), required).</summary>
    public string Address { get; private set; } = string.Empty;

    /// <summary>Maps to CityID (int, required, FK_Clinics_Cities).</summary>
    public int CityId { get; private set; }

    /// <summary>Maps to AreaID (int, nullable, FK_Clinics_Areas).</summary>
    public int? AreaId { get; private set; }

    /// <summary>Maps to IsPartner (bit, required, default 0).</summary>
    public bool IsPartner { get; private set; }

    /// <summary>Maps to ClinicStatus (tinyint, required, default 1).</summary>
    public ClinicStatus ClinicStatus { get; private set; } = ClinicStatus.Active;

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Maps to UpdatedAt (datetime2(7), nullable).</summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public City City { get; private set; } = null!;

    public Area? Area { get; private set; }

    public ICollection<ClinicStaff> Staff { get; private set; } = new List<ClinicStaff>();

    public ICollection<ClinicService> Services { get; private set; } = new List<ClinicService>();

    public ICollection<MedicalVisit> MedicalVisits { get; private set; } = new List<MedicalVisit>();

    public ICollection<Expense> Expenses { get; private set; } = new List<Expense>();
}
