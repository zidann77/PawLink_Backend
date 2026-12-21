namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.Expenses.ExpenseStatus (tinyint, CHECK 0-3).
/// </summary>
public enum ExpenseStatus : byte
{
    Draft = 0,
    Pending = 1,
    Approved = 2,
    Rejected = 3
}
