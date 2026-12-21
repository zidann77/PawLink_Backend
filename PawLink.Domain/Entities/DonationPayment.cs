using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.DonationPayment.
/// </summary>
public sealed class DonationPayment : BaseEntity<long>
{
    private DonationPayment()
    {
    }

    /// <summary>Maps to DonationID (bigint, required, FK_DonationPayment_Donation).</summary>
    public long DonationId { get; private set; }

    /// <summary>Maps to PaymentProvider (nvarchar(50), nullable).</summary>
    public string? PaymentProvider { get; private set; }

    /// <summary>Maps to ProviderReference (nvarchar(150), nullable, unique with PaymentProvider).</summary>
    public string? ProviderReference { get; private set; }

    /// <summary>Maps to Amount (decimal(12,2), required).</summary>
    public decimal Amount { get; private set; }

    /// <summary>Maps to PaymentStatus (tinyint, required).</summary>
    public PaymentStatus PaymentStatus { get; private set; }

    /// <summary>Maps to PaymentMethod (tinyint, required, CHECK 1-4).</summary>
    public PaymentMethod PaymentMethod { get; private set; }

    /// <summary>Maps to PaidAt (datetime2(7), nullable).</summary>
    public DateTime? PaidAt { get; private set; }

    /// <summary>Maps to FailureReason (nvarchar(500), nullable).</summary>
    public string? FailureReason { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    public Donation Donation { get; private set; } = null!;

    public ICollection<DonationRefund> Refunds { get; private set; } = new List<DonationRefund>();
}
