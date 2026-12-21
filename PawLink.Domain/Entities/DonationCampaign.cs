using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.DonationCampaign.
/// </summary>
public sealed class DonationCampaign : BaseEntity<int>
{
    private DonationCampaign()
    {
    }

    /// <summary>Maps to CampaignName (nvarchar(150), required).</summary>
    public string CampaignName { get; private set; } = string.Empty;

    /// <summary>Maps to Description (nvarchar(2000), nullable).</summary>
    public string? Description { get; private set; }

    /// <summary>Maps to GoalAmount (decimal(12,2), required).</summary>
    public decimal GoalAmount { get; private set; }

    /// <summary>Maps to CurrencyCode (char(3), required, default 'JOD', FK_DonationCampaign_Currencies).</summary>
    public string CurrencyCode { get; private set; } = "JOD";

    /// <summary>Maps to StartDate (datetime2(7), required).</summary>
    public DateTime StartDate { get; private set; }

    /// <summary>Maps to EndDate (datetime2(7), nullable).</summary>
    public DateTime? EndDate { get; private set; }

    /// <summary>Maps to CampaignStatus (tinyint, required, default 0).</summary>
    public CampaignStatus CampaignStatus { get; private set; } = CampaignStatus.Draft;

    /// <summary>Maps to CreatedBy (int, required, FK_DonationCampaign_Users).</summary>
    public int CreatedBy { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public Currency Currency { get; private set; } = null!;

    public User CreatedByUser { get; private set; } = null!;

    public ICollection<Donation> Donations { get; private set; } = new List<Donation>();

    public ICollection<CampaignExpenseAllocation> ExpenseAllocations { get; private set; } = new List<CampaignExpenseAllocation>();
}
