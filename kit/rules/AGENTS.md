# Agent instructions (story-to-PR pipeline)

This repository demonstrates an AI-assisted pipeline for small **Angular + .NET** teams.

## Pipeline stages

1. Intake → `01-story.md`
2. Spec → `02-spec.md`
3. Devil's advocate → `03-devils-advocate.md` (and update spec)
4. Implement + test → `04-implementation-notes.md`
5. Open PR → `05-pr-description.md`; **human merges**

## Non-negotiables

- **Never auto-merge.**
- No secrets or real customer data in git.
- Keep MIT-licensed, generic naming.

## Paths

- Web: `app/web`
- API: `app/api`
- Kit: `kit/`
- Pipeline artifacts: `docs/pipeline-run-XXX/`

Use prompts in `kit/prompts/` and Cursor rules in `.cursor/rules/` (installed from `kit/rules/`).