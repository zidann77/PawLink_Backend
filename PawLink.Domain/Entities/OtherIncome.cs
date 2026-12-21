using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.OtherIncome.
/// </summary>
public sealed class OtherIncome : BaseEntity<long>
{
    private OtherIncome()
    {
    }

    /// <summary>Maps to IncomeSourceID (int, required, FK_OtherIncome_IncomeSources).</summary>
    public int IncomeSourceId { get; private set; }

    /// <summary>Maps to Description (nvarchar(500), required).</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Maps to Amount (decimal(12,2), required).</summary>
    public decimal Amount { get; private set; }

    /// <summary>Maps to CurrencyCode (char(3), required, default 'JOD', FK_OtherIncome_Currencies).</summary>
    public string CurrencyCode { get; private set; } = "JOD";

    /// <summary>Maps to IncomeDate (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime IncomeDate { get; private set; }

    /// <summary>Maps to IncomeStatus (tinyint, required, default 1).</summary>
    public IncomeStatus IncomeStatus { get; private set; } = IncomeStatus.Received;

    /// <summary>Maps to CreatedBy (int, required, FK_OtherIncome_Users).</summary>
    public int CreatedBy { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public IncomeSource IncomeSource { get; private set; } = null!;

    public Currency Currency { get; private set; } = null!;

    public User CreatedByUser { get; private set; } = null!;

    public ICollection<OtherIncomePayment> Payments { get; private set; } = new List<OtherIncomePayment>();
}
