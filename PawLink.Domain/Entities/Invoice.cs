using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Invoices.
/// </summary>
public sealed class Invoice : BaseEntity<long>
{
    private Invoice()
    {
    }

    /// <summary>Maps to ExpenseID (bigint, required, unique, FK_Invoices_Expenses).</summary>
    public long ExpenseId { get; private set; }

    /// <summary>Maps to InvoiceNumber (nvarchar(100), required, unique).</summary>
    public string InvoiceNumber { get; private set; } = string.Empty;

    /// <summary>Maps to InvoiceDate (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime InvoiceDate { get; private set; }

    /// <summary>Maps to DueDate (datetime2(7), nullable).</summary>
    public DateTime? DueDate { get; private set; }

    /// <summary>Maps to Subtotal (decimal(12,2), required).</summary>
    public decimal Subtotal { get; private set; }

    /// <summary>Maps to TaxAmount (decimal(12,2), required, default 0).</summary>
    public decimal TaxAmount { get; private set; }

    /// <summary>Maps to TotalAmount (decimal(12,2), required).</summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>Maps to CurrencyCode (char(3), required, default 'JOD', FK_Invoices_Currencies).</summary>
    public string CurrencyCode { get; private set; } = "JOD";

    /// <summary>Maps to InvoiceStatus (tinyint, required, default 0).</summary>
    public InvoiceStatus InvoiceStatus { get; private set; } = InvoiceStatus.Draft;

    /// <summary>Maps to InvoiceFile (nvarchar(500), nullable).</summary>
    public string? InvoiceFile { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public Expense Expense { get; private set; } = null!;

    public Currency Currency { get; private set; } = null!;

    public ICollection<InvoiceItem> Items { get; private set; } = new List<InvoiceItem>();
}
