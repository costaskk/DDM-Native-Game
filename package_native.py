"""Package the independently tested local build. Never include player files."""
import re
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
from hashlib import sha256

root=Path("lab/isolated/bin")
log=Path("lab/isolated/lab/arena-ui.txt")
assert "Native duel completed, save restored." in log.read_text()
assert sha256((root/'RulesV5.dll').read_bytes()).hexdigest()=='9376f43388084543cf9553f33e5041d70292f6f28ca5bb4f9330a9477a90c58f'
assert sha256((root/'RulesV4.dll').read_bytes()).hexdigest()=='7bfe4fd27372c741dc6695d6d342a5621ca48c9777072ea6fe88ba353d21920c'
assert sha256((root/'RulesV3.dll').read_bytes()).hexdigest()=='16e97532e359ab6d1e825b71dd5b94bd2bc385fcb9381a74989fae925d6849ca'
assert sha256((root/'RulesV2.dll').read_bytes()).hexdigest()=='1464b23d0b4e97a810f8f62efd774deba3136608802fcebd79180784919d8e64'
assert 'title defense, 12 staff pages' in log.read_text()
assert '24 career cups in mixed order, 97 scripted rewards' in log.read_text()
assert '24 bracket fixtures' in log.read_text()
assert '102 full CPU rival matches' in log.read_text()
assert 'champion and audio mixing verified' in log.read_text()
assert len(list((root/'Audio').glob('*.wav')))==64
for table,n in [('Native',389),('ArenaCards',389),('Shop',389),('Dialogue',102),('Scenes',14),('Staff',12),('Sculpts',287)]:
    assert len((root/(table+'.tsv')).read_text(encoding="utf-8-sig").splitlines())==n
# Keep the release, Workshop viewer and native rules descriptions in sync.
def workshop_rows(table):
    rows = (root / (table + '.tsv')).read_text(encoding='utf-8-sig').splitlines()
    return {int(r[0]):r for r in (line.split('\t') for line in rows) if r[0].isdigit() and 371 <= int(r[0]) <= 399}
native, abilities, library, codex = map(workshop_rows, ['Native','Abilities','ArenaCards','Codex'])
assert native.keys() == abilities.keys() == library.keys() == codex.keys() == set(range(371,400))
for die, row in native.items():
    assert row[1] and row[1] == abilities[die][2] == library[die][9] == codex[die][9], die
    assert abilities[die][3:] == ['Game', ''] and not library[die][11] and not codex[die][11], die
checks=(log.parent/'sculpt-checks.tsv').read_text(encoding="utf-8-sig").splitlines()
assert len(checks)==331 and len({r.split("\t")[2] for r in checks})==331
assert all(int(r.split("\t")[1])>0 for r in checks)
assert len(set(sha256(p.read_bytes()).digest() for p in (root/'Figures').glob('*.portrait.png')))==26
out=Path('NativeDuel-portable.zip')
files=['NativeDuel.exe','Crests.pack','Dice.tsv','Arena.dll','RulesV3.dll','RulesV3.tsv','RulesV2.dll','RulesV2.tsv','SDL2.dll','Codex.tsv','Abilities.tsv','Native.tsv','ArenaCards.tsv','Shop.tsv','Dialogue.tsv','RulesV5.dll','RulesV5.tsv','Winner.png','Confetti.png','RulesV4.dll','RulesV4.tsv','Staff.tsv','Credits.png','Counter.png','Grandpa0.png','Grandpa1.png','Grandpa2.png','Grandpa3.png','King0.png','King1.png','King2.png','King3.png','Prize0.png','Prize1.png','Prize2.png','Scenes.tsv','Court0.png','Court1.png','Court2.png','Sculpts.tsv','Starter.tsv','Events.tsv','Rivals.tsv']
roster=(root/'Masters/Roster.tsv').read_text(encoding="utf8").splitlines()
assert len(roster)==50
files.append('Masters/Roster.tsv')
for row in roster:
    stem=row.split('\t')[0]
    assert re.fullmatch('master[0-9]{3}',stem)
    files.extend(['Masters/'+stem+'.mesh','Masters/'+stem+'.skin.png'])
for name,digest in [('slifer.mesh','94f29643d7ba6bccd325d8808add223aabc52c9b5f73b09cdc15d188f14b56e1'),
                    ('slifer.skin.png','68e1761a09c9ced142e4bf047ce12620ca5686007ac511259501b3ae3d45f9d9')]:
    assert sha256((root/'Prints'/name).read_bytes()).hexdigest()==digest
    files.append('Prints/'+name)
for name,digest in [
    ('obelisk.mesh','a71b24ec67e921d45b1e585a47b295f2774582c44f849e721ce64e81f04c5868'),
    ('obelisk.skin.png','09e43efcd70084706ab3e26651667705131cb7498b8d4b17d8ccbec634abe09e'),
    ('ra.mesh','b5cd8ba64814482d9cbd3d84564070b289548535614215303444359f0a0bbb5d'),
    ('ra.skin.png','81c857200a09a4ed163b44f22e221974dd5de85e8e70b8d4575199acc984e9ff'),
]:
    assert sha256((root/'Prints'/name).read_bytes()).hexdigest()==digest
    files.append('Prints/'+name)
for name,digest in [
    ('curse.mesh', '9ef3ddedbad29e5f9391fb5266ea1020160321f7ef20c4707b71b9c694be5891'),
    ('curse.skin.png', '759fd3836222d725f303188d9fe9593cd8c5b8c5a8aeff91bf3da6c9e27e3e0e'),
    ('soldier.mesh', 'a7bcb4a0c32fa590b061cc51dcb83a062c7225b9fcf7bb92364d8029491b0743'),
    ('soldier.skin.png', '7419de9430bb73237bd0f0dac1407de78a1f30630c0636d5976ff7296af302d8'),
    ('black-chaos.mesh', '0564fbe4b98ea910d32a1ce696ceaf2d67094094a658badaac0524986425b827'),
    ('black-chaos.skin.png', 'c48fd671b34b357b1fbb36d3e4f63807159b0f58ff792d9576504cc1a5803b5d'),
    ('silver-fang.mesh', 'a186df503d3db71dda3651753b3bb7201c719733dbefb0235c61d831365d4492'),
    ('silver-fang.skin.png', '51b0fe19d82a69bbf3fc08144b8e4770a91aea39e2730330ebd409072d37ac01'),
    ('gate.mesh','71131000b4242d06a440dbe4586db974c5f4192366d79f45f2ed7d7a9bd26097'),
    ('gate.skin.png','7c55562339ed94230f993b59f111936f1748be06557ee01ee828fa0532849be3'),
]:
    assert sha256((root/'Prints'/name).read_bytes()).hexdigest()==digest
    files.append('Prints/'+name)
files.extend('Prints/die'+str(i)+'.png' for i in range(11))
files.extend('Prints/'+str(i)+'.png' for i in range(371,400))
files.extend('Prints/stand-'+str(i)+('.jpg' if i in (36,124,171) else '.png')
             for i in (36,124,125,126,127,171,243,244,245))
files.extend('Audio/'+p.name for p in Path('Game/Audio').iterdir() if p.suffix in ('.wav','.tsv'))
files.extend(f'Rivals/{i}.png' for i in range(1,103))
for line in Path('Game/Native.tsv').read_text(encoding="utf8").splitlines():
    i=line.split('\t')[0]
    files.append(f'Art/{i}.art.jpg')
    if Path(f'Game/Art/{i}.mesh').exists():files.extend([f'Art/{i}.mesh',f'Art/{i}.skin.png'])
files.extend('Figures/'+p.name for p in Path("Game/Figures").iterdir() if p.suffix in ('.png','.fig','.jpg'))
files.extend('Arenas/'+p.name for p in Path('Game/Arenas').iterdir() if p.suffix=='.jpg')
files.extend('Arenas/Custom/'+p.name for p in Path('Game/Arenas/Custom').iterdir() if p.suffix.lower() in ('.jpg','.jpeg','.png'))
calls=[p.name for p in Path('Game/Voices/Announcer').iterdir() if re.fullmatch(r'\d+\.wav',p.name)]
assert len(calls)==351
files.extend('Voices/Announcer/'+n for n in calls);files.extend(['Voices/README.txt','Sounds/README.txt','SummonSound/README.txt'])
files.extend('Sounds/Creatures/'+n+'.wav' for n in ('ember','wyvern','thunder','hydra','stone','dread','seal','aura','servo','cleave','snarl','pulse','bellow','chirp'))
# Pin the distributed clips so local replacements cannot leak into public builds.
pack={
    'Sounds/Divine/244.wav':'ff6e96d97130fda775f6f85f5c19c0fb965def17f47dbd7acf83914c296b3225',
    'Sounds/Divine/245.wav':'655082c51aa98e30e72d8da1a8cff4cbc7706852459908e47014489d4190412c',
    'Sounds/Divine/244-EN.wav':'8c9d853c5ec71ae5931c33d4d58e7904441e8396b78258925d737c352f3d13cb',
    'Sounds/Divine/245-EN.wav':'bd2f9c1535bdef24b83b7f195c68ac5720701461502a8b6bed8a94073514710b',
    'SummonSound/EN/72.wav':'0449e4d79c91a92d5f41faf26c0ff1106c0b6d26118d5fc922a4c1be946875ac',
    'SummonSound/EN/133.wav':'2e1ee91a47a167b483a91a9af7afd7c7de4269b83fe639614499a539e033a30a',
    'SummonSound/JA/1.wav':'273894778dbd1fcb92b111273019eceb8bb67b239ed7a902dd5c171468ef4afb',
    'SummonSound/JA/133.wav':'4648f1932df4c92fad872dfb96c60b8dd1f0a41b9d5d9d2fddcae8f9c7361dde',
    'Sounds/1.mp3':'c6021537bc9ad618a62036cacfee6caff17d5922fb3e2eb750c6814de6bc6178',
    'Sounds/133.wav':'9d8c8ceb0bcb524fb4458a2492121998dcf2f73556f88b4de6dbc46776300abf',
}
for clip,digest in pack.items():
    if sha256((root/clip).read_bytes()).hexdigest()!=digest:
        raise ValueError('Restore the release copy of '+clip)
    files.append(clip)
readme="""Dungeon Dice Monsters    /    Native Duel
Workshop Edition 1.1.2 for Windows x64
Includes the imported Egyptian Gods, Gate Guardian and its three parts,
Silver Fang, Black Luster Soldier, Magician of Black Chaos and Curse of
Dragon. Gaia rides the same dragon in his Dragon Champion form.

Extract the entire folder to a writable location. Open NativeDuel.exe.
Requires Windows with .NET Framework 4.8. No ROM, BIOS or network required.
Keep the accompanying game files together. Use a fresh folder when updating.

The game opens on the main menu. F11 or Alt+Enter switches full screen.
Settings holds display, board view, table, dice pictures, battle scenes,
computer player, sound, look and attack voices. Everything there is
remembered. Look switches between Classic and Anime, which draws figures,
boards and effects with ink lines and flat colour. Your own clips in the
SummonSound, Voices and Sounds folders play during summons and attacks. The README in each
explains the names. A computer announcer is available and off by default. The computer
player is Sharp or Relaxed.

When a duel ends, the result shows the figure of the duel and the totals.
Choose Rematch, Change dice or Main menu. Space replays the last battle.
A finished duel leaves Continue duel. Its save is kept as
Saves/Native.finished.sav.

The Dice library shows a live 3D figure for all 389 dice, sorted into 85
Original entries (50 supplied meshes and 35 reconstructions) and 304 other figures. Filter by type or level, search
by name or number, and play each attack, summon or defeat.

The full board fills the screen. When it is time to roll, the dice screen
opens by itself, the dice are thrown and the board returns. Press F or the
touchpad for all options, or to look at the board before rolling. Pause,
then Board, returns to the layout with a side panel.

Press V or Create from setup for the Sound room. Select any track or cue.
Use Settings > Soundtrack for Game, Anime Adaptive or Anime Playlist.
Adaptive follows the current scene and select rivals. In the anime jukebox,
V pins the selected song as your in-game soundtrack. C cycles modes.
Q/E changes pages between openings and battle themes.
Settings > Boards and statues lets you pick both Game Masters.
Use Space or Square to skip to the next group. Rival matches use their own.
Guest dice #371-399 include original prints. Use V in the figure viewer
to compare the printed rule and the current native implementation.
D or Triangle opens the Anime jukebox. Left/right changes series.
Enter or Cross imports, plays or pauses a recording. The jukebox plays
offline and skips missing tracks. See Jukebox/README.txt for filenames.
Four English/Japanese summon clips and two dragon roars are included.
Anime theme recordings are separate.
M or R3 cycles volume. Space stops playback. Escape returns to setup.

Press C or L3 for Campaign. Start with 15 dice and 200 G. Use Space or
Square to cycle through Active pool, Grandpa's Shop, Collection and Sell dice.
Only spares with a sale price can be sold. Confirm twice.
Q/E change pages. Confirm a purchase twice. Select an active slot and a
spare to equip it between tournaments. Press D or Triangle for events.
Win matches for dice and shop progress. Each cup pays gold at the final.
Play the five preliminaries in any order to open each final. Win all six
for the next circuit. New Era is available from the beginning. Defeat
rivals to unlock career exhibitions. Workshop guests are unlocked.
Each circuit's first final win plays the credits. Replay with C or L3.
After clearing the first three circuits, Yami arrives every fourth cup win
(excluding a first circuit clear). V or Create also opens a title duel. In scenes, Enter advances, Space skips an introduction or
pauses credits, and Escape goes back or skips. The scenes use original
rival dialogue and staff text with new staging and timing.
Progress saves to Saves/Career.sav. Pause to save mid-round.
The campaign uses adapted progression and rewards. Legacy campaign saves
remain separate. Some costs, timings and card stats are provisional.

Suspended matches from the last four independent releases keep their own
rules until the match ends. Retain all the included DLLs and tables.

Press F or click the touchpad in the pool, die picker or shop to inspect
a figure. Arrows rotate and zoom. Q/E cycle, Enter previews a summon,
Space previews an attack, D previews defeat, and Escape returns.
In the figure viewer, V or Create switches between the animated model
and the supplied tabletop standee for Curse of Dragon, Sanga, Kazejin,
Suijin, Gate Guardian, Magician of Black Chaos and the three Egyptian
Gods. Choices are saved per monster. Battle scenes stay animated.

Attacks, guards, counters, direct hits and defeats play as short battle
scenes. Enter or Escape skips one. Space or D speeds it up. Pause, then
Battle scenes, chooses Full, Fast, Brief or Off. The choice is remembered.

In Free Duel, choose one of ten pools or replace individual dice. Q and E switch sides.
Use Space in setup to toggle CPU or shared local play. Enter selects.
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
Roll three dice. Matching Summon levels allow a six-tile placement.
During placement, move the unfolded die with the arrows, D-pad or left
stick. Q/E or L1/R1 rotate it. Space or Square cycles legal patterns at
the star or snaps back to the nearest legal square. D or Triangle previews
the suggested placement. Enter or Cross places it. Escape or Circle cancels.
Gold tiles are legal. Red tiles cannot be confirmed. All six tiles must
be empty and touch your path or Lord along at least one edge as a group.
Up and down browse orders. Left and right change targets.
In battle, Space rolls, skips the summon, or ends your turn during orders.
D delegates one action to the computer. V switches 3D and flat views.
Press P for pause or Escape for back. Choose Save and return home before exiting.
Free Duel saves to Saves/Native.sav. Tournament saves to Saves/Tournament.sav.
D or Triangle in setup opens tournaments with your Azure dice. Use Q/E or
L1/R1 to switch circuits. Space or Square toggles single rival challenges.
Each event has four rounds. Progress saves between rounds. Use pause to
save mid-round. Rival challenges are exhibitions without saves or prizes.
Opponent pools use supported dice. Prizes are recorded as points.
This extracted copy has its own save folder.

Arena, on the Free Duel setup screen, changes the table and each Monster
Lord statue. Nine tables, your own pictures and 55 Game Masters. The choice is remembered.

Controller equivalents
D-pad or left stick    Browse
Cross                  Confirm or skip animation
Circle                 Back
Square                 Context action
Triangle               Suggested action
Create                 Switch view
Options                Pause or start Free Duel from setup
Touchpad click         Inspect figure, or board options in a duel
L3                     Campaign from setup
R3 or M                Cycle volume, including mute
L1 and R1              Change edited side or target, rotate placement

Includes 389 playable dice, original music and sound effects, a native
campaign and 24 tournaments. Figures include supplied meshes, native
reconstructions, shared character rigs and individual item models.
See Notices for sources. A software 3D renderer is
available if Windows cannot draw the board. Set DDM_SOFTWARE=1 to force it.
"""
tracks=re.findall(r'\{"([^"]+)","([^"]+)","([^"]+)","((?:DM|GX|OST)-\d\d)"\}',Path('src/Sound.cs').read_text(encoding="utf-8"))
assert len(tracks)==len({t[3] for t in tracks})==20
guide="Use Enter or Cross on an empty slot to import audio. MP3, WAV, M4A or WMA.\nAlternatively copy files here, for example DM-01.mp3. Playback is offline.\n\n"
guide+=''.join(f'{stem}  {title} ({artist})\n' for title,artist,video,stem in tracks)
with ZipFile(out,'w' ,compression=ZIP_DEFLATED,compresslevel=5) as z:
    for name in files:
        p=root/name
        assert p.stat().st_mtime<=log.stat().st_mtime and p.read_bytes()==(Path('Game')/name).read_bytes(),name
        z.write(p,'NativeDuel/'+name)
    for name in ['SDL2.txt','Figures.md']:z.write('Game/Notices/'+name,'NativeDuel/Notices/'+name)
    z.writestr('NativeDuel/README.txt',readme)
    z.writestr('NativeDuel/Jukebox/README.txt',guide)
with ZipFile(out) as z:
    assert z.testzip() is None
    assert not any(n.lower().endswith(('.gba','.sav','.bin','.bak','.log')) for n in z.namelist())
    print(len(z.namelist()),'files verified',out.stat().st_size,'bytes',sha256(out.read_bytes()).hexdigest())
