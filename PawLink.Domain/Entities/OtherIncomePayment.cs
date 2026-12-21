using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.OtherIncomePayments.
/// </summary>
public sealed class OtherIncomePayment : BaseEntity<long>
{
    private OtherIncomePayment()
    {
    }

    /// <summary>Maps to IncomeID (bigint, required, FK_OtherIncomePayments_OtherIncome).</summary>
    public long IncomeId { get; private set; }

    /// <summary>Maps to Amount (decimal(12,2), required).</summary>
    public decimal Amount { get; private set; }

    /// <summary>Maps to PaymentMethod (tinyint, required, CHECK 1-4).</summary>
    public PaymentMethod PaymentMethod { get; private set; }

    /// <summary>Maps to PaymentStatus (tinyint, required, default 1).</summary>
    public PaymentStatus PaymentStatus { get; private set; } = PaymentStatus.Completed;

    /// <summary>Maps to TransactionReference (nvarchar(150), nullable).</summary>
    public string? TransactionReference { get; private set; }

    /// <summary>Maps to ReceivedAt (datetime2(7), nullable).</summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    public OtherIncome Income { get; private set; } = null!;
}
