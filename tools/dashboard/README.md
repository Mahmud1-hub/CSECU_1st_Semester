# Dashboard: morning greeting, evening wrap-up, stats page

A small native Windows app (WPF, built with the C# compiler that ships with Windows; no SDK, nothing downloaded).

| When | What you see |
|---|---|
| The first time each day you open `E:\1st_Semester` in File Explorer (or start Claude Code here) | **Morning flyout**: greeting, a quote, streak, attendance, focus this week, Week N progress by subject, today's plate |
| After `/inbox` judges your day | **Evening flyout**: the verdict and its reason, focus today, streak, items ticked today, the week's progress |
| "Detailed stats" button, or `Dashboard.exe --stats` | **`stats.html`** at the repo root: attendance calendar, focus per day, the 75% line by block, week and syllabus progress by subject, mistakes logged, grades |

## Set up (once)
```powershell
powershell -ExecutionPolicy Bypass -File tools\dashboard\build.ps1     # makes bin\Dashboard.exe
powershell -ExecutionPolicy Bypass -File tools\dashboard\install.ps1   # starts the folder watcher now and at logon
```
`uninstall.ps1` stops the watcher and removes it from logon.

## Other commands
`Dashboard.exe --morning` shows the morning flyout again; `--evening` shows the closing one; `--json` prints the numbers.
Esc or × closes a flyout, and you can drag it anywhere.

## Where the numbers come from
It only **reads** the programme files: `ATTENDANCE.md` (verdicts, focus minutes), `schedule/src/week-NN.md` (`duedate:`, ✅/⬜ ticks),
`SYLLABUS.md` §3 (units), `<COURSE>/sessions/error-log.md`, `GRADEBOOK.md`, `schedule/src/day-NN.md` (today's sheet; the button opens `schedule/day-NN.pdf`) and,
if you write one, `PURPOSE.md` (its first `> ` line shows as "your why"). A study day runs 04:00 → 03:59.
Streak = consecutive days judged Present or Partial (today does not break it until the day is over).

Quotes: `quotes.txt`, one per line (`quote — author`). Add your own.
Subject colours are a colour-blind-safe palette (checked with a validator) and match the folder icons.
