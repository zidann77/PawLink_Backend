using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Cities.
/// </summary>
public sealed class City : BaseEntity<int>
{
    private City()
    {
    }

    /// <summary>Maps to CityName (nvarchar(50), required, unique with CountryID).</summary>
    public string CityName { get; private set; } = string.Empty;

    /// <summary>Maps to CountryID (int, required, FK_Cities_Countries).</summary>
    public int CountryId { get; private set; }

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;

    public Country Country { get; private set; } = null!;

    public ICollection<Area> Areas { get; private set; } = new List<Area>();

    public ICollection<Clinic> Clinics { get; private set; } = new List<Clinic>();

    public ICollection<Pet> Pets { get; private set; } = new List<Pet>();
}
