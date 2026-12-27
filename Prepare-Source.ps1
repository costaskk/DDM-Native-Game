# Run locally from the project root. No remote or network operations.
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)]
    [ValidatePattern('^[a-zA-Z0-9][a-zA-Z0-9-]{0,38}$')]
    [string]$GitHubUser,
    [string]$Message = "Workshop Edition native game source"
)
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    function Invoke-SourceGit {
        & git @args
        if ($LASTEXITCODE -ne 0) { throw "Git failed during $($args[0])" }
    }
    if ($env:GIT_DIR -or $env:GIT_WORK_TREE -or $env:GIT_INDEX_FILE) {
        throw 'Clear Git directory overrides before preparing this repository.'
    }
    $files = @('.gitignore','README.md','WORKSHOP_EXPANSION.md','dev.ps1','test-standalone.ps1','verify-portable.ps1','package_native.py','Prepare-Source.ps1')
    $files += @(Get-ChildItem -LiteralPath src -File | Where-Object {
        $_.Extension -in '.cs','.cpp','.h','.hpp','.inc','.toml','.rsp' -or $_.Name -eq 'die.ico'
    } | ForEach-Object { "src/$($_.Name)" })
    foreach ($path in $files + @(Get-Content src/native.rsp)) {
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Missing $path" }
    }
    if (-not (Test-Path -LiteralPath .git)) {
        Invoke-SourceGit init -b main
    }
    $existing = @(Invoke-SourceGit ls-files)
    foreach ($path in $existing) {
        if ($path -notin $files) { throw "Unexpected tracked file $path. Review before continuing." }
    }
    Invoke-SourceGit add -- @files
    $tracked = @(Invoke-SourceGit ls-files)
    if (Compare-Object $files $tracked) { throw 'Source file list does not match the Git index.' }
    Invoke-SourceGit diff --cached --stat
    $changed = @(Invoke-SourceGit diff --cached --name-only)
    if ($changed.Count -gt 0) {
        Invoke-SourceGit -c "user.name=$GitHubUser" -c "user.email=$GitHubUser@users.noreply.github.com" commit -q -m $Message
    }
    Invoke-SourceGit log -1 --oneline
    Write-Output "Checked $($tracked.Count) local source files. Nothing was pushed."
} finally {
    Pop-Location
}
