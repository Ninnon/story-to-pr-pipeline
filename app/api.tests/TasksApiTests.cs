using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskBoard.Api.Models;
using ApiTaskStatus = TaskBoard.Api.Models.TaskStatus;

namespace TaskBoard.Api.Tests;

public class TasksApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public TasksApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetTasks_ReturnsSeedData()
    {
        var response = await _client.GetAsync("/api/tasks");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var tasks = await response.Content.ReadFromJsonAsync<List<TaskItem>>(JsonOptions);
        Assert.NotNull(tasks);
        Assert.True(tasks!.Count >= 3);
    }

    [Fact]
    public async Task CreateTask_ReturnsCreated()
    {
        var payload = new CreateTaskRequest("Integration test task", "Created in test", ApiTaskStatus.Todo, "Tester");

        var response = await _client.PostAsJsonAsync("/api/tasks", payload);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<TaskItem>(JsonOptions);
        Assert.NotNull(created);
        Assert.Equal("Integration test task", created!.Title);
    }

    [Fact]
    public async Task CreateTask_WithEmptyTitle_ReturnsBadRequest()
    {
        var payload = new CreateTaskRequest("   ", null, ApiTaskStatus.Todo, null);

        var response = await _client.PostAsJsonAsync("/api/tasks", payload);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetTasks_FilterByStatus_ReturnsSubset()
    {
        var response = await _client.GetAsync("/api/tasks?status=Done");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskItem>>(JsonOptions);
        Assert.NotNull(tasks);
        Assert.All(tasks!, t => Assert.Equal(ApiTaskStatus.Done, t.Status));
    }

    [Fact]
    public async Task GetTasks_FilterByAssignee_ReturnsSubset()
    {
        var response = await _client.GetAsync("/api/tasks?assignee=Alex");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskItem>>(JsonOptions);
        Assert.NotNull(tasks);
        Assert.Contains(tasks!, t => t.Title.Contains("project board"));
    }

    [Fact]
    public async Task GetTasks_CombinedFilters_ReturnsIntersection()
    {
        var response = await _client.GetAsync("/api/tasks?status=Todo&assignee=Jordan");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskItem>>(JsonOptions);
        Assert.NotNull(tasks);
        Assert.Single(tasks!);
        Assert.Equal("Write API tests", tasks[0].Title);
    }

    [Fact]
    public async Task GetTasks_UnassignedFilter_ReturnsOnlyUnassigned()
    {
        var response = await _client.GetAsync("/api/tasks?assignee=");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskItem>>(JsonOptions);
        Assert.NotNull(tasks);
        Assert.All(tasks!, t => Assert.True(string.IsNullOrWhiteSpace(t.Assignee)));
    }
}