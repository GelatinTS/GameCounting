# CHANGELOG

## How version numbers work (vX.Y.Z)

- **Last number (Z):** fixes, tweaks and more of what the app already does, such as new games, moving something, changing a word or fixing a colour.
- **Middle number (Y):** a truly new feature, such as Playtime counting or Mac support (the last number goes back to 0).
- **First number (X):** stays at 0, even after release on GitHub. It becomes v1.0 only when the project owner says it is ready.
- The project owner sets the version. Every change goes into the version in progress until the owner moves to the next one.
- The number lives in `AssemblyVersion` in `src/App.cs` (the General tab shows it as vX.Y.Z).
- Versions are always written with a `v` in front. When the last number is 0 it is left out: v0.26, then v0.26.1.

## v0.26.2
- Cuphead theme: the heads of Cuphead, Mugman and Ms. Chalice are made while the game downloads, so they are there as soon as the bar is full. The bar now follows the real work

## v0.26.1
- Six new games, each with its own theme on the card, the banner and the OBS page: Hollow Knight, Celeste, Cuphead, Dead Cells, Monster Hunter Wilds and Minecraft
- Hollow Knight and Celeste are counted automatically; the other four use the hotkeys
- Cuphead theme: Cuphead and Mugman on the card, the banner and the OBS page, and Ms. Chalice on a snow theme in the DLC. The program makes these pictures on the computer of the user, once, from two pictures of the Steam store. A switch in Settings > General turns them off, and without them the theme is as before
- Minecraft is found without Steam, and its icon comes from the launcher on the same computer
- Hollow Knight: Silksong has its DLC Sea of Sorrow, with a count of its own
- A bin next to New game removes the downloads of every game at once, with a tick to delete their counts too; games you made are not touched
- Program icon: the body is now a game controller shape; the screen with + and - and the two antennas stay
- README: a note that this is a free fan project, not an official one, and that owners can ask to have things removed
- Version numbers are written with a `v` in front, and a last `.0` is left out (v0.26, v0.26.1)

## v0.26
- The program file is now GameCounting.exe (was DeathCount.exe) and its data lives in %APPDATA%\GameCounting. The first time it opens, it copies the old %APPDATA%\DeathCount folder over, so every count stays; the old folder is left as it was, as a backup

## v0.25.24
- Program icon: two antennas tilted out in a V on top (like an old TV); the body moves down a little to make room

## v0.25.23
- Program icon: no antenna; the handheld sits at the very top with a small neck stacked under it, like a monitor

## v0.25.22
- Program icon: the screen now shows a plain + at the top left and a plain - at the bottom right (in place of the four face buttons)

## v0.25.21
- Program icon: no dark tile or speed lines behind it any more; the handheld fills the whole icon with a dark outline, the white border round the screen is a little thicker, and the face buttons are slightly rounded squares

## v0.25.20
- Program icon: the d-pad in the screen is now four face buttons in a diamond (soft shadow and a small shine on big sizes, sharp pixel dots on small sizes)

## v0.25.19
- Program icon: the screen fills the handheld inside a white border, with only a game d-pad (arrows, a dip in the middle, a soft shadow) in the screen
- Small icon sizes (48 px and below) are drawn on whole pixels with a bigger body and d-pad, so they stay sharp on the taskbar

## v0.25.18
- Program icon: screen on top with the d-pad and four buttons below; the handheld is 76% of the icon wide and 62% tall

## v0.25.17
- Program icon: the handheld is 80% of the icon wide (was 90%) and shows only the d-pad and four buttons, centred beside the screen

## v0.25.16
- Program icon: back to the v0.25.13 layout (screen in the middle, d-pad left, four buttons right), 50% of the icon tall, and the handheld is now a rectangle with small rounded corners

## v0.25.15
- Program icon: the screen moves to the top of the handheld and the d-pad, four buttons and two small middle buttons move to the bottom

## v0.25.14
- Program icon: the handheld game console is taller (60% of the icon instead of 46%); the buttons keep their size so they do not touch the edge

## v0.25.13
- Program icon: the handheld game console is bigger (90% of the icon wide instead of 80%)

## v0.25.12
- Program icon: the antenna is half as tall, and the console sits a little higher

## v0.25.11
- Program icon: the handheld game console is now wide (screen in the middle, d-pad left, four buttons right) with an antenna on the top right

## v0.25.10
- Program icon: the game pad becomes an upright handheld game console with a blue screen; the speed lines stay behind it

## v0.25.9
- Program icon: the counter box is gone; speed lines burst out behind the game pad, the pad has a blue touch pad on top and two sticks again

## v0.25.8
- Program name is now Game Counting (window title, start page, messages); the Death Count counting kind, the exe name and the data folder stay the same

## v0.25.7
- Program icon: the one-digit counter box is wider and a little bigger; the d-pad and buttons move a little outwards

## v0.25.6
- Program icon: the counter box shows one digit (0), and the d-pad and four buttons show again on both sides of it

## v0.25.5
- Program icon: the 00 counter box is a little smaller and sits a little lower, so more of the game pad shows

## v0.25.4
- Program icon: the counter box shows two big digits (00) instead of three, and the box is bigger

## v0.25.3
- Program icon: a big 000 counter box laid across a big game pad, the pad sits behind it

## v0.25.2
- Program icon: bigger game pad with a one-digit counter box (0) tucked between its grips instead of the 000 box on top

## v0.25.1
- Program icon: smaller game pad and a bigger 000 counter box

## v0.25
- New program icon for Game Counter: a game pad with a 000 counter box on top, joined by a straight neck (no more skull); same icon in the taskbar, window and app

## v0.24
- The pretend update is gone: no more test update in General, and no update shows until the real updater (GitHub Releases) is built; the update box stays ready for it
- New file layout for GitHub: packs/ (was games/), src/ui, src/web, src/assets, docs/, tools/, and a LICENSE (MIT)

## v0.23.2
- Words: Not installed is Not Installed, Not downloaded is Require Assets, Click to download is Download Assets

## v0.23.1
- Left click on the number box: a tick shows the counting in use again; the number follows the real count
- No texts pop up any more when the mouse rests on a button or a place
- The game list (Choose a game) is wider, from 300 to 380, so long names fit; the window is 80 wider

## v0.23
- A finished download opens its card only while a game card is open; on the first page nothing opens
- The sort button sorts the banners of Game Counter too
- A download on the banner page scrolls to the new banner and lights it up once
- Letting a game go slides the card out to the right (back), not always the same way
- Switching from game to game slides the card up or down, the way the list goes
- Right click on the count box: buttons with an icon and a word: Reset Today, Reset All, Remove (red)
- Sort right-click list: no check mark; the order in use has a filled mark and a bright name; counts show 4321 / 1234
- Sort button: a faint frame only under the mouse or while pressed, none left after a click
- Left click on the count box: the real count boxes to switch between; Playtime and Day Count say Soon

## v0.22.1
- Right-click menu: opening Counting no longer makes the whole menu jump up near the bottom of the screen; the Counting box is its own popup beside the Counting row, opening down, or up when the screen ends (and to the left when there is no room at the right)

## v0.22
- Download bar: shortest time is now 0.1 s
- After an update restart, no "updated" line (the version number shows it)
- Update box is 240 wide; the version keeps room for vAA.BB.CC; file name and size on two lines
- A finished download opens that game's card (or adds its banner on the banner page)
- Clicking a game with a theme but no counting opens the game menu; only + adds a counting
- Count box: left click = switch counting, right click = manage (reset today, reset all, remove Death Count)

## v0.21.1
- Sort: counts show 321 / 123; the right-click list has the mark of each order and clearer names
- Download: a real progress bar over the row (empty track, steady fill, %), no scan look
- Side-by-side cards: the number with the word under it, and the Coming soon plate, sit at the bottom in the same place
- Reset all counts is red again; Remove download is dark red
- Update: the box unfolds from the left and the arrow drops in (no flash); while it works the round arrow turns, the box shows the file and its size, and Restarting is in the wider button

## v0.21
- Side-by-side layout: new tall cards (Iron Relic style, drawn with code) that fill the whole space
- Game card: no trash button (the trash stays only on the list banners)
- Download: the whole game row fills like a bar
- Sort button: label under the icon (A-Z / Z-A, 9-1 / 1-9, NEW / OLD)

## v0.20
- The Sort button has its sort icon back, with a small mark beside it showing the current order. Right-click the button to pick from a list
- New order `Release date, old to new`, and the count orders are renamed `Count, high to low / low to high`
- Fixed a game row staying highlighted after the mouse left it, and added a faint frame and fill to the row under the mouse
- The + button of a game whose theme is downloaded but that counts nothing yet now always shows
- Downloading a theme turns on the counting it supports right away (for now Death Count)
- The Counting menu opens on hover, no click needed, and the reset buttons use the normal text colour

## v0.19
- The counting picker page uses Iron Relic style cards: Death Count, Playtime, Day Count
- Pages slide: going in slides from the right, going back slides from the left (the old small animations are gone)
- A new update box floats up, a light sweeps across it and the icon bounces
- Clicking the Sort button cycles through the orders, and the icon changes with the order
- Games not installed: on hover the whole row turns blue and says "Click to download"; downloading shows an animation of at least 0.1 s
- DLCs have no download button of their own; clicking a DLC or its main game downloads the game with all its DLCs

## v0.18.1
- Removed the floating texts at the bottom of Game Counter everywhere (each one will get a new place later)

## v0.18
- Hovering a game that is not installed shows a faint download icon over the game logo instead of a button
- The trash button on a banner no longer asks; the banner shrinks and disappears (the counts are kept)
- Added small animations: page changes, question boxes, notices and the update box
- The update button has an icon for every state: update = arrow into a tray, downloading = arrow moving down, restart = spinning round arrow, retry = round arrow turning back

## v0.17.1
- The remove download box has new, shorter wording
- Hovering a game that is not installed shows a Download button in the number slot and brightens the game picture, instead of a cover over the whole row
- A download finishes as soon as it is complete, with no minimum time
- The trash button on a banner and on a card asks before removing the game from Death Count

## v0.17
- While updating, the Update button has no bar: the % runs inside the button with a spinning icon; at 100% it shows a spinning restart icon with "Restarting…" beside it
- Right-click on a game lists Rename, Counting ›, Remove download (or Delete game for games you made). Reset today and Reset all moved to the end of the Counting box (enabled when there is something to reset)
- Remove download has a "Also delete all data of this game" tick box. Ticking it shows a red warning and the button becomes "Delete all", which removes the death count, daily counts, counting settings and custom name of the game and its DLCs, with no way back. Without the tick the counts are kept as before

## v0.16.4
- After clicking Update the program stays open; the update box shows "Updating… %" with a bar across the box, then "Restarting…" at 100%, and only then closes and opens again by itself (the box keeps its size)
- The OBS page stops asking the program for data while its Browser Source is hidden in OBS (not in the scene on air), and starts again when it shows

## v0.16.3
- The full-row Download cover (Available games) is back to the first style: the word is centred and bigger, but see-through enough to read the game name under it
- The OBS page redraws only when the number or settings change (it used to redraw the whole page 4 times a second all the time), and while the program is closed it asks only every 3 seconds, which lowers CPU and RAM use in OBS

## v0.16.2
- Games on the computer whose theme is not downloaded get the ⬇ download button back in the badge slot (brighter on hover); the game name is brighter than before and says "Not downloaded" in light blue, still dimmer than downloaded games
- The full-row Download cover (only for games in Available games) is see-through, so the game shows under it, with the word Download on the right

## v0.16.1
- The "Not on this computer" group is renamed "Available games"
- Update box: "Update ready" is now "New version released" and the Restart button is now Update (the box is wider to fit the word)
- No more ⬇ box in the row: hovering a game that is not downloaded turns the whole row into a "Download" slot, and clicking it runs a download bar across the row
- Games on the computer whose theme is not downloaded are dimmed and say "Not downloaded"
- The add game page works the same way

## v0.16
- Every built-in game needs its theme downloaded before use (including games already counted); existing counts stay
- The badge slot of a game that is not downloaded is a ⬇ box; clicking it plays a download animation (pretend 1.5 s for now, until there is a GitHub repo)
- Right-click on a game that is not downloaded shows only "Download"
- Right-click on a downloaded game (and on banners) has a red "Remove download" at the end of the menu, with a confirmation; counts are kept
- Games that are not downloaded do not show on the Death Count page and are not counted automatically
- Renamed the groups "Not on this computer" and "Game not installed" so they are not confused with downloading
- Games you make do not need a download

## v0.15.1
- Right-click on the rest of a game row has the "Counting" row again (hover to open its box), as before; right-click on the count badge still opens only the Counting box
- The trash icon in the Counting box always shows, no hover needed

## v0.15
- The game list on the left (and the add game page) is split into "On this computer" (installed games and games you made) and "Not downloaded", instead of by supported games
- The button to remove a counting (in the Counting box and on the first page banners) is a trash icon instead of ×
- Right-click on the count badge (or the + slot of a game that counts nothing) opens only the Counting box; right-click on the rest of the row opens the normal menu (without the Counting row); first page banners keep the Counting row

## v0.14
- Right-click on a game: a "Counting" row at the top; hovering it opens the Counting box to the right, like a submenu (clicking or the right arrow key also opens it); hovering another row closes it
- Time / Day in the Counting box are dashed slots that say "Coming soon"
- Right-click menu colours: Reset today = amber, Reset all = light red, Delete game = red
- The first page title is "Game Counter" (the Death Count page is still Death Count)
- In the vertical layout of the first page, the 3 boxes stretch down to the version number
- Update test (temporary): "Update ready" shows every time the program opens; after a restart it says the update is done for 8 seconds, then the next update shows, so it can be tried again and again

## v0.13
- Right-click on a game: the counting kinds moved to a box beside the menu, as real badges with real counts (Death); missing ones are dashed + boxes that download right there, with a progress bar and spinner in the box and no floating text
- Remove a counting from the same box (× beside the badge); the counts are kept
- Remove a game from Death Count from its banner on the Death Count page (× at the top right) or from its card (trash button at the bottom right); both show on hover. Banners shown elsewhere (OBS / on screen) do not change
- Time / Day are still faint + boxes that cannot be clicked (coming soon)

## v0.12
- The + button of a game that counts nothing is a faint dashed box the same size as a real number box
- Right-click on a game lists the counting kinds at the top (✓ means in use); click a Death Count with ✓ to remove the game, the counts are kept and come back if you add it again
- The first page has 3 square boxes, laid out across or down, set in Settings > General > Counting layout
- An update button (temporary, for trying the system, no real download yet) next to the version number at the bottom right: update ready / update failed / updated, picked in Settings > General > Update test

## v0.11
- The right side of the first page is "Choose what to count": Death Count (shows the number of games), Time and Day (coming soon), with the version number at the bottom right
- The Death Count page shows banners only for games that count deaths, with a "+ Add game" slot at the end; click it to pick a game from a list (searchable; games already added are dimmed with ✓)
- Game list on the left: games that count nothing have no number box; on hover a + button shows, click it to pick Death Count right away (Time / Day not yet)
- Going back: game page → Death Count page → first page (back button or Esc)
- Existing data: games already counted, games you made and the chosen game are added to Death Count automatically; counts do not change

## v0.10.1
- Almost no CPU while idle (from about 3–4.6% of one core down to 0%): no more checking for games every second, Windows tells the program when a game window comes to the front
- Fixed: Numpad + / − and F9 no longer take keys from other programs. Keys without Ctrl/Alt count only while a game window is in front; keys with Ctrl/Alt work everywhere as before

## v0.10
- New settings tabs: General · Banner · Stream · Hotkeys
- General: groups PREFERENCES, AUTO COUNT and ABOUT; no switches, drop-downs with Off instead; and Made by Gelatin
- Pin to bottom right: Off, the screen the mouse is on, or Display n with the screen model and size
- On game launch: Off, Ask first, Always
- Stream (new): show the banner over the game, OBS link, size in OBS and tips
- Banner: 4 on/off buttons (all can be off), banner opacity 0–100% (the % can be typed); the death number does not fade with it
- Game list: DLC rows can expand, 5 sort orders, installed games always come first
- Added 8 games, each with its own theme
- Fixed: Elden Ring's gold line showing under other games, and the "Today" line not hiding with its button

## v0.9.1
- Counts Elden Ring deaths from the screen

## v0.9
- Game data moved to `games/<game>/game.json`
- Game logos and icons come from Steam
