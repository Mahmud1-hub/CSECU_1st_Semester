# CSE 114 Structured Programming Lab

Lab, 2 credits. Paired with the theory course [`../CSE_113/`](../CSE_113/README.md); the budget is shared (113 + 114 = ~65 × 25 min of study).
Source map: [`../CSE_113/research/source-map.md`](../CSE_113/research/source-map.md). Resources: [`../RESOURCES.md`](../RESOURCES.md).

**Status: Block 1 starts Sat 2026-12-05.**

## Lab outcomes (OBE outline, week plan)
1. Basic programs with variables, conditionals and loops: patterns, series, prime test, digit sum.
2. A modular, menu-driven calculator with functions (incl. exponentiation).
3. Recursive solutions (factorial, Fibonacci, Tower of Hanoi) compared with iterative ones.
4. Arrays and strings with loops and pointer arithmetic; manual `strlen`, `strcpy`, `strcmp`.
5. Structured records (student information system): arrays of structs, sort and search by field.
6. Dynamic arrays / linked lists with safe memory handling and debugging.
7. File I/O on structured data, text and binary.
8. A multi-file project with headers, macros, bitwise operations and libraries.

Checklist: `library/01_Past_Papers/CSE_113_114/CSE 113-114 - Practice Problem Set.pdf` (40 items; mapping in the source map §4).

## Lab tasks
Status: ⬜ not started · 🟨 in progress · ✅ done.

| Unit | Lab task | Block | Status |
|---|---|---|---|
| C-1.1 | Hello world; fix a deliberate syntax error from the compiler message | B1 W1 | ⬜ |
| C-1.2 | `sizeof` of every type; Celsius/Fahrenheit table | B1 W1 | ⬜ |
| C-1.3 | Receipt/table formatter; read date `mm/dd/yyyy` | B1 W1 | ⬜ |
| C-1.4 | Digit reversal; 20 output-tracing drills | B1 W1–W2 | ⬜ |
| C-1.5 | Grade/fare classifier; leap year; `switch` menu skeleton | B1 W2 | ⬜ |
| C-1.6 | Patterns, series, prime test, primes 1..N, digit sum, GCD/LCM, base conversion | B1 W2–W3 | ⬜ |
| C-1.7 | Modular calculator, one function per operation | B1 W3 | ⬜ |
| C-1.8 | `static` call counter; finish menu calculator | B1 W3 | ⬜ |
| C-1.9 | Recursive `power` in the calculator; Hanoi move printer | B1 W3 | ⬜ |
| C-2.1 | Array statistics | B2 | ⬜ |
| C-2.2 | Matrix toolkit | B2 | ⬜ |
| C-2.3 | Sort and search with array parameters | B2 | ⬜ |
| C-2.4 | `swap`, `minmax(a, n, &min, &max)` | B2 | ⬜ |
| C-2.5 | In-place reverse with two pointers | B2 | ⬜ |
| C-2.6 | `my_strlen` etc.; password-strength checker; anagram test | B2 | ⬜ |
| C-2.7 | Student records: top CGPA | B2 | ⬜ |
| C-2.8 | Shop-inventory item-type record | B2 | ⬜ |
| C-2.9 | Student information system (lab milestone) | B2 | ⬜ |
| C-3.1 | `qsort` students by different keys | B3 | ⬜ |
| C-3.2 | Growable int array (`realloc` doubling) | B3 | ⬜ |
| C-3.3 | Singly linked list of students | B3 | ⬜ |
| C-3.4 | MARKS.TXT → PASS.TXT; binary save/load | B3 | ⬜ |
| C-3.5 | Odd/even with `&`; print bits; permission flags | B3 | ⬜ |
| C-3.6 | `SQUARE` macro bug demo; `DEBUG` switch | B3 | ⬜ |
| C-3.7 | Split student system into modules + Makefile | B3 | ⬜ |
| C-3.8 | `assert` tests for the list module | B3 | ⬜ |
| C-3.9 | Link `-lm`; skim a small external library | B3 | ⬜ |
| C-3.10 | Timed past-paper session | B3 | ⬜ |

## Folder layout
```
research/   (see ../CSE_113/research/)
notes/      lab notes per task
practice/   lab problem sets + solutions, lab-final solutions
code/       C programs, one folder or file per lab task
sessions/   tutor session logs; error-log.md
```

## Files
| File | Description |
|---|---|
| `sessions/error-log.md` | Mistakes made and the rule to remember |
