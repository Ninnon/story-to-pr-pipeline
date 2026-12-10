# CI workflows

| Workflow | Purpose |
|----------|---------|
| `ci-web.yml` | Install, build, test Angular app |
| `ci-api.yml` | Restore, build, test .NET API |
| `pipeline-artifacts.yml` | On PRs, verify artifact links in description |

## Install

Copied to `.github/workflows/` by `install-kit.sh`.

## Branch protection (manual)

Configure in GitHub **Settings → Branches** for `main` (and integration branches):

1. Require pull request before merging.
2. Require status checks: `web`, `api` (job names from workflows).
3. Require `pipeline-artifacts` for PRs that use the `pipeline` label or touch `docs/pipeline-run-*`.
4. **Do not** allow bypass for bots/agents you do not trust.
5. Disable auto-merge for agent-opened PRs (policy / CODEOWNERS).

This kit does not apply branch protection via API (varies per org).