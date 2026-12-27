$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$isolated=Join-Path $PSScriptRoot 'lab\isolated'
$bin=Join-Path $isolated 'bin'
New-Item -ItemType Directory -Force -Path "$bin\Art","$isolated\lab" | Out-Null
if (Test-Path "$bin\Workshop.gba","$bin\DungeonDice.exe","$bin\gba_bios.bin" | Where-Object {$_}) {throw "Unexpected compatibility files"}
foreach ($name in 'NativeDuel.exe','Crests.pack','Dice.tsv','Arena.dll','RulesV3.dll','RulesV3.tsv','RulesV2.dll','RulesV2.tsv','SDL2.dll','Codex.tsv','Abilities.tsv','Native.tsv','ArenaCards.tsv','Shop.tsv','Dialogue.tsv','RulesV5.dll','RulesV5.tsv','Winner.png','Confetti.png','RulesV4.dll','RulesV4.tsv','Staff.tsv','Credits.png','Counter.png','Grandpa0.png','Grandpa1.png','Grandpa2.png','Grandpa3.png','King0.png','King1.png','King2.png','King3.png','Prize0.png','Prize1.png','Prize2.png','Scenes.tsv','Court0.png','Court1.png','Court2.png','Sculpts.tsv','Starter.tsv','Events.tsv','Rivals.tsv','Notices\SDL2.txt'){
    Copy-Item -LiteralPath "Game\$name" -Destination $bin
}
foreach ($line in Get-Content Game\Native.tsv) {
    $id=($line -split "\t")[0]
    foreach ($suffix in 'art.jpg','mesh','skin.png'){
        $src="Game\Art\$id.$suffix"
        if(Test-Path -LiteralPath $src){Copy-Item -LiteralPath $src -Destination "$bin\Art"}
    }
}
Copy-Item -LiteralPath 'Game\Masters','Game\Prints' -Destination $bin -Force -Recurse
Copy-Item -LiteralPath 'Game\Audio' -Destination $bin -Force -Recurse
Copy-Item -LiteralPath 'Game\Rivals' -Destination $bin -Force -Recurse
Copy-Item -LiteralPath 'Game\Figures' -Destination $bin -Force -Recurse
Copy-Item -LiteralPath 'Game\Arenas' -Destination $bin -Force -Recurse
# Only the release voice pack and creature sounds.
New-Item -ItemType Directory -Force -Path "$bin\Voices","$bin\Sounds" | Out-Null
Copy-Item -LiteralPath 'Game\Voices\Announcer' -Destination "$bin\Voices" -Force -Recurse
Copy-Item -LiteralPath 'Game\Voices\README.txt' -Destination "$bin\Voices" -Force
New-Item -ItemType Directory -Force -Path "$bin\SummonSound","$bin\Sounds\Creatures" | Out-Null
Copy-Item 'Game\SummonSound\README.txt' "$bin\SummonSound" -Force
foreach ($stem in 'ember','wyvern','thunder','hydra','stone','dread','seal','aura','servo','cleave','snarl','pulse','bellow','chirp') {
    Copy-Item "Game\Sounds\Creatures\$stem.wav" "$bin\Sounds\Creatures" -Force
}
Copy-Item -LiteralPath 'Game\Sounds\README.txt' -Destination "$bin\Sounds" -Force
foreach ($clip in 'Sounds/Divine/244-EN.wav','Sounds/Divine/245-EN.wav','Sounds/Divine/244.wav','Sounds/Divine/245.wav','SummonSound/EN/72.wav','SummonSound/EN/133.wav','SummonSound/JA/1.wav','SummonSound/JA/133.wav','Sounds/1.mp3','Sounds/133.wav') {
    New-Item -ItemType Directory -Force -Path (Split-Path "$bin/$clip") | Out-Null
    Copy-Item -LiteralPath "Game/$clip" -Destination "$bin/$clip" -Force
}
$previousAudioDriver=$env:SDL_AUDIODRIVER
try {
    $env:SDL_AUDIODRIVER='dummy'
    # Duel, saves and menus run in one process while six others check all 331 figures.
    Remove-Item "$bin\native-error.log" -ErrorAction SilentlyContinue
    $runs=@(,@('--arena-test','core'))+(0..5 | ForEach-Object {,@('--figures','part',"$_",'6')})
    $jobs=$runs | ForEach-Object {Start-Process "$bin\NativeDuel.exe" -ArgumentList $_ -WorkingDirectory $bin -PassThru}
    $jobs | ForEach-Object {$null=$_.Handle}
    $jobs | Wait-Process
    $failed=@($jobs | Where-Object ExitCode).Count
    Get-Content (0..5 | ForEach-Object {"$isolated\lab\sculpt-checks.$_.tsv"}) | Set-Content "$isolated\lab\sculpt-checks.tsv"
} finally {
    $env:SDL_AUDIODRIVER=$previousAudioDriver
}
if ($failed) {Get-Content "$bin\native-error.log" -First 12; throw 'Standalone test failed'}
Get-Content "$isolated\lab\arena-ui.txt"
