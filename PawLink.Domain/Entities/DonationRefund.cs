using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.DonationRefund.
/// </summary>
public sealed class DonationRefund : BaseEntity<long>
{
    private DonationRefund()
    {
    }

    /// <summary>Maps to DonationPaymentID (bigint, required, FK_DonationRefund_DonationPayment).</summary>
    public long DonationPaymentId { get; private set; }

    /// <summary>Maps to Amount (decimal(12,2), required).</summary>
    public decimal Amount { get; private set; }

    /// <summary>Maps to RefundStatus (tinyint, required, default 1).</summary>
    public RefundStatus RefundStatus { get; private set; } = RefundStatus.Completed;

    /// <summary>Maps to RefundReference (nvarchar(150), nullable).</summary>
    public string? RefundReference { get; private set; }

    /// <summary>Maps to Reason (nvarchar(500), nullable).</summary>
    public string? Reason { get; private set; }

    /// <summary>Maps to RefundedAt (datetime2(7), nullable).</summary>
    public DateTime? RefundedAt { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    public DonationPayment DonationPayment { get; private set; } = null!;
}
