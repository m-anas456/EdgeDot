<div align="center">

# EdgeDot

### A little more within reach.

**Music, reminders, widgets, and files in a compact Windows desktop island.**

[Explore the features](#meet-edgedot) · [Get started](#get-started) · [Keyboard shortcuts](#keyboard-shortcuts) · [Build from source](#build-from-source)

`Windows 10 & 11 · x64` &nbsp; `.NET 8` &nbsp; `Work in progress`

</div>

---

## Meet EdgeDot

EdgeDot lives at the top of your screen. Hover over the notch to open a panel for the things you reach for throughout the day, then move away to let it collapse.

<table>
<tr>
<td width="50%" align="center">
<img width="525" alt="EdgeDot music panel showing sample artwork, playback controls, and a waveform" src="https://github.com/user-attachments/assets/0f1accd6-a272-4d54-b0ec-a231d7809be1" />
<br /><strong>Music at a glance</strong><br />
See the current Windows media session, control playback, and seek in supported players.
</td>
<td width="50%" align="center">
<img width="525" alt="EdgeDot controls panel with volume, brightness, and Windows shortcuts" src="https://github.com/user-attachments/assets/4104fd7c-cb1b-42f7-bb18-429a0a496b06" />
<br /><strong>Everyday controls</strong><br />
Keep volume, brightness, capture shortcuts, and system settings close by.
</td>
</tr>
</table>

*These early previews use sample data.*

## Make space for your flow

🎵 **Now playing** — View artwork and playback information from supported Windows media sessions. Open a local timed lyrics file from the artwork.

⏱️ **Focus and reminders** — Start a focus session, set local reminders, and import upcoming events from an ICS file. EdgeDot must be running for reminders to appear.

📁 **File shelf** — Drop files onto the island and drag them out again. Shelf entries are references and are cleared when the app exits.

🧩 **Widgets** — Keep useful information in the panel or float individual widgets on your desktop.

📋 **Clipboard** — Opt in to encrypted local clipboard history. The app attempts to skip known password managers, but filtering is imperfect.

📱 **Phone deck** — Pair a phone on a trusted private network for selected controls and file transfers. Pairing requires approval on the PC.

🎬 **Creator tools** — Open stream chat, connect to a local OBS WebSocket server, watch an export folder, or send an update from a script.

## Get started

**Requirements:** Windows 10 version 2004 or later, or Windows 11, on an x64 PC. The browser, chat, and camera drawers require the Microsoft Edge WebView2 Runtime.

1. Obtain a build of EdgeDot. A release has not yet been published in this repository.
2. Extract the build and open `EdgeDot.exe`.
3. Move your pointer to the **top center** of your primary screen.
4. Explore the icon row. Use **Settings → Quit** to close the app.

The executable is unsigned, so Windows may show a warning. See the [detailed guide](Source/Island/README.md) for setup, phone pairing, privacy, and known limitations.

## Keyboard shortcuts

| Shortcut | Action |
| --- | --- |
| **Ctrl + Alt + N** | Open or close the panel |
| **Ctrl + Alt + M** | Toggle the default communications microphone |
| **Ctrl + Alt + C** | Copy the color under the pointer |
| **Ctrl + Alt + 1–6** | Launch favorites |
| **Esc** | Collapse the focused panel |

Shortcuts can conflict with other applications. The microphone shortcut affects the default communications device; apps using another microphone may still receive audio.

## Build from source

Install the .NET 8 SDK, then run these commands from the `Source` directory on Windows:

```powershell
dotnet run --project Tests
dotnet publish Island/EdgeDot.csproj -c Release -r win-x64 --self-contained true -o release
```

The desktop app lives in [Source/Island](Source/Island), and the checks live in [Source/Tests](Source/Tests). The repository also contains a small [project website](index.html).

## Project status

EdgeDot is an independent work in progress inspired by the public NotchPixel listing. Its interface and features differ from that product.

A Windows 11 virtual machine ran the app's rendering checks successfully, including the compact view and all 12 tabs. Those checks do not establish that every Windows integration works. Media controls, recording, phone pairing, notifications, and hardware-specific behavior need further end-to-end testing. Some features require Windows permissions or additional software.

For privacy details and feature limitations, read the [detailed guide](Source/Island/README.md). Preferences and local app data are stored under `%LOCALAPPDATA%\EdgeDot`.

---

<div align="center">
Made for the moments between windows.
</div>
