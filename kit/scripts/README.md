# Install scripts

## Bash

```bash
./kit/scripts/install-kit.sh --repo-root /path/to/client-repo [--web-path app/web] [--api-path app/api] [--dry-run]
```

Use `--yes` to skip confirmation prompt.

## PowerShell

```powershell
./kit/scripts/install-kit.ps1 -RepoRoot C:\path\to\client-repo [-DryRun]
```

## What gets copied

- `kit/rules/*.mdc` → `.cursor/rules/`
- `kit/rules/AGENTS.md` → repo root (optional merge)
- `kit/templates/user_story_issue_form.yml` → `.github/ISSUE_TEMPLATE/`
- `kit/templates/pull_request_template.md` → `.github/`
- `kit/ci/*.yml` → `.github/workflows/`

Prompts stay under `kit/prompts/` unless you copy them to a client docs folder.

## Limits

Does not modify GitHub branch protection or secrets. Review diff before committing.