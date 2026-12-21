using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Species.
/// </summary>
public sealed class Species : BaseEntity<int>
{
    private Species()
    {
    }

    /// <summary>Maps to SpeciesName (nvarchar(100), required, unique).</summary>
    public string SpeciesName { get; private set; } = string.Empty;

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;

    public ICollection<Breed> Breeds { get; private set; } = new List<Breed>();
}
