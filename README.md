# CSE CU — 1st Semester, Rebuilt

A self-run, re-engineered version of the University of Chittagong B.Sc. (Engg.) CSE
1st semester (OBE curriculum, 2024–26 sessions): eight courses relearned properly, with
MIT/Harvard-style pacing and assessment, over 63 study days in three 21-day blocks.

**Day 1: Sat 2026-12-05 · Finals: Fri 2027-02-12 → Tue 2027-02-16 · Results: Wed 2027-02-17**

## Start here
| I want to… | Open |
|---|---|
| See today's plan | [`schedule/`](schedule/) (the current block's file, find today's date) |
| Hand in work (any rough form) | drop it in [`inbox/`](inbox/), then type `/inbox` |
| Understand the rules, weights and calendar | [`SYLLABUS.md`](SYLLABUS.md) |
| Know which book or video to use | [`RESOURCES.md`](RESOURCES.md) |
| See where I stand | [`PROGRESS.md`](PROGRESS.md) · [`GRADEBOOK.md`](GRADEBOOK.md) · [`ATTENDANCE.md`](ATTENDANCE.md) |
| Do this week's problem set / submit work | [`assessments/`](assessments/) |
| Work on a project | [`projects/`](projects/) |
| Read these files comfortably (maths, tables, search) | [`tools/md-reader/`](tools/md-reader/): a light native Markdown reader |
| Print or read any file as a typeset PDF | every `.md` has a `.pdf` beside it (local only), made by [`tools/md2pdf/`](tools/md2pdf/) |

## Courses
| Course | Title | Credits | Folder |
|---|---|---|---|
| CSE 111 | Introduction to Computer Science | 3 | [`CSE_111/`](CSE_111/) |
| CSE 113 | Structured Programming (C) | 3 | [`CSE_113/`](CSE_113/) |
| CSE 114 | Structured Programming Lab | 2 | [`CSE_114/`](CSE_114/) |
| CSE 116 | System and Software Tools Lab | 2 | [`CSE_116/`](CSE_116/) |
| EEE 121 | Electrical Engineering | 3 | [`EEE_121/`](EEE_121/) |
| EEE 122 | Electrical Engineering Lab | 1 | [`EEE_122/`](EEE_122/) |
| MAT 133 | Discrete Mathematics | 3 | [`MAT_133/`](MAT_133/) |
| MAT 135 | Calculus and Analytic Geometry | 3 | [`MAT_135/`](MAT_135/) |

Each course folder has `README.md`, `research/` (source maps), `notes/`, `practice/`,
`code/` (CSE) and `sessions/` (tutor logs and the error log).

## Daily routine
1. Open today's `schedule/day-NN.txt` and do the pomodoros (25 min work + 5 min break).
2. After each pomodoro (or at the end of the day), drop whatever you made, however rough, into [`inbox/`](inbox/)
   and type **`/inbox`** in Claude Code. Claude files it in the right folder, gets tutor feedback, logs attendance,
   commits and pushes.
3. Open `inbox/REVIEW.md`, check the files it lists, and reply "ok".

## How this is run
A head agent (Claude) plans and reviews. Four sub-agents do the work: a researcher maps
sources, a material generator writes notes and problem sets, a tutor teaches and grades, and a
clerk keeps the records. The student decides priorities and pace.

Books and past papers stay on the local machine only (`library/`, git-ignored). This repo holds
the programme itself: syllabus, schedules, notes, code, logs and graded work.
