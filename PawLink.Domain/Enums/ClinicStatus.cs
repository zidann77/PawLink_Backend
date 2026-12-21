namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.Clinics.ClinicStatus (tinyint, CHECK 0-2).
/// </summary>
public enum ClinicStatus : byte
{
    Pending = 0,
    Active = 1,
    Suspended = 2
}
