using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.ExpensePayments.
/// </summary>
public sealed class ExpensePayment : BaseEntity<long>
{
    private ExpensePayment()
    {
    }

    /// <summary>Maps to ExpenseID (bigint, required, FK_ExpensePayments_Expenses).</summary>
    public long ExpenseId { get; private set; }

    /// <summary>Maps to Amount (decimal(12,2), required).</summary>
    public decimal Amount { get; private set; }

    /// <summary>Maps to PaymentMethod (tinyint, required, CHECK 1-4).</summary>
    public PaymentMethod PaymentMethod { get; private set; }

    /// <summary>Maps to PaymentStatus (tinyint, required, default 1).</summary>
    public PaymentStatus PaymentStatus { get; private set; } = PaymentStatus.Completed;

    /// <summary>Maps to TransactionReference (nvarchar(150), nullable).</summary>
    public string? TransactionReference { get; private set; }

    /// <summary>Maps to PaidAt (datetime2(7), nullable).</summary>
    public DateTime? PaidAt { get; private set; }

    /// <summary>Maps to CreatedBy (int, required, FK_ExpensePayments_CreatedBy).</summary>
    public int CreatedBy { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    public Expense Expense { get; private set; } = null!;

    public User CreatedByUser { get; private set; } = null!;
}
