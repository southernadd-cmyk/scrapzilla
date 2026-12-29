# Scrapzilla game loop

**The idea in one line:** read your rival, choose your answer, and remember that whatever you smash, you can't keep.

The odds fight described below was built, played and replaced: it was still picking from a menu. The fight in the game now is in [yard-fight.md](yard-fight.md). The studies still apply. The simulations behind these numbers are in the git history.

## Why today's fight is dull

The rival repeats four moves in a fixed order, and the screen gives exact results. Perfect play wins with all 95 health left, every time. Pressing buttons at random wins 84% of fights. No choice matters, so there is nothing to think about.

## What the evidence says, and what we do with it

| Finding | Source | Design decision |
|---|---|---|
| Feeling free to choose and feeling capable both predict enjoyment and wanting to play on. In one of its studies, 50 people played two games; the acclaimed one gave more of both. | [Ryan, Rigby and Przybylski 2006](https://www.rochester.edu/warner/lida/wp-content/uploads/2022/11/02bfe513dd59366750000000.pdf) | Every move is right sometimes. Skill visibly pays. |
| People felt most capable after easy wins but enjoyed close ones more. 69% chose to replay the close game. 72 students. | [Abuhamdeh and others 2014](https://www.sciencedaily.com/releases/2014/09/140903105443.htm) | Fights are tuned to finish close. |
| Curiosity about whether an action will succeed was the strongest predictor of enjoyment, and the only predictor of extra play time. Louder effects alone made things worse. 1,699 players. | [Kao and others 2024](https://spiral.imperial.ac.uk/entities/publication/253c32f5-d124-4a23-88b5-9aaaf114608d) | The rival shows odds, not certainty. Big effects are saved for a correct read. |
| In a small card game study (18 people), random draws were the least liked version. Players missed being able to plan. | [Zhang and others](https://arxiv.org/pdf/2107.08437) | No random hand. You always have the same four moves. |
| Players prefer to feel responsible when they fail. | [Juul](https://jesperjuul.net/text/fearoffailing/) | Results are shown before you choose, and explained after. |
| In a million rock-paper-scissors games, people reacted to their opponent's past habits. | [Microsoft Research](https://www.microsoft.com/en-us/research/?p=721495) | Rivals have habits worth learning. |
| Making enemies announce their attacks was a core choice in *Into the Breach*. This is a designer's account, not a study. | [Game Developer](https://gamedeveloper.com/game-platforms/road-to-the-igf-subset-games-i-into-the-breach-i-) | The rival's body language shows its plan. |
| Heavier loot box spending goes with gambling problems. Cause is not settled. | [Review](https://pmc.ncbi.nlm.nih.gov/articles/PMC8264989) | No random prizes, no daily pressure, no near-miss tricks. |

## The fight

Each round the rival shows two likely moves with odds. You pick one answer.

| | Rival smashes | Rival rushes | Rival winds up |
|---|---|---|---|
| **Strike** | Trade blows | Trade blows | **Big hit, and stops it** |
| **Brace** | Softens it | **Blocks and damages its weapon** | Nothing |
| **Slip** | **Dodges and damages its drive** | Caught | Small hit |
| **Vent** | Hurts | Hurts a little | Free breather |

- **Heat is the gamble.** Each move adds heat, and using the same one twice adds double. At 2 heat you hit harder. At 4 you overheat and get hurt. Vent cools you to zero.
- **Broken parts matter.** A broken weapon smashes softly. A broken drive rushes weakly.
- **A wind-up you ignore** makes the next attack much bigger.

## The run

Four fights, about 7 rounds each. Damage carries over. After each win, choose one:

- patch your hull, or
- take a part from the loser, but **only one you didn't break**.

Breaking its weapon makes the fight safer and costs you the prize. That is the central choice of the game, and it comes straight from the scrapyard.

In the full game, the yard map becomes the route between fights: a wreck to smash, a repair bay, or a tougher rival with a better part. A lost run keeps one part you choose, so losing still moves you on.

## Does it hold up?

| Way of playing | Today | New rules, mixed rival |
|---|---|---|
| Random buttons | 84% | 13% |
| Same move every time | - | 11% to 17% |
| Answer the likeliest attack, vent when hot | - | 75% |
| Perfect play | 100%, unhurt | 92% |

- Perfect play uses all four moves: 35% Strike, 26% Brace, 28% Slip, 12% Vent.
- About half of perfect-play fights end with one side on 4 health or less.
- Early rivals lean on one habit, so learning it pays: always slipping beats the Bruiser 41% of the time, and always bracing beats the Ripper 52%.
- Over a whole run, repairing only when hurt wins 41%. Always repairing wins 31% and always taking parts wins 28%.

## Switch play

- Four choices at most, always in the same places.
- Nothing is timed. The rival waits.
- Each button says what will happen, and speech can read it out.
- One press per round.
- An easier setting gives you more health. It never changes the rules in secret.

## Build order

1. **Built.** The new fight in Unity, with body language for each rival move. Better weapons raise Strike's interrupt only: raising every hit made mashing Strike win.
2. The four-fight run with repair or take-a-part.
3. The yard map as the route, then more rivals and parts with their own moves.
