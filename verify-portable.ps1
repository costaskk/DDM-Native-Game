# Verify the actual packaged files using only a fresh lab profile.
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$target=Join-Path $PSScriptRoot ('lab\portable-'+(Get-Date -Format 'yyyyMMdd-HHmmssfff'))
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::ExtractToDirectory((Join-Path $PSScriptRoot 'NativeDuel-portable.zip'),$target)
$bin=Join-Path $target 'NativeDuel'
New-Item -ItemType Directory -Path "$target\lab" | Out-Null
if (Test-Path "$bin\Saves") {throw 'Unexpected portable profile'}
$previousAudioDriver=$env:SDL_AUDIODRIVER
try {
    $env:SDL_AUDIODRIVER='dummy'
    $runs=@(,@('--arena-test','core'))+(0..5 | ForEach-Object {,@('--figures','part',"$_",'6')})
    $jobs=$runs | ForEach-Object {Start-Process "$bin\NativeDuel.exe" -ArgumentList $_ -WorkingDirectory "$bin" -PassThru}
    $jobs | ForEach-Object {$null=$_.Handle}
    $jobs | Wait-Process
    if($jobs | Where-Object ExitCode){
        Get-Content "$bin\native-error.log" -First 10
        throw 'Portable build failed'
    }
} finally {
    $env:SDL_AUDIODRIVER=$previousAudioDriver
}
$report=Get-Content "$target\lab\arena-ui.txt" -Raw
if(!$report.Contains('24 career cups in mixed order, 97 scripted rewards') -or !$report.Contains('102 full CPU rival matches') -or !$report.Contains('champion and audio mixing verified')){throw 'Incomplete portable test'}
Write-Output $target,$report
