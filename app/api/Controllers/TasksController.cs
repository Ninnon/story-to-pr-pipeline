using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.Models;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskStore _store;

    public TasksController(ITaskStore store)
    {
        _store = store;
    }

    [HttpGet]
    public ActionResult<IEnumerable<TaskItem>> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? assignee,
        [FromQuery] bool unassignedOnly = false)
    {
        Models.TaskStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<Models.TaskStatus>(status, ignoreCase: true, out var s))
        {
            parsedStatus = s;
        }

        var filterUnassigned = unassignedOnly || (Request.Query.ContainsKey("assignee") && string.IsNullOrEmpty(assignee));

        var query = new TaskQuery
        {
            Status = parsedStatus,
            Assignee = filterUnassigned ? null : assignee,
            UnassignedOnly = filterUnassigned ? true : null
        };

        return Ok(_store.GetAll(query));
    }

    [HttpGet("{id:guid}")]
    public ActionResult<TaskItem> GetById(Guid id)
    {
        var task = _store.GetById(id);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPost]
    public ActionResult<TaskItem> Create([FromBody] CreateTaskRequest request)
    {
        try
        {
            var created = _store.Add(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public ActionResult<TaskItem> Update(Guid id, [FromBody] UpdateTaskRequest request)
    {
        try
        {
            var updated = _store.Update(id, request);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        return _store.Delete(id) ? NoContent() : NotFound();
    }
}