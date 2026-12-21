using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.PetImages.
/// </summary>
public sealed class PetImage : BaseEntity<int>
{
    private PetImage()
    {
    }

    /// <summary>Maps to ImageURL (nvarchar(250), required).</summary>
    public string ImageUrl { get; private set; } = string.Empty;

    /// <summary>Maps to Caption (nvarchar(250), nullable).</summary>
    public string? Caption { get; private set; }

    /// <summary>Maps to IsPrimary (bit, required, default 0, at most one primary per pet).</summary>
    public bool IsPrimary { get; private set; }

    /// <summary>Maps to PetID (int, required, FK_PetImages_Pets).</summary>
    public int PetId { get; private set; }

    public Pet Pet { get; private set; } = null!;
}
