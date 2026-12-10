# Stage 3 — Devil's advocate review

Critically review `02-spec.md` for pipeline run **{{RUN_ID}}**.

## Mindset

Assume the spec will fail in production or review. Find gaps, not typos.

## Output

Write `docs/pipeline-run-XXX/03-devils-advocate.md` with:

1. **Findings** — severity (blocker / should-fix / nit), category (security, UX, testability, scope creep, ops)
2. **Spec changes applied** — bullet list of edits made to `02-spec.md` after review
3. **Residual risks** — accepted trade-offs

Update `02-spec.md` in place to reflect agreed changes. Link both files from the eventual PR.

## Guardrails

- No auto-merge.
- No secrets in specs.
- Keep scope aligned with `01-story.md`.