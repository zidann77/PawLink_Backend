namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.RescueTaskAssignments.AssignmentStatus (tinyint, CHECK 0-2).
/// </summary>
public enum AssignmentStatus : byte
{
    Cancelled = 0,
    Active = 1,
    Completed = 2
}
