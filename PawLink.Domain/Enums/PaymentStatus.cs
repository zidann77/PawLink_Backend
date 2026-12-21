namespace PawLink.Domain.Enums;

/// <summary>
/// Shared values for the PaymentStatus column in dbo.DonationPayment,
/// dbo.ExpensePayments and dbo.OtherIncomePayments (tinyint, CHECK 0-3).
/// </summary>
public enum PaymentStatus : byte
{
    Pending = 0,
    Completed = 1,
    Failed = 2,
    Refunded = 3
}
