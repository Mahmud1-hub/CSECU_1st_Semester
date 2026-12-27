---
name: inbox
description: Process the student's rough work dumped in inbox/. Sort each item into the right course folder, format it (keeping the student's words verbatim), get tutor feedback, update attendance and the day plan, commit and push, then hand the student a short review list. Use when the student types /inbox or says "check/process the inbox", "I dumped it", "Day N done", or reports their day.
---

# Inbox run (Head Agent procedure)

The student set this up on 2026-12-14 to cut the friction of saving work in many places. **Their job:** dump the work
and later verify it. **Your job:** everything in between. Never ask them to move or rename files themselves.
Student-facing guide: `inbox/README.md`.

## 0. Look
- List `inbox/` and skip `README.md`, `README.pdf`, `REVIEW.md(.pdf)`, `_filed/`, `desktop.ini`, `.folder-icon*.ico`, `*.exe` and Word's lock files (`~$*.docx`;
  one of these means the document is still open: ask the student to save and close it). If nothing is left, say so in one line and stop.
- Read every item in full: text and code with Read, and photos with Read (look at them).
- **Word files (.docx) are the student's normal format.** Convert each one into the scratchpad first:
  `python -I tools/docx2md.py <in.docx> <scratchpad>/<name>.md` (text word for word, equations as LaTeX, pictures in `img/`). Look at every
  picture. If it reports parts not converted, or `[?]` appears, open those places in the .docx XML and flag them in REVIEW.md.
- Fix the date. Day numbers are in `ATTENDANCE.md` (Day 1 = Mon 2026-12-28; rest days and the Eid holiday are not counted). Use file modification times when an item says nothing about when it was done.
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
| Can't place it | leave it in `inbox/` and ask in REVIEW.md |

`Wnn` = the week that holds the day the work was done (7 days each: W01 = Days 1–7, W02 = Days 8–14, … W09 = Days 57–63). Tags: `c`, `cse111`, `cse116`, `eee`, `mat133`, `mat135`.
If the destination already exists, **merge into it** (e.g. Part B goes under Part A) and never overwrite earlier work.
Ask the student (AskUserQuestion) only when a wrong guess would misfile graded work. Otherwise pick the likely spot and flag it in REVIEW.md.

## 2. File → `clerk`
Send one brief with the full routing table. For one or two tiny items you may file them yourself. The brief includes these rules:
- **Verbatim.** The student's explanations, answers and code comments stay word for word, because this is graded work. Allowed
  changes: headings, code fences, tables, lists, the header table used in `transcript.md`, and maths wrapped as `$...$`
  (`x^2` → `$x^2$`). Not allowed: fixing spelling, grammar or wrong answers, or adding content. Any wording the clerk must
  add is marked _[clerk: …]_.
- **Privacy (public repo).** Replace the Windows user name and the PC name with `<you>` and `<host>`. Get them at run time
  with `whoami` and `hostname`, and never write them into any tracked file or brief. Remove e-mails, phone numbers and other people's names.
- **Photos.** Run `python -I tools/clean_photo.py <in> <out.jpg>`, which strips EXIF/GPS, fixes the rotation and caps the size at 2000 px.
  If a photo shows a face, an ID or other people's details, do not file it: report it instead.
- **Submissions** start with the honour-code header (`assessments/README.md`). If hints or time are not stated,
  write `?` there and report it.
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
  recall against the mini-goal. If the case is thin, ask the student one or two pointed questions before deciding (they want to argue it).
  Write the status and a one-line reason. Do **not** write the next day's plan here: that comes when they ask "what's on today's plate?".

## 5. Commit and push
Run `git status`: no `.exe`, no PDFs, nothing from `library/` or `inbox/`. Then
`git add -A && git commit -m "Inbox YYYY-MM-DD: <what was filed>" && git push`. Corrections the student asks for later go in a follow-up commit.

## 6. Hand over: `inbox/REVIEW.md` (+ PDF) and the same text in chat, kept short
```
# Review: YYYY-MM-DD (Day N)
## Check these (open each)
| ✓ | File | What it is | What to check |
|---|---|---|---|
| [ ] | MAT_135/practice/W01-M1.0.pdf | 6 inverse/domain problems (from 2 photos) | the transcription matches your paper |
## I need from you
- pset-mat135: hints used? time taken?
## Feedback to read
- MAT_135/sessions/2026-12-28-feedback.pdf (2 new error-log rows)
## Next
- Tomorrow: ask "what's on today's plate?" (leftovers stay on the week list)
```
Name the PDFs, not the Markdown files, in what the student is asked to open.
End with: *Reply "ok", or tell me what's wrong.* Overwrite REVIEW.md on each run. It is local only.

## 7. Close the day (only when a day was reported and judged)
Run `tools/dashboard/bin/Dashboard.exe --detach --evening` (build it first with `tools/dashboard/build.ps1` if `bin/` is
missing). It shows the closing flyout (the verdict, focus, streak, items ticked today, the week's progress) and refreshes `stats.html`.
