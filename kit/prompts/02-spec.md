# Stage 2 — Technical spec

Read `01-story.md` for pipeline run **{{RUN_ID}}**.

## Output

Write `docs/pipeline-run-XXX/02-spec.md` with:

1. Summary (2–3 sentences)
2. API changes (routes, DTOs, validation)
3. UI changes (routes, components, states)
4. Data/storage approach
5. Test plan (API + UI unit; optional e2e smoke)
6. Rollout / compatibility notes
7. Task breakdown (ordered checklist)

## Conventions

- **{{WEB_STACK}}**: standalone components, typed services, Karma/Jest per repo standard.
- **{{API_STACK}}**: controller tests via `WebApplicationFactory`, xUnit.

## Hard rules

- Do not implement yet.
- Do not merge; human review required for all PRs.