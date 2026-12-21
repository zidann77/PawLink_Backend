using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.IncomeSources.
/// </summary>
public sealed class IncomeSource : BaseEntity<int>
{
    private IncomeSource()
    {
    }

    /// <summary>Maps to SourceName (nvarchar(100), required, unique).</summary>
    public string SourceName { get; private set; } = string.Empty;

    /// <summary>Maps to Description (nvarchar(300), nullable).</summary>
    public string? Description { get; private set; }

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;

    public ICollection<OtherIncome> OtherIncomes { get; private set; } = new List<OtherIncome>();
}
