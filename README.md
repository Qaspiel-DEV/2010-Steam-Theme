# 2010 Steam Theme

> **This project has moved.** It is now an optional skin (`2010steam/`) of [Classic Steam Library](https://github.com/eyedine2/Classic-Steam-Library), proposed in [pull request #62](https://github.com/eyedine2/Classic-Steam-Library/pull/62). This repository is archived and kept for reference and for the release downloads.


Steam as it looked from 2010 to 2014, rebuilt on top of today's Steam client. A theme for [Millennium](https://steambrew.app/).

Layout, fonts, spacing and colours were measured against Valve's own "A Brand New Steam" screenshots and the 2014 client's layout files.

## What is restyled

- **Library**: the game list (with the 2010 groups for Recently Played: this week, this month, this year, then each year), game pages with the play box, Friends, Achievements, Workshop, Screenshots and Recent News boxes, the SHOW menu, Grid and List views, the Links and Categories column.
- **Achievements**: the game page box and the View All Achievements button, which opens the community stats page in the 2012 layout.
- **Screenshot manager**: the Screenshot Upload window of the 2014 client (game selector, thumbnail panel, details panel with caption, visibility, Upload and Delete). Press View Screenshot Library on a game page and it opens on that game.
- **In-game overlay** (Shift+Tab): clock, return link, game name, Friends, News and Achievements panels and the Steam taskbar, after Valve's 2010 overlay. Features the 2010 overlay did not have sit in a list at the top right.
- **Store**: home, search, genre, DLC, wishlist, recommendations, news and statistics pages.
- **Community and profiles**: hubs, workshop, games list, achievements and profile pages, including animated backgrounds and avatar frames.
- **Friends list and the web toolbar.**

## Screenshots

![Cyberpunk 2077](docs/screenshots/library-red.png)
![Portal 2](docs/screenshots/library-green.png)
![Skyrim](docs/screenshots/library-blue.png)
![Achievements](docs/screenshots/achievements.png)
![Recent News](docs/screenshots/recent-news.png)
![Grid view](docs/screenshots/grid.png)
![Store](docs/screenshots/store.png)
![Community](docs/screenshots/community.png)
![In-game overlay](docs/screenshots/overlay.png)
![Screenshot manager](docs/screenshots/screenshot-manager.png)

## Install

1. Install [Millennium](https://steambrew.app/) and start Steam once.
2. Download `2010-Steam-Theme.zip` from the [latest release](https://github.com/Qaspiel-DEV/2010-Steam-Theme/releases/latest).
3. Extract it into `<Steam>\millennium\themes`, so that `<Steam>\millennium\themes\2010-Steam-Theme\skin.json` exists (keep the folder name, the theme loads its files by it). (Or use Git: `git clone https://github.com/Qaspiel-DEV/2010-Steam-Theme` inside that folder.)
4. In Steam, open Settings > Millennium > Themes, pick **2010 Steam Theme** and restart Steam.

Everything the theme needs is inside that one folder (images, scripts, stylesheets, the 2014 layouts). Nothing else has to be installed.

## Your own settings

The theme takes your preferences from your own Steam account and client, so nothing in it is set up for one person:

- **Store**: your account's store country and currency (prices are written the way Steam writes them, for example CDN$ 12.99), your hidden content descriptors, and your own wishlist, cart and age settings.
- **Library**: Steam's own *Show game icons in the left column* setting (Settings > Library) controls the icons in the list, on the game page and in the Grid view. Your view (Grid or List), zoom, sort order and last game are remembered on your own PC.
- **Overlay and screenshots**: your own friends, achievements, news and screenshots.

In Steam Settings > Millennium, the options that let themes inject style sheets and scripts must stay on (they are on by default). The theme is built and tested with Millennium 3.8.

## Options

Steam Settings > Millennium > Themes > 2010 Steam Theme (the cog next to the theme):

- **2015 Theme**: the bluer 2015 colours instead of the 2013 greys.
- **Game page colour base**: the dark coloured layer behind the game page art.

Game icons in the left list and on the game page follow Steam's own setting: Steam Settings > Library > Show game icons in the left column.

## Notes

- Made for the stable Steam client at its normal window sizes (the layout is measured at 1128 by 636). The Steam beta is untested.
- Text that the theme relabels (box headings, overlay wording, the screenshot manager) is English only.
- Steam updates can rename interface classes. If part of the theme stops working after an update, open an issue with the Steam version and a screenshot.

## Credits

- Based on [Classic Steam Library](https://github.com/eyedine2/Classic-Steam-Library) by naii_ (eyedine2).
- Steam, the Steam logo and the 2010 and 2014 client artwork and layouts are the property of Valve Corporation. This project is not affiliated with or endorsed by Valve. Valve artwork is included only to recreate the old look and will be removed on request.
