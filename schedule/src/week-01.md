---
layout: sheet
duedate: 2027-01-01
sets: C 1, MAT 135 1, MAT 133 1, CSE 111 1
top: First Semester B.Sc. Engineering, Rebuild Programme
title: Week 1
left: Monday 28 December to Friday 1 January
right: Days 1 to 5
instructions: Four courses, two a day, about 14 hours in all. Do as much each day as you wish; hand in the graded items by Friday at 23:59. Numbers in brackets are page numbers of the PDF file.
---

<!-- Routing for /inbox (not printed): C code -> CSE_113/code/W01/ ; exercises -> <COURSE>/practice/W01-<unit>.md ;
notes -> <COURSE>/notes/NN-topic.md ; lab-c, lab-cse116 -> CSE_113/code/W01/, CSE_116/code/W01/ ; lab-eee -> EEE_122/labs/ ;
problem sets, cover copies of labs, quizzes -> assessments/W01/submissions/<name>.docx + .md
Dashboard reads: duedate above, the "| ⬜ |" / "| ✅ |" rows, and headings that start with the subject name. -->

## Suggested order

| Day | Subjects |
|---|---|
| 1, Monday | C and MAT 135 |
| 2, Tuesday | MAT 133 and CSE 111 |
| 3, Wednesday | C and MAT 135 |
| 4, Thursday | MAT 133 and CSE 111 |
| 5, Friday | C and MAT 135; hand in the week |

Any two courses on any day will do. Items marked * may move to a later week; nothing graded depends on them.

## Lectures for the week

Watch a lecture before or after its reading, and pause to try things yourself.

| | Lecture | Teacher |
|---|---|---|
| C | [CS50x, Lecture 1: C](https://www.youtube.com/watch?v=SlqjA04_dpk) (2 h 30 min, in parts) | David Malan, Harvard |
| MAT 135 | [Lecture 3: Inverse Functions](https://ocw.mit.edu/courses/res-18-006-calculus-revisited-single-variable-calculus-fall-2010/resources/lecture-3-inverse-functions/) (40 min) | Herbert Gross, MIT |
| MAT 135 | [Lecture 4: Derivatives and Limits](https://ocw.mit.edu/courses/res-18-006-calculus-revisited-single-variable-calculus-fall-2010/resources/lecture-4-derivatives-and-limits/); [Lecture 5: A More Rigorous Approach to Limits](https://ocw.mit.edu/courses/res-18-006-calculus-revisited-single-variable-calculus-fall-2010/resources/lecture-5-a-more-rigorous-approach-to-limits/) | Herbert Gross, MIT |
| MAT 133 | [Discrete Math I (Rosen)](https://www.youtube.com/playlist?list=PLl-gb0E4MII28GykmtuBXNUNoej-vY5Rz), the videos for 1.1, 1.3 and 1.4 | SawFin Mathematics |
| CSE 111 | [CS50x, Lecture 0](https://www.youtube.com/watch?v=UuIEbpQms8o), from 0:16 to 1:09: binary, text, images, algorithms | David Malan, Harvard |

## C (CSE 113 and 114)

| | Unit | Work | Source |
|---|---|---|---|
| ⬜ | C-1.1 | `hello.c`; King Ex 1 and 2 | King 1 and 2.1–2.3 (30–46); Ex (62) |
| ⬜ | C-1.1 | Break it five ways and read the errors | Lab Sheet 1, Task 1 |
| ⬜ | C-1.2 | Variables, `scanf`, `#define`; King Ex 4–10 | King 2.4–2.8 (46–57); Ex (62–63) |
| ⬜ | C-1.2 | Types and `sizeof`: `sizes.c` | King 7.1–7.3 (154–171), 7.6 (180) |
| ⬜ | C-1.3 | `printf`; King Ex 1 and 3 | King 3.1 (66–75); Ex (78) |
| ⬜ | C-1.3 | `scanf`: `receipt.c` | King 3.2 (76–81) |
| ⬜ | C-1.4 | Integer arithmetic: `digits.c` | King 4.1–4.2 (82–92) |
| ⬜ | graded | Lab Sheet 1, viva V1–V12 | `lab-c.pdf` |
| ⬜ | graded | Problem Set 1 | `pset-c.pdf` |

## MAT 135 (Calculus)

| | Unit | Work | Source |
|---|---|---|---|
| ✅ | M-1.0 | Functions, domain, range, inverses; six problems | Strang 1.1 (16), 1.4 (86–103) |
| ⬜ | M-1.0 | Limit laws; six of Ex 98–130 | Strang 2.3 (168–186) |
| ⬜ | M-1.0 | Derivative rules; four each from 3.3 and 3.6 | Strang 3.3 (255–273), 3.6 (295–306), 3.8 (317–326) |
| ⬜ | M-1.2 | Epsilon and delta; one-sided limits | Strang 2.4 (187–201); Thomas 2.3–2.4 (91–106) |
| ⬜ | M-1.2 | Continuity, differentiability; eight problems | Thomas 2.5 (107–117), 3.2 (142–149) |
| ⬜ | M-1.4 | Velocity and acceleration; four problems* | Thomas 3.4 (160–169) |
| ⬜ | graded | Problem Set 1 | `pset-mat135.pdf` |

## MAT 133 (Discrete Mathematics)

| | Unit | Work | Source |
|---|---|---|---|
| ⬜ | D-1.1 | Propositions, truth tables, converse and contrapositive | Rosen 1.1 (24–36) |
| ⬜ | D-1.1 | Ex 2, 4, 12, 14, 20, 26, 30, 32, 34 | Rosen (36–39); answers (4–8) |
| ⬜ | D-1.2 | Equivalence, laws of logic, satisfiability | Rosen 1.3 (49–61) |
| ⬜ | D-1.2 | Ex 6, 8, 10, 12, 14, 18, 22, 24, 26, 66* | Rosen (61–62); answers (13–18) |
| ⬜ | D-1.3 | Predicates and single quantifiers | Rosen 1.4 (63–70) |
| ⬜ | graded | Problem Set 1 | `pset-mat133.pdf` |

## CSE 111 (Introduction to Computer Science)

| | Unit | Work | Source |
|---|---|---|---|
| ⬜ | I-1.1, I-1.2 | Data, information, code; abstraction; generations | Franchitti 1.1 (20–29); Forouzan 1.4 (29–31); Kernighan 3.4 (65–67) |
| ⬜ | I-1.3 | Computational thinking; flowchart and pseudocode for a prime test | Franchitti 2.1 (50–62); Forouzan 8.3 (236–240) |
| ⬜ | I-1.4 | Number systems; ten of P2-1 to P2-27 | Forouzan 2.2 (38–54); problems (58–62) |
| ⬜ | graded | Problem Set 1 | `pset-cse111.pdf` |

## Closing the week

- ⬜ Four quizzes of 12 to 15 minutes, closed book, each when its course is finished. Ask: "release the C quiz".
- ⬜ Redo the week's mistakes from memory.

On Saturday, 2 January, Claude marks the week, shows how every course stands, and asks which courses you want next.
