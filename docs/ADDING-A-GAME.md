# Adding a game (DRAFT)

Status: draft. The field names below are a proposal and must match what the
program reads. Dev confirms them when the games move out of the code.

One game = one folder in `packs/`. A game without a theme is not shown.

```
packs/
└─ my-game/
   ├─ game.json   what the game is and how deaths are counted
   └─ theme/      look of the Card, Banner and OBS page (drawn by us)
```

## game.json (proposed)

| Field | Meaning |
|---|---|
| `id` | Short folder-style name, e.g. `my-game` |
| `name` | Text shown when no logo is available |
| `exe` | Game file name, e.g. `MyGame.exe` (used to see the game is running) |
| `steamAppId` | Number from the Steam store URL (`store.steampowered.com/app/<number>`) |
| `count` | How deaths are counted: `hotkey` for now |

## theme/ (proposed)

Only things we draw ourselves: colours, number font, pattern, death badge,
button look, and a plain-text game name used when the Steam logo is missing.

## What is NOT in this repository

- Game logos and icons. The program loads them from the player's own Steam
  library when it first starts. They belong to the game owners.
- Fonts must allow redistribution (for example SIL OFL). Add the licence file
  next to the font.

## Rules

- Do not add screenshots or art taken from the game.
- Card is 340x460 and Banner is 300x124 for every game; buttons keep their place.
