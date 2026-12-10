using TaskBoard.Api.Models;
using ApiTaskStatus = TaskBoard.Api.Models.TaskStatus;

namespace TaskBoard.Api.Services;

public sealed class InMemoryTaskStore : ITaskStore
{
    private readonly List<TaskItem> _tasks = new();
    private readonly object _lock = new();

    public InMemoryTaskStore()
    {
        Seed();
    }

    private void Seed()
    {
        _tasks.AddRange(
        [
            new TaskItem
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Title = "Set up project board",
                Description = "Wire Angular client to the API.",
                Status = ApiTaskStatus.InProgress,
                Assignee = "Alex"
            },
            new TaskItem
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Title = "Write API tests",
                Description = "Cover CRUD endpoints with xUnit.",
                Status = ApiTaskStatus.Todo,
                Assignee = "Jordan"
            },
            new TaskItem
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Title = "Document pipeline kit",
                Description = "README and templates for consultants.",
                Status = ApiTaskStatus.Done,
                Assignee = "Alex"
            },
            new TaskItem
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Title = "Triage backlog",
                Description = "Unassigned housekeeping item.",
                Status = ApiTaskStatus.Todo,
                Assignee = null
            }
        ]);
    }

    public IReadOnlyList<TaskItem> GetAll(TaskQuery? query = null)
    {
        lock (_lock)
        {
            IEnumerable<TaskItem> items = _tasks;
            if (query?.Status is { } status)
            {
                items = items.Where(t => t.Status == status);
            }

            if (query?.UnassignedOnly == true)
            {
                items = items.Where(t => string.IsNullOrWhiteSpace(t.Assignee));
            }
            else if (query?.Assignee is { } assignee)
            {
                items = items.Where(t => string.Equals(t.Assignee, assignee, StringComparison.OrdinalIgnoreCase));
            }

            return items.OrderBy(t => t.CreatedAt).ToList();
        }
    }

    public TaskItem? GetById(Guid id)
    {
        lock (_lock)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }
    }

    public TaskItem Add(CreateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Title is required.", nameof(request));
        }

        var item = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Status = request.Status,
            Assignee = string.IsNullOrWhiteSpace(request.Assignee) ? null : request.Assignee.Trim()
        };

        lock (_lock)
        {
            _tasks.Add(item);
        }

        return item;
    }

    public TaskItem? Update(Guid id, UpdateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Title is required.", nameof(request));
        }

        lock (_lock)
        {
            var existing = _tasks.FirstOrDefault(t => t.Id == id);
            if (existing is null)
            {
                return null;
            }

            existing.Title = request.Title.Trim();
            existing.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            existing.Status = request.Status;
            existing.Assignee = string.IsNullOrWhiteSpace(request.Assignee) ? null : request.Assignee.Trim();
            return existing;
        }
    }

    public bool Delete(Guid id)
    {
        lock (_lock)
        {
            var index = _tasks.FindIndex(t => t.Id == id);
            if (index < 0)
            {
                return false;
            }

            _tasks.RemoveAt(index);
            return true;
        }
    }
}