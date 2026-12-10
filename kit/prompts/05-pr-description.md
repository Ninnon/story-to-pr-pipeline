# Stage 5 — Pull request for human review

Open a PR targeting the integration branch (e.g. scaffold branch or `main` per team policy).

## PR title

`feat(scope): <story summary>`

## PR body must include

Use [kit/templates/pull_request_template.md](../templates/pull_request_template.md) and fill:

- Links to `01-story.md`, `02-spec.md`, `03-devils-advocate.md`, `04-implementation-notes.md`
- Story ID / issue link
- Test evidence (CI green)
- **Human review required** — explicitly state the agent did not merge

## Checklist

- [ ] CI passing
- [ ] Artifact paths listed
- [ ] No secrets
- [ ] Reviewer assigned (human)

## Never

Auto-merge, squash-merge without human approval, or bypass branch protection.