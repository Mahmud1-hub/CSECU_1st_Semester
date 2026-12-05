# CSE 116 Error Log

One row per mistake found in practice, quizzes or tutor sessions. Review before each quiz and CT.

| Date | Unit | Mistake | Why | Fix / rule to remember |
|---|---|---|---|---|
| 2026-12-05 | T-1.5 | Used `ls -r` for a recursive listing (Lab W01 A12) | Options are case-sensitive: `-r` = reverse sort order, `-R` = recursive; with one entry the wrong one gives no visible error | `-R` = Recursive (capital); check with `ls --help` when unsure |
| 2026-12-05 | T-1.5 | `ls --help` failed with `bash: $'\302\203ls': command not found` | An invisible character was pasted before `ls`, so bash looked for a command with that extra character in its name | If a command fails oddly after pasting, delete the line and retype it |
