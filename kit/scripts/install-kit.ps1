param(
  [Parameter(Mandatory = $true)]
  [string]$RepoRoot,
  [string]$WebPath = "app/web",
  [string]$ApiPath = "app/api",
  [switch]$DryRun
)

$ErrorActionPreference = "Stop"
$KitRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

function Copy-KitFile {
  param([string]$Source, [string]$Dest)
  if ($DryRun) {
    Write-Host "[dry-run] Copy $Source -> $Dest"
    return
  }
  $destDir = Split-Path $Dest -Parent
  if (-not (Test-Path $destDir)) { New-Item -ItemType Directory -Path $destDir | Out-Null }
  Copy-Item -Path $Source -Destination $Dest -Force
  Write-Host "Installed $Dest"
}

$RepoRoot = Resolve-Path $RepoRoot
Write-Host "Installing story-to-PR kit v0.1.0 into $RepoRoot"

Get-ChildItem (Join-Path $KitRoot "rules\*.mdc") | ForEach-Object {
  Copy-KitFile $_.FullName (Join-Path $RepoRoot ".cursor\rules\$($_.Name)")
}

Copy-KitFile (Join-Path $KitRoot "rules\AGENTS.md") (Join-Path $RepoRoot "AGENTS.md")
Copy-KitFile (Join-Path $KitRoot "templates\user_story_issue_form.yml") (Join-Path $RepoRoot ".github\ISSUE_TEMPLATE\user_story.yml")
Copy-KitFile (Join-Path $KitRoot "templates\pull_request_template.md") (Join-Path $RepoRoot ".github\pull_request_template.md")

foreach ($wf in @("ci-web.yml", "ci-api.yml", "pipeline-artifacts.yml")) {
  Copy-KitFile (Join-Path $KitRoot "ci\$wf") (Join-Path $RepoRoot ".github\workflows\$wf")
}

Write-Host "Done. Tailor rules globs if paths differ from $WebPath and $ApiPath."