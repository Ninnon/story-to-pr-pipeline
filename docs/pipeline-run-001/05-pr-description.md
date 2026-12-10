# PR description — pipeline run 001

## Title

`feat(task-board): filter tasks by status and assignee`

## Target branch

`cursor/scaffold-and-kit-4546` (integration branch for demo story)

## Story

As a team member I can filter tasks by status and assignee.

## Artifacts

- `docs/pipeline-run-001/01-story.md`
- `docs/pipeline-run-001/02-spec.md`
- `docs/pipeline-run-001/03-devils-advocate.md`
- `docs/pipeline-run-001/04-implementation-notes.md`
- `docs/pipeline-run-001/timing-log.md`

## Summary

Adds API query filtering on `GET /api/tasks` and filter dropdowns on the Angular board. Includes xUnit and Karma coverage.

## Test evidence

- `dotnet test app/api.tests` — 7 passed
- `npm test` (ChromeHeadless) — 3 passed
- GitHub Actions `web` + `api` on story PR

## Human review

**Opened by the pipeline agent. Do not auto-merge.**