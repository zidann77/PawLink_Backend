namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.RescueTaskApplications.ApplicationStatus (tinyint, CHECK 0-2).
/// </summary>
public enum ApplicationStatus : byte
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}
