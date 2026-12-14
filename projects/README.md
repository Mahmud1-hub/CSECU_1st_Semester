# Projects (one per subject pair, graded as a bonus)

Compiled from §5–§7 "Project options" of each `<COURSE>/research/source-map.md`. See also [`../SYLLABUS.md`](../SYLLABUS.md) §6.

## Common rules
- **Final choice:** made at the start of Block 2, **Mon 2026-12-28**. ★ = the researcher's recommended option.
- **Due:** **Thu 2027-02-25, 23:59** (last day of finals).
- **Time:** 54 pom in total (1 pom ≈ 25 min of focus, about 22 h), mostly in Blocks 2–3, **outside** the learning budgets: **P2 = 14, P1/P3/P4/P5/P6 = 8 each**. The researchers sized some options larger (P2 ~20, others 8–10); scope the chosen option's "core" deliverables to fit and treat the rest as stretch goals. Four projects are in C, so they double as C practice.
- **Folder:** `projects/P<n>-<slug>/` (e.g. `projects/P2-student-records/`), with its own `README.md`, source, `Makefile` and tests. Commit often.
- **Bonus** (added to every course in the pair; course total capped at 100%):

$$\text{bonus} = \max\left(0,\ \frac{P - 50}{10}\right)\ \text{percentage points} \quad (\text{max } +5)$$

| Project score P | ≤ 50 | 60 | 70 | 78 | 85 | 90 | 100 |
|---|---|---|---|---|---|---|---|
| Bonus | 0 | +1 | +2 | +2.8 | +3.5 | +4 | +5 |

- **Recognitions** (regardless of the cap): Project Merit $P \ge 80$; Project Distinction $P \ge 90$; Highest Distinction = course grade ≥ 97% before the bonus **and** $P \ge 90$.

## Common rubric (P = 0–100)
| Criterion | Weight | What earns full marks |
|---|---|---|
| Correctness | 40 | Builds cleanly (`-Wall -Wextra`, no warnings); test cases pass, checked against hand-worked or book/exam answers |
| Design | 25 | Clear modules/functions, sensible data structures, input validation |
| Documentation | 20 | README (build/run, usage, sample output), write-up or reflection as required |
| Demo / viva | 15 | 5-minute demo; can explain every part and one bug found |

Where a map gives its own weights (P2, P5), they are shown below and map onto this rubric.

---

## P1 CSE 111 (8 pom, C)
| Option | Scope | Graded deliverables | Units |
|---|---|---|---|
| ★ A. `bitsx`: bits explorer | CLI: integer/real/string → binary/octal/hex; 8/16/32-bit unsigned, sign-magnitude, 1's and 2's complement with overflow flag; IEEE 754 single fields; UTF-8 bytes and code points; optional base-$r$ complement subtraction | `bitsx.c` + Makefile, clean with `-Wall -Wextra`; 20-case test table vs book answers (Fz P3-9–P3-20, W Ex. 40, 52); README with 3 output screenshots; 1-page reflection on a bug found with `lldb` | I-1.4–I-1.7, I-2.7 |
| B. `mgrep`: mini text tool | Line filter: literal match, `^`/`$`, `.` and `*`, flags `-i -c -n -v`; reads stdin | Source + Makefile; 15 tests diffed against `grep`; README on the matcher; pipeline demo with `sort`/`uniq`/`wc` | I-3.5, I-3.6, I-2.7 |
| C. `toycrypt` | Caesar encrypt/decrypt + brute-force breaker; toy RSA (gcd, modular inverse, modular exponentiation) | Source + Makefile; hand example matching output; README on why toy RSA is insecure; security checklist | I-3.4, I-1.4 |

## P2 CSE 113 + 114 (14 pom, C)
All options: ≥ 3 `.c` modules with headers, Makefile (`mingw32-make`), ≥ 10 meaningful Git commits, structs, dynamic memory, text **and** binary file I/O, `assert` tests, clean AddressSanitizer run.

| Option | Scope |
|---|---|
| ★ A. Student Records Manager | Menu CLI: add, list, search by roll, sort by CGPA/name (`qsort` + function pointers), update, delete; `realloc` dynamic array; binary `.dat` save/load; CSV export; text import |
| B. Shop Inventory and Billing | Items as tagged union with `enum`; linked list; discount rules (5/10/25%); bill to text file; stock in binary |
| C. Text Analyzer (mini `wc` + word frequency) | Files from `argv` or stdin; line/word/char counts; word frequency (linked list or hash table); flags as bit masks; `DEBUG` macro |

| Milestone | When | Pom | Deliverable | Weight |
|---|---|---|---|---|
| M0 Proposal | Block 2, week 2 | 1 | One-page README: features, struct design, modules | 5% |
| M1 Core in memory | End of Block 2 | 6 | Single-file working menu over a fixed array of structs; Git repo | 25% |
| M2 Memory + files | Block 3, weeks 1–2 | 7 | Dynamic array or list; binary save/load; text export; no ASan errors | 30% |
| M3 Engineering | Block 3, week 3 | 5 | Modules + headers + Makefile; `assert` tests; error handling | 25% |
| M4 Demo and review | Before finals | 1 | 5-minute demo, reflection on bugs | 15% |

## P3 CSE 116 (8 pom, shell/make/Git)
| Option | Scope | Graded deliverables | Units |
|---|---|---|---|
| ★ A. Study-repo toolkit | Bash scripts for this repo: `stats.sh`, `pomo.sh`, `attendance.sh` (warn < 75%), `backup.sh` (dated `tar -czf`, excluding `library/`) | Scripts with `--help` and exit codes; README with sample output; test run on a copy; feature branch merged by PR; 5-minute demo | T-1.5–T-1.8, T-2.4–T-2.8, T-3.3–T-3.6 |
| B. C build and debug kit | Makefile (`all clean run debug test`), `test.sh` diffing outputs, debug log of 3 planted bugs found with lldb | Incremental Makefile; `make test` passes; lldb transcripts; `feature/*` branches with one resolved merge conflict; `.gitignore` | T-2.1–T-2.2, T-3.1–T-3.5 |
| C. Text-processing pipeline | Public text dataset: word frequency, longest lines, per-chapter counts, CSV stats with `awk`; script + Makefile rebuilding reports | `report.sh` + Makefile; generated report `.md`; explanation per pipeline stage; Git history | T-2.4–T-2.8, T-3.2, T-3.6 |

## P4 EEE 121 + 122 (8 pom, C + LTspice)
All options deliver: (a) 1-page design note; (b) C source, no warnings with `gcc -Wall -Wextra`; (c) test table of C output vs hand calculation vs LTspice for ≥ 3 circuits; (d) README with build/run steps; (e) 5-minute demo or recorded walkthrough.

| Option | Scope | C component | Validation | Stretch |
|---|---|---|---|---|
| ★ A. Mesh/Nodal solver | Read a netlist-like file (R, independent V and I sources); build $G\mathbf{v}=\mathbf{i}$ or $R\mathbf{i}=\mathbf{v}$ | Gaussian elimination with partial pivoting; 2D arrays; file I/O | Exam circuits (2021 Fig. 1, 2026 Q4c) vs hand and LTspice `.op` | MNA for voltage sources; Thevenin between two nodes |
| B. RC/RL transient calculator | $v(t)$, $i(t)$ tables, time to target; CSV output | `math.h`, loops, CSV | vs LTspice `.tran` data | Euler method vs exact |
| C. RLC resonance explorer | Sweep $f$: $Z$, $\lvert I\rvert$, phase, pf; find $f_0$, BW, $Q$ | `complex.h` or own complex struct | vs LTspice `.ac` and the PYQ resonance question | Power triangle, pf-correction capacitor |

## P5 MAT 133 (8 pom, C)
Design late Block 2, build in Block 3. Every option reproduces hand-worked past-exam problems.

| Option | Scope | Exam problems to reproduce | Pom |
|---|---|---|---|
| ★ A. Number theory and RSA toy | gcd (Euclid), extended Euclid, modular inverse, fast modular exponentiation, linear congruences, CRT, Fermat test (pseudoprime 341), toy RSA ($p, q < 2^{16}$), shift cipher, check digit | 2026 Q6c, Q6d, OR (CRT, $2^{100} \bmod 13$); 2024 Q4c, Q4e; 2023 Q2a–d, Q3a–b | 8–9 |
| B. Graph toolkit | Adjacency matrix from file; degrees, handshake; BFS/DFS components; bipartite test; Euler check + Hierholzer; walks via $A^k$; Warshall; stretch Dijkstra, Prim | 2024 Q6a, 6b, 6d, 8a; 2023 Q5c, Q7a–c, Q8d; 2026 Q5a | 9–10 |
| C. Logic and counting explorer | Truth tables, tautology/satisfiability for postfix formulas (≤ 4 variables); brute-force counters verifying closed forms (MISSISSIPPI, no-adjacent subsets, inclusion–exclusion) | 2026 Q2-OR a–c, Q4-OR a; 2023 Q1b, Q4b; 2016 Q2b | 8–10 |

| Deliverable | Weight |
|---|---|
| Source + Makefile, `gcc -std=c11 -Wall -Wextra` clean | 15% |
| Correctness: ≥ 10 test cases incl. the exam problems, expected outputs worked by hand first | 35% |
| Write-up (1–2 pp.): theorem behind each function, one exam-style proof | 25% |
| Demo transcript + reflection | 15% |
| Code quality: functions, comments, input validation | 10% |

## P6 MAT 135 (8 pom, C)
Build with `gcc -std=c11 -Wall -Wextra -O2 x.c -lm`; plots via CSV. Default: A in Block 3; B if starting in Block 2.

| Option | Scope | Graded deliverables | Pom | Units |
|---|---|---|---|---|
| ★ A. ODE solver: Euler vs RK4 | $P'=kP$ (2026 Q5b data), logistic, SIR; compare with exact solutions; error vs $h$, observed order 1 vs 4 | `ode.c` with generic `step(f, t, y, h)`; error table with observed order; CSV + SIR graph; 1-page report linking to phase line/stability | 9–10 | M-3.1–M-3.4 |
| B. Numerical integration error study | Riemann sums, trapezoid, Simpson on 2025 Q5b, 2026 Q3a and an arc length (2026 Q6b) vs exact; error vs $n$ | `integrate.c` with function pointers; error table and observed orders (1, 2, 4); arc-length and polar-area routines vs hand answers; short report | 8–9 | M-2.2, M-2.6 |
| C. Taylor-series approximator | $e^x$, $\sin x$, $\ln(1+x)$ by Maclaurin sums with Lagrange remainder stop rule; compare with `<math.h>`; divergence for $\lvert x\rvert > 1$ | `taylor.c`; terms needed vs $\varepsilon$ and $x$; remainder bound vs actual error plot; report on radius of convergence | 8 | M-1.3, M-1.8 |
