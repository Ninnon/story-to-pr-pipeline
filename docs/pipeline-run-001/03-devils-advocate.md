# Devil's advocate review — pipeline run 001

## Findings

| Severity | Category | Finding |
|----------|----------|---------|
| Should-fix | UX | Client-only filtering would not satisfy "API query params" AC; spec must require server round-trip on filter change. |
| Should-fix | Testability | Need explicit test for **combined** filters and for assignee exact match. |
| Nit | API | Clarify behavior when `status` query is malformed (treat as no filter, do not 400). |
| Nit | UX | Assignee dropdown should include **Unassigned** only when unassigned tasks exist. |

## Spec changes applied

- Spec updated to reload from API on filter change (not local-only filter).
- Added combined-filter API test to test plan.
- Documented malformed `status` → ignored.
- Added task to derive assignee list from loaded data and support unassigned slice via `assignee=` empty query.

## Residual risks

- Large task lists would need server-side distinct-assignees endpoint; acceptable for demo in-memory data.