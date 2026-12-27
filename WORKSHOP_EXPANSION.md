# Workshop expansion · 27 December 2026

All eight supplied Workshop JSON files were read recursively as data. No mod code ran. Asset counts below include repeats and scenery. The final column counts references without a matching local mesh or bundle.

| Workshop ID | Model references | Distinct cached assets | Unresolved references |
|---|---:|---:|---:|
| 651415640 | 40 | 4 | 0 |
| 2471619022 | 135 | 20 | 6 |
| 3032191543 | 240 | 54 | 20 |
| 401621809 | 202 | 56 | 0 |
| 3301203403 | 56 | 22 | 0 |
| 2995818817 | 79 | 35 | 0 |
| 2512294180 | 115 | 51 | 0 |
| 1953607128 | 309 | 63 | 4 |

The 30 missing references reduce to two source URLs for accessories, including counters and random-card machinery. The cached Dice Dimensioner Unity bundle was identified but not converted. The original 21 verified card meshes already use the mod files. No further exact replacements for existing AI figures were found. Scenery, tokens and storage objects were excluded from the monster roster.

## New figures

Settings → Boards and statues includes 55 choices per side. Space or Square jumps between groups. The 12 duelists include Yami Yugi, Yugi Muto, Seto Kaiba, Joey Wheeler, Téa Gardner, Marik Ishtar, Yami Bakura, Weevil Underwood, the Kaiba Corp Guide, Yusei Fudo, Jack Atlas and Akiza Izinski. Matching campaign rivals use their own pieces. The model labeled Ryou Bakura uses the source material ML_Yami_Bakura. The four colored Monster Lords and five Capsule Monster variants use their own group. The guest monsters are also selectable here. Several models share geometry and use different skins. The original black plinths were removed where separable. The turntable and battle poses are native animations.

## Cards and dice

Open Dice library → Workshop. Select a die to inspect its model and press V or Create to toggle the full printed card. Each new die is playable in Free Duel. Shop prices are an adaptation of 1,000 G per level. Levels, HP, ATK and DEF come from the supplied prints. Source card IDs through 9004 are in mod 1953607128. The six Magician Girl cards come from the unnamed deck inside B.L.A.C.K. Magic in mod 401621809. The second Dark Magician Girl has its own stats and skin. #181 is preserved.

The level bags in 1953607128 give several six-face layouts per level. They do not assign a unique die to every card. Assignments cycle between the verified layouts at that level. The unresolved LV4 question-mark face is excluded. The dice use the original texture tiles. Native tribes map Constructs to Dragon or Warrior, Fairy and Dark to Spellcaster, Aqua to Beast and Zombie to Undead. Items and alternate summon rules differ between the native game and these tabletop sets. No engine rule is implied by a printed card image. Active rules are listed in the game and in Game/Native.tsv.

**Needs confirmation** — the three supplied Silent Swordsman figures are labeled LV1, LV2 and LV3. The associated cards form a LV2, LV3 and LV4 chain. They are paired in ascending order in the game. Masters retain their original labels. Red-Eyes B. Chick transforms into Red-Eyes B. Dragon. Its print does not name a destination. The Blue-Eyes Alternative print is separate from Blue-Eyes Shining. Attack names for the new entries are original. Cyber Twin Dragon uses two posed Cyber Dragon meshes. Insect Token uses Basic Insect. Neither form occupies a collectible slot.

| ID | Name | Geometry and skin | Print | Level | Status | Native ability |
|---|---|---|---|---:|---|---|
| 371 | Cyber Dragon | master046 | 8613 | 3 | Game | Summon as LV2 if you control no Cyber Dragon. On summon, add a copy to hand. Pay 3 Magic and sacrifice an adjacent Cyber Dragon to fuse into Cyber Twin. |
| 372 | Cyber End Dragon | master088 | 8614 | 4 | Game | Flying. Opponents cannot spend Defense against its attacks. Pay 5 Trap on destruction to become Cyber Twin Dragon instead. |
| 373 | Blue-Eyes Alternative White Dragon | master102 | 8607 | 3 | Game | Counts as Blue-Eyes White Dragon on the field, including for Kaibaman’s fusion. |
| 374 | Ancient Gear Golem | master092 | 8601 | 4 | Game | Reduce summon level by one per three fallen Constructs, down to LV1. Pay 1 Trap to ignore items for this turn. |
| 375 | Insect Queen | master055 | 8618 | 3 | Game | Tunneling. Your Beasts resist effect destruction. When you destroy an enemy monster, pay 4 Trap to create a 10/10/10 Insect Token on its square. |
| 376 | Panther Warrior | master056 | 8804 | 2 | Game | Regular attacks cost 3 Attack Crests. |
| 377 | Rocket Warrior | master060 | 8627 | 2 | Game | Spend 5 Attack to charge forward. Attack with 10 ATK per square moved or trigger a trap. Hitting a wall or obstacle costs 20 HP and shells the impact square if available. |
| 378 | Kaibaman | master064 | 8621 | 2 | Game | Dragons within three gain 10 ATK. Pay 10 Magic and sacrifice two adjacent Blue-Eyes to become Blue-Eyes Ultimate Dragon. |
| 379 | Red-Eyes B. Chick | master065 | 8502 | 1 | Game | After defeating a monster in battle, transform into Red-Eyes Black Dragon. |
| 380 | Dunames Dark Witch | master049 | 8701 | 2 | Game | Flying. Gain 10 ATK per 10 HP lost. After destroying a monster in battle, pay 1 Attack to raise maximum HP by 10. |
| 381 | Different Dimension Dragon | master089 | 8323 | 2 | Game | Flying. Immune to items. Pay 2 Defense to prevent damage from a level 2 or higher attacker. |
| 382 | Vampire Lord | master091 | 8356 | 3 | Game | After dealing battle damage, pay 1 Magic to heal allied Undead in 10 HP steps, up to the damage dealt. |
| 383 | D.D. Assailant | master098 | 8615 | 2 | Game | On defeat in battle, spend 3 Trap to banish both combatants and leave a Warp Point. All Warp Points are adjacent for movement. |
| 384 | Injection Fairy Lily | master099 | 8617 | 1 | Game | Flying. Once per turn, pay 2 Attack per 10 ATK for this monster or 2 Magic per 10 ATK for an adjacent ally until turn end. |
| 385 | D.D. Scout Plane | master100 | 8616 | 1 | Game | Tunneling. Move two squares per Movement. Spend 5 Trap to banish this monster and create a Warp Point. Pay 5 Magic at turn end to return beside your Lord. |
| 386 | Abyss Soldier | master101 | 8600 | 2 | Game | Pay 5 Trap to send an adjacent monster to an empty path next to its Lord. |
| 387 | Twin Barrel Dragon | master103 | 9004 | 2 | Game | Once per turn, spend 2 Trap to toss one coin. Heads deals 10 damage to an enemy within three. |
| 388 | Blowback Dragon | master104 | 9002 | 3 | Game | Once per turn, spend 3 Trap to toss two coins. Deal 10 damage per heads to an enemy within three. |
| 389 | Armed Dragon LV3 | master093 | 8605 | 3 | Game | Spend 3 Attack to attack a monster within six squares. Replace a legal LV3 monster summon to advance to Armed Dragon LV4. |
| 390 | Armed Dragon LV4 | master094 | 8606 | 4 | Game | Attack a distant monster for 5 Attack, or spend 8 Attack instead of attacking to deal 10 damage to every vulnerable enemy monster. |
| 391 | Silent Swordsman LV2 | master095 | 8700 | 2 | Game | Unaffected by Spell Items. Replace a legal LV2 monster summon to advance to Silent Swordsman LV3. |
| 392 | Silent Swordsman LV3 | master096 | 8629 | 3 | Game | Negate Spell Items within five squares. When an opposing Spell Item is destroyed, pay 3 Trap to advance to Silent Swordsman LV4. |
| 393 | Silent Swordsman LV4 | master097 | 8902 | 4 | Game | Negate all Spell Items. Neither player may spend Magic on effects or gain Magic from rolls. |
| 394 | Kiwi Magician Girl | master070 | girl2012 | 3 | Game | Spend 5 Magic to heal all allied Magician Girls by 10 HP. Pay 3 Trap to negate an opposing ability targeting Kiwi. |
| 395 | Chocolate Magician Girl | master071 | girl2011 | 2 | Game | Spend 3 Trap to redirect an attack to another eligible ally. Add 2 Magic to weaken the attacker by 10 ATK this turn. |
| 396 | Apple Magician Girl | master072 | girl2010 | 2 | Game | Spend 3 Trap to redirect an attack to another eligible ally. Add 2 Magic to weaken the attacker by 10 ATK this turn. |
| 397 | Lemon Magician Girl | master073 | girl2009 | 1 | Game | Spend 3 Trap to redirect an attack to another eligible ally. Add 2 Magic to weaken the attacker by 10 ATK this turn. |
| 398 | Berry Magician Girl | master074 | girl2008 | 1 | Game | Spend 2 Trap to redirect an incoming attack to another eligible ally. Pay 3 Trap to negate an opposing ability targeting Berry. |
| 399 | Dark Magician Girl (B.L.A.C.K.) | master075 | girl2014 | 3 | Game | Spend 6 Magic for +10 ATK and DEF this turn per fallen Spellcaster in your pool. Or trade 2 Magic for 1 Trap or vice versa. |

## Illustrated figures and reconstructed models

The eight JSON saves contain 1,176 mesh or bundle references. The nine figures below use separate Figurine_Custom image records. These pictures are the mod standees, with no freestanding 3D mesh found for these names. Game/Prints holds byte copies. Eight animated versions use the pictures as references. Slifer now uses a separately supplied GLB. For Magician of Black Chaos the native renderer also fits the mesh and face texture of Dark Magician #32 to a new rig.

| Die | Source label | Workshop save containing this image | Artwork SHA-256 |
|---|---|---|---|
| 36 | LV3 Curse of Dragon | 2471619022, 2512294180, 2995818817, 3032191543, 401621809 | 30becba0aa93deefacd7d6e617e65695717cd25090b6d8df223a0dc5b95b8d1d |
| 124 | LV4 Sanga of the Thunder | 2471619022, 2512294180, 2995818817, 3032191543, 401621809 | a99806f3b4e7cc9e7d4eda791c4ff93f2027f68a045320bb689f0cfaefc76431 |
| 125 | LV4 Kazejin | 2471619022, 3032191543, 401621809 | 7e02220f7df20266e26b075565ab9c37e171fd362b16556ee3c69eed58738112 |
| 126 | LV4 Suijin | 2471619022, 3032191543, 401621809 | 5af53263ffb2acc670b2e33b4aad671265c4265277a8c2c29a13dc37df59b98b |
| 127 | LV4 Gate Guardian | 2471619022, 3032191543, 401621809 | d6d5cb16a233f229f1b425755efcbfc056084363a3e97b0ba80230d59e5277c7 |
| 171 | LV4 Magician of Black Chaos | 2471619022, 2512294180, 2995818817, 3032191543, 401621809 | 47b554e119ef0e45167aa273b62b24a963f6d759cac13d215e3b3d40028a158d |
| 243 | Slifer the Sky Dragon | 3032191543, 401621809 | b1d32e0d31aa5a254ac811293f62fa552e24cd802777b6395550bc479a293f67 |
| 244 | Obelisk the Tormenter | 3032191543, 401621809 | 4085b821b154e49c45ae8200562cb2eccfc1d16aef89acebdc5e04c528060689 |
| 245 | Winged Dragon of Ra | 3032191543, 401621809 | a649cbadffe4ea286109edf03dc4b242b68a87f5e3f23cd442021223ae230af6 |

### Slifer the Sky Dragon (243)

The supplied slifer-the-sky-dragon.zip contains source/model.glb (SHA-256 7d74805d192433147b53d441d026d09cd23ba3f04974c127bbcddbc1f5990c52). The runtime preserves 10,329 vertices, 9,994 triangles, the UVs and the embedded 2048 x 2048 color texture in Prints/slifer.mesh and Prints/slifer.skin.png. The GLB has no skeleton or clips. WorkshopForms.cs animates the geometry in model space and tracks the lightning origin. The native renderer uses its own lighting and smooth normals. The separate metallic, roughness and normal maps are unused. The tabletop illustration remains available with V or Create. Older runtimes without the imported pair use the previous sculpt.
