# Patchwork

A cozy puzzle game about a tiny plush worm stuck in a forgotten craft room. Wake up 6 friends and climb out the window.

Made in Unity for CGDD F26 by Maliha Nahiyan Srotosshini.

- **Site for this project:** <https://srotosshini.github.io/patchwork-unity/>
- **Browser version:** <https://srotosshini.github.io/patchwork/>
- **Whitebox:** <https://github.com/Srotosshini/WhiteBoxPatchwork>

## How to play

Open the project in Unity **6000.3.4f1**, open `Assets/Scenes/Patchwork.unity` n press Play.

- `WASD` or arrows: move
- `Z`: undo, `R`: restart, `Esc`: menu, `M`: music

Find the lost object, carry it to the Creation Spot, n it wakes up as a friend. Don't touch thorns or fall in a pit.

## Where stuff is

- `Assets/Scripts`: the game. `Rules.cs` is the puzzle logic, `Levels.cs` has the 6 maps as text, `GameManager.cs` runs the screens
- `Assets/Editor`: `Patchwork > Build Game Scene` makes the prefabs n the scene from the models
- `Assets/Models`: the 3D models n their textures
- `site`, `docs`, `DEVLOG.md`: the class site. `CGDD > Export Trace Docs` updates it

Numbers u can tune are at the top of each script (`@tune`) n in the Inspector.

Font is Patrick Hand (Open Font License, in `Assets/Fonts`).
