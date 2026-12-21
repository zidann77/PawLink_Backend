using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Pets.
/// </summary>
public sealed class Pet : BaseEntity<int>
{
    private Pet()
    {
    }

    /// <summary>Maps to PetName (nvarchar(100), nullable).</summary>
    public string? PetName { get; private set; }

    /// <summary>Maps to BreedID (int, required, FK_Pets_Breed).</summary>
    public int BreedId { get; private set; }

    /// <summary>
    /// Maps to Gender (char(1), nullable, CHECK M/F/U). No PetGender enum is defined
    /// because the confirmed lookup data did not include this column.
    /// </summary>
    public string? Gender { get; private set; }

    /// <summary>Maps to EstimatedAge (nvarchar(50), nullable).</summary>
    public string? EstimatedAge { get; private set; }

    /// <summary>Maps to IsNeutered (bit, nullable).</summary>
    public bool? IsNeutered { get; private set; }

    /// <summary>Maps to IsVaccinated (bit, nullable).</summary>
    public bool? IsVaccinated { get; private set; }

    /// <summary>Maps to CurrentStatus (tinyint, required, default 0).</summary>
    public PetStatus CurrentStatus { get; private set; } = PetStatus.Available;

    /// <summary>Maps to MicrochipNumber (nvarchar(30), nullable, unique when not null).</summary>
    public string? MicrochipNumber { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Maps to UpdatedAt (datetime2(7), nullable).</summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>Maps to CountryID (int, required, FK_Pets_Countries).</summary>
    public int CountryId { get; private set; }

    /// <summary>Maps to CityID (int, required, FK_Pets_Cities).</summary>
    public int CityId { get; private set; }

    /// <summary>Maps to AreaID (int, nullable, FK_Pets_Areas).</summary>
    public int? AreaId { get; private set; }

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public Breed Breed { get; private set; } = null!;

    public Country Country { get; private set; } = null!;

    public City City { get; private set; } = null!;

    public Area? Area { get; private set; }

    public ICollection<PetImage> Images { get; private set; } = new List<PetImage>();

    public ICollection<RescueReport> RescueReports { get; private set; } = new List<RescueReport>();

    public ICollection<MedicalVisit> MedicalVisits { get; private set; } = new List<MedicalVisit>();

    public ICollection<Expense> Expenses { get; private set; } = new List<Expense>();
}
