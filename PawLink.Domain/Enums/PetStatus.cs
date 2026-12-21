namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.Pets.CurrentStatus (tinyint, CHECK 0-5).
/// The entity property is expected to keep the SQL column name CurrentStatus
/// and use this enum as its type.
/// </summary>
public enum PetStatus : byte
{
    Available = 0,
    Reserved = 1,
    Adopted = 2,
    InTreatment = 3,
    Lost = 4,
    Deceased = 5
}
