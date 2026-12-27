# Week 1 (W01): task list · due Sun 2026-12-20, 23:59

Self-paced (SYLLABUS v1.1 §7). Days 1–4 (Sat 12-05 → Tue 12-08) are already behind you; the rest of the week runs
**Mon 12-14 (Day 5) → Sun 12-20 (Day 11)**. Each morning, ask *"what's on today's plate?"* and Claude picks two
subjects from what is left here. Ticks are updated from your reports.

Size is in pom (1 pom ≈ 25 min of focus; a size, not a timer). What is left: **≈ 50 pom ≈ 21 h**, about 3 h a day
over 7 days. Fair share by subject (§2): C and MAT 135 get 3 days each, the other four get 2 (14 subject-days).
If the week starts to feel too heavy, say so: the items marked ↪ can move to W02 without hurting the graded work.

Books: **King** (C), **OSC1** (OpenStax Calculus 1), **Thomas** (Calculus 13e), **Rosen** (Discrete 8e) + **RosenSol**,
**Floyd** (Circuits 10e), **Fz** (Forouzan), **Fr** (Franchitti), **K** (Kernighan), **K&P** (UNIX Prog. Env.).
Full names and page offsets: [`block-1.md`](block-1.md#source-key-all-under-library-pdf-n--page-n-of-the-pdf-file-not-the-printed-number).
"PDF n" = page n of the PDF file.

## C (CSE 113 + 114): 3 days · ≈ 9 pom left
| ✓ | Unit | What | Source | Output |
|---|---|---|---|---|
| ✅ | C-1.1 | `hello.c`, compile cycle | King Ch 1–2 | `CSE_113/code/W01/hello.c` |
| ✅ | C-1.1 | Break it 5 ways, read the errors | King PDF 62–63 | `CSE_113/code/W01/errors.md` |
| ⬜ | C-1.2 | Variables, assignment, `scanf`, `#define`, identifiers, layout. Type `dweight.c`, `dweight2.c`, `celsius.c`. King Ex 4–10 | King §2.4–2.8 PDF 46–57; Ex PDF 62–63 | `CSE_113/code/W01/`, `CSE_113/practice/W01-C1.2.md` |
| ⬜ | C-1.2 | Types, ranges, `sizeof` → **`sizes.c`** (lab-c Task 1 item 3) | King Ch 7 §7.1–7.3 PDF 154–171, §7.6 PDF 180 | `CSE_113/code/W01/sizes.c` |
| ⬜ | C-1.3 | `printf`: conversion specs, width, precision, escapes. King Ex 1, 3 | King §3.1 PDF 66–75; Ex PDF 78 | `CSE_113/practice/W01-C1.3.md` |
| ⬜ | C-1.3 | `scanf` pitfalls; **receipt formatter** (lab-c Task 2); read a date `mm/dd/yyyy` | King §3.2 PDF 76–81; PP PDF 78–80 | `CSE_113/code/W01/receipt.c` |
| ⬜ | C-1.4 | Arithmetic, `/` and `%` on ints; **digits** (lab-c Task 3) | King §4.1–4.2 PDF 82–92; PP PDF 100 | `CSE_113/code/W01/digits.c` |
| ⬜ | graded | lab-c self-viva (V1–V…), cover note | `assessments/W01/lab-c.md` | `CSE_113/code/W01/viva.md` |
| ⬜ | graded | **pset-c** Q1–Q7 | `assessments/W01/pset-c.md` | `submissions/pset-c.md` |

## MAT 135 Calculus: 3 days · ≈ 8.5 pom left
| ✓ | Unit | What | Source | Output |
|---|---|---|---|---|
| ⬜ | M-1.0 | Refresher 1/3: functions, domain/range, inverses. OSC1 §1.4 Ex 183–228: pick 6 | OSC1 §1.1 PDF 16; §1.4 PDF 86–103; answers PDF 783 ff; 3B1B ch. 1 | `MAT_135/practice/W01-M1.0.md` |
| ⬜ | M-1.0 | Refresher 2/3: limit laws. OSC1 §2.3 Ex ~98–130: pick 6 | OSC1 §2.3 PDF 168–186 | same |
| ⬜ | M-1.0 | Refresher 3/3: product, quotient, chain, implicit, log differentiation (§3.3 pick 4, §3.6 pick 4), then the exit check (MAT 135 source map §5) | OSC1 §3.3 PDF 255–273, §3.6 PDF 295–306, §3.8 PDF 317–326 | same |
| ⬜ | M-1.2 | Limits precisely (ε–δ), one-sided limits | OSC1 §2.4 PDF 187–201; Thomas §2.3–2.4 PDF 91–106 | `MAT_135/notes/01-limits-continuity.md` |
| ⬜ | M-1.2 | Continuity; differentiability of piecewise functions (a CU favourite). Thomas §2.3 Ex 15–50 odd pick 4; §2.5 odd pick 4 | Thomas §2.5 PDF 107–117, §3.2 PDF 142–149 | `MAT_135/practice/W01-M1.2.md` |
| ⬜ | M-1.4 | Rate of change, velocity, acceleration. Thomas §3.4 odd pick 4 | Thomas §3.4 PDF 160–169 | `MAT_135/practice/W01-M1.4.md` |
| ⬜ | graded | **pset-mat135** Q1–Q7 | `assessments/W01/pset-mat135.md` | `submissions/pset-mat135.md` |

## MAT 133 Discrete: 2 days · ≈ 7.5 pom left
| ✓ | Unit | What | Source | Output |
|---|---|---|---|---|
| ⬜ | D-1.1 | Propositions, connectives, truth tables, converse/contrapositive/inverse (notes) | Rosen §1.1 PDF 24–36; Brehm 1.1.x | `MAT_133/notes/01-propositions.md` |
| ⬜ | D-1.1 | Rosen §1.1 Ex 2, 4, 12, 14, 20, 26, 30, 32, 34 | Rosen PDF 36–39; RosenSol PDF 4–8 | `MAT_133/practice/W01-D1.1.md` |
| ⬜ | D-1.2 | Logical equivalence, the laws, tautology, satisfiability (notes) | Rosen §1.3 PDF 49–61; Brehm 1.3.x | `MAT_133/notes/02-equivalence.md` |
| ⬜ | D-1.2 | Rosen §1.3 Ex 6, 8, 10, 12, 14, 18, 22, 24, 26, 66 | Rosen PDF 61–62; RosenSol PDF 13–18 | `MAT_133/practice/W01-D1.2.md` |
| ⬜ | D-1.3 | Start predicates and quantifiers (enough for pset Q7) | Rosen §1.4 PDF 63–70 | same |
| ⬜ | graded | **pset-mat133** Q1–Q7 | `assessments/W01/pset-mat133.md` | `submissions/pset-mat133.md` |

## EEE (121 + 122): 2 days · ≈ 8.5 pom left
| ✓ | Unit | What | Source | Output |
|---|---|---|---|---|
| ⬜ | E-1.1 | Charge, voltage, current, resistance, SI prefixes; the circuit. Floyd Ch 2 odd problems, pick 6 | Floyd §1-3 PDF 24–28 (skim); Ch 2 §2-2–2-6 PDF 43–69; probs PDF 86–90 | `EEE_121/practice/W01-E1.1.md` |
| ⬜ | E-1.2 | Ohm's law. Floyd §3-1 to 3-4; problems 1–27 odd | Floyd PDF 94–104, probs PDF 112–116; Khan-EE "Ohm's law" | `EEE_121/practice/W01-E1.2.md` |
| ⬜ | E-1.2 | Power, energy, power rating. Floyd §4-1 1–16, §4-2 17–25 (odd) | Floyd Ch 4 PDF 120–129; probs PDF 138–139 | same |
| ⬜ | E-1.3 | Series circuits and KVL. Floyd §5-1/5-2 1–14, §5-6 32–40 (odd) | Floyd §5-1–5-4 PDF 143–154, §5-6 PDF 158–161; probs PDF 185–192 | `EEE_121/practice/W01-E1.3.md` |
| ⬜ | L-1.1 | **Lab** (graded): V, I, R and Ohm's law in Tinkercad, then Falstad; the report | `assessments/W01/lab-eee.md`; `EEE_122/lab-report-template.md` | `EEE_122/labs/L-1.1-report.md` |
| ⬜ | graded | **pset-eee** Q1–Q5 | `assessments/W01/pset-eee.md` | `submissions/pset-eee.md` |

## CSE 111 Intro CS: 2 days · ≈ 5.5 pom left
| ✓ | Unit | What | Source | Output |
|---|---|---|---|---|
| ⬜ | I-1.1, I-1.2 | Data vs information vs code; abstraction; device classes; generations table (hardware, software, paradigm) | Fr §1.1 PDF 20–29; K §3.4 PDF 65–67; Fz §1.4 PDF 29–31; CS50 Week 0 | `CSE_111/notes/01-central-ideas.md` |
| ⬜ | I-1.3 | Computational thinking (4 pillars) on hostel billing; flowchart + pseudocode for a prime test | Fr §2.1 PDF 50–62; Fz §8.3 PDF 236–240 | `CSE_111/notes/02-computational-thinking.md` |
| ⬜ | I-1.4 | Number systems: any base ↔ decimal, binary ↔ octal/hex, fractions, invalid numerals. Fz P2-1–P2-27, pick 10 | Fz ch. 2 §2.2 PDF 38–54; probs PDF 58–62 | `CSE_111/practice/W01-I1.4.md` |
| ⬜ | graded | **pset-cse111** Q1–Q7 | `assessments/W01/pset-cse111.md` | `submissions/pset-cse111.md` |

## CSE 116 Tools: 2 days · ≈ 3 pom left
| ✓ | Unit | What | Source | Output |
|---|---|---|---|---|
| ✅ | T-1.5 | Part A: moving around the filesystem | MS-Shell; K&P | `CSE_116/code/W01/transcript.md` |
| ⬜ | T-1.8 | Part B: Git in a throwaway repo (B1–B8) | ProGit 1.1–1.7, 2.1–2.2 (skim) | same transcript |
| ⬜ | T-1.8 | Parts C and D: the programme repo (pull/push, ProGit 2.5); Missing Semester exercises | ProGit 2.5; MS-Shell; K&P §1.2–1.3 PDF 23–38 (skim) | same transcript |
| ⬜ | graded | Self-viva + cover note | `assessments/W01/lab-cse116.md` | `CSE_116/code/W01/viva.md` |

## End of week (any day once a subject is finished, at the latest Sun 12-20)
- ⬜ **Quizzes**, 12–15 min each, closed book, on demand: C · CSE 116 · MAT 135 · MAT 133 · EEE · CSE 111
  (say "release Week 1 quiz MAT 135" when that subject's list above is done).
- ⬜ Retrieval review: redo the week's error-log mistakes from memory.
- ⬜ Everything submitted → say **"grade W01"**.
- ↪ Diagnostic pre-test (ungraded, 75 min): optional, any time before CT 1.
