namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.RescueReports.ReportStatus (tinyint, CHECK 0-3).
/// </summary>
public enum ReportStatus : byte
{
    New = 0,
    UnderReview = 1,
    Approved = 2,
    Rejected = 3
}
