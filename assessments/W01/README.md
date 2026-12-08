# Week 1 (W01) · Days 1–9 · Sat 2026-12-05 → Sun 2026-12-13 (re-cut 2026-12-08)

Rules and weights: [`SYLLABUS.md` §4](../../SYLLABUS.md#4-evaluation-system). Day-by-day plan:
[`schedule/block-1.md`](../../schedule/block-1.md) (Week 1). Everything here is **released on Day 1** and **due on Day 9,
Sun 2026-12-13, 23:59** (re-cut 2026-12-08; was Fri 12-11).

## Files in this folder

| File | Course (gradebook column) | Units | Marks | Work on it | Finish by |
|---|---|---|---|---|---|
| [`pset-cse111.md`](pset-cse111.md) | CSE 111 · Psets | I-1.1 – I-1.4 | 20 | after the CSE 111 slots on Days 1 and 4 | Day 9 |
| [`pset-c.md`](pset-c.md) | CSE 113 · Psets | C-1.1 – C-1.4 (first part) | 20 | after the C slots, Days 1–6 | Day 9 |
| [`pset-eee.md`](pset-eee.md) | EEE 121 · Psets | E-1.1, E-1.2, E-1.3 (series + KVL) | 20 | after the EEE slots on Days 2 and 5 | Day 9 |
| [`pset-mat133.md`](pset-mat133.md) | MAT 133 · Psets | D-1.1, D-1.2, D-1.3 (first part) | 20 | after the MAT 133 slots on Days 1, 3, 4, 6 | Day 9 |
| [`pset-mat135.md`](pset-mat135.md) | MAT 135 · Psets | M-1.0, M-1.2, M-1.4 (first part) | 20 | after the MAT 135 slots on Days 1, 2, 5, 6 | Day 9 |
| [`lab-c.md`](lab-c.md) | CSE 114 · Lab tasks | C-1.1 – C-1.4 paired labs | 20 | C slots Days 1, 3, 5, 6 | **Day 8** (C slot) |
| [`lab-cse116.md`](lab-cse116.md) | CSE 116 · Lab tasks | T-1.5, T-1.8 | 20 | Day 1 P1–P2, Day 6 P4 | **Day 8** (CSE 116 slot) |
| [`lab-eee.md`](lab-eee.md) | EEE 122 · Lab tasks | L-1.1 | 20 | Day 6 P3 | report finished Day 9 |

**Due for everything: Sun 2026-12-13, 23:59.** The lab tasks are meant to be *finished* in their original Day 6 slots (now done on Day 8); the Day 9
submission slots is for completing write-ups and submitting. Late rule: up to 24 h late costs 20%; after that 0, unless a
declared breather moved the deadline (+1 day per breather day, no penalty).

Each problem set is about 60–75 minutes of work: do the questions for a unit in the last 5–10 minutes of that unit's
slot, and finish the rest on Day 9.

## Also on Days 8–9 (not in this folder yet)
Weekly quizzes, 12–15 min each, closed book, **released on demand** (say "release Week 1 quiz C", etc.):
C (counts for CSE 113 **and** CSE 114), CSE 116, MAT 135, MAT 133, EEE (counts for EEE 121 **and** EEE 122), CSE 111.
Quiz papers and your answers go in `assessments/W01/` and `assessments/W01/submissions/` on the day.

## Where to submit

| Item | Your work goes to | Cover note / typed answers |
|---|---|---|
| Problem sets | — | `assessments/W01/submissions/pset-<tag>.md` (or photos `pset-<tag>-p1.jpg`, …) |
| C lab (CSE 114) | `CSE_113/code/W01/` (`hello.c`, `errors.md`, `sizes.c`, `receipt.c`, `digits.c`, `README.md`, `viva.md`) | `assessments/W01/submissions/lab-c.md` |
| Tools lab (CSE 116) | `CSE_116/code/W01/transcript.md`, `CSE_116/code/W01/viva.md` | `assessments/W01/submissions/lab-cse116.md` |
| EEE lab (EEE 122) | `EEE_122/labs/L-1.1-report.md` + `L-1.1-*.png` | `assessments/W01/submissions/lab-eee.md` |

Tags: `cse111`, `c`, `eee`, `mat133`, `mat135`. Every submission starts with the honour-code header:
```
I worked on this myself, within the stated rules.
Hints used: none | Q3 (asked for a hint on …)
Time taken: …
```
When everything is in, commit and push, then say **"grade W01"**.

## How marks reach the gradebook
- Every item is marked out of 20 and recorded in [`GRADEBOOK.md`](../../GRADEBOOK.md) as a percentage
  (score ÷ 20 × 100) in the item log.
- **Problem sets** feed the theory courses' *Psets* column: the average of W01–W09 with the lowest one dropped,
  worth **25%** of CSE 111, CSE 113, EEE 121, MAT 133 and MAT 135.
- **Lab tasks** feed the lab courses' *Lab tasks* column: the average of W01–W09 with the lowest one dropped,
  worth **45%** of CSE 114, CSE 116 and EEE 122. Lab tasks are marked on correctness 9, design 4, style 2 and the
  self-viva write-up 5.
- **Quizzes** feed the *Quizzes* column (10%; 6 quizzes, lowest dropped).
- Grading reports go to `assessments/W01/grading.md`; weak spots go to `PROGRESS.md` and each course's
  `sessions/error-log.md`.

## Question sources
Every question is tagged with its basis, following SYLLABUS §4.5: about 60% University of Chittagong past-paper style,
25% top-university style (MIT 6.042J/MCS, MIT OCW Strang *Calculus*, Harvard CS50, Princeton COS 109/Kernighan, and
one MIT 6.002-style calibration item) and 15% textbook (Rosen, King, Floyd, Thomas, Forouzan). `original` means the CU
item is unchanged; `adapted` means the numbers or context changed but the method and level did not.

**Solutions are not in the repo.** They are written at grading time and released only after you submit.
