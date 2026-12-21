using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.ClinicServices.
/// </summary>
public sealed class ClinicService : BaseEntity<int>
{
    private ClinicService()
    {
    }

    /// <summary>Maps to ClinicID (int, required, FK_ClinicServices_Clinics).</summary>
    public int ClinicId { get; private set; }

    /// <summary>Maps to ServiceName (nvarchar(150), required, unique with ClinicID).</summary>
    public string ServiceName { get; private set; } = string.Empty;

    /// <summary>Maps to Description (nvarchar(500), nullable).</summary>
    public string? Description { get; private set; }

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;

    public Clinic Clinic { get; private set; } = null!;
}
