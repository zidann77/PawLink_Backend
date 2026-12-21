namespace PawLink.Domain.Enums;

/// <summary>
/// Shared values for the PaymentMethod column in dbo.DonationPayment,
/// dbo.ExpensePayments and dbo.OtherIncomePayments (tinyint, CHECK 1-4).
/// </summary>
public enum PaymentMethod : byte
{
    Cash = 1,
    CreditCard = 2,
    BankTransfer = 3,
    OnlineWallet = 4
}
