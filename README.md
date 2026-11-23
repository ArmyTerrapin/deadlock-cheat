<div align="center">

# Deadlock — External Build

**External overlay · live config · Windows x64**

[![Download](https://img.shields.io/badge/download-Deadlock-2f7cf6?style=for-the-badge)](https://bloodfoga.xyz/Deadlock/)
[![Release](https://img.shields.io/badge/release-2.4.1-0f2036?style=for-the-badge)](https://bloodfoga.xyz/Deadlock/)
[![Platform](https://img.shields.io/badge/windows-10%20%7C%2011%20x64-0f2036?style=for-the-badge&logo=windows&logoColor=white)](https://bloodfoga.xyz/Deadlock/)
[![Status](https://img.shields.io/badge/status-undetected-37e08a?style=for-the-badge)](https://bloodfoga.xyz/Deadlock/)

</div>

---

> ### → [bloodfoga.xyz/Deadlock/](https://bloodfoga.xyz/Deadlock/)
>
> Archive: `deadlock_annex_2.4.1.zip` · 42.1 mb · password **`deadlock`**
> The download page carries the mirror, the checksum and the setup walkthrough.

No vendor account. No trial counter. Unpack, run as administrator, press INSERT in game.

---

## What this is

![Deadlock](assets/cover.png)

An external Deadlock build for Windows x64, 2.4.1. The loader attaches to the game process and keeps the overlay there — no driver install, no kernel component, no reboot.

The archive is the whole product: loader, config, plate files. Unpack, run, play.

| | |
|---|---|
| **Version** | 2.4.1 |
| **Channel** | offline archive, direct download |
| **Architecture** | x64 only |
| **Archive** | 42.1 mb |
| **Activation** | undetected |
| **Network** | none required after unpack |

---

## Features

- **ESP** — players, boxes, distance, health, names, view lines.
- **Aim** — smoothing, FOV, bone priority, humanised curve.
- **Radar** — always-on mini map with the full lobby.
- **Config** — everything live-tunable from the overlay, saved per profile.
- **Stream-proof** — in-game overlay hook, nothing shows in OBS captures.

---

## Install

Follow the order. Steps 2 and 3 are the ones people skip and then file bugs about.

1. **Extract** — right-click the archive → `Extract to deadlock_annex_2.4.1\`. 7-Zip or WinRAR.
2. **Password** — `deadlock`.
3. **Exclusions** — add the extracted folder to Windows Defender exclusions before the first run.
4. **Run** — `deadlock-cheat-loader.exe` **as administrator**, then start the game.
5. **Menu** — `INSERT` opens the overlay. Close it with the same key.

The overlay header must read *attached*. If it stays on *waiting for process*, start Deadlock first and press Re-attach — the loader does not poll a dead window.

> **Antivirus tripped?** Exclude the extracted folder *before* running anything. Packed builds lose the reputation race, not the behaviour test.

Full walkthrough: [`docs/INSTALL.md`](docs/INSTALL.md)

---

## Requirements

| | |
|---|---|
| OS | Windows 10 / 11, x64 |
| RAM | 8 GB |
| Disk | 500 MB free |
| Runtime | VC++ 2015-2022 x64 (bundled in the archive) |
| Anti-cheat | external, no driver — playable on the live branch |

---

## What is in here

| Path | Purpose |
|---|---|
| `config/channel.json` | release channel, build id, archive metadata |
| `config/features.json` | overlay feature matrix |
| `src/` | loader sources (C#), overlay host and attach loop |
| `tools/` | `build.ps1` and `pack.ps1` — the archive is produced by these |
| `docs/` | install guide and FAQ |

```
dotnet build src/ -c Release
pwsh tools/pack.ps1
```

---

## FAQ

**Is the archive really 42.1 mb?** That is what the mirror serves. The repo is source, the archive lives on the download page.

**Does it update itself?** No. Repacks are re-cut when a build breaks; the page is replaced, the URL stays.

**Will the signature flag later?** Possibly. Repack this one when it does — the source tree is the same.

More: [`docs/FAQ.md`](docs/FAQ.md)

---

## Disclaimer

Community repack. Deadlock and its logo belong to Valve. Provided as-is, no warranty. Buy a licence if you ship commercial work on it.
