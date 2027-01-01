# Scrapzilla

**An untimed action-strategy game about building robots from junk and outsmarting rival machines.**

[Play Scrapzilla](https://southernadd-cmyk.github.io/scrapzilla/) · [Switch Game Hub](https://southernadd-cmyk.github.io/switch/) · [Hub accessibility guide](https://github.com/southernadd-cmyk/switch/blob/main/accessibility.md)

The published Unity game requires a browser with WebGL 2. It is in active development.

## How to play

1. Crack open a wreck to find a part. Fit a weapon, hull and drive in the garage after scouting your first yard.
2. Choose a position or action in a nine-space arena. Rivals show where they intend to strike; use that information to dodge, brace, attack and turn their attacks against them.
3. Use hazards such as crushers and live wires, and build Momentum towards an Overdrive attack. Fuel limits the number of turns before damage begins, but the player has as much real-world time as needed to decide.
4. Complete the yard's objective, recover parts and choose the next road. Equip your robot for the next crew and hazard combination; losing can unlock a new part and gives you another attempt.
5. Fight through five yards to face the Compactor. There are 27 parts across the three equipment slots, so the route and gear choices matter as much as the fight.

### Compare parts in the garage

Select Weapon, Hull or Drive when you have a spare. Compare the fitted part with an alternative for this yard. **Next part** cycles through additional spares. **Read again** repeats the comparison when speech is enabled. **Keep fitted** returns without changing anything. **Fit part** installs the alternative.

Health is your starting health. Damage is the most health you can take from rivals with one opening action. Move is the furthest you can end up from your starting space with one opening action. These figures are calculated before rivals and conveyors move, and can come from different actions. Advice about collecting a crate or holding a spot includes the rest of the turn.

### Parts collection

Open Menu → Parts collection to see how many of the 27 parts you have actually kept, by equipment slot. The record also remembers Mk 2 upgrades earned by keeping two copies in the same run. Starting a new run resets equipment as usual, but retains the collection record. Offers not accepted and parts destroyed in the yard do not count. Existing saves contribute their current owned parts; earlier discarded run history cannot be reconstructed. The record is per player and does not grant gear or alter combat.

Generated yards are checked by the rules engine for a feasible winning loadout using owned equipment. If the normal draws cannot pass, verified reserve layouts preserve the objective and final Compactor reinforcement. This is a rules-level solvability check, not a guarantee that every action or every equipment choice will succeed.

Details of the rules, equipment and objectives: [Design/yard-fight.md](Design/yard-fight.md).

## Switch controls and accessibility

- **One switch:** wait for the highlight, then press your switch to choose.
- **Two switches:** press your Next switch to move the highlight; press your Select switch to choose.
- Choose the scanning mode, scan speed and speech in **Menu**. Combat waits for an action rather than requiring quick or precisely timed button presses.
- The Hub integration requests shared scan, speech and display preferences and provides an exit through the in-game menu. The game's browser storage supports separate runs for Hub player profiles; standalone play uses its own save.

Speech depends on the browser. The Unity renderer still needs WebGL 2. Implementation and automated rules checks are not a claim of comprehensive physical-switch, screen-reader or WCAG conformance testing.

The game steps its picture quality up or down to suit the computer. Add `?quality=low` or `?quality=high` to the address to fix it.

## Layout

- `Unity/`: the game. `Tools/props.mjs` and `Tools/art.py` prepare its scanned models, textures and HUD art.
- `Tools/parts/`: robot parts, packed for Unity by `Tests/pack.mjs`.
- `index.html`, `Build/`: the published game, taken from the Breakers Yard workflow.
- `hub.js` and `hub.config.json`: Hub integration and catalogue manifest.

## Credits

Scanned models, surfaces and sky from [Poly Haven](https://polyhaven.com) (CC0). Robots include modified CC0 models from Quaternius's Animated Mech Pack and Sci-Fi Essentials Kit. Saira Condensed typeface under the SIL Open Font License.
