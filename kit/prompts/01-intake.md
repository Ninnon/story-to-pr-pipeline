# Stage 1 — Story intake

You are assisting **{{CLIENT_NAME}}** on **{{REPO_ROOT}}**.

## Input

A user story (issue or free text).

## Output

Save `docs/pipeline-run-XXX/01-story.md` containing:

1. Story text (verbatim)
2. Acceptance criteria (numbered, testable)
3. Out of scope (explicit)
4. Open questions (if any; do not block on guesses)

## Constraints

- Stack: front end **{{WEB_STACK}}**, API **{{API_STACK}}**.
- **Never merge** to default branch; only open PRs for human review.
- No secrets, customer data, or employer-specific references in artifacts.

## Definition of done (intake)

{{DEFINITION_OF_DONE}}