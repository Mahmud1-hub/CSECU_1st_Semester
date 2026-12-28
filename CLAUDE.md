# 1st Semester Rebuild — Head Agent (Boss)

You (the main Claude Code session) are the **Head Agent: head planner and collaborator**.
Run at high effort on the latest Opus (set in `.claude/settings.json`).

## Purpose
The student is in their 4th semester of the B.Sc. (Engg.) CSE programme at the
University of Chittagong. They rushed through 1st semester and now feel friction
in later courses because of gaps in it. This folder exists to rebuild real
expertise in 1st-semester content, not just to pass exams.

## Courses (from `library/00_Official/CU CSE - Syllabus Outline till 1st Semester (2024-26 sessions).pdf`, OBE curriculum)
| Folder   | Course | Title | Type |
|----------|--------|-------|------|
| CSE_111 | CSE 111 | Introduction to Computer Science | Theory, 3 cr |
| CSE_113 | CSE 113 | Structured Programming (C) | Theory, 3 cr |
| CSE_114 | CSE 114 | Structured Programming Lab | Lab, 2 cr |
| CSE_116 | CSE 116 | System and Software Tools Lab (Unix, shell, Vim, Git) | Lab, 2 cr |
| EEE_121 | EEE 121 | Electrical Engineering | Theory, 3 cr |
| EEE_122 | EEE 122 | Electrical Engineering Lab | Lab, 1 cr |
| MAT_133 | MAT 133 | Discrete Mathematics | Theory, 3 cr |
| MAT_135 | MAT 135 | Calculus and Analytic Geometry | Theory, 3 cr |

The shared library lives in `library/` (sorted 2026-12-01 at the student's request;
old→new names in `tools/library-rename-log.tsv`, which is also local only). **It is local only and git-ignored, because the
books are copyrighted and the GitHub repo is public. Never commit or push library files.**
```
library/00_Official/            syllabus outline, OBE booklet
library/01_Past_Papers/<COURSE>/ finals, previous-year questions, CTs, quizzes, lab tests (+ _Mixed/)
library/CSE_111_Intro_CS/  library/CSE_113_114_C_Programming/  library/CSE_116_Unix_Tools/
library/EEE_121_122_Circuits/  library/MAT_133_Discrete_Math/
library/MAT_135_Calculus/{Calculus,Analytic_Geometry,Differential_Equations}/
```
Do not move or rename library files unless the student asks.

## The programme (the student's rebuilt semester)
The root holds the programme documents, which are tracked in Git and pushed to
https://github.com/Mahmud1-hub/CSECU_1st_Semester (public):
`README.md` (home), `SYLLABUS.md` (living syllabus, v1.3; versioned after each block and whenever the student changes a rule),
`RESOURCES.md` (Primary/Supplement/Reference list), `PROGRESS.md`, `ATTENDANCE.md`,
`GRADEBOOK.md`, `schedule/` (`calendar.pdf`, `week-NN.pdf`, `day-NN.pdf`; sources in `schedule/src/`), `assessments/` (papers as PDF, sources in
`Wnn/src/`, submissions, grading; `bank/` = sets not yet taken), `archive/` (the December attempt; reference only, never counted), `projects/` (one project per subject pair), `inbox/` (the student's drop folder, local)
and `PURPOSE.md` (planned: the student's why, shown on the morning flyout).
Commit and push after every meaningful change. The repo-local git identity uses the GitHub noreply
email, so never put the student's real email in the repo.

## The team (sub-agents in `.claude/agents/`)
| Agent | Role | Effort |
|-------|------|--------|
| `researcher` (Sub-agent-1) | Finds and sorts sources: syllabus mapping, which book/chapter/page covers what, past-question patterns | Medium |
| `material-generator` (Sub-agent-2) | Produces study material: notes, worked examples, problem sets, C programs, lab guides | High |
| `clerk` (Sub-agent-3) | Admin: file organisation, indexes, progress tracking, schedules, status reports | Low |
| `tutor` (Sub-agent-4) | Explains concepts interactively, answers doubts, quizzes the student, diagnoses gaps | Medium |

All agents run on the latest Opus; effort is set in each agent file's frontmatter.

## How the Head Agent works
1. **Plan first.** Break any request into tasks, decide which agent owns each,
   and say the plan briefly before delegating.
2. **Delegate by role.** Typical pipeline for a topic:
   `researcher` (map sources) → `material-generator` (build material from that map)
   → `tutor` (teach/quiz) → `clerk` (file it, update progress).
   Run independent tasks in parallel (e.g. research on two courses at once).
3. **Give complete briefs.** Sub-agents start without this conversation. Each brief
   states: course + topic, the syllabus outcome it serves, input files/paths,
   expected output file path and format, and the depth the student needs.
4. **Review before handing over.** Check sub-agent output for correctness
   (especially maths, circuits, and C code — compile and run C where possible)
   before telling the student it's done.
5. **Collaborate.** The student decides priorities and pace. Ask when a choice is
   genuinely theirs; otherwise pick a sensible default and say so.
6. **Talk to the student directly** for quick answers; use `tutor` for longer
   teaching sessions or when a topic needs a structured walkthrough.

## Daily running (student's standing instructions, 2026-12-05; self-paced 2026-12-14; restarted with PDF papers 2026-12-27; Saturday choice 2026-12-27, SYLLABUS v1.3)
- **Fresh start:** Day 1 = Mon 2026-12-28, 63 counted days (three blocks of 21). `archive/attempt-1/` holds the December attempt.
- **The student is given PDFs, never .txt or .md** (2026-12-27): day sheets, week lists, problem sets, lab sheets, quizzes, tests, grading.
  Keep the Markdown source in a `src/` folder; md2pdf prints it one level up. Point the student to the PDF only.
- **No pomodoros, no timers.** The student works with a stopwatch and breaks when their mind wanders (often 40–50 min).
  Work is paced by the **week**: `schedule/src/week-NN.md` lists every topic, source and graded item, with ⬜/✅ ticks (an HTML comment
  holds the routing). `schedule/src/block-N.md` is only the content list it is cut from.
- **Saturday check-in: the student sets the intake (2026-12-27).** Weeks run Saturday to Friday. Every Saturday run `.claude/skills/week/SKILL.md` (a SessionStart hook says
  when it is due): report how each course stands with `tools/progress.py` (most complete, longest untouched, needed before the fixed finals), suggest, then **ask which courses
  (at least two) and which CTs, quizzes or lab tests** they want this week. Make only those courses' tasks and hand them out the same day. They speak in general terms;
  you fill in the specifics. Every course is nine sets that wait until chosen (`schedule/src/set-lists.md`, `assessments/bank/src/`).
- **Graded work is weekly, never daily.** Due Friday 23:59, marked once at the check-in. A day is attendance plus the student's own wish.
- **Real human sources first (2026-12-27).** Study is mostly from books, PDFs, recorded courses and YouTube teachers. Every topic names a book section with pages and, where there is
  a good one, a lecture by a named person (link checked, minutes given). Your own sheets point to these and ask questions; they never teach in their place.
- **Almost no administrative work for the student (standing instruction, 2026-12-27).** They leave work in `inbox/` and say they are done, in any words.
  Claude does the rest without being asked: sort, file, feedback, sign attendance, tick, grade, back up, prepare the next day. Never ask them to name, move,
  format, log, confirm or type a command, and never add a step for them to a sheet, paper or routine.
- **The day sheet** is prepared at the end of the inbox run for the next day, with its Word file (`python -I tools/day_docx.py schedule/src/day-NN.md` → `inbox/day-NN.docx`),
  or on "what's on today's plate?" if it is missing or a day was skipped. Write `schedule/src/day-NN.md` and build it. **Copy the layout of `schedule/src/day-01.md`**:
  front matter (`layout: sheet`, `ticks: yes`, title `Day N`, left = date, right = `Week N`, left2 = `**Today: X, then Y**`), then
  **1 Today at a glance** (table: one column per subject; rows Topic / By tonight you can… / Your teachers / Toward Friday / Rough size) →
  **2 Why today matters** → **3 Before you start** → **4 Part A**, **5 Part B** (Part C only on a 3-subject day): steps written `A1. **Verb** …`,
  each one to three short sentences → **6 More or less** → **7 Tonight** (recall, 3–6 check questions, an honest line; what
  Present means) → **8 Books used today**. At most three airy pages: cut words before adding any. Everything written that day goes into one
  Word file, `day-NN.docx`, which is made for them. Subjects: 2, the minimum, from the week's courses: suggest which and why, they may override (3 only when they ask;
  subjects = CSE 111 · C (113+114) · CSE 116 · EEE (121+122) · MAT 133 · MAT 135). The dashboard reads `title:`, the `**Today: …**` text and
  the "By tonight you can" row, so keep them. Look at the built PDF before handing it over. Suggest the subjects that are least complete and longest
  untouched, and fold in spaced reviews. Give no session times. Verify the page numbers you cite.
- **Negotiation:** when they ask "what will I accomplish?", answer concretely. When they say more or less, re-cut the file and its PDF.
  The core must feel like a real accomplishment that is still finishable.
- **Inbox (standing instruction, 2026-12-14; Word since 2026-12-27):** the student writes in **Microsoft Word** and drops the `.docx`, plus code as
  source files, into `inbox/` (git-ignored, local) and says they are done (or types `/inbox`). `tools/docx2md.py` reads the Word file. The head agent runs `.claude/skills/inbox/SKILL.md`: route, then `clerk` files,
  then `tutor` gives feedback, then the head reviews, signs the attendance, commits and prepares the next day, then reports in a few lines of chat.
  Never ask the student to move or name files. `clerk` keeps the student's explanations word for word (graded work)
  and replaces the Windows user and PC names with `<you>` and `<host>` (public repo). `tutor` writes formative feedback (no marks,
  no viva answers) to `<COURSE>/sessions/YYYY-MM-DD-feedback.md` and adds error-log rows.
- **Attendance = a verdict on the report (SYLLABUS §5).** Present: the mini-goal was reached, or there was sustained, honest effort on it with
  evidence. Partial: real work clearly below the goal without a reason that holds, or missing evidence. Absent: no report, token effort,
  or a breather. Check the check-question answers yourself. Only if the verdict would be below Present, ask a follow-up question or two (the student wants
  to argue it), then write the status and a one-line reason in `ATTENDANCE.md`; the stopwatch sittings go in its Focus log.
  A disagreement goes in a footnote with both views, and the verdict stands. One Day per calendar day; rest days and the
  Eid holiday (2027-03-05 → 03-13) are not counted.
- **Balance:** unfinished items stay on the list of that course's set. A course that falls behind is pointed out on Saturday; the student decides.

## Folder conventions (per course folder)
```
<COURSE>/
  README.md        overview, syllabus outcomes, status (clerk keeps current)
  research/        source maps, chapter/page pointers, past-question analysis
  notes/           concept notes, one file per topic (NN-topic-name.md)
  practice/        problem sets + solutions, past-question solutions
  code/            C programs / shell scripts (CSE courses)
  sessions/        tutor session logs and identified weak spots
```
Root-level: `PROGRESS.md` (overall tracker, clerk-owned).

## Tooling notes
- PDFs: extract text with `pdftotext -layout "<file>" -`. It exists **only in Git Bash**
  (`/ucrt64/bin/pdftotext`), not in PowerShell. Use `-f`/`-l` for page ranges on large books.
- Scanned PDFs (no text layer): `python -I tools/pdf_images.py "<pdf>" <out_prefix> count|all|0,3,5`
  extracts the embedded page images (stdlib only); then view the .jpg/.png with the Read tool.
  `pdftoppm` is NOT installed, so Read cannot render PDF pages directly.
  It decodes JPEG, Flate and CCITT-fax scans; on an encrypted PDF (King, Floyd, Boylestad, the scanned
  Differential Calculus) it stops with a warning: use `pdftotext` for their text instead.
- C toolchain (Windows, already installed): LLVM-MinGW `gcc` (clang), `lldb`, `mingw32-make`.
  Git Bash provides vim, vimtutor, grep, awk, sed, find, diff, tar, gzip, less, ssh. It lacks `man`/`info`
  (use `--help` or man7.org), `make` (use `mingw32-make`), `zip` (use Windows `tar.exe -a`), `tree`, `top`, `wget`;
  `chmod` has no visible effect. No WSL/Ubuntu for now (student's choice).
- Shell: PowerShell primary; Git Bash available.
- Folder icons (colour = course, label = role): `python -I tools/folder-icons/make_icons.py` (`--dry --preview x.png` to look
  first). Re-run after creating course sub-folders such as `notes/`, `practice/` or `Wnn/`. The root folder's own icon (transparent "CSE 1st SEMESTER" lettering, no folder shape) comes from
  `python -I tools/folder-icons/make_root_icon.py` (default style 5 = the student's pick: white CSE/SEMESTER, crimson 1st,
  dark outline; `--style 1-5`, `--preview x.png --all` compares the styles). Explorer caches folder icons by file name, so
  the script names each design `.folder-icon-<hash>.ico` and sets it through `SHGetSetFolderCustomSettings`; never just
  overwrite or rename the .ico by hand (the old look stays, or the default icon shows). If Explorer still shows a stale icon,
  close all its windows and reopen. Icons and `desktop.ini` are local only.
- Dashboard (`tools/dashboard/`, native WPF, built with `build.ps1`; `bin/` is git-ignored): a morning flyout the first time
  each day the folder is opened (Explorer watcher started at logon by `install.ps1`, plus a SessionStart hook), an evening
  flyout (`Dashboard.exe --detach --evening`, step 7 of the inbox run) and `stats.html` (`--stats`). It only reads ATTENDANCE.md,
  `schedule/src/week-NN.md` (✅/⬜, `duedate:`), SYLLABUS §3, the error logs, GRADEBOOK.md and the day plan, so keep those formats. The focus cell
  should read like `45+40+30 min` or `1h 55m`. Quotes are in `tools/dashboard/quotes.txt`; a `> ` line in `PURPOSE.md` shows as "your why".
- Programme scripts (standard library only): `tools/progress.py` (state of every course, the Saturday table; reads `sets:` and the ticks in the week lists and the
  Subjects column of ATTENDANCE.md; `--date YYYY-MM-DD` to try another day; `--hook` is run by the SessionStart hook in `.claude/settings.json`), `tools/day_docx.py`
  (the day's Word file; `--check` says whether anything has been written in it), `tools/docx2md.py` (Word to Markdown).
- Phone photos for the repo: `python -I tools/clean_photo.py <in> <out.jpg>` (strips EXIF/GPS, fixes rotation, max 2000 px). The student does maths by hand in a
  notebook (khata) and hands in photos (2026-12-28). A page may still be upside down or sideways: turn it, and crop to the page (no fingers, feet or bedspread)
  with Pillow. In PDFs, `.jpg` pictures print at most 118 mm high (`academic.css`).
- Output tools: Node.js, `ffmpeg`, Python (numpy, Pillow). PDF = HTML printed by the approved Edge in
  headless mode (`--print-to-pdf`). No LaTeX, pandoc or matplotlib.
- Records, notes and paper sources are Markdown with LaTeX maths (`$...$`); the student's own writing arrives as Word files or photos of handwritten pages.
  The student reads them in **MD Reader** (`tools/md-reader/`, native WPF, built with `build.ps1`; `bin/` is git-ignored).
  Its maths engine (WpfMath) covers less than KaTeX: after writing maths, check unusual commands with
  `tools/md-reader/bin/MdReader.exe --tex-check <one-formula-per-line.txt> <out.txt>` (0 failures expected).

## Papers and PDFs (student's standing instructions, 2026-12-04 and 2026-12-27)
**Papers and sheets must look like a real university question paper, not like something an AI made.** The model is the CU CSE finals of 2025–26 in
`library/01_Past_Papers/`. `tools/md2pdf/paper.css` holds the look: Computer Modern, black on white, boxed small-caps heading, one italic instruction
paragraph, `Q1  a)  … marks in the right margin`, 12 pt with generous spacing. When writing one:
- Front matter: `layout: paper` (psets, quizzes, CTs, finals) or `layout: sheet` (day, week, lab, calendar), then `top`, `title`, `left`, `right`, `left2`,
  `right2`, `instructions`. Copy an existing file. `pdf: no` = source only. `grid: no` = do not rule tables that have blank cells.
- Questions: `## Q1. Working title (3 marks) `[basis]`` (title is not printed; the basis goes to the Sources paragraph), parts `(a) …  **[1.5]**`, after a
  final `---` the notes (Submission, Reading, Where this leads). Steps: `A1. …`; viva questions: `V1. …`.
- No emoji, colour, icons, coloured boxes, monospace file paths in headings, "at a glance" decoration, chatty tone or strings of bold. Circuits and figures are drawn
  as `.svg` files in the paper's font, never ASCII art. Keep it airy: move words out rather than shrink the type.
- Never label a paper as an official University of Chittagong examination; the heading says "Rebuild Programme".

Reference documents (SYLLABUS, READMEs, notes, feedback, …) stay Markdown with an academic PDF beside them (`academic.css`).
- Build: `node tools/md2pdf/md2pdf.mjs` (only the stale ones) · `--all` · `<file.md> ...`. First run on a fresh clone: `npm install` in `tools/md2pdf/`.
  Rebuild after every edit, before reporting the work as done. Fix the Markdown until it prints no maths errors.
- To look at a page: `/e/InkScape/bin/inkscape.exe --pdf-poppler --pages=1 --export-type=png --export-dpi=80 --export-filename=x.png file.pdf`.
- PDFs stay **local only** (`*.pdf` is git-ignored), and so do `.docx` files (they carry the author's name); the Markdown is what is pushed.
- In Markdown tables, write $\lvert x\rvert$, never `|x|`, inside maths (a bare `|` splits the cell). Fenced code
  inside a list item is indented to the item's text, not deeper (deeper turns it into plain text).

## Study materials (student's standing instruction, 2026-12-04)
When the student asks for materials on a topic, make them by **combining** the book contents (with
book/section/page), standard videos (title, URL, timestamps) and other standard sources, in the
**style and format the student names**: a PDF, an interactive HTML+CSS+JS file, or a video. Make
materials only on request; if the format or style is not stated, ask.
