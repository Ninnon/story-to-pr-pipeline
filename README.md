# story-to-pr-pipeline

Demo and reusable **kit** for an AI-assisted dev pipeline aimed at small **Angular + .NET** teams. A user story flows through intake → spec → devil's-advocate review → implementation with tests → **human-reviewed PR**. The pipeline **never auto-merges**.

## Repository layout

| Path | Description |
|------|-------------|
| [app/](app/) | Sample task board (Angular web + ASP.NET Core API) |
| [kit/](kit/) | Consultant-tailorable prompts, rules, templates, CI, install scripts (v0.1.0) |
| [docs/](docs/) | Pipeline run artifacts (`pipeline-run-001/` added in the story PR) |
| [AGENTS.md](AGENTS.md) | Agent guardrails (installed from kit) |

## Install the kit in another repo

```bash
git clone https://github.com/Ninnon/story-to-pr-pipeline.git
cd story-to-pr-pipeline
./kit/scripts/install-kit.sh --repo-root /path/to/your-repo --yes
```

See [kit/README.md](kit/README.md) for tailoring prompts and branch protection notes.

## Local development

See [app/README.md](app/README.md).

## Pipeline walkthrough

**Run 001** (filter tasks by status and assignee) is documented in the story PR with artifacts under `docs/pipeline-run-001/`. After that PR merges, this section links each stage and measured timings — see the story branch README diff for the full walkthrough.