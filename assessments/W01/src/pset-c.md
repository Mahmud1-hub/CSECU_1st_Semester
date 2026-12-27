---
layout: paper
top: First Semester B.Sc. Engineering, Rebuild Programme
title: CSE 113 (Structured Programming)
left: Problem Set 1
right: Marks: 20
left2: Due: Sunday, 3 January 2027
right2: Time: about 75 minutes
instructions: Answer all seven questions. Open book; the compiler is allowed. In Q2 to Q5 write your prediction by hand first, then run the code and explain any difference. Use no `if`, loop, cast or `?:` anywhere in this set. Figures in the right-hand margin indicate full marks.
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

## Submission
Write your answers in one Word file named `pset-c.docx`, and put `change.c` and `idcode.c` beside it. Begin it with three lines: *I worked on this myself, within the stated rules. Hints used: … Time taken: …* Drop everything in the `inbox` folder and type `/inbox`.
All outputs are for this PC: 64-bit Windows, where `int` is 4 bytes and `double` is 8. Compile with `gcc -Wall -Wextra -std=c17 -o name name.c`; warnings lose marks.

## Reading
King 2e: chapter 2 for Q1; chapter 3 for Q3; 4.1 and 4.2 for Q2, Q4, Q6 and Q7; 7.1 to 7.3 and 7.6 for types and `sizeof`.

## Where this leads
The operators `/` and `%` drive digit problems, base conversion and hashing; integer and floating-point behaviour matters in every numerical course.
