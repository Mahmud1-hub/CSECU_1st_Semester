# CSE CU — 1st Semester, Rebuilt

A self-run, re-engineered version of the University of Chittagong B.Sc. (Engg.) CSE
1st semester (OBE curriculum, 2024–26 sessions): eight courses relearned properly, with
MIT/Harvard-style pacing and assessment, over 63 counted study days, run as self-paced weeks from Saturday to Friday.

**Day 1: Mon 2026-12-28 · Finals: Sun 2027-03-14 → Thu 2027-03-18 · Results: Fri 2027-03-19**

## Start here
| I want to… | Open |
|---|---|
| See today's plan | [`schedule/`](schedule/): `day-NN.pdf`, `week-NN.pdf` and `calendar.pdf` |
| Hand in work | leave it in [`inbox/`](inbox/) (Word, code, or photos of handwritten pages) and tell Claude you are done |
| Read the feedback on my work | `<COURSE>/sessions/YYYY-MM-DD-feedback.pdf` |
| Understand the rules, weights and calendar | [`SYLLABUS.md`](SYLLABUS.md) |
| Know which book or video to use | [`RESOURCES.md`](RESOURCES.md) |
| See where I stand | [`PROGRESS.md`](PROGRESS.md) · [`GRADEBOOK.md`](GRADEBOOK.md) · [`ATTENDANCE.md`](ATTENDANCE.md) |
| See my stats and streak | `stats.html` (local), or the **Detailed stats** button on the morning/evening flyout ([`tools/dashboard/`](tools/dashboard/)) |
| Do this week's problem sets and lab sheets | [`assessments/`](assessments/): `Wnn/*.pdf` |
| Work on a project | [`projects/`](projects/) |
| Read these files comfortably (maths, tables, search) | [`tools/md-reader/`](tools/md-reader/): a light native Markdown reader |
| Print or read any file as a typeset PDF | every `.md` has a `.pdf` (local only), made by [`tools/md2pdf/`](tools/md2pdf/). Files in a `src/` folder print one level up |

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

## Weekly routine
Every **Saturday** Claude shows how each course stands and asks which courses (at least two) and tests to take. Their tasks are made and
handed out that day; graded work is due on **Friday** at 23:59. A single day counts for attendance only.

## Daily routine
1. **Morning:** open `schedule/day-NN.pdf` (a goal for the day, 2 subjects, content, sources and strategy) and the ready
   Word file in [`inbox/`](inbox/). Ask for more or less if it does not fit the day.
2. **Work** with a stopwatch; take a break when your mind wanders.
3. **Evening:** leave your work in [`inbox/`](inbox/) and tell Claude you are done. Claude files it, signs the attendance,
   gives feedback, backs up and prepares the next day.

## How this is run
A head agent (Claude) plans and reviews. Four sub-agents do the work: a researcher maps
sources, a material generator writes notes and problem sets, a tutor teaches and grades, and a
clerk keeps the records. The student decides priorities and pace.

Books and past papers stay on the local machine only (`library/`, git-ignored). This repo holds
the programme itself: syllabus, schedules, notes, code, logs and graded work.
