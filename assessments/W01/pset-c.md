# W01 Problem Set: C Programming (counts for CSE 113)

| | |
|---|---|
| Programme week | W01 (Days 1–7) |
| Released | Day 1, Sat 2026-12-05 |
| **Due** | **Day 9, Sun 2026-12-13, 23:59** |
| Units | C-1.1 toolchain and compile cycle · C-1.2 identifiers, types, constants, `sizeof` · C-1.3 `printf`/`scanf` · C-1.4 (first part) arithmetic operators, `/` and `%` on integers, simple assignment |
| Marks | 20 (CSE 113 problem-set component, 25% of the course). The lab programs are separate: see `lab-c.md` (CSE 114) |
| Expected time | about 60–75 minutes |

**When to work on it** (from `schedule/block-1.md`): Q1 after Days 1–3 (C-1.1, C-1.2); Q3 after Days 4–5 (C-1.3);
Q2, Q4–Q7 after Day 6 (C-1.4). Finish by Day 9.

**Only Week 1 C is needed.** No question needs `if`, loops, `++`/`--`, logical operators, `?:` or casts. Do not use
them in your programs either: the point is to see how far `/`, `%` and assignment can take you.

## Rules
- **Open book, open notes, compiler allowed.** For the "predict the output" questions (Q2–Q5), **write your prediction
  first, by hand, with a short trace**, then run the code to check. If the run disagrees, keep your original prediction
  in the submission, add the real output, and explain the difference. Honest corrections earn method marks; a prediction
  silently copied from the run does not.
- **Own work.** Do not copy a worked solution (solutions sites, AI-generated code). Hints from Claude are allowed and
  never penalised, but must be declared.
- **Programs (Q6, Q7):** compile with `gcc -Wall -Wextra -std=c17 -o name name.c` in Git Bash. A program that does not
  compile, or compiles with warnings, loses marks. Put the source code **and** the terminal output of the listed test
  runs into your submission.
- **Late work:** up to 24 h late costs 20%; after that 0 (unless a declared breather moved the deadline).
- **Submit** as `assessments/W01/submissions/pset-c.md`. You may also keep the `.c` files in
  `assessments/W01/submissions/pset-c/` (never commit `.exe` files; `.gitignore` already blocks them).

Paste this at the top of your submission:
```
I worked on this myself, within the stated rules.
Hints used: none | Q3 (asked for a hint on …)
Time taken: …
```

**Basis tags.** `original` = the CU question unchanged; `adapted` = values or context changed, same method and level.
Mix in this set: CU style 12 marks (60%), top-university style 5 marks (25%), textbook 3 marks (15%).
All outputs are for our toolchain: LLVM-MinGW `gcc` (clang) on 64-bit Windows, where `int` is 4 bytes and `double` is 8.

---

## Q1. Theory one-liners (5 marks) `[CU 2020 Final Q1(a), Q1(b), Q1(d); CU previous-year paper Q4(b), adapted]`
(a) What is the difference between a **keyword** and an **identifier**? Then say which of these are **legal**
identifiers, and give the reason for each illegal one:
`roll_no`, `2nd_term`, `_total`, `cgpa-final`, `float`, `Float`. **[1.5]**

(b) Briefly describe the four basic data types of C (`char`, `int`, `float`, `double`). How can the range of values of
an integer type be extended or changed? Name the modifiers and give one example declaration. **[1.5]**

(c) What is the difference between `'A'` and `"A"` in C? How many bytes does `"A"` occupy, and why? **[0.5]**

(d) Identify every token in the code below and name its class (keyword, identifier, constant, string literal, operator,
punctuator). How many tokens are there in total? **[1.5]**
```c
float rate = 7.5;
printf("Rate=%.2f\n", rate * 12);
```

## Q2. Integer division and remainder (3 marks) `[King 2e, Ch 4 Exercises 1–6 (C99 rules), adapted]`
(a) Give the value of each expression under C99/C17 rules: **[1.5]**

$\quad$ `17 / 5`, $\quad$ `17 % 5`, $\quad$ `-17 / 5`, $\quad$ `-17 % 5`, $\quad$ `17 / -5`, $\quad$ `17 % -5`

(b) With `int i = 7, j = 4, k = 10;` what does `printf("%d", (i + 10) % k / j);` print? Show the order in which the
operations are done. **[0.5]**

(c) If `i` and `j` are positive integers, does `(-i) / j` always have the same value as `-(i / j)` in C99? Justify in
two or three lines, using the rule for the sign of `/` and `%` and the identity `(a / b) * b + a % b == a`. **[1]**

## Q3. `printf` formatting and `sizeof` (2 marks) `[CU 2020 Final Q2(c), adapted]`
(a) What is the `sizeof` operator, and what type of value does it give? Why is `%zu` the right conversion for it? **[0.5]**

(b) Write the exact output of this program. Use the symbol `␣` (or a dot) to show every space inside the brackets. **[1.5]**
```c
#include <stdio.h>
#define RATE 0.25

int main(void)
{
    int qty = 6, price = 125;
    double total = qty * price * (1 + RATE);

    printf("[%5d][%-5d]\n", qty, price);
    printf("[%8.2f][%.1f]\n", total, total);
    printf("[%e]\n", total);
    printf("%d %d\n", price / qty, price % qty);
    printf("%zu %zu %zu\n", sizeof(char), sizeof qty, sizeof total);
    return 0;
}
```

## Q4. Characters are small integers (2 marks) `[CU previous-year paper Q4(c), adapted]`
Given that the ASCII codes of `'A'` and `'a'` are 65 and 97, write the output of the program and show the value of
`a`, `b`, `c` and `d` after each assignment in a trace table.
```c
#include <stdio.h>

int main(void)
{
    int a, b, c;
    char d;

    a = 7;
    b = 3;
    c = a / b;
    d = 'a' + 2;
    a = a % b;
    b = c * 4 - a;
    d = d - 32;
    printf("%d %d %d %c %d\n", a, b, c, d, d);
    return 0;
}
```
Then explain in one sentence why subtracting 32 has the effect it has.

## Q5. Truncation and imprecision (2 marks) `[Harvard CS50x Week 1 lecture: "truncation" and "floating-point imprecision", adapted]`
```c
#include <stdio.h>

int main(void)
{
    int x = 2, y = 3;
    float z = x / y;
    double w = 1.0 / 3;

    printf("%d %f\n", x / y, z);
    printf("%.20f\n", w);
    return 0;
}
```
(a) Predict the first line of output and explain **why** `z` is not 0.666667 even though `z` is a `float`. Rewrite the
declaration of `z` so that it does hold about 0.666667, **without** using a cast. **[1]**

(b) Run the program. The second line does not show twenty 3s after the point. Explain why, in terms of how a `double`
stores a fraction in binary (link it to CSE 111: $\tfrac13$ in binary). **[1]**

## Q6. Fewest notes and coins (3 marks) `[Harvard CS50x Problem Set 1 "Cash", adapted: taka instead of cents, no loops, no cs50.h]`
Write `change.c`. It reads an amount of money in taka (an integer from 0 to 9999) and prints how many notes or coins of
100, 50, 20, 10, 5, 2 and 1 taka a cashier should give so that the **total number of notes and coins is as small as
possible**, followed by that total. Use only `scanf`, `printf`, `/`, `%`, `+` and assignment: **no `if`, no loops**.

Sample run (your prompt text may differ, the numbers must not):
```
Amount (taka, 0-9999): 387
100:3 50:1 20:1 10:1 5:1 2:1 1:0
Total notes/coins: 8
```
Submit the code and the output for the inputs **387**, **0**, **999** and **4**. Then answer: why does taking the
largest note first give the fewest notes for this set of notes? (One or two sentences; a proof is not required.)

## Q7. Decode a student ID (3 marks) `[CU CSE 114 Lab Final 2022 Set B Q3, adapted]`
At a university, an 8-digit student ID encodes information in its digits:
- the **first two digits** are the batch number;
- the **fourth and fifth digits** together are the department code;
- the **third digit from the right** is the section.

For example, in `22705317` the batch is 22, the department code is 05 and the section is 3.

Write `idcode.c`. It reads an ID as an integer and prints the three fields using only `/` and `%` (no strings, no
arrays, no `if`). The department code must always print as two digits.
```
Student ID (8 digits): 22705317
Batch: 22
Department code: 05
Section: 3
```
Submit the code and the output for **22705317**, **21102409** and **25106280**. Then answer: why can an 8-digit ID
safely be stored in an `int` on our machine? What would go wrong with a 12-digit ID, and which type would you use
instead?

---

### Further reading
- King Ch 2 (PDF 38–57) for Q1; Ch 3 (PDF 66–81) for Q3; Ch 4 §4.1–4.2 (PDF 82–92) for Q2, Q4, Q6, Q7;
  Ch 7 §7.1–7.3 and §7.6 (PDF 154–171, 180) for types, ranges and `sizeof`.
- Balagurusamy Ch 2–4 (PDF 34–123) for more drill in the CU style.
- Where this is used later: `/` and `%` drive digit problems, base conversion and hashing (MAT 133 number theory,
  Data Structures); integer vs floating-point behaviour matters in every numerical course and in Computer Architecture.
