using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Currencies. The primary key is the natural char(3) currency code,
/// exposed through the inherited <see cref="BaseEntity{TId}.Id"/> property.
/// </summary>
public sealed class Currency : BaseEntity<string>
{
    private Currency()
    {
    }

    /// <summary>Maps to CurrencyName (nvarchar(50), required).</summary>
    public string CurrencyName { get; private set; } = string.Empty;

    /// <summary>Maps to Symbol (nvarchar(10), nullable).</summary>
    public string? Symbol { get; private set; }

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;

    public ICollection<DonationCampaign> DonationCampaigns { get; private set; } = new List<DonationCampaign>();

    public ICollection<Donation> Donations { get; private set; } = new List<Donation>();

    public ICollection<Expense> Expenses { get; private set; } = new List<Expense>();

    public ICollection<Invoice> Invoices { get; private set; } = new List<Invoice>();

    public ICollection<MedicalTreatment> MedicalTreatments { get; private set; } = new List<MedicalTreatment>();

    public ICollection<OtherIncome> OtherIncomes { get; private set; } = new List<OtherIncome>();
}
