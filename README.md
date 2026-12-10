# story-to-pr-pipeline

Demo and reusable **kit** for an AI-assisted dev pipeline aimed at small **Angular + .NET** teams. A user story flows through **intake → spec → devil's-advocate review → implementation with tests → human-reviewed PR**. The pipeline **never auto-merges**.

## What the pipeline is

| Stage | Output | Who merges? |
|-------|--------|-------------|
| 1. Intake | `01-story.md` | — |
| 2. Spec | `02-spec.md` | — |
| 3. Devil's advocate | `03-devils-advocate.md` (+ spec updates) | — |
| 4. Implement | Code + tests + `04-implementation-notes.md` | — |
| 5. Pull request | `05-pr-description.md` + GitHub PR | **Human reviewer** |

Guardrails live in [AGENTS.md](AGENTS.md), [kit/rules/](kit/rules/), and the `pipeline-artifacts` CI check for PRs that reference `pipeline-run-*`.

## Repository layout

| Path | Description |
|------|-------------|
| [app/](app/) | Sample **team task board** (Angular 19 + ASP.NET Core 8) |
| [kit/](kit/) | Consultant kit v**0.1.0** — prompts, rules, templates, CI, scripts |
| [docs/pipeline-run-001/](docs/pipeline-run-001/) | End-to-end proof artifacts for the filter story |

## Pipeline walkthrough — run 001

**Story:** *As a team member I can filter tasks by status and assignee.*

### Stage 1 — Intake

Artifact: [docs/pipeline-run-001/01-story.md](docs/pipeline-run-001/01-story.md)  
Acceptance criteria cover combined filters, API query parameters, and automated tests.

### Stage 2 — Spec

Artifact: [docs/pipeline-run-001/02-spec.md](docs/pipeline-run-001/02-spec.md)  
Defines `GET /api/tasks?status=&assignee=`, Angular filter controls, and test matrix.

### Stage 3 — Devil's advocate

Artifact: [docs/pipeline-run-001/03-devils-advocate.md](docs/pipeline-run-001/03-devils-advocate.md)  
Forced server-side filtering (not client-only), combined-filter tests, and unassigned handling. Spec updated in place.

### Stage 4 — Implementation

Artifact: [docs/pipeline-run-001/04-implementation-notes.md](docs/pipeline-run-001/04-implementation-notes.md)  
API + UI changes with **7** xUnit and **3** Karma tests passing locally.

### Stage 5 — Pull request

Artifact: [docs/pipeline-run-001/05-pr-description.md](docs/pipeline-run-001/05-pr-description.md)  
Story PR targets the scaffold branch; **human review required**.

### Timings (measured)

See [docs/pipeline-run-001/timing-log.md](docs/pipeline-run-001/timing-log.md). Total agent time for run 001: **~2m 49s** wall-clock on the Cloud Agent VM (Dec 2026).

### Before / after (app behavior)

**Before (scaffold):** Task board listed all seeded tasks with no filters; `GET /api/tasks` returned the full list.

**After (run 001):** Status and assignee dropdowns call the API with query parameters; combined filters use AND semantics; unassigned tasks filter via `assignee=`.

Screenshots (with dev servers running locally):

| View | Image |
|------|--------|
| All tasks | ![All tasks](docs/pipeline-run-001/screenshots/01-board-all-tasks.png) |
| Status = Done | ![Filtered](docs/pipeline-run-001/screenshots/02-board-filter-status-done.png) |

## Install the kit in another repo

```bash
git clone https://github.com/Ninnon/story-to-pr-pipeline.git
cd story-to-pr-pipeline
./kit/scripts/install-kit.sh --repo-root /path/to/your-repo --yes
```

Tailor placeholders in [kit/prompts/](kit/prompts/) and glob paths in [kit/rules/](kit/rules/). Configure **branch protection** manually per [kit/ci/README.md](kit/ci/README.md).

## Local development

```bash
# API (http://localhost:5250)
cd app/api && dotnet run --launch-profile http

# Web (http://localhost:4200)
cd app/web && npm start
```

Details: [app/README.md](app/README.md).

## Guardrails

- **No auto-merge** — agents open PRs only.
- **No secrets** or customer data in the repo.
- **MIT licensed**, generic naming (no employer-specific references).

## Known limits

- In-memory task store (not production persistence).
- Assignee dropdown is derived from tasks visible when filters are **All**; large teams would need a dedicated endpoint.
- Pipeline artifact CI checks PR **body text**, not attachment uploads.
- Kit v0.1.0 does not include a hosted orchestrator — stages are prompt-driven in Cursor or similar.

## Pull requests in this demo

| PR | Base | Contents |
|----|------|----------|
| Scaffold + kit | `main` | Sample app, `/kit`, dogfood install |
| Story run 001 | `cursor/scaffold-and-kit-4546` | Filters feature + `docs/pipeline-run-001/` |