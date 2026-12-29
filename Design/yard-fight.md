# The yard fight and the garage

Rules: `yard.mjs`, and the same rules in C# in `Unity/Assets/Brawl.cs`. `Tests/turns.mjs` records turns from the first and `Tests/Program.cs` replays them in the second.
Tests: `fair.mjs` (can every yard be won?), `parts.mjs` (is every part useful?) and `garage.mjs` (does switching gear pay?).

## The fight
- One line of nine spaces: you, up to three rivals, and up to two hazards.
- You choose a **place**, not a menu item. Five choices at most, and nothing is timed.
- Rivals mark exactly where they will strike. They hit whatever is there, including each other.
- Highlight a choice and the spaces that will then be hit turn red.
- Each yard gives you fuel for a set number of turns. After that you lose 1 health a turn, so dodging forever does not work.
- From yard 2 on, rivals wear 1 extra health of armour (not the Toaster).

## Fair fights
A playtest found a yard no gear could win. Three rules now stop that:
1. **No rival is out of reach.** Every one of the 729 load-outs can beat every kind of rival alone. `fair.mjs` searches the positions to prove it.
2. **No yard is offered until it has been won.** The game plays each new yard with gear you own and only shows it if one set wins. It also rejects a yard where a set of your gear dies within three turns whatever you do. It checks up to eight sets.
3. **Losing leaves a way on.** The first loss in a yard gives you one new part. You also see gear that is known to win, and can retry or pick from two other yards.

## Momentum and Overdrive
Earn 1 Momentum, at most once a turn, when a rival is hurt by another rival, the crusher, a wire, a blast or a collision, goes over the edge, or when its attack misses or you stop it completely. Five fills the meter. It carries over to the next yard.

A full meter adds **Overdrive**: every rival on both sides takes 2 and is hurled outwards (heavy ones stay put), and nothing can touch you that turn. Chains of two or more are counted on screen.

## Objectives
- Wreck every rival
- Hold the marked space for 5 turns
- Collect all 3 crates
- Wreck the Compactor

The first yard is always a straight fight and the fifth is always the boss. The others draw one. The boss smashes two spaces deep until it is half wrecked, then it charges.

## The 27 parts
The weapon is what you do to a rival. The hull is what bracing does. The drive is how you move. A second copy makes a part Mk 2.

| Slot | Part | What it does | Mk 2 | Does best against |
|---|---|---|---|---|
| Weapon | Excavator | Hits 1 and knocks back 3. Heavy ones take 2 | hits 1 more | Menders |
| Weapon | Hydraulic claw | Hooks far rivals, throws or crushes near ones | throws hit 1 | Magnets |
| Weapon | Disc saw | Cuts for 3, does not move them | cuts for 4 | All sorts |
| Weapon | Magnet | Drags any far rival 2 spaces closer | and hits 1 | Magnets |
| Weapon | Burner | Burns everyone within 3 spaces for 1 | burns for 2 | Bombers |
| Weapon | Scrubber drum | Hits 1 and spins a rival to face away | hits 2 | Smashers |
| Weapon | Harpoon | Spears a far rival for 2, then reloads | spears for 3 | Chargers |
| Weapon | Frying pan | Hits 1 and stuns: it misses a turn | hits 2 | Chargers |
| Weapon | Hay fork | Stabs 2 deep, and whoever is behind | stabs for 3 | Live wires |
| Hull | Truck grille | Blocks 1 and bounces 2 back | bounces 3 | Throwers |
| Hull | Steam boiler | Blocks 1, blasts both sides away for 1 | blasts for 2 | Smashers |
| Hull | Roll cage | Blocks everything, then 1 while it rests | 1 more health | Chargers |
| Hull | Washing machine | Blocks 1, spins both sides to face away | and hits 1 | Smashers |
| Hull | Television | Every rival loses its aim, then blocks 1 | rests less | Smashers |
| Hull | Fridge | Blocks 1, freezes both sides for a turn | freezes for 2 | Bombers |
| Hull | Toaster | Blocks 1 and repairs 1, then rests | rests less | Magnets |
| Hull | Transformer | Blocks 1, next hit does 2 more | 3 more | Throwers |
| Hull | Vacuum | Blocks 1, sucks in the nearest each side | and hits 1 | Throwers |
| Drive | Six wheels | Rolls 2 spaces at a time | and rams for 1 | All sorts |
| Drive | Tracks | Bulldozes a rival 1 space for 1 | for 2 | Smashers |
| Drive | Spider legs | Swaps places with a rival, then rests | and hits 1 | All sorts |
| Drive | Walker legs | Leaps over a rival to the space behind | and hits 1 | Menders |
| Drive | Road roller | Driving up to a rival hits 1 | hits 2 | Throwers |
| Drive | Cowcatcher | Drives until it hits something, for 2 | for 3 | Menders |
| Drive | Skis | Blocks 1 whenever you move | blocks 2 | Menders |
| Drive | Tractor | Rolls 2, towing a rival behind you for 1 | for 2 | Bombers |
| Drive | Insulated legs | Yard hazards never hurt you | 1 more health | Bombers |

"Does best against" is the crew where the part most beats the average part (40 fights per crew, third yard, other gear random). Parts win between 65% and 86% of those fights overall.

## The rivals
| Rival | Health | Hits for | What it does |
|---|---|---|---|
| Bruiser | 5 | 4 | Smashes the space in front |
| Ripper | 3 | 2 | Charges until it hits someone |
| Lobber | 2 | 2 | Lobs at where you stood |
| Shield | 3 | 2 | First hit from the front only breaks its shield |
| Whistle | 4 | 3 | Charges hard, then needs a rest |
| Magnetron | 3 | 1 | Drags you 2 spaces closer |
| Dust Devil | 3 | 1 | Blows you 2 spaces away |
| Mender | 2 | 0 | Repairs the others |
| Toaster | 1 | 3 | Blows up both sides, even when wrecked |
| Blackout | 4 | 2 | Zaps the spaces 2 away |
| Compactor | 9 | 3 | Boss: smashes 2 deep. Half wrecked, it charges |
| Fuel drum | 1 | 2 | Blows up both sides when hit |

Crews: Smashers (Bruiser, Shield, Ripper); Chargers (Ripper, Whistle, Bruiser); Throwers (Lobber, Dust Devil, Bruiser); All sorts (Bruiser, Ripper, Lobber, Shield); Menders (Mender, Bruiser, Shield, Ripper); Bombers (Toaster, Lobber, Bruiser); Magnets (Magnetron, Whistle, Shield); Live wires (Blackout, Lobber, Toaster). The last four appear from yard 3.

## The hazards
- Crusher: slams every 4 turns
- Oil: anyone who lands on it slides on
- Live wire: hurts whoever ends a turn there
- Fuel drums: blow up when hit
- Belt: carries everyone along each turn
- Open ends: shove rivals off

The first yard always has the crusher. Later yards draw two.

## Contracts
Each yard offers a bonus part for one of these: take 2 damage or less; finish quickly; lose 2 rivals to the yard; make rivals wreck 2 of their own.

## The run
1. Smash one of three wrecks for its part.
2. In the garage, see the objective, every rival who will turn up and the hazards, and set your gear.
3. Every rival visibly carries a part. **Wreck it and you can salvage the part. Crush it or shove it off the end and the part is gone.** Crushing one repairs 1.
4. Keep two of the parts you recovered. The screen compares each with what you have fitted.
5. Choose the next of five yards.

## Does the garage matter?
Everyone here fights equally well, looking two turns ahead. Only their gear choices differ. 80 runs each, retrying after a loss.

| Garage habit | Clears all five yards without a loss | Fights needed on average |
|---|---|---|
| Never changes gear | 18% | 8.1 |
| Changes at random | 16% | 7.1 |
| Matches gear to the yard | 56% | 5.8 |
