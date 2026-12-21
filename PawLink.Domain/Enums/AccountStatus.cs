namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.Users.AccountStatus (tinyint, CHECK 0-3).
/// </summary>
public enum AccountStatus : byte
{
    Pending = 0,
    Active = 1,
    Suspended = 2,
    Banned = 3
}
