---
layout: sheet
top: First Semester B.Sc. Engineering, Rebuild Programme
title: CSE 114 (Structured Programming Lab)
left: Lab Sheet 1
right: Marks: 20
left2: Due: Sunday, 3 January 2027
right2: Units: C-1.1 to C-1.4
instructions: Complete all three tasks. Use only what Week 1 teaches: no `if`, loops, arrays, `++` or functions of your own. Marks: correctness 9, design 4, style 2, viva answers 5.
---

Compile every program in Git Bash with the line below. It must give no warnings.

```bash
gcc -Wall -Wextra -std=c17 -g -o sizes sizes.c && ./sizes
```

## Task 1. The compile cycle and the sizes of types

A1. **`hello.c`** Write the K&R "hello, world" program with `int main(void)` and `return 0;`.

A2. **Five errors.** Break `hello.c` in five separate ways, one at a time: delete a `;`, delete the closing `"` of the string, delete the final `}`, misspell `printf` as `print`, and delete the `#include`. For each one, copy the first compiler message into your Word file and explain in one line what it means and how its line and column number lead you to the fix.

A3. **`sizes.c`** Print a table of the size of every basic type on this machine, then the range of `int` and `long`.

- Use `sizeof` and print it with `%zu`.
- Define `BITS_PER_BYTE` with `#define` and use it for the bits column.
- Take `INT_MIN`, `INT_MAX`, `LONG_MIN` and `LONG_MAX` from `<limits.h>`.
- Left-justify the type name in width 12 and right-justify the numbers in width 5, with one space between columns.

```
type         bytes  bits
char             1     8
short          ...   ...
int            ...   ...
long           ...   ...
long long      ...   ...
float          ...   ...
double         ...   ...
long double    ...   ...
int range: ... to ...
long range: ... to ...
```

### Viva questions

V1. What do the preprocessor, the compiler and the linker each do when you run `gcc`? Which of them produced each of your five errors?

V2. Why does deleting `#include <stdio.h>` stop the program compiling with `-std=c17`, when old C compilers only warned?

V3. On this machine `long` has the same size as one of the other types. Which one, and why might Linux print a different size for `long`? What does that teach you about portable C?

V4. Why is `%zu`, and not `%d`, the right conversion for `sizeof`?

## Task 2. Receipt formatter

B1. **`receipt.c`** Ask for an item number (integer), a unit price (real), a quantity (integer) and a purchase date typed as `mm/dd/yyyy`. Print a blank line, a header line and one data line. Field widths: `Item` left-justified 8; `Qty` right-justified 5; `Unit price` and `Total` right-justified 12 with 2 decimals; then two spaces and the date as `yyyy-mm-dd` with leading zeros.

```
Enter item number: 583
Enter unit price: 13.5
Enter quantity: 4
Enter purchase date (mm/dd/yyyy): 12/5/2026

Item      Qty  Unit price       Total  Date
583         4       13.50       54.00  2026-12-05
```

B2. Run it again with `1207`, `19.99`, `3`, `1/31/2027`. Copy both runs into your Word file.

### Viva questions

V5. Why does `scanf("%d/%d/%d", &mm, &dd, &yyyy)` read `12/5/2026` correctly? Type `12-5-2026` instead and describe what is stored.

V6. Why does `scanf` need `&` before each variable when `printf` does not?

V7. Which conversion reads a `double` with `scanf`, and why does it differ from the one `printf` uses?

V8. How do `%-8d`, `%5d` and `%12.2f` decide width and alignment? What happens if a number is wider than its field?

## Task 3. Digits with / and %

C1. **`digits.c`** Read a three-digit integer (100 to 999) and print the four lines shown: the digits reversed, printed one by one so that 120 gives `021`; the sum of the digits; the number in octal with five digits, worked out by repeated `/ 8` and `% 8`; and the same number printed with `%05o` as a check.

```
Enter a three-digit number: 827
The reversal is: 728
Sum of digits: 17
In octal (by / and %): 01473
In octal (by %o):       01473
```

C2. Run it for 827, 120, 999 and 100. Copy the four runs into your Word file.

### Viva questions

V9. Explain how `n / 100`, `(n / 10) % 10` and `n % 10` pick out the three digits. Why does this work only because `/` on two `int` values throws away the fraction?

V10. Why does repeated `% 8` then `/ 8` give the octal digits from right to left? Link it to repeated division in CSE 111.

V11. Why print the reversal digit by digit instead of computing `d3 * 100 + d2 * 10 + d1`? When would the two outputs differ?

V12. What does your program print for `1234` and for `-56`? It need not handle these, but explain what happens and why.

---

## Submission
Four programs (`hello.c`, `sizes.c`, `receipt.c`, `digits.c`) and one Word file, `lab-c.docx`, with the five errors, the test runs and answers V1 to V12. Begin the Word file with three lines: *I worked on this myself, within the stated rules. Hints used: … Time taken: …* Drop everything in the `inbox` folder and type `/inbox`.

## Reading
King 2e: chapter 2, chapter 3, 4.1 and 4.2, 7.1 to 7.3 and 7.6. Harvard CS50x, Week 1 lecture, for the compile cycle.

## Sources
Task 1: King 2e Ch 2 Ex 1 and Project 1. Task 2: King 2e Ch 3 Projects 1 and 2, adapted. Task 3: King 2e Ch 4 Projects 2 and 4, adapted.
