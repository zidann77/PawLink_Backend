using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.ExpenseCategories.
/// </summary>
public sealed class ExpenseCategory : BaseEntity<int>
{
    private ExpenseCategory()
    {
    }

    /// <summary>Maps to CategoryName (nvarchar(100), required, unique).</summary>
    public string CategoryName { get; private set; } = string.Empty;

    /// <summary>Maps to Description (nvarchar(300), nullable).</summary>
    public string? Description { get; private set; }

    /// <summary>Maps to IsActive (bit, required, default 1).</summary>
    public bool IsActive { get; private set; } = true;

    public ICollection<Expense> Expenses { get; private set; } = new List<Expense>();
}
