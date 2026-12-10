# Technical spec — pipeline run 001

## Summary

Add optional `status` and `assignee` query parameters to `GET /api/tasks` and wire Angular filter controls that call the API when either filter changes from "All".

## API

- `GET /api/tasks?status=Todo|InProgress|Done` — omit or invalid enum → no status filter.
- `GET /api/tasks?assignee=<string>` — exact match on `TaskItem.Assignee`; use query `assignee=` (empty) to match tasks with null/empty assignee.
- Combined filters apply AND semantics.
- Implementation: `ITaskStore.GetAll(TaskQuery? query)` with optional filters; controller parses query string.

## UI

- `TaskBoardComponent`: dropdowns for status and assignee above the list.
- Assignee options: distinct non-null assignees from last successful load plus static handling for unassigned when seed data includes assignees only (dropdown lists unique assignees from tasks returned by unfiltered fetch on init).
- On filter change, reload from API with query params (not client-only filter) to satisfy AC #4.
- Show count of visible tasks.

## Data

In-memory store unchanged; filtering in store layer.

## Test plan

- API: filter by status, assignee, combined; empty assignee edge case.
- Angular: component test verifies HTTP call includes query params when filters set.

## Tasks

1. Extend `ITaskStore` + `InMemoryTaskStore` with filtering.
2. Update `TasksController` GET with `[FromQuery]` parameters.
3. Add xUnit tests.
4. Extend `TaskService.list({ status?, assignee? })`.
5. Add filter UI + reload logic.
6. Update component spec.