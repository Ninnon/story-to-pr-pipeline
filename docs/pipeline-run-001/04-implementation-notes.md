# Implementation notes — pipeline run 001

## Files touched

### API

- `app/api/Services/ITaskStore.cs` — `TaskQuery` record and filtered `GetAll`.
- `app/api/Services/InMemoryTaskStore.cs` — filter logic; seed task for unassigned.
- `app/api/Controllers/TasksController.cs` — `status` / `assignee` query params.
- `app/api.tests/TasksApiTests.cs` — filter and combined-filter tests.

### Web

- `app/web/src/app/services/task.service.ts` — query string builder.
- `app/web/src/app/task-board/*` — filter UI and reload behavior.
- `app/web/src/app/task-board/task-board.component.spec.ts` — filter HTTP test.

## Tests added

- API: `GetTasks_FilterByStatus`, `GetTasks_FilterByAssignee`, `GetTasks_CombinedFilters`, `GetTasks_UnassignedFilter`.
- Web: `requests API with status filter`.

## Test results (2026-12-10 VM)

```text
$ dotnet test app/api.tests/TaskBoard.Api.Tests.csproj
Passed!  - Failed: 0, Passed: 7

$ cd app/web && npm test -- --watch=false --browsers=ChromeHeadless
TOTAL: 3 SUCCESS
```