# Assessments

Rules, weights and the question-design policy are in [`SYLLABUS.md` §4](../SYLLABUS.md#4-evaluation-system).
This folder holds every paper, submission and grading report.

## Layout
```
assessments/
  W01/ … W09/            one folder per programme week: the papers, as PDF
    pset-<tag>.pdf       problem sets: cse111, c, eee, mat133, mat135 (released at the start of the week)
    lab-<tag>.pdf        lab sheets: c (CSE 114), cse116, eee (EEE 122)
    quiz-<tag>.pdf       weekly quizzes (on demand, once that subject's content is done)
    submissions/         your answers: the Word file, and a Markdown copy of it for grading and backup
    grading.pdf          scores, feedback, worked solutions (after you submit)
    src/                 the Markdown each PDF is made from
  diagnostic/            optional pre-test, any time before CT 1 (ungraded)
  CT1/  midterm/  CT2/   theory papers     LT1/  LT2/  lab tests     finals/  finals week
```

## Calendar (Block 1)
Quizzes, CTs and lab tests are taken **on demand within the week**, at the latest by its last day, 23:59.
The whole programme is in `schedule/calendar.pdf`.

| Week | Days | Dates | Assessment |
|---|---|---|---|
| W01 | 1–7 | Mon 2026-12-28 → Sun 2027-01-03 | W01 psets and labs; Week 1 quizzes |
| W02 | 8–14 | Mon 01-04 → Sun 01-10 | W02 psets and labs; Week 2 quizzes |
| W03 | 15–21 | Mon 01-11 → Sun 01-17 | W03 psets and labs; **CT 1 + Lab Test 1** |
| Rest | — | Mon 01-18 → Tue 01-19 | not counted |

## How to take a timed paper
1. When you are ready (within the week), say **"release Week N quiz"** (or "release CT 1 MAT 135", etc.). The paper is written then.
2. Time it with your stopwatch. Closed book, no calculator unless the paper says so.
3. Leave the Word file (or photos of handwritten work) in `inbox/` and tell Claude you are done. It is graded in the same run.
4. Grading goes in `grading.md` and `GRADEBOOK.md`; weak spots go in `PROGRESS.md`.

## Submission header (Claude writes it)
Handing work in states: *I worked on this myself, within the stated rules.* Claude records the hints and the time when they are known.
