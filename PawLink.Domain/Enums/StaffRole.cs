namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.ClinicStaff.StaffRole (tinyint, CHECK 1-4).
/// Separate from dbo.Roles (database roles such as Donor).
/// </summary>
public enum StaffRole : byte
{
    Vet = 1,
    Assistant = 2,
    Manager = 3,
    Receptionist = 4
}
