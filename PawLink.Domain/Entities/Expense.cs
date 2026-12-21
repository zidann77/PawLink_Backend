using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Expenses.
/// </summary>
public sealed class Expense : BaseEntity<long>
{
    private Expense()
    {
    }

    /// <summary>Maps to CategoryID (int, required, FK_Expenses_ExpenseCategories).</summary>
    public int CategoryId { get; private set; }

    /// <summary>Maps to VendorID (int, nullable, FK_Expenses_Vendors).</summary>
    public int? VendorId { get; private set; }

    /// <summary>Maps to ClinicID (int, nullable, FK_Expenses_Clinics).</summary>
    public int? ClinicId { get; private set; }

    /// <summary>Maps to PetID (int, nullable, FK_Expenses_Pets).</summary>
    public int? PetId { get; private set; }

    /// <summary>Maps to AssignmentID (int, nullable, FK_Expenses_Assignments).</summary>
    public int? AssignmentId { get; private set; }

    /// <summary>Maps to VisitID (bigint, nullable, FK_Expenses_MedicalVisit).</summary>
    public long? VisitId { get; private set; }

    /// <summary>Maps to Description (nvarchar(500), required).</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Maps to Amount (decimal(12,2), required).</summary>
    public decimal Amount { get; private set; }

    /// <summary>Maps to CurrencyCode (char(3), required, default 'JOD', FK_Expenses_Currencies).</summary>
    public string CurrencyCode { get; private set; } = "JOD";

    /// <summary>Maps to ExpenseStatus (tinyint, required, default 0).</summary>
    public ExpenseStatus ExpenseStatus { get; private set; } = ExpenseStatus.Draft;

    /// <summary>Maps to ExpenseDate (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime ExpenseDate { get; private set; }

    /// <summary>Maps to CreatedBy (int, required, FK_Expenses_CreatedBy).</summary>
    public int CreatedBy { get; private set; }

    /// <summary>Maps to ApprovedBy (int, nullable, FK_Expenses_ApprovedBy).</summary>
    public int? ApprovedBy { get; private set; }

    /// <summary>Maps to ApprovedAt (datetime2(7), nullable).</summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>Maps to CreatedAt (datetime2(7), required, default sysutcdatetime()).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public ExpenseCategory Category { get; private set; } = null!;

    public Vendor? Vendor { get; private set; }

    public Clinic? Clinic { get; private set; }

    public Pet? Pet { get; private set; }

    public RescueTaskAssignment? Assignment { get; private set; }

    public MedicalVisit? Visit { get; private set; }

    public Currency Currency { get; private set; } = null!;

    public User CreatedByUser { get; private set; } = null!;

    public User? ApprovedByUser { get; private set; }

    public ICollection<ExpensePayment> Payments { get; private set; } = new List<ExpensePayment>();

    /// <summary>
    /// One-to-one with Invoice (UQ_Invoices_ExpenseID).
    /// </summary>
    public Invoice? Invoice { get; private set; }

    public ICollection<CampaignExpenseAllocation> CampaignAllocations { get; private set; } = new List<CampaignExpenseAllocation>();
}
