namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.CampaignExpenseAllocation.
/// Composite primary key (CampaignID, ExpenseID); no single-column Id.
/// </summary>
public sealed class CampaignExpenseAllocation
{
    private CampaignExpenseAllocation()
    {
    }

    /// <summary>Maps to CampaignID (int, PK part, FK_CampaignExpenseAllocation_DonationCampaign).</summary>
    public int CampaignId { get; private set; }

    /// <summary>Maps to ExpenseID (bigint, PK part, FK_CampaignExpenseAllocation_Expenses).</summary>
    public long ExpenseId { get; private set; }

    /// <summary>Maps to AllocatedAmount (decimal(12,2), required, CHECK > 0).</summary>
    public decimal AllocatedAmount { get; private set; }

    /// <summary>Maps to AllocatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime AllocatedAt { get; private set; }

    public DonationCampaign Campaign { get; private set; } = null!;

    public Expense Expense { get; private set; } = null!;
}
