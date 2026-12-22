# 2010 Steam Theme

Steam as it looked from 2010 to 2014, rebuilt on top of today's Steam client with [Millennium](https://steambrew.app/).

The Library (game list, game pages, Recent News, Friends and Achievements boxes, SHOW menu, Grid and List views), the Store, the Community pages and the web toolbar are restyled to match the "A Brand New Steam" client and its 2014 successor. Layout, fonts, spacing and colours were measured against Valve's own screenshots.

![preview](preview.png)

## A tour

**An accent colour for every game.** As in the 2010 client, each game page is tinted red, green or blue, picked from the strongest colour in that game's art. Headings, links and the coloured base behind the art all follow it.

| Red (Cyberpunk 2077) | Green (Portal 2) | Blue (Skyrim) |
|---|---|---|
| ![red](docs/screenshots/library-red.png) | ![green](docs/screenshots/library-green.png) | ![blue](docs/screenshots/library-blue.png) |

**The game page, box by box.** Friends ("You have 3 Friends who play...", with friends who wishlist the game on their own line), Achievements (Most Recent, locked icons and the grey +N tile), Workshop, Screenshots and Recent News with Read More and View All News. Spacing, fonts and button sizes were measured against Valve's own "A Brand New Steam" screenshots.

| Achievements and Workshop | Recent News |
|---|---|
| ![achievements](docs/screenshots/achievements.png) | ![news](docs/screenshots/recent-news.png) |

**The game list.** SHOW > Recently Played groups games into TODAY, THIS WEEK, THIS MONTH, THIS YEAR and one group per earlier year. Rows are 18 pixels apart with 12 pixel text, like the 2010 list. Grid and List views, with the zoom slider, are back.

![grid](docs/screenshots/grid.png)

**Store and Community.** Both are restyled to the 2010-2014 look.

| Store | Community |
|---|---|
| ![store](docs/screenshots/store.png) | ![community](docs/screenshots/community.png) |
## Install

1. Install [Millennium](https://steambrew.app/) and start Steam once.
2. Open PowerShell (Start menu, type `powershell`) and paste this line:

```powershell
irm https://raw.githubusercontent.com/Qaspiel-DEV/2010-Steam-Theme/main/installer/install.ps1 | iex
```

3. The setup wizard opens. Follow it. Steam is restarted at the end if you choose so.

Prefer a file? Download `Install-2010-Steam-Theme.cmd` from the [latest release](https://github.com/Qaspiel-DEV/2010-Steam-Theme/releases/latest) and double-click it. It runs the same line.

Downloading `2010-Steam-Theme-Setup.exe` directly also works, but Windows SmartScreen may warn about it because it is not code-signed (More info, then Run anyway). The two methods above avoid that.
## Updates

The theme is a normal Millennium theme (`metadata.json` and the `github` entry in `skin.json` point to this repository), so once it is listed in Millennium's community store, updates arrive through Millennium itself (Steam Settings > Millennium > Updates).

Until then, and in addition, the installer can set up a small sign-in updater (an option on the Options page, on by default). At every Windows sign-in it compares the installed version with this repository and downloads new files if there are any, so you never need to run the installer again. Run `2010-Steam-Theme-Setup.exe /uninstall /S` to remove the theme and the updater.

## Building the installer

`installer\build.ps1` packs the committed theme into `installer\out\2010-Steam-Theme-Setup.exe` (needs only the .NET Framework compiler that ships with Windows). Silent switches: `/S`, `/steam=<folder>`, `/2015`, `/nobase`, `/noupdater`.

## Changing options later

Steam Settings > Millennium > Themes > 2010 Steam Theme (the cog next to the theme):

- **2015 Theme**: the bluer 2015 colours instead of the 2013 greys.
- **Game page colour base**: the dark coloured layer behind the game page art.

Game icons in the left list and on the game page follow Steam's own setting: Steam Settings > Library > Show game icons in the left column.

## Manual install

Copy this folder to `<Steam>\millennium\themes\2010-Steam-Theme`, then pick it in Steam Settings > Millennium > Themes.

## Credits

- Based on [Classic Steam Library](https://github.com/eyedine2/Classic-Steam-Library) by naii_ (eyedine2).
- Steam and the Steam logo, the 2010 and 2014 client artwork and layouts are the property of Valve Corporation. This project is not affiliated with or endorsed by Valve. Valve artwork is included only to recreate the old look and will be removed on request.




