namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.RescueTasks.TaskStatus (tinyint, CHECK 0-3).
/// Named RescueTaskStatus to avoid collision with System.Threading.Tasks.TaskStatus.
/// </summary>
public enum RescueTaskStatus : byte
{
    Open = 0,
    Assigned = 1,
    InProgress = 2,
    Completed = 3
}
