using PawLink.Domain.Common;
using PawLink.Domain.Enums;

namespace PawLink.Domain.Entities;

/// <summary>
/// Represents dbo.Users.
/// </summary>
public sealed class User : BaseEntity<int>
{
    private User()
    {
    }

    /// <summary>Maps to UserName (nvarchar(100), required, unique).</summary>
    public string UserName { get; private set; } = string.Empty;

    /// <summary>Maps to PasswordHash (nvarchar(255), required).</summary>
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>Maps to PersonID (int, required, unique, FK_Users_People).</summary>
    public int PersonId { get; private set; }

    /// <summary>Maps to LastSeen (datetime2(7), nullable).</summary>
    public DateTime? LastSeen { get; private set; }

    /// <summary>Maps to AccountStatus (tinyint, required, default 1).</summary>
    public AccountStatus AccountStatus { get; private set; } = AccountStatus.Active;

    /// <summary>Maps to IsDeleted (bit, required, default 0).</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Maps to DeletedAt (datetime2(7), nullable).</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Maps to DeletedBy (int, nullable, no foreign key).</summary>
    public int? DeletedBy { get; private set; }

    public Person Person { get; private set; } = null!;

    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();

    public ICollection<ClinicStaff> ClinicStaffMemberships { get; private set; } = new List<ClinicStaff>();

    public ICollection<AuditLog> AuditLogs { get; private set; } = new List<AuditLog>();

    public ICollection<DonationCampaign> CreatedDonationCampaigns { get; private set; } = new List<DonationCampaign>();

    public ICollection<Donation> Donations { get; private set; } = new List<Donation>();

    public ICollection<Expense> CreatedExpenses { get; private set; } = new List<Expense>();

    public ICollection<Expense> ApprovedExpenses { get; private set; } = new List<Expense>();

    public ICollection<ExpensePayment> CreatedExpensePayments { get; private set; } = new List<ExpensePayment>();

    public ICollection<MedicalVisit> CreatedMedicalVisits { get; private set; } = new List<MedicalVisit>();

    public ICollection<OtherIncome> CreatedOtherIncomes { get; private set; } = new List<OtherIncome>();

    public ICollection<RescueReport> ReportedRescueReports { get; private set; } = new List<RescueReport>();

    public ICollection<RescueReport> ReviewedRescueReports { get; private set; } = new List<RescueReport>();

    public ICollection<RescueTask> CreatedRescueTasks { get; private set; } = new List<RescueTask>();

    public ICollection<RescueTaskApplication> SubmittedRescueTaskApplications { get; private set; } = new List<RescueTaskApplication>();

    public ICollection<RescueTaskApplication> ReviewedRescueTaskApplications { get; private set; } = new List<RescueTaskApplication>();

    public ICollection<RescueTaskAssignment> VolunteerAssignments { get; private set; } = new List<RescueTaskAssignment>();
}
