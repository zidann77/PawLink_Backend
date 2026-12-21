namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.DonationRefund.RefundStatus (tinyint, CHECK 0-3).
/// </summary>
public enum RefundStatus : byte
{
    Pending = 0,
    Completed = 1,
    Failed = 2,
    Cancelled = 3
}
