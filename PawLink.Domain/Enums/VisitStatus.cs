namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.MedicalVisit.VisitStatus (tinyint, CHECK 0-3).
/// </summary>
public enum VisitStatus : byte
{
    Scheduled = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}
