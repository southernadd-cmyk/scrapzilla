# The yard fight and the garage

Replaces the odds fight. That fight was one guess per round: a single rule, "answer the likeliest move, vent when hot", won 75% against 92% for perfect play. There was nothing to plan.

Try it: `yard.html`. Rules: `yard.mjs`. Tests: `depth.mjs` (does planning pay?), `gear.mjs` (is every part useful?), `garage.mjs` (does switching gear pay?).

## The fight
- One line of nine spaces: you, up to three rivals, and a crusher that slams every four turns.
- You choose a **place**, not a menu item. Five choices at most, and nothing is timed.
- Rivals mark exactly where they will strike. They hit whatever is there, including each other.

## The nine parts
The weapon is what you do to a rival beside you. The hull is what bracing does. The drive is how you move.

| Slot | Part | What it does | Mk 2 adds | Strongest against |
|---|---|---|---|---|
| Weapon | Axle hammer | Hits 1, knocks a rival 3 spaces; Bruisers won't budge | 1 more damage | Chargers, close to the saw |
| Weapon | Grab claw | Hooks far rivals, throws near ones; Lobbers only | Throws hit 1 | Throwers |
| Weapon | Disc saw | Cuts for 3, doesn't move them | 1 more damage | Smashers |
| Hull | Car bonnet | Brace blocks 1, bounces 2 back | Bounces 3 | Throwers |
| Hull | Boiler | Brace blocks 1, blasts both neighbours for 1 | Blasts for 2 | Smashers |
| Hull | Press plate | Brace blocks everything, then rests | 1 more health | Chargers |
| Drive | Trolley wheels | Rolls 2 spaces at a time | Rams for 1 | Throwers once Mk 2 |
| Drive | Tracks | Bulldozes a rival 1 space and hits 1 | 1 more damage | Smashers and Throwers |
| Drive | Forklift tyres | Swaps places with a rival, then rests | Hits 1 | Chargers |

## The run
1. Smash one of three wrecks for its part.
2. In the garage, see who is in the yard and set your gear.
3. Every rival visibly carries a part. **Wreck it and the part is yours. Crush it and you repair 1, but the part is gone.**
4. A second copy of a part makes it Mk 2.
5. Choose the next yard by who is in it and what they carry.
6. If you lose, face the same yard again with different gear.

## Does the garage matter?
Everyone here fights equally well, looking two turns ahead. Only their gear choices differ. 200 runs each.

| Garage habit | Finishes the four-yard run |
|---|---|
| Never changes gear | 30% |
| Changes at random | 45% |
| Matches gear to the crew | 62% |

Across all crews, the nine parts average between 62% and 72% wins, so none is best everywhere (60 fights per load-out and crew).

## Does planning still pay?
Fourth yard, starter gear, 100 fights each: one simple rule wins 4%. Looking 1, 2, 3 and 4 turns ahead wins 16%, 45%, 66% and 85%.
