# The yard fight

Replaces the odds fight. That fight was one guess per round: a single rule, "answer the likeliest move, vent when hot", won 75% against 92% for perfect play. There was nothing to plan.

Try it: `yard.html`. Rules: `yard.mjs`. Test: `node depth.mjs '{"waves":4}' 40`.

## How it works
- One line of nine spaces: you, up to three rivals, and a crusher that slams every four turns.
- You choose a **place**, not a menu item: drive to it, ram or throw the rival there, hook a far one closer, or brace.
- Rivals mark exactly where they will strike before they do it. They hit whatever is there, including each other.
- So the best weapon is usually a rival: shove it into a blow, throw it behind you so it faces its friend, or hook it under the crusher.
- Hook and throw then need two turns to recover.
- **What you smash, you can't keep:** a crushed rival repairs you by 1 but gives no part. A wrecked one gives a part. Three parts buy an upgrade that changes a move.
- Nothing is timed. Five choices at most.

## Does planning pay?
Wins in the fourth and hardest yard, 40 bouts each, so read these as rough:

| Player | Wins |
|---|---|
| Random, or one simple rule | 0% |
| Looks 1 turn ahead | 35% |
| Looks 2 turns ahead | 65% |
| Looks 3 turns ahead | 78% |
| Looks 4 turns ahead | 88% |

The first yard is gentler: one-rule play wins 18%, looking one turn ahead 65%.
