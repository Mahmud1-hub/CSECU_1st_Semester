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

## Calendar
Weeks run Saturday to Friday; dates are in `schedule/calendar.pdf`. Each Saturday the student chooses the courses, and only their papers are
made and handed out. Graded work is due on Friday at 23:59 and marked once, at the next Saturday check-in. Quizzes, CTs and lab tests are
taken in the week the student chooses. Papers written but not yet taken wait in `bank/`.

## How to take a timed paper
1. When you are ready, say **"release Week N quiz"** (or "release CT 1 MAT 135", etc.). The paper is written then.
2. Time it with your stopwatch. Closed book, no calculator unless the paper says so.
3. Leave the Word file (or photos of handwritten work) in `inbox/` and tell Claude you are done. It is graded in the same run.
4. Grading goes in `grading.md` and `GRADEBOOK.md`; weak spots go in `PROGRESS.md`.

## Submission header (Claude writes it)
Handing work in states: *I worked on this myself, within the stated rules.* Claude records the hints and the time when they are known.
