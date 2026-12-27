# CSE CU — 1st Semester, Rebuilt
**Living syllabus · v1.3 · issued 2026-12-27 · next revision: after Block 1 (2027-01-18)**

This is a re-engineered version of the University of Chittagong B.Sc. (Engg.) CSE
1st semester (OBE curriculum, 2024–26 sessions). The **content** stays faithful to the
official syllabus. The **delivery, pacing, assessment and grading** are redesigned on the
model of MIT and Harvard courses, for one student studying alongside their 4th semester.

> Revision rule: this document is updated after every completed block (3 weeks).
> Each revision bumps the version, records what changed in the [Revision log](#9-revision-log),
> and re-plans the remaining blocks from actual progress and grades.

---

## 1. Programme at a glance

| | |
|---|---|
| Courses | CSE 111, CSE 113, CSE 114, CSE 116, EEE 121, EEE 122, MAT 133, MAT 135 (20 credits) |
| Duration | 10 weeks, Saturday to Friday (63 counted study days), plus rest days, the Eid holiday and a final-exam week |
| Start / end | Mon 2026-12-28 → Thu 2027-03-18 (restarted from Day 1; see §1.1) |
| How work is paced | **By the week, not the day.** Each Saturday you choose the courses for the week (at least two); their work is handed in by Friday. How much you do on a day is up to you (§7) |
| A day | A **mini-goal** in **2 subjects** (3 if you ask, never more). Work with a stopwatch and break when your mind starts to wander (often 40–50 min). No timers |
| Load | About **16 h of focus a week** on average (≈ 146 h over the programme), shared by subject as in §2 |
| Environment | Windows. C: LLVM-MinGW `gcc`, `lldb`, `mingw32-make`. Shell: Git Bash. Circuits: simulators |
| Resources | English only. See [`RESOURCES.md`](RESOURCES.md) |

### 1.1 Calendar

| Week | Days | Dates | Notes |
|---|---|---|---|
| W01 | 1–5 | Mon 2026-12-28 → Fri 2027-01-01 | Short first week |
| W02 | 6–12 | Sat 01-02 → Fri 01-08 | |
| W03 | 13–19 | Sat 01-09 → Fri 01-15 | CT 1 and Lab Test 1, by the usual pace |
| W04 | 20–24 | Sat 01-16 → Fri 01-22 | Rest Mon 01-18 and Tue 01-19 (syllabus v1.4). Projects start |
| W05 | 25–31 | Sat 01-23 → Fri 01-29 | |
| W06 | 32–38 | Sat 01-30 → Fri 02-05 | Midterm and Lab Test 2, by the usual pace |
| W07 | 39–43 | Sat 02-06 → Fri 02-12 | Rest Wed 02-10 and Thu 02-11 (syllabus v1.5) |
| W08 | 44–50 | Sat 02-13 → Fri 02-19 | |
| W09 | 51–57 | Sat 02-20 → Fri 02-26 | |
| W10 | 58–63 | Sat 02-27 → Thu 03-04 | CT 2; catching up. Last day for sets and tests: Thu 03-04 |
| Eid holiday | — | Fri 03-05 → Sat 03-13 | Eid al-Fitr is expected about 03-10. Light revision only if you wish; project polish |
| **Finals week** | F1–F5 | Sun 2027-03-14 → Thu 03-18 | **Fixed.** 5 theory finals, 3 lab finals. **Projects due Thu 03-18, 23:59** |
| Results | — | Fri 2027-03-19 | Final grades, project bonuses, recognitions. Syllabus v2.0 (archive) |

**Sets.** Every course is nine sets of work (topics: `schedule/calendar.pdf`; units: §3, where Block 1 = Sets 1–3, Block 2 = Sets 4–6,
Block 3 = Sets 7–9). A course moves to its next set in a week when you choose it; the others wait, without penalty.
For attendance, the three blocks are Days 1–21, 22–42 and 43–63 (§5).

**Fresh start (student's decision, 2026-12-27).** Day 1 is Mon 2026-12-28 and everything begins again from Week 1. The
December attempt (Days 1–5 of the old count) is kept in `archive/attempt-1/` and counts for nothing here.
**Days are counted, not scheduled.** One day per calendar day; rest days and the holiday are not counted.
**Each week ends on Friday at 23:59**: the problem sets, lab tasks and quizzes of the courses you chose are due then.
The printable calendar with the topics of every week is `schedule/calendar.pdf`; the current week's list is
`schedule/week-NN.pdf`; how a day is planned is in §7.

### 1.2 Breathers
You may call a breather whenever you need one. Tell Claude in advance when you can.
A breather day counts as **absent** (see §5); the 75% rule leaves room for about 15 of them in the programme.
Because weeks are self-paced, a breather does not move any work; only a deadline that falls on the breather day
moves by +1 day without penalty.

---

## 2. How time is allocated

Weights reflect **credit hours × how weak the foundation is × how much later semesters depend on it**.
Sizes are still counted in **pomodoro units ("pom" = about 25 min of focused work)**. That is only a unit of size,
so 6 pom ≈ 2.5 h. It is never a timer.
Self-ratings at intake (0–5): CSE 111 = 3, C (113/114) = 2, CSE 116 = 3, EEE = 1, MAT 133 = 0, MAT 135 = 0.

| Subject pair | Learning + problem sets | Share | Why |
|---|---|---|---|
| CSE 113 + 114 (C) | 65 pom (≈ 27 h) | 25% | Everything later (DS, algorithms, OS, systems) runs on it. Rated 2 |
| MAT 135 Calculus | 50 | 20% | Largest syllabus. Rated 0. Feeds probability, signals, ML, graphics |
| MAT 133 Discrete | 45 | 18% | Rated 0. The language of algorithms and theory |
| EEE 121 + 122 | 45 | 18% | Rated 1. Feeds digital logic and electronics |
| CSE 111 Intro CS | 25 | 10% | Rated 3, so it needs consolidation more than first learning |
| CSE 116 Tools | 25 | 10% | Rated 3. Also practised daily (Git, terminal, Vim) |
| **Total learning** | **255** | | |
| Assessments | ≈ 42 | | Diagnostic, 6 weekly quizzes, CT 1, Midterm, Lab Tests, CT 2 |
| Projects | ≈ 54 | | Mostly Blocks 2–3. Four of the six projects are written in C, so they double as C practice |
| **Grand total** | **351** | | |

**Topic tiers.** Every study unit is tagged:
- **Core**: must master. It is exam-critical and needed in later semesters. Target ≥ 80% on related questions.
- **Standard**: solid working knowledge. You can solve typical exam problems.
- **Enrichment**: survey only. Read or watch once and know what it is; it is not heavily examined here.

Tiers are how 20 credits fit into 146 hours honestly: depth goes where it pays off.

---

## 3. Course content

> Detailed unit lists (IDs, tiers, size estimates in pom units, exact chapters and pages) for every course are in
> §3.1–3.6. They are generated from the source maps in each course's `research/` folder.

### 3.1 CSE 111 Introduction to Computer Science
Source map (chapters, pages, exercises, past-paper analysis): [`CSE_111/research/source-map.md`](CSE_111/research/source-map.md).
Size per block (pom): B1 8 · B2 9 · B3 8

| Block | ID | Unit | CLO | Tier | Pom |
|---|---|---|---|---|---|
| 1 | I-1.1 | Central ideas: data vs information vs code, abstraction, modularity, algorithms, programming, creativity | 1 | Core | 0.5 |
| 1 | I-1.2 | Device classes and infrastructure (mobile, IoT, embedded, cloud clusters); generations, 5th gen, ULSI, technological singularity | 2 | Standard (exam: Core for generations) | 0.5 |
| 1 | I-1.3 | Computational thinking: decomposition, pattern recognition, abstraction, algorithm design; flowchart/pseudocode | 4 | Core | 0.5 |
| 1 | I-1.4 | Number systems and conversions: any base ↔ decimal, binary ↔ octal/hex, fractions, invalid-numeral check | 1 | Core | 1.5 |
| 1 | I-1.5 | Signed/unsigned integers, sign-magnitude, 1's and 2's complement, overflow; binary add/sub/mul; **complement ("additive") subtraction in any base** incl. base 7, meaning of the end carry | 1 | Core | 1.5 |
| 1 | I-1.6 | Floating point: normalisation, excess/bias, IEEE 754 single and double | 1 | Standard | 0.5 |
| 1 | I-1.7 | Text: ASCII-7/8 and ordering, Unicode code points, **UTF-8 by hand**, EBCDIC, **BCD, zoned and packed decimal**, Gray code | 1, 5 | Core | 1 |
| 1 | I-1.8 | Images and sound (raster vs vector, pixels, colour/grayscale depth, sampling); logic, shift and arithmetic operations on bit patterns (masks) | 1, 5 | Standard | 0.5 |
| 1 | I-1.9 | Boolean algebra and gates: laws, De Morgan, minterms/maxterms, SOP/POS, 3–4 variable K-map, **NAND-only and NOR-only circuits**, half/full adder | 1 | Core | 1.5 |
| 2 | I-2.1 | Machine organisation: anatomy/block diagram, CPU (ALU, CU, registers, `ADD A,B` walk-through), instruction cycle, system bus (address/data/control), multicore and why more processors are not always faster, GPU | 2 | Core | 2 |
| 2 | I-2.2 | Memory: hierarchy, RAM/ROM types (SRAM/DRAM, PROM/EPROM/EEPROM), cache, interleaving, cost per bit | 2 | Core | 1 |
| 2 | I-2.3 | Storage and I/O: HDD geometry and capacity, access time vs transfer rate, SSD vs HDD, optical; I/O devices (keyboard path, scanner, OMR, OCR, LED vs LCD, printers); interrupts and DMA | 2 | Core | 2 |
| 2 | I-2.4 | OS role: kernel, drivers, program/process/thread, user vs kernel mode, memory management (uni-/multiprogramming) | 2 | Core | 1 |
| 2 | I-2.5 | Virtualisation (hypervisors, VMs) and containers | 2 | Standard | 0.5 |
| 2 | I-2.6 | Directory structures, file systems, physical vs logical drives, partition tables (MBR/GPT), boot process and boot managers | 2, 5 | Standard | 1 |
| 2 | I-2.7 | Programming systems: high- vs machine-level, compiler, interpreter, JIT, assembler, linker, loader; errors (syntax/run-time/logic), testing vs debugging; editors, IDEs, LSP, debuggers | 3 | Core | 1.5 |
| 3 | I-3.1 | Programming paradigms: procedural, OO, functional, declarative; language generations | 3 | Core | 1 |
| 3 | I-3.2 | ADTs, algorithm correctness and efficiency, Big-O, linear vs binary search; design an algorithm for a scenario | 1, 4 | Core | 1.5 |
| 3 | I-3.3 | Networks: layering, OSI vs TCP/IP, protocols, addressing (MAC/IP/port), IPv4 vs IPv6, DNS/domains, hub/switch/bridge/router/gateway, point-to-point vs end-to-end, wireless (Bluetooth, IR, satellite), Internet/intranet/extranet | 2, 6 | Core | 2 |
| 3 | I-3.4 | Security and privacy: malware types, public-key crypto (concept and toy RSA), best practices and tools | 6 | Standard | 1 |
| 3 | I-3.5 | Text vs binary files, file formats, pipes and power tools (`grep`, `sort`, `uniq`, `wc`, `cut`), archiving and compression (`tar`, `gzip`, lossless vs lossy) | 5 | Standard | 1 |
| 3 | I-3.6 | Regular expressions (character classes, anchors, quantifiers, groups) | 5 | Standard | 0.5 |
| 3 | I-3.7 | Mock final under 2026 rules (answer all 6, with ORs) and review | all | Core | 1 |

### 3.2 CSE 113 + CSE 114 Structured Programming (C)
Source map (chapters, pages, exercises, past-paper analysis): [`CSE_113/research/source-map.md`](CSE_113/research/source-map.md).
Size per block (pom): B1 22 · B2 22 · B3 21

| Block | ID | Unit | CLO | Tier | Pom |
|---|---|---|---|---|---|
| 1 | C-1.1 | Toolchain and compile cycle (`gcc -Wall -Wextra -std=c17 -g`, reading errors, `lldb` basics); program structure, `main`, comments | 1, 5 | Core | 2 |
| 1 | C-1.2 | Identifiers, keywords, tokens; basic types and ranges, modifiers; constants (`#define`, `const`); `sizeof` | 1 | Core | 2 |
| 1 | C-1.3 | Formatted I/O: `printf`/`scanf` conversion specs, field width/precision, escape sequences, `scanf` pitfalls | 1 | Core | 2 |
| 1 | C-1.4 | Expressions and operators: arithmetic, `/` and `%` on ints, assignment, compound, `++`/`--` (pre/post), relational, logical, conditional `?:`, precedence and associativity, implicit conversion and casts | 1 | Core (exam-heavy) | 3 |
| 1 | C-1.5 | Selection: `if`/`else`, cascaded `if`, nested `if`, `switch` (fall-through, `break`), `?:` rewrites | 1 | Core (exam-heavy) | 3 |
| 1 | C-1.6 | Loops: `while`, `for`, `do-while`, `break`/`continue`, nested loops, loop conversion, patterns and series | 1 | Core (most exam-heavy) | 4 |
| 1 | C-1.7 | Functions: definition, prototype, parameters (call by value), `return`, library functions (`math.h`, `ctype.h`), `exit` | 2 | Core | 3 |
| 1 | C-1.8 | Scope and storage: local, global (external), `static` local, blocks | 2 | Core | 1 |
| 1 | C-1.9 | Recursion: factorial, Fibonacci, power (fast exponentiation), GCD, sum of series, Tower of Hanoi; recursive vs iterative; tracing call stacks | 2 | Core (exam-heavy) | 2 |
| 2 | C-2.1 | 1D arrays: declare, initialise, traverse, max/min, frequency count, linear search | 3 | Core | 3 |
| 2 | C-2.2 | 2D arrays: matrix input/output, add, multiply, diagonal sum, transpose | 3 | Core | 2 |
| 2 | C-2.3 | Arrays and functions; bubble/selection sort; binary search | 3 | Core | 2 |
| 2 | C-2.4 | Pointers: `&`, `*`, pointer assignment, pointers as arguments (swap; "call by reference"), pointers as return values, `const`, `NULL` | 3 | Core | 3 |
| 2 | C-2.5 | Pointer arithmetic; pointers and arrays; array name as pointer; pointers and 2D arrays | 3 | Core | 2 |
| 2 | C-2.6 | Strings: literals vs arrays, `scanf("%s")` vs `fgets`, `<string.h>`, manual `strlen`/`strcpy`/`strcmp`/concat/reverse, palindrome, case conversion, arrays of strings, `argv` | 3 | Core (exam-heavy) | 4 |
| 2 | C-2.7 | `typedef`; structures, nested structures, arrays of structures, structures and functions/pointers (`->`); padding and alignment | 3 | Core (exam-heavy) | 3 |
| 2 | C-2.8 | Unions, enumerations, tagged union (enum + union) | 3 | Standard | 1 |
| 2 | C-2.9 | Integration: student information system (array of structs, sort by field, search by roll) | 3 | Core | 2 |
| 3 | C-3.1 | Pointers to pointers, `void *` and casts with pointers, function pointers (`qsort` comparator) | 3, 4 | Standard | 2 |
| 3 | C-3.2 | Dynamic memory: `malloc`/`calloc`/`realloc`/`free`, dynamic strings and arrays, leaks, dangling pointers, AddressSanitizer | 4 | Core | 3 |
| 3 | C-3.3 | Linked lists: insert, delete, search, traverse, free | 4 | Core | 3 |
| 3 | C-3.4 | Files: streams, `stdin`/`stdout`/`stderr`, redirection, `fopen` modes, `fprintf`/`fscanf`/`fgets`/`fputs`, text vs binary, `fread`/`fwrite`, `feof` pitfalls | 4 | Core (exam-heavy) | 4 |
| 3 | C-3.5 | Bitwise operators, shifts, masking (set/clear/toggle/test), hex/binary tracing, bit-fields | 4 | Core | 2 |
| 3 | C-3.6 | Preprocessor: `#include`, object- and function-like macros, parenthesisation and side-effect pitfalls, conditional compilation, include guards | 5 | Core | 2 |
| 3 | C-3.7 | Multi-file programs: headers, `extern`, separate compilation, Makefile (`mingw32-make`) | 5 | Core | 2 |
| 3 | C-3.8 | Error handling and testing: return codes, `errno`/`perror`, `assert`, simple test functions | 5 | Standard | 1 |
| 3 | C-3.9 | Standard and external libraries survey; storage classes and declarations recap | 5 | Enrichment | 1 |
| 3 | C-3.10 | Exam rehearsal: one timed past paper plus error review | all | Core | 1 |

The C project (~20 pom) comes from the project budget, not from these 65.

### 3.3 CSE 116 System and Software Tools Lab
Source map (chapters, pages, exercises, past-paper analysis): [`CSE_116/research/source-map.md`](CSE_116/research/source-map.md).
Size per block (pom): B1 8 · B2 9 · B3 8

| Block | ID | Unit | CLO | Tier | Pom |
|---|---|---|---|---|---|
| 1 | T-1.1 | OS families, Unix history, Unix philosophy | 1 | Core | 1 |
| 1 | T-1.2 | Power-user computing: terminals, shells, CLI vs GUI, control keys | 1 | Standard | 0.5 |
| 1 | T-1.3 | Reading technical texts and manual pages | 1 | Core | 1 |
| 1 | T-1.4 | Finding information online and judging reliability | 1 | Standard | 0.5 |
| 1 | T-1.5 | Filesystem navigation: `pwd ls cd mkdir cp mv rm rmdir`, absolute/relative paths, `.` `..` `~` | 1 | Core | 1.5 |
| 1 | T-1.6 | Viewing and counting: `cat less head tail wc echo`, wildcards | 1 | Core | 1 |
| 1 | T-1.7 | Redirection and pipes: `>`, `>>`, `<`, `2>`, `\|`, `sort`, `uniq` (preview) | 1 | Core | 1 |
| 1 | T-1.8 | Basic Git daily workflow: `config init status add commit log diff push`, `.gitignore` intro | 2 | Core | 1.5 |
| 2 | T-2.1 | Programming environments: compiler toolchain, IDE vs editor + terminal, PATH | 3 | Core | 1 |
| 2 | T-2.2 | Vim I: modes, motion, edit, save (vimtutor ch. 1) | 3 | Core | 1.5 |
| 2 | T-2.3 | Vim II: text objects, visual mode, search and replace, `.vimrc` | 3 | Standard | 1 |
| 2 | T-2.4 | GNU core utilities tour, `find`, `xargs` | 1 | Core | 1 |
| 2 | T-2.5 | Regular expressions and `grep` | 1 | Core | 1.5 |
| 2 | T-2.6 | `sed` and `awk` | 1 | Core | 1.5 |
| 2 | T-2.7 | Pipelines that solve a problem (word frequency, data cleaning) | 1 | Standard | 1 |
| 2 | T-2.8 | Compression and archiving: `tar gzip bzip2 xz unzip` (`zip` missing) | 1 | Core | 0.5 |
| 3 | T-3.1 | Debugging with LLDB (instead of gdb) | 3 | Core | 2 |
| 3 | T-3.2 | Build systems: GNU make (`mingw32-make`) | 3 | Core | 1.5 |
| 3 | T-3.3 | Git branching and merging | 2 | Core | 1.5 |
| 3 | T-3.4 | Merge conflicts and undoing things | 2 | Core | 1 |
| 3 | T-3.5 | Remotes, `.gitignore`, history, pull requests | 2 | Core | 1 |
| 3 | T-3.6 | Shell scripting basics (variables, `$1`, `if`, `for`, exit status) | 1 | Standard | 1 |
| 3 | T-3.7 | OverTheWire Bandit, levels 0–10 | 1 | Enrichment | (outside budget) |

T-3.7 (OverTheWire Bandit) is optional enrichment outside the budget. Permissions, processes/job control and package managers wait for WSL (Git Bash cannot show them).

### 3.4 EEE 121 + EEE 122 Electrical Engineering
Source map (chapters, pages, exercises, past-paper analysis): [`EEE_121/research/source-map.md`](EEE_121/research/source-map.md).
Size per block (pom): B1 12 · B2 10 · B3 11

| Block | ID | Unit | CLO | Tier | Pom |
|---|---|---|---|---|---|
| 1 | E-1.1 | Quantities, SI units and prefixes; charge, voltage, current, resistance; sources; passive elements (R, L, C overview) | 1 | Standard | 1 |
| 1 | E-1.2 | Ohm's law; power and energy; resistor power rating | 1, 2 | Core | 1.5 |
| 1 | E-1.3 | Series circuits, KVL, voltage-divider rule (VDR), ground/subscript notation ($V_{ab}$, $V_b$) | 2 | Core | 2 |
| 1 | E-1.4 | Parallel circuits, KCL, current-divider rule (CDR) | 2 | Core | 1.5 |
| 1 | E-1.5 | Series-parallel (compound) circuits; loaded dividers; bridge networks | 2 | Core | 1.5 |
| 1 | E-1.6 | Practical sources, source conversion; branch-current method | 2 | Core | 1.5 |
| 1 | E-1.7 | Mesh (incl. supermesh) and nodal (incl. supernode) analysis; determinants/Cramer | 2, 3 | Core | 3 |
| 2 | E-2.1 | Superposition (and why it fails for power) | 2 | Core | 1.5 |
| 2 | E-2.2 | Thevenin and Norton equivalents | 2 | Core | 2.5 |
| 2 | E-2.3 | Maximum power transfer; reciprocity | 2 | Standard | 1 |
| 2 | E-2.4 | Capacitors: capacitance, series/parallel, energy; inductors: inductance, series/parallel, energy | 1 | Standard | 1.5 |
| 2 | E-2.5 | RC charging and discharging; time constant $\tau = RC$; $v_C$, $i_C$ sketches | 3 | Core | 2 |
| 2 | E-2.6 | RL storage and decay; $\tau = L/R$ | 3 | Standard | 1.5 |
| 3 | E-3.1 | AC generation; sinusoid parameters (peak, p-p, period, frequency, $\omega$); phase lead/lag | 3 | Core | 1.5 |
| 3 | E-3.2 | Average and RMS (effective) values; proof of $V_{rms} = V_m/\sqrt{2}$ | 3 | Core | 1 |
| 3 | E-3.3 | Complex numbers (rectangular/polar, conversions, arithmetic) and phasors | 5 | Core | 2 |
| 3 | E-3.4 | R, L, C response to sinusoids; reactance; frequency response of R, L, C | 3 | Core | 1.5 |
| 3 | E-3.5 | Impedance and admittance; series, parallel and series-parallel ac circuits; phasor diagrams | 3, 5 | Core | 2 |
| 3 | E-3.6 | Average (real), reactive and apparent power; power triangle; power factor (leading/lagging) | 4 | Core | 1.5 |
| 3 | E-3.7 | Series and parallel resonance; quality factor $Q$; bandwidth and selectivity | 4 | Standard | 1.5 |

Plus labs and review per block (EEE 122): Block 1 labs L-1.1–L-1.3 (3); Block 2 labs L-2.1–L-2.2, past-paper set and timed test (5); Block 3 labs L-3.1–L-3.3 and final past-paper set (4). Lab plan: `EEE_121/research/source-map.md` §6.

### 3.5 MAT 133 Discrete Mathematics
Source map (chapters, pages, exercises, past-paper analysis): [`MAT_133/research/source-map.md`](MAT_133/research/source-map.md).
Size per block (pom): B1 15 · B2 15 · B3 15

| Block | ID | Unit | CLO | Tier | Pom |
|---|---|---|---|---|---|
| 1 | D-1.1 | Propositions, connectives, truth tables, conditionals (converse, contrapositive, inverse) | 2 | Core | 2 |
| 1 | D-1.2 | Logical equivalence, laws of the algebra of propositions, tautology and satisfiability ("logical truth") | 2 | Core | 2.5 |
| 1 | D-1.3 | Predicates, quantifiers, nested quantifiers, negating quantified statements, translating English | 2 | Core | 2.5 |
| 1 | D-1.4 | Sets: notation, subsets, power set, Cartesian product, set operations and identities, element-wise proofs | 1 | Core | 2 |
| 1 | D-1.5 | Functions: injective, surjective, bijective, inverse, composition, floor and ceiling | 1 | Core | 2 |
| 1 | D-1.6 | Relations: properties (ref/sym/antisym/trans), representation, closures (reflexive, symmetric, transitive; Warshall) | 1 | Core | 2 |
| 1 | D-1.7 | Equivalence relations and partitions; partial orders, Hasse diagrams | 1 | Core (equiv.) / Standard (posets) | 1.5 |
| 1 | D-1.8 | Cardinality of infinite sets: countable sets, Cantor's diagonal argument | 1 | Standard | 0.5 |
| 2 | D-2.1 | Rules of inference; proof methods: direct, contrapositive, contradiction, cases, iff, counterexample | 2 | Core | 2.5 |
| 2 | D-2.2 | Ordinary induction, strong induction, well ordering | 2 | Core | 3 |
| 2 | D-2.3 | Recursive definitions and structural induction | 2 | Standard | 1.5 |
| 2 | D-2.4 | State machines, the invariant principle, partial correctness and termination | 2 | Standard | 1.5 |
| 2 | D-2.5 | Counting rules: sum, product, generalized product, bijection, division; counting sequences and subsets | 3 | Core | 2 |
| 2 | D-2.6 | Permutations, combinations, repetition (MISSISSIPPI-type), binomial theorem | 3 | Core | 2 |
| 2 | D-2.7 | Pigeonhole principle | 3 | Core | 1 |
| 2 | D-2.8 | Inclusion–exclusion and combinatorial proofs | 3 | Core (I–E) / Standard (comb. proofs) | 1.5 |
| 3 | D-3.1 | Recurrences: setting up, linear homogeneous and non-homogeneous with constant coefficients | 3 | Core | 2 |
| 3 | D-3.2 | Ordinary generating functions: closed forms, using them to count and to solve recurrences | 3 | Standard | 1 |
| 3 | D-3.3 | Asymptotic growth: $O$, $\Omega$, $\Theta$, $o$, $\sim$ | 3 | Core | 1 |
| 3 | D-3.4 | Graphs: terminology, degree and handshake, special graphs, bipartite, isomorphism, representations, connectivity | 4 | Core | 2 |
| 3 | D-3.5 | Euler circuits and paths, Hamiltonian cycles | 4 | Core | 1 |
| 3 | D-3.6 | Planarity, Euler's formula, Kuratowski; graph colouring | 4 | Standard | 1.5 |
| 3 | D-3.7 | Trees and rooted trees: terminology, $n-1$ edges, expression trees and traversals, DFS/BFS spanning trees; plus shortest path (Dijkstra) and MST (Prim), which are examined in 2023 | 4 | Core | 2 |
| 3 | D-3.8 | Divisibility, gcd and Euclid's algorithm, primes, fundamental theorem of arithmetic, prime number theorem (statement) | 5 | Core | 2 |
| 3 | D-3.9 | Congruences, linear congruences, inverses, CRT, Fermat's little theorem, RSA overview | 5 | Core | 2.5 |

Shortest paths (Dijkstra) and minimum spanning trees (Prim) are added to D-3.7 because the 2023 final examined them.

### 3.6 MAT 135 Calculus and Analytic Geometry
Source map (chapters, pages, exercises, past-paper analysis): [`MAT_135/research/source-map.md`](MAT_135/research/source-map.md).
Size per block (pom): B1 17 · B2 17 · B3 16

| Block | ID | Unit | CLO | Tier | Pom |
|---|---|---|---|---|---|
| 1 | M-1.0 | Prerequisite refresher: functions, inverse, domain/range; limit laws; derivative rules (product, quotient, chain, implicit, inverse trig, log differentiation) | 1 | Core | 3 |
| 1 | M-1.1 | Real numbers: bounds, sup/inf, completeness (LUB); ε-neighbourhoods, interior/isolated/accumulation points, open/closed sets; countable vs uncountable | 1 | Core (sup/inf, neighbourhoods) / Enrichment (countability) | 2 |
| 1 | M-1.2 | Limits and continuity formally: ε–δ, one-sided limits, continuity and differentiability of piecewise functions | 1 | Core | 2 |
| 1 | M-1.3 | Sequences and series: convergence, geometric/telescoping, nth-term, integral, comparison, limit comparison, ratio, root, alternating; absolute vs conditional; lim sup / lim inf | 2 | Core (tests) / Enrichment (lim sup) | 2.5 |
| 1 | M-1.4 | Derivatives modelling change: velocity/acceleration, related rates, critical points, first/second derivative tests, concavity, inflection, curve sketching, optimisation | 1 | Core | 2.5 |
| 1 | M-1.5 | IVT, Rolle's theorem, Mean Value Theorem (statement, verification, finding $c$) | 1–2 | Core | 1.5 |
| 1 | M-1.6 | Indeterminate forms and L'Hôpital's rule (incl. $0^0$, $1^\infty$, $\infty-\infty$) | 1 | Standard | 1 |
| 1 | M-1.7 | Successive differentiation, $n$th derivatives, Leibniz's theorem ($y_n$ relations) | 1 | Standard | 1 |
| 1 | M-1.8 | Power series, radius/interval of convergence; Taylor/Maclaurin series; Taylor's theorem with remainder | 2 | Core | 1.5 |
| 2 | M-2.1 | Antiderivatives, indefinite integrals, substitution | 4 | Core | 2 |
| 2 | M-2.2 | Riemann sums, definite integral as a limit of sums, FTC I and II | 4 | Core | 2 |
| 2 | M-2.3 | Techniques: by parts, trig integrals, trig substitution, partial fractions, completing the square | 4 | Core | 3.5 |
| 2 | M-2.4 | Reduction formulas ($\int\tan^n x$, $\int\sin^n x$), Wallis' formula; beta–gamma (survey) | 4 | Standard (reduction/Wallis) / Enrichment (beta–gamma) | 1.5 |
| 2 | M-2.5 | Area between curves | 4 | Core | 1 |
| 2 | M-2.6 | Arc length (Cartesian); parametric and polar curves: area and arc length (cycloid, cardioid) | 4 | Core | 2.5 |
| 2 | M-2.7 | Double integrals over rectangles (iterated, Fubini); polar double integrals | 4 | Standard | 1.5 |
| 2 | M-2.8 | Triple integrals; cylindrical and spherical coordinates; volumes | 4 | Standard | 2 |
| 2 | M-2.9 | Mixed review: past-paper Q3/Q5/Q6-type set | 4 | Core | 1 |
| 3 | M-3.1 | ODE basics and modelling: order/degree, solutions, IVPs, slope fields; exponential growth/decay, Newton cooling, logistic | 5 | Core | 2 |
| 3 | M-3.2 | First-order techniques: separable, linear (integrating factor), exact, homogeneous, Bernoulli, substitution $u=x+y$ | 5 | Core | 3 |
| 3 | M-3.3 | Existence and uniqueness; autonomous equations, phase line, equilibria and stability | 5 | Standard | 1.5 |
| 3 | M-3.4 | Systems as models: predator–prey, SIR epidemic, phase plane (qualitative) | 5 | Enrichment | 1 |
| 3 | M-3.5 | 2D: change of axes (translation, rotation), pair of straight lines, general second-degree equation, classifying and reducing conics (focus, directrix, latus rectum) | 3 | Core | 3 |
| 3 | M-3.6 | 3D basics: coordinates, direction cosines/ratios, projection, collinear/coplanar points | 3 | Core | 1.5 |
| 3 | M-3.7 | Planes and lines in 3D; shortest distance between skew lines | 3 | Core | 2 |
| 3 | M-3.8 | Sphere, cone, cylinder, surfaces of revolution, quadrics; homogeneous coordinates | 3 | Enrichment | 1 |
| 3 | M-3.9 | Final mixed review (timed half paper) | all | Core | 1 |

Second-order constant-coefficient ODEs and partial derivatives appear only in the old MAT 131/231 papers: Enrichment, outside the 50 pom.

---

## 4. Evaluation system

### 4.1 Why it looks like this
At the university, a single final exam decides 72% of the grade. MIT and Harvard courses
spread the weight over steady work instead. For example:
- MIT 6.042J (Mathematics for CS, Spring 2015): problem sets 15%, midterms 10% each, final **25%**.
- MIT 18.01 (Calculus, Fall 2006): problem sets 250, exams 400, final 250 of 900 points (final **≈ 28%**).
- Harvard Math 21a: homework 20–25%, two midterms 20% each, final **30–35%**.
  One offering let the final score replace a lower midterm.
- Harvard Math 1a (2021): homework 30%, two midterms 15% each, projects 10%, final **30%**.
- Harvard CS50 (2025): problem sets **60%**, final project 15%, checks for understanding 10%, attendance 10%, quizzes 5%.

This programme follows the same pattern: **no single assessment is worth more than 30%**, and
weekly work is worth the most.

### 4.2 Theory courses: CSE 111, CSE 113, EEE 121, MAT 133, MAT 135

| Component | Weight | Details |
|---|---|---|
| Problem sets | **25%** | 9 psets (Sets 1–9), each due in the week you take it. Open book, own work. Lowest one dropped |
| Weekly quizzes | **10%** | 6 quizzes (with Sets 1, 2, 4, 5, 7, 8), 12–15 min each, closed book. Lowest one dropped |
| CT 1 | **10%** | Once Set 3 is done, in a week you choose (usual pace: by Fri 2027-01-15). 35 min. Sets 1–3 |
| Midterm | **15%** | Once Set 6 is done, in a week you choose (usual pace: by Fri 2027-02-05). 50 min. Sets 1–6 |
| CT 2 | **10%** | Once Set 9 is done, by Thu 2027-03-04. 35 min. Sets 7–9 |
| Final exam | **30%** | Finals week. 2 h. Cumulative, weighted toward Blocks 2–3 |

**Final-replacement rule** (as in Harvard Math 21a): if your Final percentage is higher than
your lowest of CT 1 / Midterm / CT 2, it replaces that one score. A bad day early on
can be fixed by learning the material by the end.

### 4.3 Lab courses: CSE 114, CSE 116, EEE 122

| Component | Weight | Details |
|---|---|---|
| Weekly lab tasks | **45%** | 9 tasks (one per set). Graded on correctness, design and style (CS50 axes), plus a short self-viva write-up: "explain how it works and why". Lowest one dropped |
| Weekly quizzes | **10%** | The subject pair's weekly quiz (the C quiz counts for CSE 113 and 114; the EEE quiz counts for 121 and 122; CSE 116 has its own Tools quiz) |
| Lab Test 1 | **10%** | After Set 3, in a week you choose. 30 min timed practical |
| Lab Test 2 | **10%** | After Set 6, in a week you choose. 30 min timed practical |
| Lab final | **25%** | Finals week. Timed practical (1–1.5 h) + 10-min oral viva with Claude |

### 4.4 Grading scale (Harvard letter grades and 4.0 grade points; common US cutoffs)

| % | ≥ 93 | 90–92.99 | 87–89.99 | 83–86.99 | 80–82.99 | 77–79.99 | 73–76.99 | 70–72.99 | 67–69.99 | 63–66.99 | 60–62.99 | < 60 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Grade | A | A− | B+ | B | B− | C+ | C | C− | D+ | D | D− | E (fail) |
| Points | 4.00 | 3.67 | 3.33 | 3.00 | 2.67 | 2.33 | 2.00 | 1.67 | 1.33 | 1.00 | 0.67 | 0 |

- **Programme GPA** = credit-weighted mean of grade points, using the official credits
  (CSE 111 3, CSE 113 3, CSE 114 2, CSE 116 2, EEE 121 3, EEE 122 1, MAT 133 3, MAT 135 3).
- **Pass** = D− or better. **Mastery target** = B+ or better in every course.
- Grades are computed in [`GRADEBOOK.md`](GRADEBOOK.md) after every graded item, so you always know where you stand.

### 4.5 Where questions come from (question-design policy)
Every quiz, CT, midterm, lab test and final is built from **real, standard questions**.
There are no invented trick questions and nothing harder or stranger than a real exam would ask.

1. **Basis: CU past papers.** Semester finals, previous-year questions, CTs, quizzes and lab
   tests in `library/01_Past_Papers/`. They set the style, marks per part and difficulty. The 2025–2026
   OBE papers count most because they match the current syllabus.
2. **Calibration: MIT, Harvard and other top universities.** For example MIT OCW 6.042J/6.1200J,
   18.01/18.02/18.03, 6.002, Harvard CS50 and Math 1a/21a, plus Stanford, Berkeley, CMU and UBC (CLP) problem sets and
   exams. These are used where they test the same syllabus outcome at a comparable level.
3. **Standard textbook exercises** from the course's Primary books (King, Rosen/MCS, Floyd/Boylestad,
   Thomas/Stewart, Kernighan & Pike, etc.).

Rules:
- Each paper aims for about **60% CU-style, 25% top-university-style and 15% textbook** questions.
  Every question is tagged with its basis, e.g. `[CU 2025 Q2(c), adapted]`, `[MIT 6.042 F10 PS3]`,
  `[Rosen 8e §5.1 #12]`.
- Questions are adapted (numbers or functions changed) so the paper can't be answered from memory, but
  they keep the original's method and level.
- Weekly quizzes test only content that has been taught. CTs, the midterm and finals follow the
  CU format: sections, "answer any N", marks in the margin. They are scaled to the shorter time.
- A question that turns out to be ambiguous or out of syllabus is voided and the paper is rescaled.

### 4.6 How assessments run
- **Papers** (psets, lab sheets, quizzes, tests, finals) are PDFs set like a CU question paper.
- **Answers** are written in Word (the day's file will do) and code is submitted as `.c` files, all left in `inbox/` under any name. Claude sorts them.
- **Problem sets and lab sheets** are made for the courses you choose, handed out that Saturday in `assessments/Wnn/`, and due on
  Friday at 23:59. Solutions are released only after you submit.
- **Graded work is weekly, never daily.** Answers may come in on any day and can be changed until Friday; they are marked once, at the
  Saturday check-in.
- **Sets and tests not taken** have no mark while they wait. Those still open after Thu 2027-03-04 count as 0 (the lowest pset, lab task and quiz are dropped as usual).
- **Quizzes, CTs, the Midterm and Finals** are released **on demand**. Ask for a subject's quiz once you have finished
  its set, and for a CT or lab test in the week you chose for it; say "release Week N quiz C" (or CT 1, etc.). Claude writes the paper then, so there is nothing to peek at.
  Work timed and closed book, then submit a Word file or photos of handwritten work.
  Claude grades with written feedback and writes your weak spots into `PROGRESS.md`.
- **Lab tasks** are submitted as code, or as a simulator report in Word, together with the self-viva answers in Word.
- **Late work**: up to 24 h late costs 20%. After that it gets 0, unless a declared breather moved the deadline.
- **Honour code**: handing work in states *"I worked on this myself, within the stated rules."* There is nothing to write each time.
  On psets, using books and notes is allowed; copying a worked solution is not. Asking Claude for a hint is allowed but
  is noted: Claude records the hints it gave, and you mention any from elsewhere ("hint used on Q3"). Hints are never penalised; hiding them breaks the code.

---

## 5. Attendance (tracked, not graded, but enforced)

**Attendance is earned by a report, not by a clock** (student's rule). Each evening, or before you ask for the
next day's plate at the latest, you report the day: leave your work in `inbox/` and tell Claude you are done. Claude signs the attendance.
The report answers the **"Tonight"** section of the day's sheet. Claude reads the case,
may push back with questions (the argument), then gives a verdict with a one-line reason in [`ATTENDANCE.md`](ATTENDANCE.md).

| Status | The report shows… | Counts as |
|---|---|---|
| **Present** | The mini-goal reached, **or** sustained, honest work on it with evidence (the work turned out harder than planned) | 1 |
| **Partial** | Real work, but clearly below the agreed goal without a reason that holds up, or the evidence is missing | 0.5 |
| **Absent** | No report, token effort, or a breather | 0 |
| Assessment | Present if a quiz, CT or test was taken that day, and it counts toward that day's case | 1 |

What makes a case convincing: the output files themselves; your stopwatch times, if you mention them; a closed-book
recall (what you learned, in your own words); the day's check questions answered **before** looking anything up; and an
honest line on what slipped. A thin day with honest, sustained effort beats a long day with no evidence.
If you disagree with a verdict, both views go in a footnote; the verdict stays.

- **Block rule:** below **75%** of a block's counted days (16 of 21) → **Block Retake**. Before the next
  block starts, you redo the missed days' content and the block's CT/test (taking the rest days and,
  if needed, pushing the calendar back). The original score is replaced by the retake score, capped at 80%.
- **Programme rule:** below **75% overall (48 of 63 days)** → every course is marked
  **E (Attendance)** and the programme must be retaken from the first block that broke the rule.
- Rest days, the Eid holiday and finals week are not counted in the denominator.

---

## 6. Projects (one per subject pair), graded as a bonus

| # | Subject pair | Project (final choice made at the start of Block 2) |
|---|---|---|
| P1 | CSE 111 | Recommended: **`bitsx` bits explorer** in C (number bases, complements, IEEE 754, UTF-8) |
| P2 | CSE 113 + 114 | Recommended: **Student Records Manager** (multi-file C, structs, files, dynamic memory, Makefile, Git) |
| P3 | CSE 116 | Recommended: **shell toolkit for this study repo** (stats on notes, logs and attendance) |
| P4 | EEE 121 + 122 | Recommended: **mesh/nodal solver** in C by Gaussian elimination, checked against LTspice |
| P5 | MAT 133 | Recommended: **number-theory and toy RSA tool** in C (gcd, modular inverse, fast exponentiation) |
| P6 | MAT 135 | Recommended: **Euler vs RK4 ODE solver** in C for exponential, logistic and SIR models |

Full specifications, milestones and rubrics are in [`projects/README.md`](projects/README.md).
All projects are due **Thu 2027-03-18, 23:59**, the last day of finals.

### 6.1 Bonus rule
Each project is scored 0–100 against its rubric (correctness, design, documentation, demo/viva).
The bonus is added to **every course in that pair**:

$$\text{bonus} = \max\left(0,\ \frac{P - 50}{10}\right)\ \text{percentage points} \quad (\text{max } +5)$$

| Project score P | ≤ 50 | 60 | 70 | 78 | 85 | 90 | 100 |
|---|---|---|---|---|---|---|---|
| Bonus | 0 | +1 | +2 | +2.8 | +3.5 | +4 | **+5** |

Example: a course grade of 78% (C+) with a project score of 85 becomes 81.5% (B−).
The course total is capped at 100%.

### 6.2 Recognition (awarded regardless of the cap)
| Recognition | Requirement |
|---|---|
| **Project Merit** | P ≥ 80 |
| **Project Distinction** | P ≥ 90 |
| **Highest Distinction** | Course grade ≥ 97% before the bonus **and** P ≥ 90. This is the award for a perfect main grade, where the bonus can't raise the number |
| **Programme Honours** | Programme GPA ≥ 3.67 and attendance ≥ 90% |

Recognitions appear on the transcript in `GRADEBOOK.md`.

---

## 7. How a week and a day work

**Saturday: you choose.** Claude shows how every course stands: which is furthest along, which has not been taken for a long time, and which
needs attention to be ready for the finals. Then you say which courses to take this week (at least two) and whether to sit a test. A general
answer is enough. The same day Claude makes those courses' tasks and hands them out: the list `schedule/week-NN.pdf` and the papers in
`assessments/Wnn/`. You can add, drop or swap a course later.

**The daily part is yours.** A day counts for attendance only (§5); how much you finish is your own wish. What matters is that the week's graded
work is in by Friday.

**The day's sheet is ready before you start.** Claude prepares it, with a ready Word file in `inbox/`, when it closes the day before
(or whenever you ask **"what's on today's plate?"**). It is a one-day sheet, `schedule/day-NN.pdf`:
1. **Today's mini-goal**: one or two sentences on what you will be able to do by tonight, and why it matters.
2. **Two subjects** (the minimum) from the week's courses. Claude suggests which, from what is least complete and longest untouched, and says why;
   you can always take others, or ask for a third.
   Subjects: CSE 111 · C (CSE 113 + 114) · CSE 116 · EEE (121 + 122) · MAT 133 · MAT 135.
3. **For each subject**: the content (what to learn), where (exact source), and how (the strategy).
4. **Stretch** (if you want more) and **lighter** (if the day is short): what to add or drop.
5. **Tonight**: what to report to earn the attendance (§5).

**You learn from people.** Study is based on real books, papers, recorded courses and YouTube teachers: each topic names a book section and,
where there is a good one, a lecture by a named teacher. Claude's sheets point to them and ask the questions; they do not replace them.

Then talk it over. Ask *"what will I actually be able to do after this?"*; say **more** or **less**, and the plan is
re-cut until it feels like a real accomplishment that you can still finish. The shares in §2 guide
what Claude suggests; the choice is yours.

**While working:** start a stopwatch (not a timer) and work until your mind starts to wander, often 40–50 min. Then
take a real break, note the minutes, and go again. There is no set number of sittings.

**Learning method** (evidence-based, unchanged):
- **Retrieval practice:** attempt before reading the solution. Start each subject with 2–3 minutes of recall of its last session, from memory.
- **Spaced review:** each topic resurfaces after 1, 3, 7 and 21 days (Claude folds these into the day plans).
- **Interleaving:** two subjects a day, rotating through the week.
- An **error log** per course in `<COURSE>/sessions/error-log.md`.

**Evening:** leave the work in `inbox/` and tell Claude you are done. Claude files everything, gives tutor feedback, signs the
attendance, updates the records, backs up and prepares the next day. You have no paperwork.

---

## 8. Folder map

```
E:\1st_Semester\
  README.md            start here
  SYLLABUS.md          this document (living, versioned)
  RESOURCES.md         every resource, tagged Primary / Supplement / Reference, by block and week
  PROGRESS.md          topic status, weak spots, next actions
  ATTENDANCE.md        daily verdicts on your reports (the 75% rule)
  GRADEBOOK.md         every score, running grades, transcript
  inbox/               where you leave your work; the day's ready Word file waits here (local only)
  schedule/            calendar.pdf, week-NN.pdf (each week's list), day-NN.pdf (each day's sheet); src/ = their Markdown sources
  assessments/         W01..W10 papers as PDF (sources in Wnn/src/), bank/ (sets not yet taken), CTs, midterm, finals, with submissions and grading
  archive/             the December attempt, for reference only
  projects/            README (specs + rubrics) and one folder per project
  CSE_111 … MAT_135/   per course: README, research/, notes/, practice/, code/, sessions/
  tools/               helper scripts
  library/             books and past papers (LOCAL ONLY, never pushed to GitHub)
```

---

## 9. Revision log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-12-01 | First issue, after the intake interview |
| v1.0.1 | 2026-12-04 | Whole calendar moved +2 days (Day 1 = Sat 2026-12-05), because the Block 1 schedule was not ready by the original start date. Structure, weights and rules are unchanged. CSE 116 quiz source clarified. §3 course content filled from the six source maps; §6 recommended projects named |
| v1.0.2 | 2026-12-05 | §7: carry-over and subject-balance rule (late start on Day 1: P2–P7 moved to Day 2) |
| v1.1 | 2026-12-14 | **Self-paced redesign (student's request).** Fixed daily pomodoros removed: work is paced by the week, and each day gets a morning plan with a mini-goal in 2 subjects (3 on request, never more). Stopwatch, not timer. Attendance is earned by a daily report that Claude judges (§5). 2026-12-09 → 12-13 overlooked; Day 5 = 2026-12-14; W01 extended to Sun 12-20; calendar +9 days (finals Sun 02-21 → Thu 02-25). Diagnostic pre-test made optional. Weights, content and assessments unchanged |
| v1.2 | 2026-12-27 | **Fresh start (student's request).** Day 1 = Mon 2026-12-28, Week 1 from the beginning; three even blocks of 21 days (63 in all, 48 needed); finals after Eid al-Fitr (Sun 03-14 → Thu 03-18). Daily sheets, week lists, problem sets and lab sheets are PDFs in the style of CU question papers (sources in `src/` folders). Written work is submitted in Word (.docx), code as source files, all through `inbox/`. Content, weights and questions unchanged. All paperwork moved to Claude: you leave the work in `inbox/` and say you are done |
| v1.3 | 2026-12-27 | **You set the intake (student's request).** Weeks run Saturday to Friday (W01 is short; W10 added; finals, day count and attendance rule unchanged). Each Saturday: a progress report, then you choose the courses (at least two) and tests. Every course is nine sets that wait until chosen; open until 2027-03-04. Graded work is weekly, marked once; days are for attendance only. Two subjects a day, suggested by Claude, yours to override. Real human sources first |
