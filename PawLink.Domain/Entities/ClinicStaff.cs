using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.ClinicStaff. Composite primary key (ClinicID, UserID); no single-column Id.
/// </summary>
public sealed class ClinicStaff
{
    private ClinicStaff()
    {
    }

    /// <summary>Maps to ClinicID (int, PK part, FK_ClinicStaff_Clinics).</summary>
    public int ClinicId { get; private set; }

    /// <summary>Maps to UserID (int, PK part, FK_ClinicStaff_Users).</summary>
    public int UserId { get; private set; }

    /// <summary>Maps to StaffRole (tinyint, required, CHECK 1-4).</summary>
    public StaffRole StaffRole { get; private set; }

    /// <summary>Maps to StaffStatus (tinyint, required, default 1).</summary>
    public StaffStatus StaffStatus { get; private set; } = StaffStatus.Active;

    /// <summary>Maps to JoinedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime JoinedAt { get; private set; }

    public Clinic Clinic { get; private set; } = null!;

    public User User { get; private set; } = null!;
}
