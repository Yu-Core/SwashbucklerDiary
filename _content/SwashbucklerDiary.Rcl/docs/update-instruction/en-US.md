# Update Announcement

[toc]

## Update Time

2027.1.1

The first version in 2027. It was originally planned to be released on the last day of 2026, which is both the first and the last. The release took a little time, missed it.

Tomorrow is New Year's Day. Happy New Year's Day to all swashbucklers. In the new year, may you ride the long wind for ten thousand miles and enjoy Jianghu to your heart's content.

## Preface

Thanks to `ค้้้้้้้`,`DF_LCEN`,`新月`,`*白`,`**钧`,`无名侠客`,`徐静芝`,`**昊`,`雅君`,`li`,`**森`,`槟郎`,`joker`,`**杨`,`*梦`,`G*g` and other swashbucklers for their donations and encouragement.

The development of the project cannot be separated from everyone's support. Interested friends can support it at [Donate](sponsor).

Recently, several developers submitted PRs. Thanks to [self-exiler](https://github.com/self-exiler), [brokenstring314](https://github.com/brokenstring314), [qmday](https://github.com/qmday), and [ERROR0cai](https://github.com/ERROR0cai).

## Added

* Support Arabic and RTL layout
* Updated settings [Go to related settings](updateSetting)
* Numeric lock supports keyboard input
* Support blockquotes [View examples](#Blockquote-Examples)
* Linux client title bar supports dark mode

## Fixed

* Folder-related operations failed on some devices
* After merging diaries, media files were not recorded
* Audio file reading exception on the file browsing page
* Fixed an exception when navigating back before the editor was fully initialized
* The soft keyboard could not be dismissed after adding media files
* Desktop Markdown toolbar hover tooltips were not displayed
* When importing diaries, tags with the same name are merged instead of being created repeatedly [@self-exiler](https://github.com/self-exiler)
* An exception occurred when restoring backups [@brokenstring314](https://github.com/brokenstring314)
* When the WebDAV server address did not end with `/`, the request path was incorrect, causing configuration failure [@brokenstring314](https://github.com/brokenstring314)
* Headings starting with numbers could not be jumped to from the outline
* Diary reference titles were sometimes lost
* Diary references and external links did not include anchors
* Adding media files occasionally failed
* First-line indentation also indented images
* After enabling the use of original filenames, importing files containing Chinese characters failed
* Gesture unlock exception on older WebView versions
* Mermaid diagrams could not be rendered on older WebView versions
* On mobile date and time pickers, after changing an earlier column, the values in later columns were reset
* After clicking an external link in the Linux client, the browser opened multiple times
* The Linux client taskbar icon and application name were displayed incorrectly
* Videos could not be played in fullscreen in the macOS client
* The UrlScheme launch parameters of the macOS client were invalid
* Fixed immediate crash on launch on iOS 27 / Mac Catalyst [@qmday](https://github.com/qmday)
* The Android client page position was offset when using classic navigation keys or in a small window
* Windows client image sharing: images in diaries could not be displayed

## Improved

* Fingerprint lock should not be set separately
* When canceling the numeric lock and resetting, the digits were not cleared
* Changed the display position of message bars
* Optimized titles and links for diary references
* Changed some styles and text
* Link cards are rendered only when they are alone on a single line
* Link cards are disabled by default
* Optimized desktop UI layout
* Optimized diary card loading method
* Optimized the style for image loading failures
* Maximum file size allowed for image sharing changed from 10M to 50M [@ERROR0cai](https://github.com/ERROR0cai)
* The settings file in backups no longer includes default values
* Default cover for videos in the Android client

## Blockquote Examples

> [!NOTE]
> Useful information that users should know, even when skimming content.

> [!TIP]
> Helpful advice for doing things better or more easily.

> [!IMPORTANT]
> Key information users need to know to achieve their goal.

> [!WARNING]
> Urgent info that needs immediate user attention to avoid problems.

> [!CAUTION]
> Advises about risks or negative outcomes of certain actions.