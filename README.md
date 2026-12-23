# 2010 Steam Theme

Steam as it looked from 2010 to 2014, rebuilt on top of today's Steam client with [Millennium](https://steambrew.app/).

The Library (game list, game pages, Recent News, Friends and Achievements boxes, SHOW menu, Grid and List views), the Store, the Community pages, the web toolbar and the in-game overlay (Shift+Tab) are restyled to match the "A Brand New Steam" client and its 2014 successor. Layout, fonts, spacing and colours were measured against Valve's own screenshots.

The in-game overlay is rebuilt after Valve's 2010 overlay: clock, return link and game name along the top, Friends, News and Achievements panels, and a Steam taskbar along the bottom. Features the 2010 overlay did not have (Notes, Guides, Controller Settings, Game Recording and so on) sit in a list at the top right. Steam's own Settings window, when opened from the overlay, is left unthemed.

## Screenshots

![Cyberpunk 2077](docs/screenshots/library-red.png)
![Portal 2](docs/screenshots/library-green.png)
![Skyrim](docs/screenshots/library-blue.png)
![Achievements](docs/screenshots/achievements.png)
![Recent News](docs/screenshots/recent-news.png)
![Grid view](docs/screenshots/grid.png)
![Store](docs/screenshots/store.png)
![Community](docs/screenshots/community.png)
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
- **2010 Steam icons** (installer option): the taskbar, title bar, Alt+Tab and tray icons. Setup writes them into `steam.exe` and Steam's web helper without changing their size (a `.backup` copy is kept) and a small background helper re-applies them after Steam updates. To go back, run the setup again and untick the option, or run it with `/uninstall /S`.

Game icons in the left list and on the game page follow Steam's own setting: Steam Settings > Library > Show game icons in the left column.

## Manual install

Copy this folder to `<Steam>\millennium\themes\2010-Steam-Theme`, then pick it in Steam Settings > Millennium > Themes.

## Credits

- Based on [Classic Steam Library](https://github.com/eyedine2/Classic-Steam-Library) by naii_ (eyedine2).
- Steam and the Steam logo, the 2010 and 2014 client artwork and layouts are the property of Valve Corporation. This project is not affiliated with or endorsed by Valve. Valve artwork is included only to recreate the old look and will be removed on request.







