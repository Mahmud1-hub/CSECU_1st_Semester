---
layout: sheet
ticks: yes
top: First Semester B.Sc. Engineering, Rebuild Programme
title: Day 1
left: Monday, 28 December 2026
right: Week 1
left2: **Today: C, then MAT 135**
right2: About three hours
instructions: Do the steps in order and tick each box. Work with a stopwatch, and take a break when your mind wanders. Numbers in brackets are page numbers of the PDF file.
---

## 1. Today at a glance

| | Part A · C (CSE 113 and 114) | Part B · MAT 135 |
|---|---|---|
| Topic | The compile cycle | Functions and their inverses |
| By tonight you can… | write, compile and repair a C program from its error messages | find the domain, range and inverse of a function |
| Graded work | Lab Sheet 1, A1 and A2 | Problem Set 1, Q1 |
| Rough size | 1.5 hours | 1.5 hours |

## 2. Why today matters

Every later course is written, compiled and debugged, and reading an error message calmly is the skill that saves the most hours.

Inverses are the way into calculus: $\ln x$ is the inverse of $e^x$, and $\sin^{-1}x$ exists only because the domain of $\sin x$ is restricted. The 2025 final opened with this topic.

## 3. Before you start

- [ ] Put the phone away and start the stopwatch.
- [ ] Open one Word file, `day-01.docx`, for everything you write today. Save it in the `inbox` folder.
- [ ] From memory, in two lines each: what does a compiler do, and what is a function in mathematics?

## 4. Part A. C

A1. **Read** King, chapter 1 quickly (30–37), then sections 2.1 to 2.3 with care (38–46).

A2. **Write `hello.c`** without looking at the book. It must print exactly `hello, world`. Open Git Bash and run:

```bash
cd /e/1st_Semester/inbox
gcc -Wall -Wextra -std=c17 -g -o hello hello.c && ./hello
```

A3. **Try** King, Exercises 1 and 2 (62). Predict the output of Exercise 2 on paper before you run it.

A4. **Break `hello.c` in five ways**, as step A2 of Lab Sheet 1 asks (`assessments/W01/lab-c.pdf`). For each one, copy the first message into Word and explain it in one line. Repair the program each time.

A5. **Answer** viva questions V1 and V2 of Lab Sheet 1 in Word, in your own words.

## 5. Part B. MAT 135

B1. **Read** Strang, section 1.4 (86–99): one-to-one functions, finding an inverse, restricting a domain. If domain and range feel rusty, look first at section 1.1 (from 16). Cover each worked example and try it yourself.

B2. **Solve** Strang 1.4, Exercises 189, 191, 193, 201, 203 and 213 (100–102). Then check them in the Answer Key at the back of the book (from 783).

B3. **Write** Question 1 of Problem Set 1 (`assessments/W01/pset-mat135.pdf`). Note how long it took and any hint you used.

## 6. More or less

| | C | MAT 135 |
|---|---|---|
| To do more | King, Project 1 (63) | Exercises 199, 205 and 211 |
| If the day is short | Leave A5 for Wednesday | Four exercises; leave B3 for Thursday |

## 7. Tonight

Close the books, and add these to `day-01.docx`.

- [ ] Your stopwatch log, for example: C 45 + 35, MAT 40 + 25.
- [ ] Four to six lines from memory on what you learned today.
- [ ] Answers to the check questions below, written before you look anything up.
- [ ] One honest line on anything that slipped.

**C.** (i) A missing `}` is often reported on a later line than the mistake. Why? (ii) What does `return 0;` tell the operating system? (iii) What does `\n` do?

**MAT 135.** (i) What is the domain of $\dfrac{\sqrt{4 - x^2}}{x - 1}$? (ii) Find the inverse of $f(x) = \dfrac{2x + 1}{x - 3}$. (iii) Why has $f(x) = x^2$ no inverse on all real numbers, and what is the usual remedy?

Leave `day-01.docx` and `hello.c` in the `inbox` folder, with photographs of any handwritten work pasted into the Word file. Then type `/inbox`. The day counts as **present** if both parts are done, or honestly attempted with the work to show for it.

## 8. Books used today

- King, *C Programming: A Modern Approach*, 2nd edition.<br>`library/CSE_113_114_C_Programming`
- Strang and Herman, *Calculus*, volume 1.<br>`library/MAT_135_Calculus/Calculus`
