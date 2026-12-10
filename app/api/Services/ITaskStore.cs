using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public interface ITaskStore
{
    IReadOnlyList<TaskItem> GetAll();
    TaskItem? GetById(Guid id);
    TaskItem Add(CreateTaskRequest request);
    TaskItem? Update(Guid id, UpdateTaskRequest request);
    bool Delete(Guid id);
}