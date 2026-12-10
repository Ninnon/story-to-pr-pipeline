namespace TaskBoard.Api.Models;

public enum TaskStatus
{
    Todo = 0,
    InProgress = 1,
    Done = 2
}

public sealed class TaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    public string? Assignee { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed record CreateTaskRequest(string Title, string? Description, TaskStatus Status, string? Assignee);

public sealed record UpdateTaskRequest(string Title, string? Description, TaskStatus Status, string? Assignee);