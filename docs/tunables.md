# Tunables

Generated from `@tune` headers by the menu `CGDD/Export Trace Docs`. Hand edits are overwritten on the next export.

| Script | Field | Type | Range | Default | Note |
| --- | --- | --- | --- | --- | --- |
| EndingStage | hopSeconds | float | 0.2-1.5 | 0.6 | how long each friend's jump takes |
| EndingStage | climbSeconds | float | 1-8 | 3.2 | how long the Worm's climb takes |
| GameManager | gameOverDelay | float | 0.2-3 | 0.9 | time to see what happened before the card appears |
| GameManager | winDelay | float | 0.2-3 | 1.2 | time to enjoy the new friend before the card appears |
| GameManager | storyLineSeconds | float | 1-6 | 3.2 | how long each line of the opening story stays |
| GameUI | textPopSeconds | float | 0.1-1 | 0.25 | how quickly a card pops up |
| LevelCamera | fieldOfView | float | 15-60 | 25 | small looks flat, big looks deep |
| LevelCamera | margin | float | 0-4 | 0.75 | empty tiles around the level |
| LevelCamera | drift | float | 0-3 | 0.8 | how far the camera leans towards the Worm |
| LevelCamera | followSpeed | float | 0.5-10 | 2 | how quickly it does that |
| LevelRoom | stepSeconds | float | 0.05-0.4 | 0.13 | how long one step takes |
| LevelRoom | fallSeconds | float | 0.02-0.2 | 0.06 | how long falling one tile takes |
| LevelRoom | humpHeight | float | 0-0.5 | 0.14 | how much the Worm humps up while it walks |
| LevelRoom | leanDegrees | float | 0-60 | 28 | how far the head turns towards a move |
| MusicPlayer | volume | float | 0-1 | 0.8 | how loud the music is |
| MusicPlayer | tempo | float | 50-110 | 72 | beats per minute |
| SoundPlayer | volume | float | 0-1 | 0.35 | how loud every sound is |
| TitleStage | bobHeight | float | 0-0.5 | 0.07 | how far the letters float up and down |
| TitleStage | bobSpeed | float | 0-5 | 1.6 | how fast they do it |
| WormController | firstRepeatDelay | float | 0.1-0.6 | 0.24 | hold a key this long before the Worm keeps walking |
| WormController | repeatDelay | float | 0.05-0.4 | 0.15 | time between steps while a key is held |

