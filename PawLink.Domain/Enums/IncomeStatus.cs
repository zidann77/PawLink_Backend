namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.OtherIncome.IncomeStatus (tinyint, CHECK 0-2).
/// </summary>
public enum IncomeStatus : byte
{
    Pending = 0,
    Received = 1,
    Cancelled = 2
}
