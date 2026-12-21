namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.ClinicStaff.StaffStatus (tinyint, CHECK 0-2).
/// </summary>
public enum StaffStatus : byte
{
    Inactive = 0,
    Active = 1,
    OnLeave = 2
}
