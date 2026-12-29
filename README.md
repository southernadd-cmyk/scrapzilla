# Scrapzilla

[Play it in the browser](https://southernadd-cmyk.github.io/scrapzilla/) (needs WebGL 2).

Break open a wreck, fit your gear, then fight through five yards. Each choice is a space in the yard: Space moves the highlight and Enter selects. For automatic scanning, choose one switch in **Controls**. Rules and parts: [Design/yard-fight.md](Design/yard-fight.md).

The game steps its picture quality up or down to suit the computer. Add `?quality=low` or `?quality=high` to the address to fix it.

## Layout

- `Unity/`: the game. `Tools/props.mjs` and `Tools/art.py` prepare its scanned models, textures and HUD art.
- `Tools/parts/`: robot parts, packed for Unity by `Tests/pack.mjs`.
- `index.html`, `Build/`: the published game, taken from the Breakers Yard workflow.

## Credits

Scanned models, surfaces and sky from [Poly Haven](https://polyhaven.com) (CC0). Robots include modified CC0 models from Quaternius's Animated Mech Pack and Sci-Fi Essentials Kit. Saira Condensed typeface under the SIL Open Font License.
