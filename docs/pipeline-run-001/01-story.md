# Pipeline run 001 — Story intake

**Recorded:** 2026-12-10 (stage 1)

## User story

As a **team member**, I want to **filter tasks by status and assignee** on the task board, so that **I can focus on the work relevant to me and our current sprint**.

## Acceptance criteria

1. The task list can be filtered by **status** (`Todo`, `InProgress`, `Done`) including an **All** option that shows every task.
2. The task list can be filtered by **assignee** using a dropdown of assignees present in the current task set, plus **All assignees**.
3. Status and assignee filters **combine** (logical AND).
4. The API exposes filtering via **query parameters** on `GET /api/tasks` so the UI and other clients can reuse the same behavior.
5. Automated tests cover API filtering and Angular UI filter behavior.

## Out of scope

- Pagination, search by title, or saved filter presets.
- Persisting filter selection across browser sessions.
- Authentication / per-user assignee defaults.

## Open questions

_None — defaults accepted for demo: assignee list derived from loaded tasks; empty assignee shown as "Unassigned" in filters only if such tasks exist._