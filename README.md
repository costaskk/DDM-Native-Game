# Dungeon Dice Monsters · Workshop Edition

A fan-made Windows strategy game. Roll three dice, unfold a path across the board and fight your way to the opposing Monster Lord. Play against the computer or share a PC with another player.

**[Download v1.1.2 for Windows x64](https://github.com/costaskk/DDM-Native-Game/releases/download/v1.1.2/DDM-Native-Game-v1.1.2-win-x64.zip)** · [Latest release and checksum](https://github.com/costaskk/DDM-Native-Game/releases/latest)

## New in 1.1.2

- Curse of Dragon and Gaia the Dragon Champion share a painted dragon sculpt. Gaia rides with two articulated lances. The wings, neck, jaw and tail move together.
- Silver Fang howls when summoned and lunges on attack. Magician of Black Chaos performs a staff ritual. Both use animation tracks from the supplied models.
- Black Luster Soldier uses the Forbidden Memories model with native sword, shield and torso animation.
- Gate Guardian and its three component monsters use the same supplied model. Obelisk and Ra have new meshes, separate entrances and audio cues.

In the figure viewer, V or Create switches between the animated model
and the supplied tabletop standee for Curse of Dragon, Sanga, Kazejin,
Suijin, Gate Guardian, Magician of Black Chaos and the three Egyptian
Gods. Choices are saved per monster. Battle scenes stay animated.

Select the best three dice with 1–7 or Q/E (L1/R1). Auto is the computer
pick. Move, Attack, Defense, Magic and Trap maximize expected crests.
Summon maximizes the chance of a legal match. The choice lasts for the
duel session for that seat. Space / Square rolls your selection. D or
Triangle immediately rolls the suggested three for that priority.
Picking a fourth die replaces the oldest selection. Click a checked die
to remove it. Historical rules keep the original roll recommendation.

Click a friendly monster and then its legal destination or attack target.
During orders Q/E or L1/R1 changes units. C or L3 aims a move with the
arrows or D-pad. Enter / Cross commits it. Esc / Circle cancels aiming.
Use the action buttons on the full board or press F for all options.
End turn immediately with Space / Square or the End turn button.
A turn without orders and a hit without a defensive choice advance after
a short delay. Effects and costs still use the legal command menu.

## Workshop expansion 1.1.0

This build adds 29 playable dice, bringing the library to 389. The Workshop filter collects the 29 imported dice. In their figure viewer press V or Create to view the original print and again to see the implemented rules. All 29 have native effects. Settings → Boards and statues includes 55 Game Masters per side. Space or Square jumps to the next group.

[Browse the Workshop roster, effects and source mapping](WORKSHOP_EXPANSION.md)

### Workshop rules

- Roll a matching pair for a Cyber Dragon in hand. A legal LV2 or LV3 monster summon can also advance the corresponding Silent Swordsman or Armed Dragon already on the board. The replacement spends the summon and leaves the die in the pool.
- Cyber Twin Dragon uses two posed Cyber Dragon meshes. The Insect Token uses Basic Insect. Both appear during play and stay outside deck selection.
- Teal rings mark Warp Points. Travel between any two costs one movement step. Banishment keeps the die out of the graveyard.
- Medical Aid Kit, Energy Disc, Resurrection Scroll and Warp Vortex count as Spell Items. Construct checks use the monster identity, separate from the five native battle types. The imported dice use level-matched face layouts where the tabletop mod supplies multiple options.
- Open the figure viewer for the exact costs and the original print. Reactions pause the action for the defending player. Declining a reaction keeps the crests.

Settings → Soundtrack switches between the original score, scene-based anime music and a continuous playlist. The adaptive option starts automatically on first launch when DM-01 is installed. It follows the active rival and reduces music volume during voices and summons. From the anime jukebox, use Q/E or the shoulder buttons for the second page and V or Create to pin a favorite. C or L3 cycles modes. The soundtrack setting is remembered. The game falls back to its original music when recordings are missing.

## Install and play

1. Use 64-bit Windows 10 or 11 on an Intel or AMD PC with .NET Framework 4.8 or later and a writable local folder. The game uses WPF and includes SDL2. A keyboard is sufficient. A compatible gamepad is optional.
2. Download `DDM-Native-Game-v1.1.2-win-x64.zip` from **Assets**. GitHub’s automatic source archives contain code only.
3. Choose **Extract All**. Open the extracted **NativeDuel** folder and run **NativeDuel.exe**. Keep the files together. No installer, BIOS, ROM or internet connection is required to play.
4. Choose **Free Duel** to try a preset pool. Pick three dice and roll. When two summon crests match in level, choose a die and move its six-square preview. The star marks where the figure will appear.
5. Find six empty squares with at least one edge touching your path or Lord. Gold indicates a legal placement. Red blocks confirmation. Confirm to unfold the die, then spend crests to move, attack or use abilities.

To verify the archive, run `Get-FileHash .\DDM-Native-Game-v1.1.2-win-x64.zip -Algorithm SHA256` in PowerShell and compare the result with **SHA256SUMS.txt** on the release page. The build is unsigned.

## Modes and progression

- **Free Duel** offers ten preset pools, custom dice selection, two CPU settings and shared local play. In setup, use Space to switch between CPU and local play or Q/E to change sides.
- **Campaign** starts with 15 dice and 200 G. Buy and sell spares at Grandpa’s Shop, equip your pool between events and win cups to advance. Space cycles inventory views. D opens events. Purchases and sales need two confirmations.
- **Tournaments** include 24 four-round cups across four circuits. Switch circuits with Q/E and toggle single rival exhibitions with Space. Exhibitions carry no prizes or saves.
- **Dice library** has 389 dice. Search by name or number, filter by type and level, and inspect summons, attacks and defeats without affecting a match.
- **Settings** includes full or panel board layouts, 3D and flat views, Classic and Anime looks, arena choices, battle timing, sound and voice language.

## Controls

Prompts use PlayStation symbols. Button names describe the corresponding positions on other controllers.

| Action | Keyboard | Controller |
|---|---|---|
| Browse or move the placement | Arrows | D-pad or left stick |
| Confirm or skip a scene | Enter | Cross |
| Back or cancel | Esc | Circle |
| Roll, cycle legal nets or end orders | Space | Square |
| Suggest placement or delegate an action in orders | D | Triangle |
| Rotate the net or change pages | Q / E | L1 / R1 |
| Inspect a figure or open board options | F | Touchpad click |
| Change view or open Sound room from setup | V | Create |
| Campaign from setup | C | L3 |
| Tournaments from setup | D | Triangle |
| Pause | P | Options |
| Cycle volume | M | R3 |
| Toggle fullscreen | F11 or Alt+Enter | — |

During placement, Space also returns an invalid preview to a nearby legal square.

In the figure viewer, arrows rotate and zoom, Q/E cycle dice, Enter previews a summon, Space plays an attack and D shows defeat. C switches English and Japanese character voices.

## Audio and anime jukebox

From setup press **V**, then **D** in the Sound room. Left/right switches series, up/down selects an opening and Enter plays it. On a controller use Create, Triangle, the D-pad and Cross. Space or Square stops local playback. D returns to game audio.

Playback is offline. Press Enter or Cross on an empty slot to choose an audio file. The game copies it into **Jukebox** and keeps your original in place. Select the playing track again to pause or resume. Playback advances through the remaining tracks and skips empty slots. Space or Square stops it.

You can also place recordings in **Jukebox** beside the executable using the names below. For example, use `Jukebox/DM-01.mp3`. MP3, WAV, M4A and WMA are checked in that order. Playback depends on your Windows media codecs. The links below identify the songs for reference. The game never opens a browser.

| File stem | Opening | Artist or version |
|---|---|---|
| DM-01 | [Yu-Gi-Oh! Theme](https://www.youtube.com/watch?v=5cqTiRoOQbw) | English • Duel Monsters |
| DM-02 | [Voice](https://www.youtube.com/watch?v=-PG7eyV5soA) | CLOUD • Japanese |
| DM-03 | [Shuffle](https://www.youtube.com/watch?v=7xzNrzaqFiA) | Masami Okui • Japanese |
| DM-04 | [Warriors](https://www.youtube.com/watch?v=pkwO51Nx6Gc) | Yuichi Ikusawa • Japanese |
| DM-05 | [Overlap](https://www.youtube.com/watch?v=KI25lQ-lKiA) | KIMERU • Japanese |
| GX-01 | [Get Your Game On](https://www.youtube.com/watch?v=CN_DjYDHEVU) | English • GX |
| GX-02 | [Fine Weather Rising Hallelujah](https://www.youtube.com/watch?v=bDfgAKPrfq8) | Jindou • Japanese |
| GX-03 | [99%](https://www.youtube.com/watch?v=wlte4NVoVng) | BOWL • Japanese |
| GX-04 | [Teardrop](https://www.youtube.com/watch?v=8vRkbpCASo4) | BOWL • Japanese |
| GX-05 | [Precious Time, Glory Days](https://www.youtube.com/watch?v=aSnMNV2d-ms) | Psychic Lover • Japanese |

The second page accepts OST-01 through OST-10. See Jukebox/README.txt for the exact order.

The release includes game music, effects, creature cues and an optional computer announcer. The release includes Japanese Blue-Eyes White Dragon, English Red-Eyes Black Dragon, English and Japanese Blue-Eyes Ultimate Dragon summons and both Blue-Eyes roars. Obelisk and Ra have English summon cues and creature calls. Choose Auto for all available lines. A strict language selection skips missing translations. Anime theme recordings are separate. See the guides in **SummonSound**, **Voices** and **Sounds** for custom summons, attacks and roars. Choose the character language under Settings.

## Saves and troubleshooting

- Pause and choose **Save and return home** before exiting mid-match. **Saves** beside the executable contains `Native.sav`, `Tournament.sav` and `Career.sav`. Completed free duels move to `Native.finished.sav`.
- Close the game and back up **Saves** before updating. Extract to a fresh folder and copy your saves and custom audio across. Keep the new DLLs and tables together. Older suspended duels use versioned rules until completion.
- If the game fails to start, check extraction, folder write access, Windows architecture and .NET Framework. A missing DLL usually means an incomplete extraction. Check `native-error.log` if present.
- If the 3D board fails to render, try the flat view or run the following in PowerShell from the game folder. This setting lasts for the shell session.

```powershell
$env:DDM_SOFTWARE = '1'
.\NativeDuel.exe
```

## Building from source

Use Windows x64, PowerShell, the .NET Framework 4.8 compiler and WPF assemblies, and a Windows x64 clang++ toolchain with C++20 and static linking support on PATH. The packaging checks also use Python 3.10+ and PowerShell 7. Git is optional for local source snapshots.

1. Extract the matching release and copy its clean **NativeDuel** folder into the repository root as **Game**, next to **src**. It provides the tables, art, models, audio, crest data, SDL2 and historical rule libraries. The checkout alone cannot regenerate these assets.
2. From the repository root run the following commands. The first run copies the runtime into an isolated development folder. Use a fresh checkout when switching runtime versions.

```powershell
.\dev.ps1 -Engine -BuildOnly
.\lab\dev\Game\NativeDuel.exe
```

Close the game before rebuilding. Pass `-Engine` after C++ changes. The WPF entry point is in `src/Standalone.cs` and `src/native.rsp` lists the other C# files. The engine exports its interface in `src/arena_api.cpp`. See `src/dungeon.hpp` for layouts, `src/Cinematics.cs` for summons and `src/Sound.cs` for audio.

### Testing and packaging

Use a disposable checkout with a clean **Game** runtime. The copy step replaces its executable and engine with your build. The tests write profiles and reports under **lab**. Close running copies first.

```powershell
.\dev.ps1 -Engine -BuildOnly
clang++ -std=c++20 -O2 -static src/duel.cpp src/combat.cpp src/expansion.cpp src/pilot.cpp src/arena_test.cpp -o lab/arena-test.exe
if ($LASTEXITCODE) { throw 'Fixture build failed' }
.\lab\arena-test.exe
if ($LASTEXITCODE) { throw 'Engine test failed' }
Copy-Item .\lab\dev\Game\NativeDuel.exe, .\lab\dev\Game\Arena.dll .\Game\ -Force
.\test-standalone.ps1
python -X utf8 package_native.py
.\verify-portable.ps1
```

The engine fixtures cover both seats and 60 Workshop duels. Packaging checks card text across four tables, the standalone report, historical rule hashes and asset counts, then creates **NativeDuel-portable.zip**. The final script extracts the ZIP into a new profile and exercises the arena and figure renderer. Automated checks use dummy audio. Test physical audio, controllers and GPU behavior on target hardware separately.

## Scope and credits

This is an unofficial fan project. The campaign adapts progression, rewards and scene timing. Some effects and stats remain provisional, including Zanki (#82) and Dungeon Worm (#128). The Original filter includes supplied meshes, adaptations and reconstructions. The viewer identifies imported figures separately. Other figures include stylized models with shared rigs. Visual fidelity varies by die.

See **Notices/SDL2.txt** and **Notices/Figures.md** in the release for library and model credits. Yu-Gi-Oh! and third-party materials belong to their respective owners. This project has no official affiliation or endorsement.
