# Pipeline stage prompts

One markdown file per pipeline stage. Copy into your agent runner or paste into Cursor chat.

## Tailoring

Replace placeholders:

- `{{CLIENT_NAME}}` — neutral client label
- `{{REPO_ROOT}}` — monorepo or split paths
- `{{WEB_STACK}}` — e.g. `Angular 19 standalone`
- `{{API_STACK}}` — e.g. `.NET 8 Web API`
- `{{DEFINITION_OF_DONE}}` — your team's DoD bullets
- `{{BRANCH_PREFIX}}` — e.g. `feature/`

## Limits

Prompts do not enforce git operations; pair with [rules](../rules/) and CI checks.