# Game Counting

A small Windows app that counts things in your games. Right now it counts how many times you die (Death Count). Just open `GameCounting.exe`, no install needed.

![Game Counting](docs/screenshot.png)

**Download:** get `GameCounting.exe` from the [latest release](https://github.com/GelatinTS/GameCounting/releases/latest). It needs .NET Framework 4.8, which Windows 10 and 11 already have.

The window sits in the bottom-right corner of the screen your mouse is on. In Settings > General you can pick a fixed screen, or turn off **Pin to bottom right** and drag the window anywhere (it remembers the spot).

The left side lists your games and has a search box. The right side shows a banner for every game. Click a banner or a game name to see its count, and the arrow at the top left to go back. While no game is chosen, the banner is the plain one and the hotkeys do not count, unless a game is being counted automatically. You can switch the whole app between English and Thai in Settings > General.

## Available games

This group holds every game that has its own theme. Games on this computer come first; the rest say **Not Installed**. The app finds games in every Steam library on every drive, in the list of programs installed in Windows (for example GOG), and from games it has seen running while it was open. Minecraft is found through the Microsoft Store app, its launcher, or the `.minecraft` folder.

These are counted with the hotkeys: Cuphead, Dead Cells, Monster Hunter Wilds, Minecraft, and every other game that is not in the list below.

## Games counted automatically

Keep the app open. When you start a game, a small box in the bottom-right corner asks if it should count.

- If you do not answer in 15 seconds, the box closes and nothing is counted. Click the status label in the counter's title bar to start later.
- Don't want to be asked? In Settings > General, set **On game launch** to **Always**, or to **Off** to stop automatic counting.

The app only reads values. It installs no mods and never changes game files.

- **Hollow Knight: Silksong**: reads the running game. Spikes and pits that only cost health are not counted as deaths.
- **Hollow Knight**: reads the running game, the same way as Silksong.
- **Celeste**: reads the death count in the game's own save files (`Saves` in the game folder). The game saves only at some moments, so the number can go up a little late.
- **Undertale**: reads the death count the game keeps itself in `%LOCALAPPDATA%\UNDERTALE\undertale.ini`.

If a game update breaks reading, use the +1 button or the hotkeys until it is fixed.

## Other games

Click **New game** at the bottom left, give it a name and pick a colour. These games are counted with the hotkeys. Change the name or colour, or delete the game, from the pencil icon.

## How to use

- Hotkeys **+** and **−** on the number pad work even inside a game. **F9** hides or shows the banner. Change them in the **Hotkeys** tab.
- The + and − keys on the top row only work inside the app window, because they are also used for typing.
- **Right-click a game** to rename it, reset today's count, reset all counts, or delete a game you made.
- The **bin** next to **New game** removes the downloads of every game at once. Counts are kept unless you tick the box to delete them too. Games you made are not touched.
- Click the number to type a count. Type 0 to start over.
- **Banner**: choose style A or B, set the size from 50 to 200%, and pick what it shows. Move it by dragging the icon at its top-right corner.
- Run games in Borderless or Windowed mode. In true Fullscreen the banner may not appear.
- **OBS**: add a Browser source, paste the link from the **Stream** tab and set the size to 900 × 372 (the app must be open). OBS keeps showing it even when the on-screen banner is hidden.
- Your data is in `%APPDATA%\GameCounting\data.json`, with a backup in `data.json.bak`.

## Fan-made, free, and not official

Game Counting is a free fan project. It is not sold and makes no money. It is not made, approved or sponsored by Mojang, Microsoft or the maker of any other game here.

- The names, logos and characters belong to their owners. The MIT license covers the code of this project, not those.
- The pictures in the themes, including the Creeper in the Minecraft theme, are drawn by the code of this project. No picture files from the games are stored here. The heads in the Cuphead theme are the exception to the drawing: the program cuts them out of two Steam store pictures on your computer. Those characters belong to Studio MDHR, and a switch in Settings > General turns them off.
- If you own something shown here and want it removed, open an [issue](https://github.com/GelatinTS/GameCounting/issues) and it will be taken out.

## For developers

```
build.ps1            builds GameCounting.exe (everything is packed into one exe)
CHANGELOG.md         version history
LICENSE              MIT
docs/                ADDING-A-GAME.md, screenshot.png
packs/<id>/          data for each game (game.json)
src/                 C# code (App.cs, AutoCount.cs, Library.cs, GameArt.cs, Scene.cs)
  ui/                layouts (Main, Banner, Notice, Art, Scenes .xaml)
  web/               OBS page (overlay.html)
  assets/            icon, manifest, art/ images, fonts/
tools/icon.ps1       draws the app icon
```
- Build: `powershell -ExecutionPolicy Bypass -File build.ps1`. It uses the C# compiler that comes with Windows, so code must stay within C# 5.
- The version shown in Settings comes from `AssemblyVersion` in `src/App.cs`. How versions are numbered and what changed in each one is in `CHANGELOG.md`.
- Every text exists in two languages: XAML texts are in the `Words` table, and texts in code use `Words.Of("Thai", "English")`. Both live in `src/App.cs`.
- `src/ui/Main.xaml` is the app window, `src/ui/Banner.xaml` the banner, `src/ui/Notice.xaml` the box shown when a game starts, `src/ui/Art.xaml` and `src/assets/art` the images, `src/Library.cs` finds installed games, and `src/web/overlay.html` is the OBS page.
- Banner positions are set in `Banner.Update` in `src/App.cs` and again in `src/web/overlay.html`. Change one, change the other.
- `src/AutoCount.cs` reads `HeroController._instance.cState.dead` in Hollow Knight and Silksong, `Gameover` in Undertale and `TotalDeaths` in Celeste, read-only.
- To support a new game: `Store.BuiltIn` and `Theme` in `src/App.cs`, images in `Art.xaml`, `Banner.xaml` and `overlay.html`, game detection in `src/Library.cs`, and a reader in `src/AutoCount.cs`.
- Game icons are not stored in this repo. The app gets them from Steam (for Minecraft, from its launcher on the same computer) when it runs. They belong to their game makers.
- The Undertale heart is drawn in `Art.xaml` and `overlay.html`. The pixel digits use `DeathDots-400.ttf`, a custom font with only the digits 0 to 9; one dot is 1/10 of the font size.
- Set `GAMECOUNTING_STEAM` to a folder to use it as the Steam library (handy for testing).
- The other fonts in `src/assets/fonts` are under the SIL Open Font License (OFL).
