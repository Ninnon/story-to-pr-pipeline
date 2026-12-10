# Stage 4 — Implementation + tests

Implement the approved spec (`02-spec.md` after devil's-advocate) for **{{CLIENT_NAME}}**.

## Branch

Create `{{BRANCH_PREFIX}}<short-description>` from the agreed base branch (not `main` if forbidden).

## Output

1. Code in **{{WEB_PATH}}** and **{{API_PATH}}** per spec.
2. Tests: xUnit for API; Angular unit tests for UI.
3. `docs/pipeline-run-XXX/04-implementation-notes.md` with:
   - Files touched
   - Tests added
   - Local/CI test commands and results

## Must not

- **Merge** or enable auto-merge.
- Commit secrets or real customer data.
- Skip tests for behavior claimed in acceptance criteria.

## Definition of done

{{DEFINITION_OF_DONE}}