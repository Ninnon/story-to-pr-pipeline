# Pipeline rules

Copy into `.cursor/rules/` (or merge into `AGENTS.md`) when installing the kit.

| File | Use |
|------|-----|
| `pipeline-guardrails.mdc` | Never merge; PR-only; no secrets |
| `angular-conventions.mdc` | Standalone Angular patterns |
| `dotnet-conventions.mdc` | ASP.NET Core API patterns |
| `testing-expectations.mdc` | Required test coverage mindset |

Tailor glob patterns in each `.mdc` if your paths differ from `app/web` and `app/api`.