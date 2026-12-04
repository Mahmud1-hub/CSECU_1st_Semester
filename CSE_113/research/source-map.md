# CSE 113 + CSE 114 Structured Programming (C): Source Map

Researcher output, 2026-12-04. Covers CSE 113 (theory) and CSE 114 (lab) together.
Budget: about 65 pomodoros (25 min) in total: Block 1 = 22, Block 2 = 22, Block 3 = 21.
Calendar: Block 1 Sat 2026-12-05 to Fri 2026-12-25; Block 2 Mon 2026-12-28 to Sun 2027-01-17;
Block 3 Wed 2027-01-20 to Tue 2027-02-09; finals Fri 2027-02-12 to Tue 2027-02-16.

**Tiers:** **Core** = must master (exam-critical, needed in later semesters). **Standard** = solid working knowledge. **Enrichment** = survey only.
**CLOs:** CLO1 syntax, types, expressions, control flow. CLO2 functions and recursion. CLO3 arrays, structures, pointers. CLO4 pointer-based memory, file I/O, bits. CLO5 larger programs: macros, preprocessor, libraries.

### Page-number conventions (verified by extracting pages)
| Book (path under `library/CSE_113_114_C_Programming/`) | Text layer | PDF page = printed page + | Checked at printed pages |
|---|---|---|---|
| `King - C Programming, A Modern Approach (2nd ed).pdf` | yes | **+29** | 1, 99, 214, 241, 415 |
| `Balagurusamy - Programming in ANSI C.pdf` (6th ed.) | yes | **+12** | 8, 151, 188, 270 |
| `Hall - Beej's Guide to C Programming.pdf` | yes | **+10** | 29 |
| `Prinz, Crawford - C in a Nutshell.pdf` | yes | **+18** | 3 |
| `Moffat - Programming, Problem Solving and Abstraction with C (Pearson 2013).pdf` | **scanned** (243 page images, about 10 text pages of front matter) | about +10 (inferred) | image #50 shows printed p. 51. Page text is not searchable. |

All page ranges below are **printed pages, with PDF pages in brackets**. "Ex" = King's end-of-chapter Exercises; "PP" = Programming Projects. In King, exercises marked **W** have answers on the author's site (knking.com/books/c2). That site refused a TLS connection from here, so open it in the browser to confirm.

---

## 1. Study units (teaching order)

| ID | Unit | CLO | Tier | Pom. | Paired lab task (CSE 114) |
|---|---|---|---|---|---|
| **Block 1 (22 pom.)** | | | | | |
| C-1.1 | Toolchain and compile cycle (`gcc -Wall -Wextra -std=c17 -g`, reading errors, `lldb` basics); program structure, `main`, comments | 1, 5 | Core | 2 | Hello world, then a program with a deliberate syntax error: fix it from the compiler message |
| C-1.2 | Identifiers, keywords, tokens; basic types and ranges, modifiers; constants (`#define`, `const`); `sizeof` | 1 | Core | 2 | Print `sizeof` for every type; Celsius/Fahrenheit table |
| C-1.3 | Formatted I/O: `printf`/`scanf` conversion specs, field width/precision, escape sequences, `scanf` pitfalls | 1 | Core | 2 | Receipt/table formatter; read date `mm/dd/yyyy` |
| C-1.4 | Expressions and operators: arithmetic, `/` and `%` on ints, assignment, compound, `++`/`--` (pre/post), relational, logical, conditional `?:`, precedence and associativity, implicit conversion and casts | 1 | **Core (exam-heavy)** | 3 | Digit reversal of a 3-digit number; 20 output-tracing drills from the past-paper file |
| C-1.5 | Selection: `if`/`else`, cascaded `if`, nested `if`, `switch` (fall-through, `break`), `?:` rewrites | 1 | **Core (exam-heavy)** | 3 | Grade/fare-category classifier; leap year; menu skeleton with `switch` |
| C-1.6 | Loops: `while`, `for`, `do-while`, `break`/`continue`, nested loops, loop conversion, patterns and series | 1 | **Core (most exam-heavy)** | 4 | Star/number patterns, series sums, prime test, primes 1..N, digit sum, GCD/LCM, base conversion |
| C-1.7 | Functions: definition, prototype, parameters (call by value), `return`, library functions (`math.h`, `ctype.h`), `exit` | 2 | Core | 3 | Modular calculator: one function per operation |
| C-1.8 | Scope and storage: local, global (external), `static` local, blocks | 2 | Core | 1 | Call counter with `static`; menu-driven calculator finished |
| C-1.9 | Recursion: factorial, Fibonacci, power (fast exponentiation), GCD, sum of series, Tower of Hanoi; recursive vs iterative; tracing call stacks | 2 | **Core (exam-heavy)** | 2 | Add recursive `power` (exponentiation) to the calculator; Hanoi move printer |
| **Block 2 (22 pom.)** | | | | | |
| C-2.1 | 1D arrays: declare, initialise, traverse, max/min, frequency count, linear search | 3 | Core | 3 | Array statistics program |
| C-2.2 | 2D arrays: matrix input/output, add, multiply, diagonal sum, transpose | 3 | Core | 2 | Matrix toolkit |
| C-2.3 | Arrays and functions; bubble/selection sort; binary search | 3 | Core | 2 | Sort and search with array parameters |
| C-2.4 | Pointers: `&`, `*`, pointer assignment, pointers as arguments (swap; "call by reference"), pointers as return values, `const`, `NULL` | 3 | **Core** | 3 | `swap`, `minmax(a, n, &min, &max)` |
| C-2.5 | Pointer arithmetic; pointers and arrays; array name as pointer; pointers and 2D arrays | 3 | Core | 2 | In-place reverse with two pointers (the 2026 bug question) |
| C-2.6 | Strings: literals vs arrays, `scanf("%s")` vs `fgets`, `<string.h>`, manual `strlen`/`strcpy`/`strcmp`/concat/reverse, palindrome, case conversion, arrays of strings, `argv` | 3 | **Core (exam-heavy)** | 4 | Own `my_strlen` etc.; password-strength checker; anagram test |
| C-2.7 | `typedef`; structures, nested structures, arrays of structures, structures and functions/pointers (`->`); padding and alignment | 3 | **Core (exam-heavy)** | 3 | Student records: read N, print top CGPA |
| C-2.8 | Unions, enumerations, tagged union (enum + union) | 3 | Standard | 1 | Item-type record (shop inventory) |
| C-2.9 | Integration: student information system (array of structs, sort by field, search by roll) | 3 | Core | 2 | Lab milestone; also seeds the project |
| **Block 3 (21 pom.)** | | | | | |
| C-3.1 | Pointers to pointers, `void *` and casts with pointers, function pointers (`qsort` comparator) | 3, 4 | Standard | 2 | `qsort` students by different keys |
| C-3.2 | Dynamic memory: `malloc`/`calloc`/`realloc`/`free`, dynamic strings and arrays, leaks, dangling pointers, AddressSanitizer | 4 | **Core** | 3 | Growable int array (`push`, `realloc` doubling) |
| C-3.3 | Linked lists: insert, delete, search, traverse, free | 4 | Core | 3 | Singly linked list of students |
| C-3.4 | Files: streams, `stdin`/`stdout`/`stderr`, redirection, `fopen` modes, `fprintf`/`fscanf`/`fgets`/`fputs`, text vs binary, `fread`/`fwrite`, `feof` pitfalls | 4 | **Core (exam-heavy)** | 4 | Filter MARKS.TXT into PASS.TXT; save/load records in binary |
| C-3.5 | Bitwise operators, shifts, masking (set/clear/toggle/test), hex/binary tracing, bit-fields | 4 | Core | 2 | Odd/even with `&`; print bits of a 16-bit value; permission flags |
| C-3.6 | Preprocessor: `#include`, object- and function-like macros, parenthesisation and side-effect pitfalls, conditional compilation, include guards | 5 | Core | 2 | `SQUARE` bug demo; `DEBUG` switch |
| C-3.7 | Multi-file programs: headers, `extern`, separate compilation, Makefile (`mingw32-make`) | 5 | Core | 2 | Split the student system into modules plus a Makefile |
| C-3.8 | Error handling and testing: return codes, `errno`/`perror`, `assert`, simple test functions | 5 | Standard | 1 | Add `assert` tests to the list module |
| C-3.9 | Standard and external libraries survey; storage classes and declarations recap | 5 | Enrichment | 1 | Link `-lm`; skim one small external library |
| C-3.10 | Exam rehearsal: one timed past paper plus error review | all | Core | 1 | Timed past-paper session |

Totals: Block 1 = 22, Block 2 = 22, Block 3 = 21 (**65**). The project (Section 6, about 20 pomodoros) is **not** inside these 65; the Head Agent should decide whether it is extra or shares this budget.

---

## 2. Source map per unit

### Block 1 (verified page ranges)
Primary for every Block 1 unit: **King 2e**. Secondary for drill and patterns: **Balagurusamy 6e** (the local style most CU questions resemble). Beej is a quick, friendly re-read.

| Unit | Primary: King (printed [PDF]) | Recommended King exercises (PDF pages) | Secondary local sources |
|---|---|---|---|
| C-1.1 | Ch 1 skim, pp. 1-8 [30-37]; Ch 2 §2.1-2.3 (Writing a Simple Program; General Form; Comments), pp. 9-17 [38-46], incl. "Compiling and Linking" p. 10 [39] | Ex 1 (hello world), Ex 2 ([PDF 62]); PP 1 ([PDF 63]) | Beej Ch 2 "Hello, World!", pp. 5-10 [15-20]; Nutshell Ch 19 "Compiling with GCC", p. 669 [687] (reference only) |
| C-1.2 | Ch 2 §2.4-2.8 (Variables and Assignment; Reading Input; Defining Names for Constants; Identifiers; Layout), pp. 17-28 [46-57]; Ch 7 §7.1-7.3 (Integer, Floating, Character types), pp. 125-142 [154-171]; §7.6 `sizeof`, p. 151 [180] | Ex 4-10 (§2.7 identifiers/keywords, §2.8 tokens; Ex 8 is **W**) [62]; PP 2, 3 (sphere volume) [63] | Balagurusamy Ch 2 "Constants, Variables, and Data Types", pp. 22-51 [34-63], Review Qs p. 48 [60]; Beej Ch 3, pp. 11-24 [21-34] |
| C-1.3 | Ch 3 "Formatted Input/Output" §3.1-3.2, pp. 37-52 [66-81] | Ex 1 (printf output), 3, 6 [78]; PP 2, 4 [79-80] | Balagurusamy Ch 4 "Managing Input and Output Operations", pp. 83-111 [95-123] |
| C-1.4 | Ch 4 "Expressions" §4.1-4.5, pp. 53-72 [82-101]; §5.1 relational/logical operators, pp. 74-76 [103-105]; conditional expressions p. 83 [112]; §7.4 "Type Conversion" (usual arithmetic conversions, casting), pp. 142-149 [171-178]; Appendix A operator table, p. 735 [764] | Ex 1, 3-6, 10-12, 14-15 (output and precedence tracing) [97-100]; PP 1, 3 (digit reversal) [100] | Balagurusamy Ch 3 "Operators and Expressions", pp. 52-82 [64-94], Review Qs p. 77 [89]; Nutshell Ch 5, p. 67 [85] (precedence table, reference) |
| C-1.5 | Ch 5 "Selection Statements" §5.1-5.3, pp. 73-98 [102-127] | Ex 1, 2 (**W**), 7, 9, 10 (**W**, switch output) [121-123]; PP 1, 5 (tax brackets, like the fare question), 7 (largest/smallest of 4), 9 [124-126] | Balagurusamy Ch 5 "Decision Making and Branching", pp. 112-149 [124-161], Programming Exercises p. 147 [159] |
| C-1.6 | Ch 6 "Loops" §6.1-6.5, pp. 99-124 [128-153] | Ex 1, 2, 6, 7, 9 (loop conversion: an exact exam pattern), 11, 13 [150]; PP 1, 3, 5, 11 (series for $e$) [151-153] | **Balagurusamy Ch 6 "Decision Making and Looping", pp. 151-194 [163-206]; Programming Exercises from p. 188 [200]** (patterns and series that King lacks); `Balagurusamy - ... Exercise Solutions.pdf` for worked answers |
| C-1.7 | Ch 9 §9.1-9.5 (Defining and Calling; Declarations; Arguments; `return`; Program Termination), pp. 183-204 [212-233] | Ex 1, 3 (gcd), 5 (num_digits), 7 [243-244]; PP 6 (polynomial) [245-246] | Balagurusamy Ch 9 "User-Defined Functions", from p. 270 [282]; Beej Ch 4, pp. 25-28 [35-38] |
| C-1.8 | Ch 10 §10.1-10.4 (Local, External, Blocks, Scope), pp. 219-229 [248-258]; static locals p. 220 [249] | Ex in §10.4 [265-266] | Moffat §6.3-6.5 Scope / Global / Static, pp. 85-90 (scanned) |
| C-1.9 | §9.6 "Recursion" (incl. Quicksort), pp. 204-211 [233-240] | Ex 16 (condense `fact`) [244]; PP 1 (recursive selection sort), PP 7 (faster `power`, the same idea as the 2026 Q3c trace) [245-246] | Moffat §5.5 "Recursion", p. 74 (scanned). **Tower of Hanoi is not in King, Balagurusamy or Beej** (full-text search found nothing); Moffat could not be searched. The material generator must supply it. |

### Blocks 2-3 (chapter/section level; page ranges from King's TOC, PDF = printed + 29)
| Unit | Primary: King | Secondary |
|---|---|---|
| C-2.1 | §8.1 One-Dimensional Arrays, pp. 161-169 [190-198]; Ex/PP from [206-207] | Balagurusamy Ch 7 "Arrays", pp. 195-237 [207-249]; Moffat §7.1-7.2 |
| C-2.2 | §8.2 Multidimensional Arrays, pp. 169-174 [198-203] | Balagurusamy Ch 7; Moffat §7.5 |
| C-2.3 | §9.3 Arguments, incl. Array Arguments p. 195 [224]; §9.6 Quicksort p. 205 [234] | Moffat §7.3 "Sorting an array", §7.4 "Arrays and functions" (pp. 103-109, scanned) |
| C-2.4 | Ch 11 "Pointers" §11.1-11.5, pp. 241-256 [270-285] | Beej Ch 5, pp. 29-35 [39-45]; Moffat §6.6-6.7 |
| C-2.5 | Ch 12 "Pointers and Arrays" §12.1-12.4, pp. 257-270 [286-299] | Beej Ch 11 "Pointers II", p. 66 [76] |
| C-2.6 | Ch 13 "Strings" §13.1-13.7, pp. 277-314 [306-343] (string idioms p. 296 [325]; arrays of strings p. 300 [329]; command-line args p. 302 [331]) | Balagurusamy Ch 8 "Character Arrays and Strings", pp. 238-269 [250-281]; Beej Ch 7, p. 45 [55] |
| C-2.7 | §7.5 Type Definitions, p. 149 [178]; Ch 16 §16.1-16.3, pp. 377-396 [406-425] | Balagurusamy Ch 10 (structures and unions), pp. 324-356 [336-368]; **padding/alignment:** Nutshell Ch 10, p. 159 [177] (pages: verify before Block 2) |
| C-2.8 | §16.4 Unions, p. 396 [425]; §16.5 Enumerations, p. 401 [430] | Beej Ch 22 `enum`, p. 166 [176] |
| C-2.9 | Synthesis of C-2.1 to C-2.8 | Moffat §8.4 "Structures and arrays", p. 137 (scanned) |
| C-3.1 | §17.6 Pointers to Pointers, p. 438 [467]; §17.7 Pointers to Functions, p. 439 [468] | Beej Ch 23, p. 170 [180]; Balagurusamy §11 "Pointers to Functions", p. 379 [391] |
| C-3.2 | §17.1-17.4 Dynamic allocation, strings, arrays, deallocation, pp. 414-424 [443-453] | Beej Ch 12 "Manual Memory Allocation", p. 75 [85]; Balagurusamy Ch 13, from p. 419 [431] |
| C-3.3 | §17.5 Linked Lists, pp. 424-438 [453-467] | Balagurusamy Ch 13; Moffat §10.2 "Linked structures" |
| C-3.4 | Ch 22 "Input/Output" §22.1-22.6 (Streams; File Operations; Formatted, Character, Line, Block I/O), pp. 539-572 [568-601] | Beej Ch 9 "File Input/Output", p. 54 [64]; Balagurusamy Ch 12 (file management), from p. 395 [407]; Moffat Ch 11 |
| C-3.5 | Ch 20 §20.1-20.2 Bitwise Operators; Bit-Fields, pp. 509-518 [538-547] | Beej Ch 24, p. 181 [191]; Moffat §13.2 |
| C-3.6 | Ch 14 "The Preprocessor" §14.1-14.4, pp. 315-338 [344-367] (parentheses in macros p. 326 [355]) | Nutshell Ch 15, p. 261 [279]; Balagurusamy Ch 14, p. 452 [464] |
| C-3.7 | Ch 15 "Writing Large Programs" §15.1-15.4, pp. 349-376 [378-405] | Beej Ch 17 "Multifile Projects", p. 116 [126]; Nutshell Ch 20 "Using make", p. 695 [713] |
| C-3.8 | Ch 24 §24.1 `<assert.h>`, §24.2 `<errno.h>`, pp. 627-631 [656-660] | Moffat §5.7 "Testing functions and programs", p. 78 |
| C-3.9 | Ch 21 "The Standard Library", pp. 529-538 [558-567]; Ch 18 "Declarations", p. 457 [486] (skim) | Appendix D library function list, p. 747 [776] |
| C-3.10 | Past papers (Section 4) | none |

Other local files: `Hoover - System Programming with C and Unix (2010).pdf` is Enrichment for C-3.4/3.7 (not mapped). `Saxena, Arya, Tanwar - Modern Approach to C Programming.epub` was not opened (epub). `Subeen - Computer Programming (Bangla).pdf` is Reference only (Bangla). The second Moffat copy duplicates the first.

---

## 3. External resources (free, English)

| Resource | Tag | Units | How to use |
|---|---|---|---|
| Harvard **CS50x 2026**, Weeks 1 C, 2 Arrays, 3 Algorithms, 4 Memory, 5 Data Structures: https://cs50.harvard.edu/x/ (verified) | **Primary** (lecture video) | C-1.1 to 1.9 (Wk 1), C-2.1/2.6 (Wk 2), C-2.3/1.9 (Wk 3), C-2.4/3.2/3.4 (Wk 4), C-3.3 (Wk 5) | Watch at 1.25-1.5x; one lecture spans several units, so split it at the chapter markers. CS50 uses `cs50.h` (`get_int`); rewrite every example with `scanf`/`fgets`, because exams do not allow `cs50.h`. Skip the Scratch week. |
| CS50x Problem Set 1: Mario (less), Cash: https://cs50.harvard.edu/x/psets/1/ (verified: Hello World, Hello It's Me, Mario less/more, Cash/Credit) | **Supplement** (practice) | C-1.3, 1.6 | Do Mario-less as pattern practice and Cash for loops/arithmetic. Later psets (2-5) suit Blocks 2-3; their problem names were not checked in this run. |
| MIT OCW **6.087 Practical Programming in C** (IAP 2010), lecture notes: https://ocw.mit.edu/courses/6-087-practical-programming-in-c-january-iap-2010/pages/lecture-notes/ (verified) | **Supplement** | C-2.4 to 3.7 | Read the slide PDFs for pointers, memory, files and data structures after the King chapter, as a compact second view. Ignore Athena/Unix setup notes. Assignments page: https://ocw.mit.edu/courses/6-087-practical-programming-in-c-january-iap-2010/pages/assignments/ |
| MIT OCW **6.S096 Effective Programming in C and C++** (IAP 2014): lecture PDF seen at https://ocw.mit.edu/courses/electrical-engineering-and-computer-science/6-s096-effective-programming-in-c-and-c-january-iap-2014/lecture-notes/MIT6_S096IAP14_Lecture3S.pdf | Reference / Enrichment | C-3.2, 3.7 | Optional. Only the C lectures are relevant; skip the C++ part. |
| freeCodeCamp **"C Programming Tutorial for Beginners"** (Mike Dane / Giraffe Academy, 3:46:13): https://www.youtube.com/watch?v=KJgsSFOSQv0 (existence confirmed via search, not opened) | **Supplement** | C-1.1 to 1.7, quick preview of 2.x | One-time fast overview in the first week: watch at 1.5x, code along, about 2 pomodoros spread over Block 1. Shallow on operators and recursion, so do not use it for exam depth. |
| Neso Academy playlist, page title "C Programming & Data Structures": https://www.youtube.com/playlist?list=PLBlnK6fEyqRhX6r2uhhlubuF5QextdCSM (URL loads; channel and contents **not verified**) | Supplement (verify first) | C-1.4, 1.6, 2.x | If confirmed, use the short single-topic videos for operator precedence and output tracing, which match the CU question style. Check the channel and playlist in the browser before scheduling it. |
| **Exercism C track**: https://exercism.org/tracks/c (verified: free, about 82 exercises, unit tests plus Make) | **Supplement** (practice) | all, from C-1.7 onwards | 1-2 exercises per unit after the reading. Run in Git Bash with `mingw32-make`; the Makefile may need `CC=gcc` (not tested here). |
| **cppreference: C**: https://en.cppreference.com/w/c (not fetched; well known) | **Reference** | all | Look up exact function behaviour (`scanf`, `fgets`, `realloc`) and the operator precedence table. |
| **Beej's Guide to C**, online: https://beej.us/guide/bgc/ (not fetched; local PDF exists) | Reference | all | Use the local PDF instead (pages above). |
| King's book site, knking.com/books/c2 (answers to **W** exercises; per search, instructor resources too) | Reference | Block 1-3 exercises | The site failed a TLS handshake from this machine, so check it in the browser. Never copy answers before attempting the exercise. |
| **AddressSanitizer** in the installed clang (`gcc -g -fsanitize=address`): tested here and it reports heap-buffer-overflow. **Leak detection is NOT supported on this Windows build** (`detect_leaks is not supported on this platform`, tested). | Tool | C-2.5, 3.2, 3.3 | Use ASan for out-of-bounds and use-after-free. Check leaks by hand (count allocations against frees) or with a Windows leak tool (none verified). |

---

## 4. Past-paper analysis

### Files examined
| File (under `library/01_Past_Papers/`) | Type | What was read |
|---|---|---|
| `CSE_113_114/CSE 113 - Semester Final.pdf` | Scanned, 4 pp. | **All 4 pages**: 1st Semester Exam **2026**, 60 marks, 3 h, 6 questions (Q2, Q4, Q6 have OR alternatives), each 10 marks |
| `CSE_113_114/CSE 113 - Previous Year Questions.pdf` | Scanned, 49 pp. | Sampled 3 images: #1 (**2024** final, 54 marks, 4 h, answer 3 of Section A + 3 of B; booklet pp. 1 and 14), #15 (**2020** final, p. 1), #31 (year not shown on page) |
| `CSE_113_114/CSE 113-114 - Program Output Practice.pdf` | Text, 6 pp. | Q1-Q14 read |
| `CSE_113_114/CSE 113-114 - Practice Problem Set.pdf` | Text, 3 pp. | All 40 problems read |
| `CSE_113_114/CSE 114 - Lab Final 2022 - Set A.pdf`, `... Set B.pdf` | Text | All read (50 marks, 5 questions each) |
| `CSE_113_114/CSE 114 - Lab Tests (Batch 22).pdf` | Scanned, 5 pp. | Only one page image can be extracted (Q4-Q5) |
| `_Mixed/1st Semester - CT Questions Collection (mixed courses).pdf` | Scanned, 60 pp. | 2 of 33 images sampled: a CSE 111 CT and a MAT-131 CT. **No CSE 113 CT found yet.** |
| `_Mixed/1st Semester Finals 2025` | Scanned, 13 pp. | The tool extracted only page 1 (CSE 111). *Fixed 2026-12-04: all 13 pages now extract; analyse the CSE 113 2025 paper before Block 2.* |

### 2026 final: marks by unit (60 marks, main questions, not the OR alternatives)
| Unit | Question (marks) | Style |
|---|---|---|
| C-1.4 operators | 1b `z = x++ + ++y` trace and explain (3) | trace |
| C-1.5 selection | 2a ride-share fare category with nested if and logical operators (4); 5c benefits of `?:`, rewrite an if-else ladder (3) | program; rewrite |
| C-1.6 loops | 1c N x N +/- grid with nested loops (4); 2b do-while to for (3); 2c break/continue nested-loop output (3) | program; convert; trace |
| C-1.8 scope | 1a fix `fun()` to print `1 2 3` (needs `static`) (3) | debug |
| C-1.9 recursion | 3b recursive `sumOfCubes(n)` + main (4); 3c trace fast `power(2,5)` (3) | program; trace |
| C-2.4 pointers | 3a "call by reference is impossible in C": minimal example (3) | explain + code |
| C-2.5 pointer arithmetic | 5a in-place reverse bug (`e = arr+n`, off by one): trace and fix (3) | debug |
| C-2.6 strings | 5b merge First_Name/Last_Name 2D char arrays into Full_Name (4) | program |
| C-2.7 structs | 4a padding of two struct orders with a layout diagram (3); 4c array of 3 Student structs, print highest CGPA (4) | compute; program |
| C-2.8 unions | 4b `sizeof` union and memory overlap (3) | compute + explain |
| C-3.4 files | 6a MARKS.TXT to PASS.TXT, records with mark >= 40 (3) | program |
| C-3.5 bitwise | 6b `0x5A3F`: `~b`, `b & 0x0F0F`, `b<<3`, `b>>4` in binary and hex (3) | compute |
| C-3.6 macros | 6c `SQUARE(x) x*x` with `2+3` and `a++`; give a safe macro (4) | trace + explain |

**Share of marks: Block 1 units = 30/60 (50%), Block 2 = 20/60 (33%), Block 3 = 10/60 (17%).**
By style: write-a-program 23 marks; trace/debug/compute 25; convert/rewrite/explain 12. The OR alternatives test the same units with different numbers (telecom package; while to do-while; Sensor struct padding; tagged union design; Book array min price; EMPLOYEE.TXT; `0x3C7A` bit ops; `grow`/`shrink` macro trace).

### Older papers (sampled pages)
- **2024 (54 marks):** 1a output trace with `++a`, `b++`, `?:`, `%`, `(float)(a/b)` (3); 1b count vowels and uppercase until a non-letter, no arrays (3.5); 1c average of a 20-element array skipping multiples of 3 (2.5); 2a print digits as English words, "113" gives "One One Three" (3.5); 6a struct `Team`, input 200 teams, `DecideChampion`, write Champion.txt (3+1+3+2); 7a how many times `for(;;)` with `if(-1) break` prints (2); 7b call by value vs reference via swap (3); 7c actual vs formal arguments (2); 7d print a NULL pointer (2); 8a pointer declaration/initialisation (3); 8b `fopen` modes, `fclose` (2); 8c `fscanf` vs `fgets` (2); 8d struct vs union (2).
- **2020 (54 marks), Section A p. 1:** why C is "structured", keyword vs identifier (2.5); four basic types and extending range with modifiers (3.5); logical vs relational (1); name the tokens in a `scanf("%[^\n]s")` snippet (2); values of `abs`, `ceil`, `floor`, `pow`, `tolower`, `strlen` (3); `++m` vs `m++` (1.5); `sizeof` plus a `p = q = -11` trace (3.5); `scanf` problem with strings (1).
- **Undated page (PYQ image #31):** escape sequences (2); break vs continue (2.5); function `sum` program; `'A'` vs `"A"` (1); char/ASCII assignment trace (2); truthiness of `if(3+2%5)`, `if(a=10)`, `if(-5)` (1.5); truth values of compound conditions (1.5).

### Recurring patterns (most to least frequent in the sample)
1. **Pre/post increment output tracing**: 2026 Q1b; 2024 Q1a; 2020 Q2b-c; Output Practice Q2, Q4, Q6. The 2020 `p = q = -11` program is the Output Practice Q4 program with different numbers. **Highest-yield drill.**
2. **Loop tracing and conversion, break/continue**: 2026 Q2b-c; undated Q(e); Output Practice Q5, 7, 9, 10, 11, 14.
3. **Structures and arrays of structures (+ files)**: 2026 Q4; 2024 Q6a, 8d; Practice Set 34, 39; Lab Set B Q4.
4. **Conditional operator rewrite / nested if program**: 2026 Q2a, Q5c; Output Practice Q3, Q8.
5. **Call by value vs reference / swap**: 2026 Q3a; 2024 Q7b-c; Practice Set 32.
6. **Library function values** (`abs`, `ceil`, `floor`, `pow`, `tolower`, `strlen`): 2020 Q2a is nearly verbatim Output Practice Q1.
7. **Strings without the library**: Practice Set 21-27, 36, 38, 40; 2026 Q5b; **password-strength checker appears in both Practice Set Q40 and Lab Final Set B Q2.**
8. **Recursion (write + trace)**: 2026 Q3b-c; Practice Set 23, 24, 29, 33, 35-37.
9. **Files (filter records, modes, fscanf/fgets)**: 2026 Q6a; 2024 Q6a, 8b-c; Lab Set B Q4.
10. **Bitwise/macros**: 2026 Q6b-c; Practice Set 20, 31.
11. **Theory one-liners** (tokens, keywords vs identifiers, escape sequences, `'A'` vs `"A"`): 2020, undated page. These are cheap marks, so keep a one-page glossary.

### Lab (CSE 114) style
- Lab Final 2022 (50 marks): word-problem framing. Seen: path simulation from a direction string; SMS format validation `validate()` (string parsing); semi-prime test; password strength; decode digits of a student ID (`/` and `%`); read `CourseName-NumberOfBooks` lines and write the max to max.txt; Jaro similarity; hash-table linear probing. **Caution:** Set A Q3 asks for a *Java* program and Q4 for a *C++ STL* answer, so these papers seem to mix in later-course questions or contain errors. Treat them as C practice only.
- Lab Tests (Batch 22), readable page: point inside a circle (centre (5,7), r = 7; the question text says "rectangle"); implement `Average(list, size)` from pseudocode.
- Practice Problem Set (40 items): the canonical CU lab list (digits, primes, Fibonacci, base conversions, patterns, GCD/LCM, arrays, matrices, strings without the library, recursion, macro swap, structs, a shop inventory with discount rules, password strength). **Use it as the CSE 114 checklist.** Items map to units: 1-11 to C-1.4/1.6; 12-19 to C-2.1-2.3; 20 to C-3.5; 21-27 and 36-38 to C-2.6; 23-24, 29, 33, 35-37 to C-1.9; 31 to C-3.6; 32 to C-2.4; 34, 39 to C-2.7/2.8; 40 to C-2.6.

**Difficulty:** mostly standard textbook level. The hard parts are careful tracing (side effects, padding, macro expansion, off-by-one) and writing complete programs under time pressure. 2026 added "design and justify" items (tagged union, padding diagram) beyond the older recall style.
**Most exam-heavy units:** C-1.6, C-1.4, C-1.5, C-1.9, C-2.7, C-2.6, C-3.4, then C-2.4/2.5, C-3.5, C-3.6.

---

## 5. Prerequisite gaps to fill first

| Gap | Why it matters | Source | When |
|---|---|---|---|
| Integer arithmetic: `/` truncation, `%` for digit extraction, place value | Digit sum/reverse, ID decoding and base conversion appear in nearly every lab paper | King §4.1, pp. 54-58 [83-87] | Day 1-2, inside C-1.4 |
| Number systems (binary, octal, hex, two's complement) from **CSE 111** | `%o`/`%x`, bitwise questions in hex, base-conversion programs | CSE 111 notes; Nutshell Ch 2 table of signed representations (PDF p. 45) | Review before C-1.2 and again before C-3.5 |
| Boolean logic / propositional logic from **MAT 133** | Compound conditions, truth-value questions, De Morgan in `if` rewrites | MAT 133 logic notes | Before C-1.5 |
| Algorithm thinking (flowcharts, pseudocode, hand tracing with a variable table) from **CSE 111** | The student cannot yet write loops unaided; every trace question needs a trace table | Balagurusamy Exercise Solutions (flowchart plus program format) | Throughout Block 1 |
| Command line from **CSE 116**: `cd`, `ls`, running `./a.exe`, `<`/`>` redirection, Git basics | Compile cycle, file I/O testing, project Git history | CSE 116 material | Day 1 (C-1.1) |
| Series and number theory (sum formulas, primes, GCD/LCM, $\sum_{k=1}^{n} k^3 = \left(\frac{n(n+1)}{2}\right)^2$) from **MAT 133** | Series programs and checking recursive outputs | MAT 133 notes | With C-1.6 and C-1.9 |

---

## 6. Project options (about 20 pomodoros of student work, mostly Blocks 2-3)

All options require: 3 or more `.c` modules with headers, a Makefile (`mingw32-make`), a Git history with at least 10 meaningful commits, `struct`s, dynamic memory, text **and** binary file I/O, `assert`-based tests, and a clean AddressSanitizer run.

| Option | Scope | Why it fits |
|---|---|---|
| **A. Student Records Manager** (recommended) | Menu CLI: add, list, search by roll, sort by CGPA/name (`qsort` + function pointers), update, delete; dynamic array with `realloc`; save/load binary `.dat`; export CSV; import from text | Matches the most recurrent exam item (array of structs + files) and the Block 2 lab C-2.9. Lowest risk. |
| **B. Shop Inventory and Billing** (from Practice Set Q39) | Items as a tagged union (t-shirt/toy/card) with `enum` kind; linked list of items; discount rules (5/10/25%); bill generation to a text file; stock persisted in binary | Exercises unions, enums, linked lists and money formatting. Medium difficulty. |
| **C. Text Analyzer (mini `wc` + word frequency)** | Reads files given in `argv` or via stdin redirection; counts lines, words and chars; word-frequency table (linked list or simple hash table with chaining); option flags stored as bit masks; `DEBUG` macro | Strong on strings, files, bits and the preprocessor. Harder: dynamic strings and hashing. |

**Graded deliverables (same for every option)**
| Milestone | When | Pom. | Deliverable | Weight |
|---|---|---|---|---|
| M0 Proposal | Block 2, wk 2 | 1 | One-page README: features, `struct` design, module list | 5% |
| M1 Core in memory | End of Block 2 | 6 | Single-file working menu over a fixed array of structs; Git repo | 25% |
| M2 Memory + files | Block 3, wk 1-2 | 7 | Dynamic array or linked list; binary save/load; text export; no ASan errors | 30% |
| M3 Engineering | Block 3, wk 3 | 5 | Split into modules + headers + Makefile; `assert` tests; error handling (`perror`, bad input) | 25% |
| M4 Demo and review | Before finals | 1 | 5-minute demo, short reflection on bugs found | 15% |

---

## Summary for the Head Agent
- **File:** `E:\1st_Semester\CSE_113\research\source-map.md`.
- **Findings:** King 2e is the Primary for all units. Its PDF offset is +29, verified at five points, and the Block 1 page ranges and exercise lists were checked against the extracted pages. Balagurusamy 6e (offset +12) fills King's gap in pattern and series drills. Moffat is a scanned copy, so its pages are cited by printed number only.
- **The 2026 final was read in full.** It gives 50% of marks to Block 1 units and leans on output tracing and short programs.
- **Recurring items:** pre/post increment traces, loop conversion, `?:` rewrites, arrays of structs with files, call by value vs reference, strings without the library, and the password-strength checker.
- **Gaps:**
  - Tower of Hanoi is not in the searchable local books.
  - The CSE 113 2025 paper and the CSE 113 CTs were not found or extracted.
  - Only 3 of 49 previous-year pages were sampled.
  - The Lab Final 2022 papers contain Java and C++ questions, so treat them as C practice only.
  - The Neso playlist and the King answers site still need a browser check.
  - LeakSanitizer is unsupported on this Windows build. AddressSanitizer works.
- **Decision needed:** whether the 20-pomodoro project sits on top of the 65-pomodoro budget or inside it.
