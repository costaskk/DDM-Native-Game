using System;
using System.Collections.Generic;
using System.Linq;

// The named attack of every monster:
// id | name | source | style element | effect | count | tint | core | other name
// Source: E called out in the English show, J translated from the Japanese show or manga,
// D from later games, O invented for this game. "-" keeps the figure's usual style.
// "*" in front of the effect gives the attack the long cinematic.
partial class Studio {
    sealed class Move {
        public string name,source,style,kind,tint,core,other;public int count;public bool grand;
        public bool Official{get{return source!="O";}}
    }
    const string attackTable=@"
1|White Lightning|E|beam storm|*torrent|3|#69B8FF|#FFFFFF|Burst Stream of Destruction
2|Rune Harp Refrain|O|-|strings|7|#8FF5D8|#FFFFFF
3|One-Eyed Avalanche|O|crush earth|fissure|7
4|Dragon Flame|D|breath fire|fireball|5
5|Hungry Cellar Dark|O|-|wheel|5
6|Magic Lightning|E|lightning thunder|thunder|4
7|Fireball Attack|E|breath fire|fireball|7
8|Cap Quake|O|-|quake|6
9|Edge of Nothing|O|-|gaze|1
10|Flame Breath|J|breath fire|fireball|7
11|Sword Tail Slash|E|slash steel|cross|2|||Dragon Tail Sword
12|Mire Hammer|O|crush earth|fissure|6
13|Horn Furrow|O|-|quake|7
14|Flaming Sword of Battle|E|slash fire|*firesword|3|#FF6A22|#FFE9A8|Salamandra Flame Strike
15|Time Magic|E|spell holy|clock|12|#FFD98A|#FFFFFF|Time Roulette
16|Unsealed Stomp|O|-|cage|6
17|Unsealed Kick|O|-|cage|6
18|Unsealed Palm|O|-|cage|6
19|Unsealed Grip|O|-|cage|6
20|Obliterate|E|spell fire|*column|8|#FF8A2A|#FFF6D0|Hellfire of Rage
21|Lightning Strike|E|lightning thunder|*thunder|8|#FFE066|#FFFFFF|Demon Lightning
22|Poison Zole|J|-|miasma|5
23|Axe Slam Attack|E|crush steel|cross|1|||Axe Crusher
24|Riverbank Riposte|O|-|crescent|2
25|Cave-In|O|crush earth|fissure|6
26|Ridge Splitter|O|-|crescent|2
27|Rusted Oath|O|-|cross|2
28|Night Wing Shriek|O|breath dark|sonic|5
29|Foot Stomp|E|crush earth|fissure|8
30|Double Mace Bash|E|crush steel|cross|2
31|Dark Light|E|spell dark|sigil|2|||Dark Glide
32|Dark Magic Attack|E|spell dark|*sigil|3|#A24CFF|#FFD6FF|Black Magic
33|Stone Blizzard|E|spell earth|shards|18|#B9A98C|#F4EBD6
34|Double Dragon Lance|E|thrust fire|*drill|5|#FF5A3C|#FFE2C0
35|Spiral Spear Strike|E|thrust steel|*drill|6|#FF4F6A|#FFE9F0|Spiral Shaver
36|Dragon Flame|E|breath fire|fireball|8|||Hell Flame
37|Scale of Unrest|O|-|strings|6
38|Silver Blade Slash|E|slash steel|cross|2|||Faerie Blade Slash
39|Faceless Recital|O|-|sigil|2
40|Twin Fist Rally|O|crush steel|fist|2
41|Glaring Chaos|E|spell holy|sigil|2|||Shine Chaos
42|Three-Eyed Surprise|O|-|gaze|1
43|Ultimate Laser Beam Shock|E|beam plasma|torrent|1
44|Armoured Lunge|O|bite venom|claws|3
45|Scissor Boomerang|J|slash earth|blades|3
46|Needle Swarm|O|-|rain|13
47|Shell Rush|O|dive earth|quake|5
48|Long Leap|O|-|quake|4
49|Silk Trap|O|spores plant|strings|7
50|Tornado of Doom|E|spores wind|tornado|5|||Moth Burning Death Tornado
51|Fluffy Panic|O|-|halo|3
52|Tusks of the Lost|O|thrust ice|spears|7
53|Undertow Maw|O|-|tidal|1
54|Scratch Slash|D|claw wind|claws|3|#74E8C4|#FFFFFF|Cyber Slash
55|Triangle Ecstasy Spark|E|claw wind|*triangle|3|#8FF5C8|#FFFFFF|Triple Scratch Attack
56|Striped Cleaver|O|-|crescent|2
57|Moonless Rush|O|pounce ice|crescent|3|#BFD4F2|#FFFFFF
58|Quarry Swing|O|-|fissure|5
59|Perfect Moth Hurricane|D|spores wind|*tornado|7|#B7F08A|#FFFFFF
60|Battle-Axe Crush|E|crush steel|cross|2|||Speeding Killer Slash
61|Noxious Nostril Gust|E|breath venom|miasma|9|||Thousand Nose Breath
62|Squid Submission|J|jet water|tidal|1
63|Drifting Sting|O|-|strings|8
64|Silk Eclipse|O|-|tornado|3
65|Tidal Attack|E|jet water|tidal|2|||Rage of the Sea Dragon God
66|Rock Crush Sword|J|slash earth|fissure|7
67|Bone Mace Round|O|-|fissure|5
68|Coil Break|O|-|spiral|3
69|Rummaging Axe Attack|E|slash steel|cross|2|||Air Slice
70|Stampede Bite|O|-|quake|7
71|Furrowed Charge|O|-|quake|6
72|Inferno Fire Blast|E|breath fire|*fireball|16|#FF4A1E|#FFD9A0|Dark Flame Shot
73|Falling Keep|O|-|meteor|5
74|Call of the Graveyard|E|slash dark|crescent|3|||Card Eraser
75|Electroshock Attack|E|lightning thunder|thunder|4|||Magical Wave
76|Three-Mouthed Howl|O|-|sonic|5
77|Iron Vigil|O|-|fist|1
78|Artillery|J|cannon earth|salvo|4
79|Goddess Reversal|O|-|halo|6
80|Tail-Lash Charge|O|-|crescent|2
81|Battle Axe Swipe|E|slash steel|cross|2
82|Autumn Draw|O|-|petals|14|#FF7A4A|#FFE3B0
83|Low Crawl Bite|O|-|quake|5
84|Big Top Blast|O|-|halo|5
85|Second March|O|-|cross|2
86|Deadly Zombie Breath|E|breath venom|miasma|9
87|Flame Dagger Acrobatic Attack|E|slash fire|blades|5|||Acrobatic Hell Dance
88|Gourd Moon Dirge|O|-|halo|3|#FF9A3D|#C8FF7A
89|Ultimate Battle Fist|E|crush steel|fist|2|||Ultimate Screw Knuckle
90|Four Winds Reel|O|-|tornado|4
91|Sentence at Midnight|O|-|chain|3
92|Silent Crossing|O|-|cross|3
93|Thirteenth Toll|O|-|cage|5
94|Riptide Snare|O|-|tidal|1
95|Coal Heart Flare|O|breath fire|fireball|6
96|Little Leaf Gale|O|-|leaves|14
97|Flamethrower Waltz|O|-|spiral|4
98|Wall of Standing Water|O|-|tidal|2
99|Molten Fireball|E|breath fire|*meteor|7|#FF5A1E|#FFE0A0|Meteor Flare
100|Headsman's Ribbon|O|-|crescent|3
101|Severed Dusk|O|-|cross|2
102|Pearl Claw|O|-|claws|3
103|Dust-Wing Bite|O|-|leaves|9
104|Juggler's Secret|O|-|halo|5
105|Quiet Seal Script|O|-|sigil|1
106|Locked and Loaded|O|-|salvo|4
107|One-Breath Draw|O|-|cross|1
108|Lid of the Unseen|O|-|cage|6
109|Mirror Parry Thrust|O|-|crescent|3
110|Fin Flurry|O|-|tidal|1
111|Stuffing Slam|O|-|quake|4
112|Megaphone Ray|O|-|sonic|6
113|Three-Headed Kindling|O|-|fireball|7
114|Three-Legged Stumble|O|-|quake|4
115|Belly Flop from Orbit|O|-|shards|12|#AEE6FF|#FFFFFF
116|Bulwark Fall|O|-|halo|4
117|Enchanted Dust|E|spores holy|petals|16|#FFC2E8|#FFFFFF|Fairy Dust
118|Chaos Blade|E|slash dark|*chaos|4|#6E7BFF|#FFE38A
119|Borrowed Reflection|O|-|gaze|1
120|No Way Out|O|-|cage|9
121|Pit Spider Drop|O|-|strings|8
122|Ambush Attack|E|claw venom|miasma|6|||Fears of Cemetery
123|Labyrinth Drill|D|thrust earth|drill|4
124|Electric Breaker|D|lightning thunder|thunder|5
125|Gale Force Shock|D|spell wind|tornado|4|||Evil Gale of Destruction
126|Tidal Surge|E|jet water|tidal|2
127|Thunderstroke|E|lightning thunder|*guardian|3|#FFD23C|#FFFFFF|Majin Shockwave
128|Tunnel Swallow|O|-|fissure|7
129|Whip Hand Lesson|O|-|strings|4
130|Charged Gargoyle Breath|O|-|thunder|3
131|Vengeance Strike|E|slash steel|cross|3
132|Lamp Smoke Fist|O|-|fist|2
133|Neutron Blast|E|beam storm|*triple|3|#7CC8FF|#FFFFFF|Ultimate Burst
134|Swamp Pun|O|-|claws|3
135|Forearm Slash|E|slash earth|cross|2
136|Bombarding Beak|E|dive wind|feathers|14
137|Toon Attack|J|pounce dark|halo|4
138|Fearsome Fire Blast|E|breath fire|*fireball|12|#FF4F2A|#FFE6B0|Saint Fire Giga
139|Uncorked|O|-|spiral|3
140|Slashing Blade Attack|E|slash steel|clockblade|3
141|Soul Spear|E|thrust holy|drill|4
142|Shock Rocket Attack|E|cannon fire|salvo|9
143|Belly Laugh|O|-|claws|4
144|Riveted Ruin|O|-|claws|4
145|Reed Reel|O|-|leaves|10
146|Lightning Force|E|lightning thunder|thunder|5
147|Second Reading|O|-|sigil|1
148|Coin of Fortune|O|-|halo|5
149|Older than Roots|O|-|leaves|14
150|Red Bone Dive|O|-|feathers|12|#FF6A5A|#FFE0D0
151|Bamboo Rain|O|-|blades|5
152|Shell Joust|O|-|crescent|2
153|Trapdoor Snap|O|-|claws|2
154|Spare Cannonball|O|-|fireball|6
155|Boulder Sneeze|O|-|shards|12|#D9974B|#FFE2AE
156|Sisters' Duet|O|-|sigil|2
157|Bow of Small Mercies|O|-|feathers|9|#FFF0C0|#FFFFFF
158|Ear Clap|O|-|sonic|3
159|Spore Lance|O|-|petals|12|#B9D94A|#FFFFFF
160|Three-Eyed Hush|O|-|gaze|1
161|Cinder Paw|O|-|claws|3
162|Ice Block Bash|O|-|shards|16|#9BE4FF|#FFFFFF
163|Twin Thunder Choir|O|-|thunder|6
164|First Good Spell|O|-|sigil|1
165|Crowned Gale|O|-|feathers|14|#5AA8FF|#FFFFFF
166|Nightmare Sonic Blast|E|breath dark|sonic|8|||Nightmare Shadow Sonic
167|Falling Ember|O|dive fire|meteor|5
168|Meteor Black Barrage|O|-|*meteor|9|#FF5A1E|#FFE0A0
169|Blazing Breath Attack|E|breath fire|fireball|8
170|Skull Wheel Burnout|O|-|wheel|6
171|Chaos Scepter Blast|E|spell dark|*sigil|4|#5C6CFF|#E8D8FF|Spell of Destruction
172|Plasma Laser Cannon|E|cannon plasma|salvo|6
173|Heartstring Arrow|O|-|spiral|3
174|Mesmerizing Magic|E|spell dark|gaze|1|#B06BFF|#FFE6FF
175|Pilfered Power Attack|E|soul dark|gaze|1|#9A4CFF|#FFD0FF
176|Absorption Force|E|soul dark|gaze|5|#9A4CFF|#FFD0FF|Thousand-Eyes Spell
177|Flute of Command|O|-|sonic|4
178|Flash Flare Blast|E|breath fire|*fireball|15|#FF3C3C|#FFEFD0|Dark Mega Flare
179|Gun Cannon Shot|J|cannon plasma|*salvo|9|#35E0D2|#FFFFFF|Proton Blast
180|Cyber Energy Shock|E|spell plasma|*psychic|5|#5CFF9A|#F0FFE0|Psychic Wave
181|Dark Burning Attack|E|spell holy|*sigil|3|#FF7CC0|#FFF3D8|Black Burning
182|Twofold Grave Breath|O|-|miasma|7
183|Swamp Fire Blast|E|breath fire|fireball|8
184|Short Fuse Lunge|O|-|fireball|6
185|Twin Sword Slash Attack|E|slash steel|cross|2
186|Rampaging Ball Attack|E|dive thunder|thunder|4
187|Dragon Tongue Sigil|O|-|sigil|2
188|Stealth Slash Attack|E|slash dark|cross|4
189|Lightning Staff Attack|E|lightning thunder|thunder|5|||Lightning Rod
190|Marsh King Bite|O|-|claws|4
191|Diamond Blade Strike|E|slash ice|shards|14|#BFEFFF|#FFFFFF
203|Diamond Devastator|E|breath ice|*shardstorm|22|#9BE4FF|#FFFFFF|Diamond Breath
204|Twin Barrel Salute|O|-|salvo|4
205|Wing Turret Flame|O|-|fireball|6
206|Treadline Barrage|O|-|salvo|5
207|Alligator Blade Swipe|E|slash steel|cross|2
208|Mighty Fist|E|crush dark|*fist|2|#8E5CFF|#C9FFB0|Exodia Crush
210|Judgement of Dunes|O|-|tornado|4|#E9C46A|#FFF6D8
211|Riddle of Claws|O|-|claws|4
212|Roar of the Valley|O|-|sonic|6
213|Shining Burst|J|beam holy|*torrent|4|#9FD8FF|#FFFFFF
214|Halo Bump|O|-|halo|4
215|Quill Cascade|E|dive wind|feathers|18|#7BF4BC|#FFFFFF|Feather Break
216|Flare Storm|E|spell fire|firestorm|5|#FF542D|#FFEE8E|Burst Fire
217|Clay Clobberer|E|crush earth|fist|1|#D29D76|#FFF8BF|Clay Knuckle
218|Slice and Dice Attack|E|slash steel|cross|3|#FFCA4C|#FFFFFF|Power Edge Attack
219|Infernal Rage|E|breath fire|*firestorm|7|#FF4420|#FFFBC4|Flame Shoot
220|Voltic Thunder|E|beam thunder|*thunder|7|#FFCB39|#9DFDFF
221|Ruby Sonic|D|beam fire|sonic|4|#FF4F7A|#FFE0EC|Ruby Flash
222|Sapphire Tornado|E|spell wind|tornado|5|#4F86FF|#E6F0FF
223|Amethyst Power Pounce|E|pounce dark|claws|4|#B07CFF|#F6E8FF|Amethyst Nail
224|Sevenfold Crystal Arc|O|-|prism|7
225|Rainbow Refraction|E|beam holy|*prism|7|#FF9ACB|#FFFFFF|Over the Rainbow
226|Stripe Run Cannonade|O|-|salvo|5
227|Broad Wing Volley|O|-|salvo|5
228|Tiger Dive Bombardment|O|-|salvo|7
229|Ultimate Destruction|D|cannon plasma|*salvo|12|#35E0D2|#FFFFFF
230|Cannon Firestorm|E|cannon plasma|*salvo|10|#FFB23C|#FFFFFF|XYZ Hyper Cannon
231|Hook and Bind|O|-|chain|2
232|Rapid Blast Barrage|E|cannon steel|salvo|8|||Revolving Shot
233|Wapper Shoot|J|bite steel|chain|3
234|Closing Gate|O|-|cage|7
235|Goyo Lariat|D|slash steel|*chain|4|#FF7A4A|#FFF0C8
236|Firestorm Slash|E|slash fire|firesword|2
237|Fossil Headbutt|O|-|fist|1
238|Sky Cannon Blast|E|cannon plasma|salvo|9
239|Launchpad Jab|O|-|fist|1
240|Jet Punch|E|crush plasma|fist|1
241|Perfect Jet Punch|O|crush plasma|fist|3
242|Overclocked Slash|O|-|cross|2
243|Thunderforce Attack|E|beam thunder|*thunderforce|9|#FFD23C|#FFFFFF|Super Conduction Wave Thunder Force
244|Fist of Fate|E|crush storm|*godfist|1|#5C86FF|#E3ECFF|God Hand Crusher
245|Blaze Cannon|E|beam fire|*sunbeam|12|#FFA51E|#FFFFFF|God Blaze Cannon
246|Prow Breaker|O|-|quake|6|#D07A3C|#FFE3B0
247|Reed Bow Snap|O|-|spears|4|#C9E060|#FFF6C0
248|Falling Portcullis|O|-|cage|7|#E0B45A|#FFFFFF
249|Blue Pyre Toll|O|-|halo|4|#3FA9F5|#E8FBFF
250|Unblinking Pounce|O|-|wheel|3|#E3C23B|#C79BFF
251|Eight-Move Checkmate|O|-|cage|8|#D9694F|#F2E3CB
252|Four Palm Thunder|O|-|fist|4|#4FD08A|#FFE9A0
253|Twin Glaive Coil|O|-|cross|4|#E2542F|#C6D0FF
254|Last Lantern Out|O|-|petals|16|#F04C9C|#FFC95A
256|Static Shockwave|E|lightning thunder|thunder|6|#50EAFE|#FFFFFF|Spark Flash
257|Bubble Blast|E|jet water|bubbles|20|#3AA5FF|#E1FEFF|Bubble Shoot
258|Wild Slash|E|slash earth|cross|3|#DB6946|#FFE3A0
259|Topaz Incisor Shred|E|bite earth|claws|4|#FFC24A|#FFF6D8|Topaz Bite
260|Emerald Cutter|E|slash plant|blades|6|#3FD98A|#E6FFF0
261|Cobalt Wing|D|dive wind|feathers|16|#4F7CFF|#DCE8FF
262|Amber Stomp|D|crush earth|fissure|8|#FFAE3C|#FFF0C8
263|Clever Strike|D|slash steel|cross|2
264|Closing Speed|O|-|sonic|4
265|Badge Bite|O|-|claws|3
266|Headgear Pulse|O|-|psychic|3
267|Hold the Line|O|-|fist|1
268|Afterburner Hook|O|-|fist|2
269|Buster Combination|O|-|fist|4
270|Gilfer Flame|E|spell fire|firestorm|6|||Scorching Flame
271|Gong of Patience|O|-|halo|4|#E9B23E|#8FD8FF
272|Black Rose Flare|E|beam fire|*rosefire|24|#EB1454|#FFBAD6|Hate Rose Whip
273|Blue Rose Requiem|O|-|petals|20|#4F86E8|#E0ECFF
274|White Lightning|E|beam storm|torrent|2|#69B8FF|#FFFFFF|Burst Stream
275|Sewer Swarm|O|-|miasma|5
276|Dragon Sword|E|slash steel|*greatsword|1|#8FB6FF|#FFFFFF|Destruction Sword Flash
277|Slow Bell Sermon|O|-|halo|6|#2FB8BD|#FFE3C0
278|Throne of Chaos Flame|O|-|firestorm|6
279|Bedrock Bore|O|-|drill|5|#F0B52E|#FFFFFF
280|Red Bell Tantrum|O|-|halo|5|#F0683A|#FFE9A0
281|Doom Gaze|D|spell dark|gaze|1|#7A5CFF|#FFD0F0|Pray-for-Death Gaze
282|Midnight Drumroll|O|-|quake|8|#9A6BE8|#F0DCFF
283|Crimson Audience|O|-|cage|10|#E0345C|#FFC2D0
284|Hourglass Verdict|O|-|clock|12|#B79CFF|#FFFFFF
285|Every Tool at Once|O|-|blades|7|#FF9A5A|#DCE8FF
286|Trench Lance|O|-|tidal|1
287|Sleep Pollen Aria|O|-|petals|14|#C8E88A|#FFFFFF
288|Bramble Volley|O|-|leaves|16
289|Five-Gate Annihilation|O|-|*fivefold|5|#FF7A3C|#FFFFFF
290|Metal Forearm Thrust|E|thrust steel|drill|3|||Iron Slash
291|Rolling Shriek|O|-|sonic|4
292|Lucky Six|O|-|petals|12|#FFE07A|#FFFFFF
293|Coupling Strike|O|-|salvo|4
294|Rosebush Rebuff|O|-|leaves|14
295|Hyper Gear Lance|O|-|torrent|1
296|God Phoenix|J|dive fire|*phoenix|14|#FF7A2E|#FFF2B0|Immortal Phoenix
297|Jade Interceptor|O|-|salvo|4
298|Pull-Cord Punch|O|-|fist|1
299|Scrap Fist|E|crush storm|*fist|1|#5AA8FF|#F0E8FF
300|Hedge Ambush|O|-|leaves|14|#9DC84A|#FF8A5A
301|Dust of Absolution|O|-|petals|20|#C79BE0|#FFE9A8
302|Star Nibble|O|-|halo|4
303|Orchard of Lamps|O|-|rain|8|#8FE0B8|#FFFFFF
304|Lid Off|O|-|petals|18|#F2A93B|#6CF0D0
305|Nasty Nostril Flame Attack|E|breath fire|fireball|7
306|Dark Destruction|D|claw dark|claws|6|#8E5CFF|#FFD0F0
307|Umbrella Trick|O|-|shards|14|#8FC8FF|#FFFFFF
308|Bombarding Light|D|spell holy|rain|12
309|Shadow of the Fist|O|-|fist|1|#5C86FF|#E3ECFF
310|Cold Fish Torpedo|O|-|salvo|3
311|Flame Petal|D|breath fire|petals|20|#FF6A2A|#FFE0A0
312|Seedling Spark|O|-|petals|10|#FF8A4A|#FFE9A8
313|Six-Shot Draw|O|-|salvo|6
314|Bolt Bristle|O|-|spears|7
315|Shadow of the Sun|O|-|wheel|9|#FFB52E|#FFFFFF
316|Scorching Crimson Flare|E|breath fire|*firestorm|9|#FF2E2E|#FFE0B0|Absolute Power Force
317|Wave of Destruction|E|crush dark|sonic|7|#D9405C|#FFD98A|Devilish Vacuum Wave
318|Second Spring|O|-|petals|14|#FF9FC8|#FFFFFF
319|Bouquet Bite|O|-|petals|10|#FF7CA8|#FFE6F0
320|Rose Retaliation|E|spores plant|leaves|18|||Thorn Whip
321|Shield Line Press|O|-|halo|3
322|Unlucky One|O|-|cage|6
323|Shadow of the Storm|O|-|thunder|4|#FF5A5A|#FFF2A8
324|Black Wick Drift|O|-|strings|9|#8E5CD8|#FFC2DC
325|Sonic Peck|O|-|sonic|4
326|Hyper Sonic Slash|E|slash wind|cross|3|||Sonic Edge
327|Aerial Twist|E|slash plant|tornado|4|#FF8AB8|#FFFFFF
328|Cosmic Flare|E|beam holy|*stardust|16|#80DEFF|#F7EDFF|Shooting Sonic
329|Strong Wind Stream|O|-|tornado|5
330|Iron Warrant|O|-|chain|3
331|Patrol Burnout|O|-|wheel|6
332|Gemini Double Radiation|D|spell storm|sigil|2
333|Goblin Pile-On|O|-|quake|7
334|Page-Turn Dive|O|-|claws|3|#FF9AD0|#FFFFFF
335|Seashell Pluck|O|-|bubbles|12
336|Lightning Strike|E|lightning thunder|thunder|6|#FFE066|#FFFFFF|Demon Lightning
337|Twilight Thorn Cut|O|-|petals|14|#A884E8|#FFFFFF
338|Both Edges|O|-|cross|2
339|Dragon Flame Blast|E|breath fire|firestorm|7
340|Malice Plume|O|-|spears|5|#A44CD8|#FFB0F0
341|Violet Hour|O|-|sigil|2|#B07CFF|#FFFFFF
342|Ivy Clasp|O|-|leaves|14
343|Fireball Attack|E|breath fire|fireball|7|||Fiery Cannonballs
344|Brilliant Backlash|O|-|*halo|9|#FFE27A|#FFFFFF
345|General's Verdict|O|-|cross|2|#C9D8FF|#FFFFFF
346|Harpoon of Doom|E|thrust water|tidal|2|#2F93E6|#D8F6FF|Hunting Attack
347|Lightning Blade Slash|E|slash thunder|thunder|3|||Magnet Sky Sword Flash
348|Attraction Press|O|-|fist|1|#FFC83C|#FFFFFF
349|Repulsion Wing|O|-|sonic|4|#FF7AB0|#FFFFFF
350|Magnet Saber|D|slash thunder|*greatsword|1|#FFD23C|#FFFFFF
351|Mana Break|J|slash fire|cross|2|#FF5A4A|#FFE0B0
352|Cemetery of Fire|E|breath fire|*firestorm|10|#FF6A2A|#FFF0C0
353|Pulverizing Pounce|E|pounce earth|claws|5|||Chimera Impact Dash
354|Sword of Dark Magic Attack|E|slash dark|sigil|2|#A24CFF|#FFD6FF|Rune Sword
355|Claw of Destruction|E|claw earth|claws|4
356|Dark Mega Slash|J|slash steel|cross|4|#FF4A4A|#FFFFFF
357|Rotting Inferno|O|-|miasma|10|#8FD84A|#F0FFC0
358|Skull Mountain Slam|O|-|fissure|8
359|Dark Burning Attack|D|spell holy|sigil|2|#FF7CC0|#FFF3D8
360|Sand Grave|O|-|tornado|3|#D9B46A|#FFF0C8
361|Scimitar of the Damned|O|-|cross|2
362|Skull Rider Guillotine|O|-|cross|3|#8E5CFF|#FFFFFF
363|Star Bump|O|-|halo|3
371|Circuit Surge|O|beam storm|torrent|3
372|Threefold Burst|O|beam storm|torrent|3
373|Azure Flash|O|beam storm|torrent|3
374|Clockwork Crush|O|slash steel|cross|2
375|Royal Sting|O|slash steel|cross|2
376|Panther Rush|O|slash steel|cross|2
377|Rocket Impact|O|slash steel|cross|2
378|Azure Command|O|slash steel|cross|2
379|Ember Peck|O|beam storm|torrent|3
380|Nightfall|O|spell holy|sigil|3
381|Dimensional Rift|O|beam storm|torrent|3
382|Crimson Bite|O|slash steel|cross|2
383|Banishing Cut|O|slash steel|cross|2
384|Healing Needle|O|spell holy|sigil|3
385|Warp Salvo|O|beam storm|torrent|3
386|Tidal Strike|O|slash steel|cross|2
387|Twin Salvo|O|beam storm|torrent|3
388|Recoil Shot|O|beam storm|torrent|3
389|Armed Burst|O|beam storm|torrent|3
390|Draconic Barrage|O|beam storm|torrent|3
391|Quiet Edge|O|slash steel|cross|2
392|Silent Slash|O|slash steel|cross|2
393|Silencing Blade|O|slash steel|cross|2
394|Kiwi Charm|O|spell holy|sigil|3
395|Chocolate Charm|O|spell holy|sigil|3
396|Apple Charm|O|spell holy|sigil|3
397|Lemon Charm|O|spell holy|sigil|3
398|Berry Charm|O|spell holy|sigil|3
399|Midnight Charm|O|spell holy|sigil|3
999|Sun Sphere Pulse|O|-|wheel|12|#FFB52E|#FFFFFF
";
    static readonly Dictionary<int,Move> moves=ReadMoves();
    static Dictionary<int,Move> ReadMoves(){
        var all=new Dictionary<int,Move>();
        foreach(var line in attackTable.Split('\n').Select(q=>q.Trim()).Where(q=>q!="")){
            var q=line.Split('|');Func<int,string> at=i=>q.Length>i&&q[i]!=""?q[i]:null;
            all.Add(int.Parse(q[0]),new Move{name=q[1],source=q[2],style=q[3]=="-"?null:q[3],kind=q[4].TrimStart('*'),grand=q[4][0]=='*',count=int.Parse(q[5]),tint=at(6),core=at(7),other=at(8)});
        }
        return all;
    }
    static Move AttackOfDie(int id){Move q;return moves.TryGetValue(id,out q)?q:null;}
    static string SignatureOf(int id){var q=AttackOfDie(id);return q==null?null:q.name;}
    static string NameNote(int id){
        var q=AttackOfDie(id);if(q==null)return "Items do not attack.";
        return (q.source=="E"?"Name called in the show":q.source=="J"?"Name translated from the Japanese original":q.source=="D"?"Name from later games":"Name made for this game")+(q.other==null?".":".  Also known as "+q.other+".");
    }
    static string[] InkOf(int id,string element){
        var q=AttackOfDie(id);var ink=elements[element];
        return q==null||q.tint==null?ink:new[]{q.tint,q.core};
    }
}
