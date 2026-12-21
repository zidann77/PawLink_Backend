using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Donation.
/// </summary>
public sealed class Donation : BaseEntity<long>
{
    private Donation()
    {
    }

    /// <summary>Maps to DonorID (int, nullable, FK_Donation_Users).</summary>
    public int? DonorId { get; private set; }

    /// <summary>Maps to CampaignID (int, nullable, FK_Donation_DonationCampaign).</summary>
    public int? CampaignId { get; private set; }

    /// <summary>Maps to Amount (decimal(12,2), required).</summary>
    public decimal Amount { get; private set; }

    /// <summary>Maps to CurrencyCode (char(3), required, default 'JOD', FK_Donation_Currencies).</summary>
    public string CurrencyCode { get; private set; } = "JOD";

    /// <summary>Maps to IsAnonymous (bit, required, default 0).</summary>
    public bool IsAnonymous { get; private set; }

    /// <summary>Maps to DonationStatus (tinyint, required, default 0).</summary>
    public DonationStatus DonationStatus { get; private set; } = DonationStatus.Pending;

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Maps to CompletedAt (datetime2(7), nullable).</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public User? Donor { get; private set; }

    public DonationCampaign? Campaign { get; private set; }

    public Currency Currency { get; private set; } = null!;

    public ICollection<DonationPayment> Payments { get; private set; } = new List<DonationPayment>();
}
