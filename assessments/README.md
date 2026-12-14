# Assessments

Rules, weights and the question-design policy are in [`SYLLABUS.md` §4](../SYLLABUS.md#4-evaluation-system).
This folder holds every paper, submission and grading report.

## Layout
```
assessments/
  W01/ … W09/            one folder per programme week
    README.md            the week's files, due dates, submission paths
    pset-<pair>.md       theory problem sets: cse111, c, eee, mat133, mat135 (released at the start of the week)
    lab-<pair>.md        lab tasks: c (CSE 114), cse116, eee (EEE 122)
    quiz-<pair>.md       weekly quiz papers (on demand within the week, once that subject's content is done)
    submissions/         your answers: typed .md, photos (.jpg), or code
    grading.md           scores, feedback, worked solutions (written at grading, after you submit)
  diagnostic/            optional pre-test, any time before CT 1 (ungraded)
  CT1/  midterm/  CT2/   theory papers, submissions, grading
  LT1/  LT2/             lab tests
  finals/                theory finals and lab finals (finals week)
```
Subject-pair tags used in filenames: `c` (CSE 113/114), `cse111`, `cse116`, `eee` (EEE 121/122), `mat133`, `mat135`.

## Calendar (Block 1)
Syllabus v1.1 (2026-12-14). Dec 9–13 is not counted. Quizzes, CTs and lab tests are taken **on demand within the week**,
at the latest by the week's due date (last day, 23:59).

| Week | Days | Dates | Assessment |
|---|---|---|---|
| — | any time before CT 1 | — | Diagnostic pre-test (optional, ungraded) |
| W01 | 1–4, 5–11 | Sat 2026-12-05 → Tue 12-08, Mon 12-14 → Sun 12-20 | W01 psets + labs released Day 1 · Week 1 quizzes on demand · all due **Sun 2026-12-20, 23:59** |
| W02 | 12–18 | Mon 2026-12-21 → Sun 2026-12-27 | W02 psets released Mon 12-21 (or when W01 is graded) · Week 2 quizzes · due Sun 2026-12-27, 23:59 |
| W03 | 19–25 | Mon 2026-12-28 → Sun 2027-01-03 | **CT 1 + Lab Test 1** on demand, by Sun 01-03 (last two days recommended) · W03 psets due Sun 2027-01-03, 23:59 |
| Rest | — | Mon 2027-01-04 → Tue 01-05 | not counted |

## How to take a timed paper
1. When you are ready (within the week), say **"release Week N quiz"** (or "release CT 1 MAT 135", etc.). The paper is written then.
2. Time it with your stopwatch. Closed book, no calculator unless the paper says so.
3. Submit typed answers in `submissions/`, or photos of handwritten work, then say **"grade it"**.
4. Grading goes in `grading.md` and `GRADEBOOK.md`; weak spots go in `PROGRESS.md`.

## Submission header (paste at the top of every submission)
```
I worked on this myself, within the stated rules.
Hints used: none | Q3 (asked for a hint on …)
Time taken: …
```
