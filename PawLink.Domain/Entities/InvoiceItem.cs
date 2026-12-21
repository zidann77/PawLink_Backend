using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.InvoiceItems.
/// </summary>
public sealed class InvoiceItem : BaseEntity<long>
{
    private InvoiceItem()
    {
    }

    /// <summary>Maps to InvoiceID (bigint, required, FK_InvoiceItems_Invoices).</summary>
    public long InvoiceId { get; private set; }

    /// <summary>Maps to TreatmentID (bigint, nullable, FK_InvoiceItems_MedicalTreatment).</summary>
    public long? TreatmentId { get; private set; }

    /// <summary>Maps to Description (nvarchar(300), required).</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Maps to Quantity (decimal(10,2), required).</summary>
    public decimal Quantity { get; private set; }

    /// <summary>Maps to UnitPrice (decimal(12,2), required).</summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>
    /// Maps to the persisted computed column LineTotal = Quantity * UnitPrice.
    /// Read-only in the domain; it must be configured as a computed column in EF Core.
    /// </summary>
    public decimal LineTotal { get; private set; }

    public Invoice Invoice { get; private set; } = null!;

    public MedicalTreatment? Treatment { get; private set; }
}
