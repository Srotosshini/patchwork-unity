# How the challenge changes

Look first at whether win and loss change, then at whether the player's verb changes. If neither changes, it is the same game, just tighter or looser.

Win: the head reaches the Creation Spot with the object. Lose: touch thorns or fall in a pit.

| Change | Win/loss changed | Verb changed | Data | Script.field |
| --- | --- | --- | --- | --- |
| Level 1: crate covers thorns (baseline) | — (baseline) | — (move, push, carry) | 1 crate, 1 thorn | Levels.All |
| Level 2: tunnels, where do i turn around | no | no | no crates, 5 thorns, one way drop | Levels.All |
| Level 3: two crates with two different jobs | no | no | 2 crates, 1 pit | Levels.All |
| Level 4: body as a bridge | no | no, but the body is now the tool | 2 crates, 4 thorns, 1 pit | Levels.All |
| Level 5: plan the way back before dropping anything | no | no | 2 crates, the order matters | Levels.All |
| Level 6: pipe, no room to turn | no | no | 3 crates, all needed | Levels.All |
| Walking speed | no | no | stepSeconds=0.13 | LevelRoom.stepSeconds |
| Holding a key | no | no | repeatDelay=0.15 | WormController.repeatDelay |
