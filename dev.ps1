# Fast lab loop. Builds only NativeDuel into lab\dev and leaves Game untouched.
# Usage: ./dev.ps1 [-Engine] [-- arguments for the lab executable]
param([switch]$Engine,[switch]$BuildOnly,[switch]$Sheets,[string[]]$Run)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$bin="$PSScriptRoot\lab\dev\Game"
if (!(Test-Path $bin)) {
    New-Item -ItemType Directory -Force $bin,"$PSScriptRoot\lab\dev\lab" | Out-Null
    robocopy Game $bin /E /XD Saves /XF Workshop.gba DungeonDice.exe *.print.png *.hd.png *.cfg *.sav /MT:16 /NFL /NDL /NJH /NJS /NP | Out-Null
}
if ($Engine -or !(Test-Path "$bin\Arena.dll")) {
    clang++ -std=c++20 -O2 -static -shared src/duel.cpp src/combat.cpp src/expansion.cpp src/pilot.cpp src/arena_api.cpp src/raster.cpp -o "$bin\Arena.dll"
    if ($LASTEXITCODE) {throw 'Engine build failed'}
}
$fx="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$sources=Get-Content src\native.rsp
& "$fx\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /win32icon:src\die.ico "/out:$bin\NativeDuel.exe" "/reference:$fx\WPF\PresentationFramework.dll" "/reference:$fx\WPF\PresentationCore.dll" "/reference:$fx\WPF\WindowsBase.dll" /reference:System.Xaml.dll src\Standalone.cs $sources
if ($LASTEXITCODE) {throw 'Lab build failed'}
if ($BuildOnly) {return}
$env:SDL_AUDIODRIVER='dummy'
if ($Sheets) {
    # Six independent processes render the figure sheets.
    Remove-Item "$bin\native-error.log" -ErrorAction SilentlyContinue
    $jobs=0..5 | ForEach-Object {Start-Process "$bin\NativeDuel.exe" -ArgumentList '--figures','part',$_,6 -WorkingDirectory $bin -PassThru}
    $jobs | ForEach-Object {$null=$_.Handle}
    $jobs | Wait-Process
    if ($jobs | Where-Object ExitCode) {Get-Content "$bin\native-error.log" -TotalCount 14; throw 'Figure sheets failed'}
    Get-Content (0..5 | ForEach-Object {"$PSScriptRoot\lab\dev\lab\sculpt-checks.$_.tsv"}) | Set-Content "$PSScriptRoot\lab\dev\lab\sculpt-checks.tsv"
}
if ($Run) {
    Remove-Item "$bin\native-error.log" -ErrorAction SilentlyContinue
    $p=Start-Process "$bin\NativeDuel.exe" -ArgumentList $Run -WorkingDirectory $bin -PassThru -Wait
    if ($p.ExitCode) {Get-Content "$bin\native-error.log" -TotalCount 14; throw "Lab run failed ($($p.ExitCode))"}
}
