---
layout: sheet
ticks: yes
top: First Semester B.Sc. Engineering, Rebuild Programme
title: Day 1
left: Monday, 28 December 2026
right: Week 1
left2: **Today: C, then MAT 135**
right2: About three and a half hours
instructions: Do the steps in order and tick each box. Work with a stopwatch, and take a break when your mind wanders. Numbers in brackets are page numbers of the PDF file.
---

## 1. Today at a glance

| | Part A · C (CSE 113 and 114) | Part B · MAT 135 |
|---|---|---|
| Topic | The compile cycle | Functions and their inverses |
| By tonight you can… | write, compile and repair a C program from its error messages | find the domain, range and inverse of a function |
| Your teachers | David Malan (Harvard); K. N. King | Herbert Gross (MIT); Strang and Herman |
| Toward Friday | Lab Sheet 1, A1 and A2 | Problem Set 1, Q1 |
| Rough size | 1.75 hours | 1.75 hours |

## 2. Why today matters

Every later course is written, compiled and debugged, and reading an error message calmly is the skill that saves the most hours.

Inverses are the way into calculus: $\ln x$ is the inverse of $e^x$, and $\sin^{-1}x$ exists only because the domain of $\sin x$ is restricted. The 2025 final opened with this topic.

## 3. Before you start

- [ ] Put the phone away and start the stopwatch.
- [ ] Open `day-01.docx` in the `inbox` folder. It is ready, with a heading for each step; write everything there.
- [ ] From memory, in two lines each: what does a compiler do, and what is a function in mathematics?

## 4. Part A. C

A1. **Watch** David Malan compile and break his first C program: [CS50x, Lecture 1](https://www.youtube.com/watch?v=SlqjA04_dpk), the first 27 minutes. Then **read** King, sections 2.1 to 2.3 (38–46).

A2. **Write `hello.c`** without looking at the book. It must print exactly `hello, world`. Open Git Bash and run:

```bash
cd /e/1st_Semester/inbox
gcc -Wall -Wextra -std=c17 -g -o hello hello.c && ./hello
```

A3. **Try** King, Exercises 1 and 2 (62). Predict the output of Exercise 2 on paper before you run it.

A4. **Break `hello.c` in five ways**, as step A2 of Lab Sheet 1 asks (`assessments/W01/lab-c.pdf`). For each one, copy the first message into Word and explain it in one line. Repair the program each time.

A5. **Answer** viva questions V1 and V2 of Lab Sheet 1 in Word, in your own words.

## 5. Part B. MAT 135

B1. **Watch** Herbert Gross on [Inverse Functions](https://ocw.mit.edu/courses/res-18-006-calculus-revisited-single-variable-calculus-fall-2010/resources/lecture-3-inverse-functions/), the first 21 minutes. Then **read** Strang, section 1.4 (86–99). Cover each worked example and try it yourself.

B2. **Solve** Strang 1.4, Exercises 189, 191, 193, 201, 203 and 213 (100–102). Then check them in the Answer Key at the back of the book (from 783).

B3. **Write** Question 1 of Problem Set 1 (`assessments/W01/pset-mat135.pdf`).

## 6. More or less

| | C | MAT 135 |
|---|---|---|
| To do more | King, Project 1 (63) | The rest of the lecture; Exercises 199 and 205 |
| If the day is short | Leave A5 for Wednesday | Four exercises; leave B3 for Wednesday |

## 7. Tonight

Close the books, and finish `day-01.docx`.

- [ ] Four to six lines from memory on what you learned today.
- [ ] Answers to the check questions below, written before you look anything up.
- [ ] One honest line on anything that slipped.

**C.** (i) A missing `}` is often reported on a later line than the mistake. Why? (ii) What does `return 0;` tell the operating system? (iii) What does `\n` do?

**MAT 135.** (i) What is the domain of $\dfrac{\sqrt{4 - x^2}}{x - 1}$? (ii) Find the inverse of $f(x) = \dfrac{2x + 1}{x - 3}$. (iii) Why has $f(x) = x^2$ no inverse on all real numbers, and what is the usual remedy?

Save the file and tell Claude you are done, with your stopwatch times if you have them: *“done, C 80, MAT 65”*. Photographs of handwritten work may be pasted into the Word file or left in `inbox`. Claude does the rest. How much you finish is up to you: honest work on both parts makes the day **present**. The graded pieces are due only on Friday.

## 8. Books used today

- King, *C Programming: A Modern Approach*, 2nd edition.<br>`library/CSE_113_114_C_Programming`
- Strang and Herman, *Calculus*, volume 1.<br>`library/MAT_135_Calculus/Calculus`
