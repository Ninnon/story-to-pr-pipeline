#!/usr/bin/env bash
set -euo pipefail

KIT_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
REPO_ROOT="."
WEB_PATH="app/web"
API_PATH="app/api"
DRY_RUN=0
ASSUME_YES=0

usage() {
  echo "Usage: $0 --repo-root PATH [--web-path PATH] [--api-path PATH] [--dry-run] [--yes]"
}

while [[ $# -gt 0 ]]; do
  case "$1" in
    --repo-root) REPO_ROOT="$2"; shift 2 ;;
    --web-path) WEB_PATH="$2"; shift 2 ;;
    --api-path) API_PATH="$2"; shift 2 ;;
    --dry-run) DRY_RUN=1; shift ;;
    --yes) ASSUME_YES=1; shift ;;
    -h|--help) usage; exit 0 ;;
    *) echo "Unknown arg: $1"; usage; exit 1 ;;
  esac
done

REPO_ROOT="$(cd "$REPO_ROOT" && pwd)"

copy_file() {
  local src="$1" dest="$2"
  if [[ $DRY_RUN -eq 1 ]]; then
    echo "[dry-run] cp $src -> $dest"
  else
    mkdir -p "$(dirname "$dest")"
    cp "$src" "$dest"
    echo "Installed $dest"
  fi
}

echo "Installing story-to-PR kit v0.1.0 into $REPO_ROOT"
echo "  web: $WEB_PATH"
echo "  api: $API_PATH"

if [[ $ASSUME_YES -eq 0 && $DRY_RUN -eq 0 ]]; then
  read -r -p "Continue? [y/N] " ans
  [[ "${ans:-}" =~ ^[Yy] ]] || { echo "Aborted."; exit 1; }
fi

for rule in "$KIT_ROOT/rules/"*.mdc; do
  [[ -f "$rule" ]] || continue
  copy_file "$rule" "$REPO_ROOT/.cursor/rules/$(basename "$rule")"
done

copy_file "$KIT_ROOT/rules/AGENTS.md" "$REPO_ROOT/AGENTS.md"
copy_file "$KIT_ROOT/templates/user_story_issue_form.yml" "$REPO_ROOT/.github/ISSUE_TEMPLATE/user_story.yml"
copy_file "$KIT_ROOT/templates/pull_request_template.md" "$REPO_ROOT/.github/pull_request_template.md"

for wf in ci-web.yml ci-api.yml pipeline-artifacts.yml; do
  copy_file "$KIT_ROOT/ci/$wf" "$REPO_ROOT/.github/workflows/$wf"
done

echo "Done. Tailor rules globs if paths differ from $WEB_PATH and $API_PATH."