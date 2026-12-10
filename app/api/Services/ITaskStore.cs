using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public sealed record TaskQuery
{
    public Models.TaskStatus? Status { get; init; }
    public string? Assignee { get; init; }
    public bool? UnassignedOnly { get; init; }
}

public interface ITaskStore
{
    IReadOnlyList<TaskItem> GetAll(TaskQuery? query = null);
    TaskItem? GetById(Guid id);
    TaskItem Add(CreateTaskRequest request);
    TaskItem? Update(Guid id, UpdateTaskRequest request);
    bool Delete(Guid id);
}