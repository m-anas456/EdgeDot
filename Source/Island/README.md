# EdgeDot 3 for Windows

Extract the archive and launch EdgeDot.exe on Windows 10 version 2004 or newer, or Windows 11 x64. Quit the original EdgeDot first. The app is unsigned and Windows may show a warning. There is no installer, account, trial, or subscription. The .NET runtime is bundled. This version fixes a startup failure in EdgeDot 2. Source and checks are under Source.

## First use

Hover at the top center of the primary display. Hover over icons to see their names. Pin keeps the panel open. Escape collapses it when focused. Use Settings to quit, choose black, translucent glass or plum, change the shape, enable the bottom dock, or hide over specific process names. Use Apply after adjusting the sliders. The glass theme requests Windows blur with a translucent fallback. Animation follows the Windows animation preference. A hidden notch still has a narrow hover target at the top.

- Ctrl + Alt + N opens or closes the panel. Ctrl + Alt + M toggles the default communications microphone. Apps using a different microphone may still hear you. Ctrl + Alt + C copies the color under the pointer. Ctrl + Alt + 1 through 6 launch favorites. Other applications can claim these shortcuts first.
- Music uses the current Windows media session. Click the waveform to seek in supported players. Click the artwork to open your own timed LRC file. The waveform is decorative.
- Alerts offers focus sessions and local reminders. Set a date and time using your Windows regional format. Reminders require the app to be running. Import calendar reads up to 100 future local or UTC events from an ICS file. It skips explicit TZID fields and does not expand recurrence rules or synchronize changes.
- Shelf accepts dropped files. Tick several items and drag a selected thumbnail to copy the group. The shelf stores references only for this session.
- Clipboard history starts disabled. Enabling it saves up to 35 entries encrypted for your Windows account. It attempts to skip known password managers and excluded copies. Filtering is imperfect and sensitive content may be saved. Pause and clear it before handling secrets.
- Widgets lets you cycle each tile or float it on the desktop. Drag floating widgets to move them and right-click to close. Enter a task or city in the box before using Add task or Set city. City searches send the name and forecast coordinates to Open-Meteo. Weather data by Open-Meteo at https://open-meteo.com/.
- Browser, stream chat and camera mirror require the Microsoft Edge WebView2 Runtime. The mirror requests camera access locally. Close its window to end preview. Chat and websites contact their providers. OBS controls use a local OBS WebSocket v5 server on port 4455. The password is kept in memory.
- Scripts accepts a command such as EdgeDot.exe "Build finished" or EdgeDot.exe --tile "42 tests". Use Clear tile to remove the text. Start local API binds only to 127.0.0.1 on port 37842, copying a curl command with a temporary access token. Keep that command private. POST to /notify for one message or /tile for a persistent tile. The limit is 2 KB. Stop the API when finished. The token changes each time you start it. The History button opens the last 100 mirrored notifications for this session. Export monitoring reports file size and inactivity after 15 seconds. Inactivity does not guarantee completion.
- Controls uses Windows shortcuts and Settings for several actions including Game Bar recording. WMI brightness depends on monitor support. Frame counting is opt-in and requires Windows ETW access. It counts foreground DXGI present calls, so it is an estimate. Some games and exclusive fullscreen modes are unsupported.

## Optional phone access

In Shelf, select only the files you want to share, then click Phone. Use this feature only on a trusted private IPv4 network. Click Start private session. Scan the temporary QR code and confirm the expected phone address on the PC. Windows Firewall may require permission. The app creates a temporary self-signed HTTPS certificate, so your browser cannot independently verify the PC identity. If the network or device identity is uncertain, close the pairing window.

An approved phone can move and click the pointer, send media and arrow keys, launch favorites, download selected files and upload files up to 64 MB. Keep the PC attended. Close the pairing window to stop access. The connection stops accepting requests after one hour. The phone can send text for approval before copying. Files in Inbox get a random prefix and a sanitized filename. Unrecognized extensions get a .received suffix. Verify the source and contents before renaming or opening them.

## Scope and verification

This independent build approximates NotchPixel from its public listing. The interface is English only. Glass uses transparency. The bottom dock supplements the Windows taskbar and reads available pinned shortcuts. Some Windows versions store pins elsewhere. It does not replace the system tray or Windows flyouts. Notification mirroring may require packaged app permissions and falls back to opening Windows notifications. There is no permanent notification archive, calendar sync, online lyrics lookup, universal privacy indicator, gamepad emulation or independent screen recorder. Voice and video capture use Xbox Game Bar. FPS is approximate and no temperature sensors are read. Several device switches open Windows settings. Phone controls and transfers are a subset of the Store product. The Store app's resource use and visual effects have not been reproduced.

Cross-compiled on Linux. The Windows executable ran in Wine 10 using an isolated virtual desktop. Automated checks rendered the compact view and all 12 tabs, then exercised hover, tab switching and collapse during ordinary startup. The screenshots use sample data. Wine did not provide Windows media sessions or an audio device. Native Windows, hardware, blur, game overlays, LAN transfer, notification permissions, account encryption and streaming services remain unverified. The visual reference was the public Store gallery and the silent music demo at https://notchpixel.com/. Timing and styling are estimates.

Check-Windows.cmd runs EdgeDot.exe --self-test on Windows. It generates a report and PNGs under %TEMP% in a timestamped EdgeDot-checks folder without loading your existing preferences or clipboard. A successful render does not test system integration or hardware.

Quit the app and remove the extracted folder to uninstall. Settings, browser data, clipboard history and incoming files are under %LOCALAPPDATA%\EdgeDot. Back up any incoming files you need before deleting this folder.

## Build

From Source with a .NET 8 SDK, run these commands.

    dotnet run --project Tests
    dotnet publish Island/EdgeDot.csproj -c Release -r win-x64 --self-contained true -o release
