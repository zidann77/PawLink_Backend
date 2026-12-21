using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Areas.
/// </summary>
public sealed class Area : BaseEntity<int>
{
    private Area()
    {
    }

    /// <summary>Maps to AreaName (nvarchar(50), required, unique with CityID).</summary>
    public string AreaName { get; private set; } = string.Empty;

    /// <summary>Maps to CityID (int, required, FK_Areas_Cities).</summary>
    public int CityId { get; private set; }

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;

    public City City { get; private set; } = null!;

    public ICollection<Clinic> Clinics { get; private set; } = new List<Clinic>();

    public ICollection<Pet> Pets { get; private set; } = new List<Pet>();
}
