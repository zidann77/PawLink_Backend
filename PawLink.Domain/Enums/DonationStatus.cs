namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.Donation.DonationStatus (tinyint, CHECK 0-3).
/// </summary>
public enum DonationStatus : byte
{
    Pending = 0,
    Completed = 1,
    Failed = 2,
    Refunded = 3
}
