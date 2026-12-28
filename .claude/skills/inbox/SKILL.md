---
name: inbox
description: Process the student's rough work dumped in inbox/. Sort each item into the right course folder, format it (keeping the student's words verbatim), get tutor feedback, sign the attendance, update every record, prepare the next day, commit and push, then report in a few lines. Use when the student types /inbox or says in any words that they are finished ("done", "I'm done for today", "Day N done", "check the inbox", "I dumped it", "sign my attendance") or reports their day.
---

# Inbox run (Head Agent procedure)

The student set this up on 2026-12-14 to cut the friction of saving work in many places. **Their job:** leave the work in
`inbox/` and say they are done. **Your job:** everything else (student's instruction, 2026-12-27: administrative work for them is almost none).
- Never ask them to name, move, format, tick, log, or confirm anything, or to type a command. One message from them = the whole run, start to finish.
- Do not stop the run to ask. Pick the sensible option, finish, and mention it only if it matters. The only questions allowed are the ones in step 4 (attendance).
- Missing extras (stopwatch time, hints, a header, a file name) are never a reason to mark a day down or send work back. Write "not recorded" and never invent a value.
Student-facing guide: `inbox/README.md`.

## 0. Look
- List `inbox/` and skip `README.md`, `README.pdf`, `REVIEW.md(.pdf)`, `_filed/`, `desktop.ini`, `.folder-icon*.ico`, `*.exe` and Word's lock files (`~$*.docx`).
  If the document is still open in Word, work from a copy of its last saved version and file the copy; the original moves on the next run. Never close their Word.
  Mention it only if the saved text looks unfinished.
- `python -I tools/day_docx.py --check inbox/day-NN.docx schedule/src/day-NN.md` says "untouched" when the prepared Word file has nothing written in it:
  then it is not work, so leave it where it is. If nothing else is there and they reported nothing, say so in one line and stop.
- The headings in a prepared `day-NN.docx` come from Claude, not the student. Use them to route the pieces.
- Read every item in full: text and code with Read, and photos with Read (look at them).
- **Word files (.docx) are the student's normal format.** Convert each one into the scratchpad first:
  `python -I tools/docx2md.py <in.docx> <scratchpad>/<name>.md` (text word for word, equations as LaTeX, pictures in `img/`). Look at every
  picture. If it reports parts not converted, or `[?]` appears, open those places in the .docx XML and flag them in REVIEW.md.
- Fix the date. Day numbers are in `ATTENDANCE.md` (Day 1 = Mon 2026-12-28; rest days and the Eid holiday are not counted). Use file modification times when an item says nothing about when it was done.
- **Part of a day.** If they hand in one subject and the other is still to come, do steps 1 to 5 for what is there and put its time in the Focus log, but leave the
  attendance row empty and do not prepare the next day or run step 7. The day closes when they say they are done with it.
- Load the plan. The day's `schedule/src/day-NN.md` (goal, steps, "Tonight") and the current `schedule/src/week-NN.md` (every item; its HTML
  comment gives the routing) say what was due and where it goes.

## 1. Route (head does this: it needs judgement)
Write a routing table with one row per piece: original → course, kind, unit, week item → destination.
If one file holds several things, split it into pieces. First rule: **if a piece is the work of a week-list item,
it follows that week's routing comment**, and the item gets its ✅ in `week-NN.md`. In general:

| Piece looks like | Destination |
|---|---|
| C source | `CSE_113/code/Wnn/<name>.c` (keep the student's name if sensible) + a row in that folder's `README.md` |
| Shell / Git / Vim session | `CSE_116/code/Wnn/transcript.md`, under the matching Part and item (same layout as Part A) |
| Topic notes | `<COURSE>/notes/NN-topic.md` |
| Practice problems (book exercises) | `<COURSE>/practice/Wnn-<unit>.md` |
| Pset answers (Q numbers from `assessments/Wnn/src/pset-*.md`) | `assessments/Wnn/submissions/pset-<tag>.md`, with the original `.docx` copied beside it (local only) |
| Lab work | where `assessments/Wnn/src/README.md` ("Filed to") says, + `submissions/lab-<tag>.md` and its `.docx` |
| Quiz answers | `assessments/Wnn/submissions/quiz-<tag>.md` |
| Photo of handwritten work | `<dest folder>/img/<md-name>-pN.jpg` (cleaned), embedded in its `.md` with a typed transcription under it, headed _Transcribed by Claude: check against the photo_ |
| A mistake they noticed | a row in `<COURSE>/sessions/error-log.md` |
| A `?` question / doubt | answered by the tutor in the feedback file |
| Day report (the "Tonight" section, usually inside `day-NN.docx`: stopwatch log, recall, check answers, what slipped) | attendance verdict (step 4); `ATTENDANCE.md` row + Focus log |
| Can't place it | `<likeliest COURSE>/practice/` (or leave it in `inbox/` if no course fits) and one line in REVIEW.md |

`Wnn` = the week that holds the day the work was done (Saturday to Friday: W01 = Days 1–5, W02 = 6–12, W03 = 13–19, W04 = 20–24, W05 = 25–31, W06 = 32–38, W07 = 39–43, W08 = 44–50, W09 = 51–57, W10 = 58–63). Tags: `c`, `cse111`, `cse116`, `eee`, `mat133`, `mat135`.
If the destination already exists, **merge into it** (e.g. Part B goes under Part A) and never overwrite earlier work.
Never stop to ask where something goes: pick the likely spot and flag it in REVIEW.md if you are unsure.

## 2. File → `clerk`
Send one brief with the full routing table. For one or two tiny items you may file them yourself. The brief includes these rules:
- **Verbatim.** The student's explanations, answers and code comments stay word for word, because this is graded work. Allowed
  changes: headings, code fences, tables, lists, the header table used in `transcript.md`, and maths wrapped as `$...$`
  (`x^2` → `$x^2$`). Not allowed: fixing spelling, grammar or wrong answers, or adding content. Any wording the clerk must
  add is marked _[clerk: …]_.
- **Privacy (public repo).** Replace the Windows user name and the PC name with `<you>` and `<host>`. Get them at run time
  with `whoami` and `hostname`, and never write them into any tracked file or brief. Remove e-mails, phone numbers and other people's names.
- **Photos.** Run `python -I tools/clean_photo.py <in> <out.jpg>`, which strips EXIF/GPS, fixes the rotation and caps the size at 2000 px.
  Turn pages that are still upside down or sideways, and crop to the page. One notebook run often mixes notes, exercises, problem-set answers and doubts: split it by
  page and by heading. If the ink of an unphotographed page shows through, say so once, and never count its content as missing.
  If a photo shows a face, an ID or other people's details, do not file it: report it instead.
- **Submissions**: the clerk writes the header (`assessments/README.md`). Handing in is the honour statement. Hints: what the student wrote, plus hints
  Claude gave in chat; otherwise "none stated". Time: from their message or file; otherwise "not recorded". Do not chase either.
- **Pieces of one problem set or lab** may arrive on different days: add each to the same submission file.
- **Records.** Update the code-folder `README.md` index, the course `README.md` status, `PROGRESS.md`, `ATTENDANCE.md`
  (the real count; a status the student chose → footnote it as their decision) and the ✅ ticks in `schedule/src/week-NN.md`.
- Rebuild the PDF twin of every `.md` it touched: `node tools/md2pdf/md2pdf.mjs <files…>`.
- Move each processed original into `inbox/_filed/YYYY-MM-DD/`. **Never delete.** If it made a new folder, run
  `python -I tools/folder-icons/make_icons.py` so that folder gets its icon.
- Report: original → destination for each piece, plus anything not filed or left with a `?`.

## 3. Feedback → `tutor`
Send this after filing, one brief per course; run them in parallel when there are several courses. Skip admin-only pieces.
- Formative feedback in `<COURSE>/sessions/YYYY-MM-DD-feedback.md`: no marks, no viva answers, and no full solutions
  to pset questions that have not been graded yet.
- Add error-log rows for real mistakes, and answer the student's `?` questions in the same file.
- The tutor must **not** edit the student's filed work. Build the PDF twins.

## 4. Review (head)
- `git diff` on every filed graded file: the student's words must be unchanged apart from formatting.
- Privacy check over the changes. This must print nothing:
  `git diff HEAD --cached -U0 | grep -inE "$(whoami)|$(hostname)|@gmail|@yahoo|\+?880[0-9]{6}"` (after `git add`).
- Compile every new or changed `.c` with `gcc -Wall -Wextra -std=c17 -g -o name name.c` and run it. Report warnings
  in REVIEW.md, but do not fix the student's code.
- Check the maths in the feedback and transcriptions. Use `MdReader.exe --tex-check` for unusual LaTeX. The PDF builds must show no errors.
- **Attendance verdict** (SYLLABUS §5) if a day was reported. Mark the check questions yourself and weigh the files, the stopwatch log and the
  recall against the mini-goal. If the evidence supports Present, sign it without
  asking anything. Only when the verdict would be below Present, ask one or two pointed questions first (they want to argue it), and finish all the other steps meanwhile.
  Write the status and a one-line reason in `ATTENDANCE.md`, with the totals.
- **Graded work is weekly, never daily** (student, 2026-12-27). File answers to problem sets and labs as they come, give formative feedback without marks, and replace an
  answer when a newer one arrives (keep the older one below it as _[clerk: earlier version]_). Mark them once, after Friday 23:59, in the Saturday check-in (`week` skill). Only a quiz or
  test sat that day is marked in the same run. Attendance never depends on how much of the graded work is finished.
- **Prepare the next day** so that nothing has to be asked for in the morning: write `schedule/src/day-NN.md` for the next counted day (CLAUDE.md "Daily running"; carry over
  what is unfinished), build and look at the PDF, then `python -I tools/day_docx.py schedule/src/day-NN.md` to put the ready Word file in `inbox/`. They can still say more or less.
  Suggest two of the week's courses, the least complete and longest untouched first (`python -I tools/progress.py`), and say why in one line; they may override.
  **On a Friday do not prepare Saturday:** the courses are not chosen yet. If graded work is still open, name it in one line, without pressure.

## 5. Commit and push
Run `git status`: no `.exe`, no PDFs, nothing from `library/` or `inbox/`. Then
`git add -A && git commit -m "Inbox YYYY-MM-DD: <what was filed>" && git push`. Corrections the student asks for later go in a follow-up commit.

## 6. Hand over (chat, at most about eight lines)
Say, in this order: the attendance verdict and its reason · one thing done well and the one mistake most worth fixing · anything graded, with its mark ·
tomorrow in one line: the two courses you suggest and why (`schedule/day-NN.pdf`; the Word file is ready), or on a Friday "tomorrow you choose the week's courses". Then stop. No "reply ok", no checklist, no list of files moved.
- Add a "please look at" line only if something could really be wrong: an unreadable photo, a transcription you doubt, a piece you could not place.
- `inbox/REVIEW.md` (+ PDF, local only, overwritten each run) keeps the full routing list and the links to the feedback, for whenever they want it. Reading it is optional.

## 7. Close the day (only when a day was reported and judged)
Run `tools/dashboard/bin/Dashboard.exe --detach --evening` (build it first with `tools/dashboard/build.ps1` if `bin/` is
missing). It shows the closing flyout (the verdict, focus, streak, items ticked today, the week's progress) and refreshes `stats.html`.
