using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Countries.
/// </summary>
public sealed class Country : BaseEntity<int>
{
    private Country()
    {
    }

    /// <summary>Maps to CountryName (nvarchar(50), required, unique).</summary>
    public string CountryName { get; private set; } = string.Empty;

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;

    public ICollection<City> Cities { get; private set; } = new List<City>();

    public ICollection<Person> People { get; private set; } = new List<Person>();

    public ICollection<Pet> Pets { get; private set; } = new List<Pet>();
}
