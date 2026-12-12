# Shardline UI Motion Spec

Reference canvas: 1080×1920 portrait. Values are unscaled Canvas pixels; durations use unscaled time. Easing names follow DOTween conventions. Every pooled screen resets all alpha, scale, anchored position, and active states in `BeforeScreenActivation`. Only the final show/hide tween invokes `ShowCompleted`/`HideCompleted`.

## Global motion language

- Glass UI moves as rigid, light pieces: 8–16 px overshoot, no rubbery deformation; cyan highlight travels in the direction of motion.
- Standard button press: pointer-down 0.07 s, scale 1→0.92 with `easeOutQuad`, highlight alpha 1→0.55; release 0.16 s to 1.04 with `easeOutBack`, then 0.08 s to 1.00 with `easeOutQuad`. Disabled buttons do not scale.
- Round icon toggle: apply the press above, then icon rotates 0→8°→0 over 0.20 s and emits a 1.00→1.18→1.00 rim pulse over 0.24 s.
- Respect reduced motion: replace offsets/rotations/overshoot with alpha fades of the same total duration; retain counter color warnings.

## Main screen

### Show — total 0.82 s

- t=0.00: backdrop already live; full-screen veil fades 1→0 over 0.32 s, `easeOutQuad`.
- t=0.05: logo enters from y=+90 px, alpha 0→1, scale 0.92→1.00 over 0.48 s, `easeOutBack` (overshoot 1.04).
- t=0.18: Play enters from y=+120 px and scale 0.78→1.00 over 0.46 s, `easeOutBack`; glass rim alpha 0→1 over 0.24 s.
- t=0.30: best-distance plate enters from y=+60 px, alpha 0→1 over 0.32 s, `easeOutCubic`.
- t=0.38: start-zone picker enters from y=+56 px, alpha 0→1 over 0.34 s, `easeOutCubic`; left/right arrows arrive from x=-36/+36 px with 0.05 s stagger.
- t=0.46: bottom round buttons rise from y=+72 px, alpha 0→1, scale 0.82→1.00 over 0.30 s, `easeOutBack`, stagger 0.035 s left-to-right.
- At t=0.82 invoke `ShowCompleted`. Then Play breathes 1.00↔1.025 over 1.31 s each way, `easeInOutSine`; logo floats y ±12 px over 3.49 s, `easeInOutSine`.

### Interaction and hide

- Play release adds a launch pulse: scale 0.92→1.10 over 0.14 s, `easeOutBack`; a 6 px cyan rim expands to 70 px and fades over 0.28 s.
- Zone arrow tap: old label exits x=±42 px/alpha 0 in 0.12 s, `easeInQuad`; new label enters from opposite x=∓42 px in 0.20 s, `easeOutCubic`. Picker plate stays fixed.
- Best-distance update: digits roll vertically 28 px over 0.24 s per changed digit, `easeOutCubic`; plate flashes cyan alpha 0→0.35→0 in 0.34 s.
- Hide on Play — total 0.42 s: stop idle loops; bottom buttons drop 48 px/fade over 0.18 s with 0.02 s reverse stagger; picker and best fade/drop 42 px from t=0.08 over 0.20 s; logo lifts 64 px/fades from t=0.12 over 0.26 s; Play scales 1.00→1.28 and fades over 0.24 s, `easeInCubic`. Invoke `HideCompleted` at 0.42 s.

## Gameplay screen

### Show/hide HUD

- Show — total 0.36 s: ball counter enters x=-90 px, distance enters y=-64 px, lives/pause enter x=+90 px; all alpha 0→1 over 0.28 s, `easeOutCubic`, stagger 0.04 s. Power and combo remain hidden until populated. Invoke `ShowCompleted` at 0.36 s.
- Hide — 0.22 s: HUD shifts outward by its entry vector ×0.55 and fades with `easeInCubic`; invoke `HideCompleted` at 0.22 s.

### HUD events

- Ball count change: counter punches 1.00→1.22 in 0.09 s, `easeOutQuad`, then 1.22→1.00 in 0.17 s, `easeOutBack`. Gain: cyan flash and `+N` rises 54 px/fades over 0.46 s. Spend: white flash; number nudges x=-10/+10/0 over 0.15 s.
- Low ammo at 5 balls: counter rim and digits turn amber over 0.16 s; pulse scale 1.00↔1.06 and alpha 1↔0.72 every 0.52 s, `easeInOutSine`. At 2 balls, red-orange pulse every 0.34 s plus one 8 px horizontal shake (4 oscillations, 0.24 s) on each decrement. Stop/reset above 5 or at run over.
- Combo: on x2+, scale 0.72→1.22→1.00 over 0.30 s, `easeOutBack`; each increment repeats a 1.00→1.16→1.00 punch over 0.22 s. Clearing combo fades upward 30 px over 0.20 s.
- Life lost: icon scales 1→1.35 and flashes white for 0.08 s, then scales 0.65 and fades to 0.18 alpha over 0.26 s, `easeInBack`; crash flash peaks at 0.55 alpha and clears over 0.38 s.
- Power-up: root drops from y=-46 px, alpha 0→1 over 0.24 s, `easeOutBack`; fill drains linearly. Last 20% pulses label alpha 1↔0.55 every 0.30 s; expiry lifts 36 px/fades over 0.18 s.

### Checkpoint banner

- Restart the banner sequence if another checkpoint arrives. Entry: y=-110→0 px, alpha 0→1, scale 1.28→1.00 over 0.28 s, `easeOutBack`.
- Hold 1.18 s; during hold, a diagonal specular streak crosses 720 px left-to-right in 0.46 s, `easeInOutSine`.
- Exit: y=0→-74 px, alpha 1→0, scale 1.00→0.96 over 0.48 s, `easeInCubic`; total 1.94 s. Boss-down uses the same timing with one 1.00→1.10→1.00 text punch at hold start.

### Pause and run over

- Pause: dimmer alpha 0→0.62 over 0.18 s; panel scales 0.88→1.00 and rises 60 px over 0.30 s, `easeOutBack`; Resume/Restart/Quit enter from y=32 px with 0.05 s stagger. Resume reverses in 0.20 s, `easeInCubic`.
- Run over t=0.00: HUD fades/scatters outward 40 px over 0.18 s; overlay alpha 0→0.72 over 0.22 s.
- t=0.12: reason label fades/scales 1.18→1.00 over 0.18 s, holds 0.32 s, then fades and lifts 28 px over 0.18 s.
- t=0.76: result panel unfolds scaleY 0.015→1.00 over 0.34 s, `easeOutBack`; title, distance, best, combo, panes reveal downward with 0.055 s stagger, each y=-24→0 px/alpha 0→1 over 0.22 s.
- t=1.12: New Best badge, when present, rotates -8→0° and scales 0→1.12→1 over 0.38 s, `easeOutBack`; emit one cyan sweep.
- t=1.22: Retry and Menu enter from y=70 px, scale 0.86→1.00 over 0.30 s, `easeOutBack`, 0.08 s stagger. Inputs enable at 1.60 s.

## Collection screen

### Show — total 0.74 s

- Dimmer fades 0→0.68 over 0.20 s. Main glass panel rises y=+110→0 px, alpha 0→1, scale 0.94→1.00 over 0.34 s, `easeOutBack`.
- Close button rotates -35→0° and scales 0.70→1.00 from t=0.16 over 0.24 s, `easeOutBack`; shard balance slides x=+48→0 px over 0.26 s.
- Mission cards enter x=-90→0 px, alpha 0→1 over 0.30 s, `easeOutCubic`, starting t=0.22 with 0.07 s stagger. Their fills animate 0→current over 0.48 s, `easeOutCubic`, after each card lands.
- Upgrade cards enter x=+90→0 px with identical timing starting t=0.26; lit pips pop scale 0→1 over 0.18 s, `easeOutBack`, 0.025 s stagger.
- Skin cards rise y=+76→0 px, alpha 0→1, scale 0.86→1.00 over 0.28 s, `easeOutBack`, starting t=0.38 with 0.045 s stagger. Invoke `ShowCompleted` at 0.74 s.

### Collection interaction and hide

- Skin card press uses standard feedback. Selected/WORN card lifts 14 px and frame brightens to white in 0.22 s, `easeOutBack`; previous selection settles 14 px in 0.18 s. Purchase success spins swatch 0→360° over 0.42 s, `easeOutBack`, then shard total counts down over 0.36 s. Insufficient shards: cost flashes coral twice and card shakes x ±9 px, 5 oscillations over 0.28 s.
- Upgrade purchase: card punch 1→1.05→1 over 0.22 s; newly lit pip scales 0→1.35→1 over 0.28 s, `easeOutBack`; gain text floats 44 px/fades over 0.42 s. MAX state gets a single 0.24 s cyan rim sweep.
- Completed mission: fill reaches 1 over 0.30 s, bar shifts cyan→green over 0.20 s, DONE text punches 0.82→1.10→1 over 0.28 s; reward rises 50 px/fades over 0.48 s.
- Hide — total 0.34 s: cards fade and move 36 px away from panel center with 0.018 s reverse stagger; panel drops 80 px, scales 1→0.96, fades over 0.26 s, `easeInCubic`; dimmer clears by 0.34 s, then invoke `HideCompleted`.

## Visual reference

Main-menu mockup: `Docs/UIConcepts/shardline_main_menu_mockup.png`
