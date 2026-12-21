using PawLink.Domain.Common;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.MedicalTreatment.
/// </summary>
public sealed class MedicalTreatment : BaseEntity<long>
{
    private MedicalTreatment()
    {
    }

    /// <summary>Maps to VisitID (bigint, required, FK_MedicalTreatment_MedicalVisit).</summary>
    public long VisitId { get; private set; }

    /// <summary>Maps to TreatmentName (nvarchar(150), required).</summary>
    public string TreatmentName { get; private set; } = string.Empty;

    /// <summary>Maps to Description (nvarchar(500), nullable).</summary>
    public string? Description { get; private set; }

    /// <summary>Maps to Quantity (decimal(10,2), required, default 1).</summary>
    public decimal Quantity { get; private set; } = 1m;

    /// <summary>Maps to UnitCost (decimal(12,2), nullable).</summary>
    public decimal? UnitCost { get; private set; }

    /// <summary>Maps to CurrencyCode (char(3), nullable, FK_MedicalTreatment_Currencies).</summary>
    public string? CurrencyCode { get; private set; }

    /// <summary>Maps to PerformedAt (datetime2(7), nullable).</summary>
    public DateTime? PerformedAt { get; private set; }

    public MedicalVisit Visit { get; private set; } = null!;

    public Currency? Currency { get; private set; }

    public ICollection<InvoiceItem> InvoiceItems { get; private set; } = new List<InvoiceItem>();
}
