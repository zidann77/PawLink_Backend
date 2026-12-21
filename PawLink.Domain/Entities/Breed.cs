using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Breed (table name is singular in the database).
/// </summary>
public sealed class Breed : BaseEntity<int>
{
    private Breed()
    {
    }

    /// <summary>Maps to BreedName (nvarchar(150), required, unique with SpeciesID).</summary>
    public string BreedName { get; private set; } = string.Empty;

    /// <summary>Maps to SpeciesID (int, required, FK_Breed_Species).</summary>
    public int SpeciesId { get; private set; }

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;

    public Species Species { get; private set; } = null!;

    public ICollection<Pet> Pets { get; private set; } = new List<Pet>();
}
