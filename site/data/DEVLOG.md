# DEVLOG

Only append. Do not edit old sections. Two samples stay so students can see the format.

Only changes to the game itself are logged: the verb, win and loss, pressure, and what the player can feel.
Site language, diagram styling, and click-to-read-script do not go into an Interaction or a Stage Reflection.

Each gameplay change should add a section `## Interaction NNN — title` (the Agent can append this when it changes the game).
Add `## Stage Reflection NNN — title` only when you ask for one: Keep / Change / Cut, and which AI suggestions you accepted or rejected. That reflection stays on the game.

## Interaction 000 — EXAMPLE (sample, do not delete)

- Date: —
- Who asked: teacher (sample)
- Request: Tighten one tunable and see if it is still the same game.
- What changed: Sample only. The current code was not changed. A real change would touch only one `@tune` field.
- Result: The player's verb did not change. Win and loss did not change. Pressure changed, not the skeleton.

## Stage Reflection 000 — EXAMPLE (sample, do not delete)

### Keep
- A core verb you can say in one sentence, and a clear win/loss.

### Change
- To make it harder, turn an existing `@tune` first. Do not add a new system yet.

### Cut
- No shop, no deep inventory, no optimization that is off-lesson.

### AI
- Accept: tune feel with existing fields; avoid opening new scripts.
- Reject: GraphView, object pools, long hand-written scene YAML. This class is about script relationships and tunable numbers.

## Interaction 001 — first playable level in Unity

- Date: 2026-10-13
- Who asked: Maliha
- Request: one level that works from start to end with placeholder shapes.
- What changed: grid movement with a 3 tile body, crate pushing, gravity, thorns, undo n restart. Title, win n game over screens.
- Result: verb is move + push + carry. Win = bring the button to the Creation Spot. Lose = thorns or a pit.

## Interaction 002 — six levels, each with its own idea

- Date: 2026-12-06 to 2026-12-08
- Who asked: Maliha
- Request: more levels, but every level needs one clear new idea n not just more stuff. Did this in the browser version.
- What changed: spool (tunnels), ribbon (two crates), safety pin (body as a bridge), bead (plan ur way back), thimble (pipe). Level 2 was too easy so it got a one way drop n a thorn trench. Level 5 was redone.
- Result: win, loss n verb stayed the same. What changes is the question each level asks.

## Interaction 003 — ending

- Date: 2026-12-08
- Who asked: Maliha
- Request: a reason to wake everyone up.
- What changed: after level 6 the friends stack up n the worm climbs out the window.
- Result: no rule changed, but the goal of the whole game is clear now.

## Interaction 004 — whitebox check

- Date: 2026-12-13
- Who asked: Maliha
- Request: the whole world in plain blocks, n check the size of everything by playing it.
- What changed: all 6 levels in one scene. Checked what the worm can really do: climbs 2 tiles not 3, stretches over a 2 tile gap not 3.
- Result: every level can be won with the real movement. Nothing had to change in the layouts.

## Interaction 005 — unity version with the real models

- Date: 2026-12-13
- Who asked: Maliha
- Request: the full game in Unity.
- What changed: all 6 levels, my models, opening story, hints, win n game over cards, ending. Undo works after dying too, so a mistake costs one move n not the whole level.
- Result: same win, loss n verb as before. Dying is softer because of the undo.

## Interaction 006 — music

- Date: 2026-12-13
- Who asked: Maliha
- Request: sound n music in the game.
- What changed: the slow music box tune from the browser version plays in Unity too. M turns it off or on.
- Result: no rule changed. It just feels calmer while u think.
