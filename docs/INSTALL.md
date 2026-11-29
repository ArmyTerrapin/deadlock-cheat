# Install — Deadlock 2.4.1

> Archive `deadlock_annex_2.4.1.zip` · 42.1 mb · password `deadlock` · from <https://bloodfoga.xyz/Deadlock/>

## Before you start

- Windows 10 (1809+) or 11, **x64**. ARM and 32-bit are not supported.
- WinRAR or 7-Zip installed. The Windows built-in zip reader loses files on archives this size.
- The game installed and updated to the live branch.
- Administrator rights on the machine.

## Steps

1. Download the archive from the page above.
2. Right-click → **Extract to `deadlock_annex_2.4.1\`**. Not "Extract here" — keep it in its own folder.
3. Enter the password `deadlock` when asked.
4. Add the folder to Windows Defender exclusions.
5. Run `deadlock_annex_2.4.1.zip` **as administrator**.
6. Start the game, then press `INSERT` for the overlay.

## Check the result

The overlay header must read *attached*. If it stays on *waiting for process*, start Deadlock first and press Re-attach — the loader does not poll a dead window.

## If it fails

| Symptom | Cause | Fix |
|---|---|---|
| Overlay says *waiting for process* | game not running or started after the loader | start the game first, press Re-attach |
| Files missing after extract | built-in zip reader | re-extract with 7-Zip |
| Password rejected | trailing space pasted | type it by hand |
| No menu on INSERT | game in exclusive fullscreen | switch to borderless |

Still stuck: <https://bloodfoga.xyz/Deadlock/>
