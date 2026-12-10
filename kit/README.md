# Story-to-PR pipeline kit (v0.1.0)

Reusable assets for consulting teams running an AI-assisted pipeline: **story → spec → devil's-advocate review → implementation + tests → human-reviewed PR**. The pipeline must **never auto-merge**.

## Contents

| Path | Purpose |
|------|---------|
| [prompts/](prompts/) | Stage prompts with client placeholders |
| [rules/](rules/) | Cursor/AGENTS conventions and guardrails |
| [templates/](templates/) | GitHub issue form, spec, checklist, PR template |
| [ci/](ci/) | GitHub Actions workflows and branch-protection notes |
| [scripts/](scripts/) | Install the kit into a client repository |

## Quick install (this demo repo)

```bash
./kit/scripts/install-kit.sh --repo-root . --yes
```

## Version

See [CHANGELOG.md](CHANGELOG.md). Current kit version: **0.1.0**.

## Known limits

- Artifact linkage checks rely on PR description conventions, not GitHub APIs for issue links alone.
- Branch protection is documented, not applied by script.
- Prompts assume a human runs each stage (Cursor agent or chat); no hosted orchestrator is included.