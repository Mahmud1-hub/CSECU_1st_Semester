# W01 Lab Tasks: CSE 114 Structured Programming Lab (C)

| | |
|---|---|
| Programme week | W01 (Days 1–11) |
| Released | Day 1, Sat 2026-12-05 |
| **Finish** | by the due date; see `schedule/week-01.md` |
| **Due** | **Sun 2026-12-20, 23:59** (re-dated 2026-12-14, syllabus v1.1) |
| Units | C-1.1 toolchain and compile cycle · C-1.2 types, constants, `sizeof` · C-1.3 `printf`/`scanf` · C-1.4 (first part) `/`, `%`, assignment |
| Marks | 20 (CSE 114 weekly lab-task component, 45% of the course; lowest of 9 weeks dropped) |
| Where the work goes | `CSE_113/code/W01/` (source, `README.md`, `viva.md`) and a short cover note in `assessments/W01/submissions/lab-c.md` |

**Schedule match (re-dated 2026-12-14, syllabus v1.1).** Task 1 (`hello.c`, `errors.md`, then `sizes.c`), Task 2
(`receipt.c`), Task 3 (`digits.c`): in that order, paced within W01, see `schedule/week-01.md`. The Celsius/Fahrenheit table in the `sizes.c` row is practice only
and is not graded (a neat table needs a loop, which comes in Week 2).

**Allowed C:** only what Week 1 teaches: `#include`, `#define`, `const`, variables of the basic types, `printf`,
`scanf`, arithmetic operators, `/`, `%` and `=`. **No `if`, loops, `++`/`--`, arrays or your own functions.**

## How every task is graded (SYLLABUS §4.3, CS50 axes)

| Axis | Marks (all three tasks together) | What earns them |
|---|---|---|
| Correctness | 9 (3 per task) | Compiles with `gcc -Wall -Wextra -std=c17` and **no warnings**; output matches the spec exactly on the listed test inputs |
| Design | 4 | Simple, direct computation; constants named with `#define` or `const` where a number has a meaning; no repeated work that a variable could hold |
| Style | 2 | Consistent 4-space indentation, one statement per line, meaningful names, a header comment saying what the file does |
| Self-viva | 5 | `viva.md`: clear answers in your own words to the "explain how it works and why" questions below |

## Build and run (Git Bash)
```bash
cd /e/1st_Semester/CSE_113/code/W01
gcc -Wall -Wextra -std=c17 -g -o sizes sizes.c
./sizes
printf '583\n13.5\n4\n12/5/2026\n' | ./receipt     # feed test input without typing it
```
Executables (`.exe`) are ignored by `.gitignore`; commit only `.c` and `.md` files.

---

## Task 1 (C-1.1, C-1.2): the compile cycle and the sizes of types
**Files:** `hello.c`, `errors.md`, `sizes.c` `[King 2e Ch 2 Ex 1 and PP 1; CSE 114 paired task "print sizeof for every type"]`

1. `hello.c`: the K&R "hello, world" program with `int main(void)` and `return 0;`.
2. `errors.md`: break `hello.c` on purpose in **five** separate ways, one at a time: (a) delete a `;`, (b) delete the
   closing `"` of the string, (c) delete the final `}`, (d) misspell `printf` as `print`, (e) delete the `#include`.
   For each one, paste the **first** compiler message (file:line:column and text) and explain in one line what it
   means and how the line/column points you to the fix.
3. `sizes.c`: prints a table of the size of every basic type on this machine, then the range of `int` and `long`.
   Requirements:
   - use `sizeof` and print it with `%zu`;
   - define `BITS_PER_BYTE` with `#define` and use it for the "bits" column;
   - use the constants `INT_MIN`, `INT_MAX`, `LONG_MIN`, `LONG_MAX` from `<limits.h>`;
   - left-justify the type name in a field of width 12, right-justify the numbers in fields of width 5, with one
     space between the three columns.

   Required format (the numbers after the second row are for you to find):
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

**Self-viva (Task 1)**
- V1. What do the preprocessor, compiler and linker each do when you run `gcc ... -o sizes sizes.c`? Which of them
  produced each of the five errors in `errors.md`?
- V2. Why does deleting `#include <stdio.h>` stop the program compiling with `-std=c17`, when old C compilers only
  warned?
- V3. On this machine `long` has the same size as one of the other types. Which one, and why might the same program
  print a different size for `long` on Linux? What does that teach you about writing portable C?
- V4. Why is `%zu` (not `%d`) the right conversion for `sizeof`?

## Task 2 (C-1.3): receipt formatter
**File:** `receipt.c` `[King 2e Ch 3 PP 1 (date mm/dd/yyyy) and PP 2 (product formatting), adapted]`

The program asks for an item number (integer), a unit price (real number), a quantity (integer) and a purchase date
typed as `mm/dd/yyyy`, then prints a one-line receipt. The date is printed as `yyyy-mm-dd` with leading zeros.

Exact output layout: a blank line, then a header line, then the data line, built with these field widths:
`Item` left-justified width 8; `Qty` right-justified width 5; `Unit price` and `Total` right-justified width 12
with 2 decimals; two spaces; the date.

Test 1 (input typed or piped: `583`, `13.5`, `4`, `12/5/2026`):
```
Enter item number: 583
Enter unit price: 13.5
Enter quantity: 4
Enter purchase date (mm/dd/yyyy): 12/5/2026

Item      Qty  Unit price       Total  Date
583         4       13.50       54.00  2026-12-05
```
Also run Test 2: `1207`, `19.99`, `3`, `1/31/2027`. Paste both runs into `README.md`.
(When you pipe the input with `printf '...' | ./receipt`, the typed values do not echo, so the prompts run together on
one line. That is expected.)

**Self-viva (Task 2)**
- V5. Why does `scanf("%d/%d/%d", &mm, &dd, &yyyy)` read `12/5/2026` correctly? What happens if the user types
  `12-5-2026` instead? Try it and describe what is stored.
- V6. Why does `scanf` need `&` before each variable, but `printf` does not?
- V7. Which conversion reads a `double` with `scanf`, and why is it different from the one `printf` uses?
- V8. How do `%-8d`, `%5d` and `%12.2f` decide the width and alignment? What happens if a number is wider than its field?

## Task 3 (C-1.4): digits with `/` and `%`
**File:** `digits.c` `[King 2e Ch 4 PP 2 (three-digit reversal) and PP 4 (octal by repeated division), adapted]`

The program reads a three-digit integer (100–999) and prints:
1. the number with its digits reversed, printed digit by digit so that 120 gives `021`;
2. the sum of its digits;
3. the number in octal using **five** digits, worked out with repeated `/ 8` and `% 8` (no `%o`);
4. the same number printed with `%05o`, as a check on line 3.

```
Enter a three-digit number: 827
The reversal is: 728
Sum of digits: 17
In octal (by / and %): 01473
In octal (by %o):       01473
```
Run it for **827**, **120**, **999** and **100**, and paste the four runs into `README.md`.

**Self-viva (Task 3)**
- V9. Explain how `n / 100`, `(n / 10) % 10` and `n % 10` pick out the three digits. Why does this only work because
  `/` on two `int`s throws away the fraction?
- V10. Why does repeated `% 8` then `/ 8` produce the octal digits from right to left? Link it to the
  "repeated division" method in CSE 111 (I-1.4).
- V11. Why do you print the reversal digit by digit instead of computing `d3 * 100 + d2 * 10 + d1` and printing that
  number? When would the two give different output?
- V12. What does your program print for the input `1234` or `-56`? It is not required to handle these, but explain
  what happens and why.

---

## What to submit
1. `CSE_113/code/W01/`: `hello.c`, `errors.md`, `sizes.c`, `receipt.c`, `digits.c`, `README.md` (one line per program:
   what it does, the build command, and the pasted test runs), `viva.md` (answers V1–V12).
2. `assessments/W01/submissions/lab-c.md`: the honour-code header below, the list of files, and anything you could not
   finish.
```
I worked on this myself, within the stated rules.
Hints used: none | Task 2 (asked for a hint on …)
Time taken: …
```
3. Commit and push with your end-of-day commit (never `git add` an `.exe`; `.gitignore` already blocks them).

**Late work:** up to 24 h late costs 20%; after that 0 (unless a declared breather moved the deadline).

### Further reading
King 2e: Ch 2 (PDF 38–57), Ch 3 (PDF 66–81), Ch 4 §4.1–4.2 (PDF 82–92), Ch 7 §7.1–7.3 and §7.6 (PDF 154–171, 180).
Harvard CS50x Week 1 lecture for the compile cycle. Later use: digit extraction and base conversion come back in the
Week 2 loop labs, in MAT 133 number theory, and in every hashing and checksum routine you will write.
