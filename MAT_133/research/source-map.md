# MAT 133 Discrete Mathematics: Source Map

Prepared by the researcher, 2026-12-04. This serves CLOs 1–5 of the OBE syllabus (`library/00_Official/`).
Budget: **45 pomodoros** (25 min each) for learning and problem sets, 15 per 21-day block. The project (8–10 pomodoros) is counted separately.
Calendar: Block 1 runs Sat 2026-12-05 → Fri 2026-12-25. Block 2 runs Mon 2026-12-28 → Sun 2027-01-17. Block 3 runs Wed 2027-01-20 → Tue 2027-02-09. Finals are Fri 2027-02-12 → Tue 2027-02-16.

**Abbreviations and page conventions (verified by extracting the running headers):**
- **MCS** = `library/MAT_133_Discrete_Math/Lehman, Leighton, Meyer - Mathematics for Computer Science (MIT, 2018).pdf`. **PDF page = printed page + 8**, checked at printed pp. 5, 52, 112, 296, 342, 440, 512, 592, 632, 656, 752 and 1002. Problems for each chapter are at the chapter end and are numbered "Problem c.n".
- **Rosen** = `library/MAT_133_Discrete_Math/Rosen - Discrete Mathematics and Its Applications (8th ed).pdf`. **PDF page = printed page + 23**, checked at printed pp. 2, 7, 122, 127, 602 and 677. Exercises sit at the end of each section.
- **RosenSol** = `library/MAT_133_Discrete_Math/Rosen - Discrete Mathematics - Even-numbered Solutions.pdf`. **PDF page = printed page + 3.** Its numbering matches the 8e (spot-checked: 2.3 Ex 2, 9.6 Ex 2). Use it to check even-numbered exercises.
- **SDB** = Stein–Drysdale–Bogart (2010). **LPV** = Lovász–Pelikán–Vesztergombi. Both are Reference only in this map.
- Tiers: **Core** = must master; it is exam-critical and used later in algorithms, data structures and theory. **Standard** = know it and be able to solve the usual problems. **Enrichment** = survey only.
- "pom" = pomodoro. Each unit's pom count includes its problem set.

## 1. Study units (teaching order, by block)

Teaching order note: inside Block 1, logic comes **before** sets. Set, relation and function definitions are written with $\forall$, $\exists$, $\Rightarrow$ and $\iff$, and the exam asks for "element-wise logical" set proofs, so the student needs logic first.

| ID | Unit | CLO | Tier | Pom |
|----|------|-----|------|-----|
| **Block 1 (15 pom)** |||||
| D-1.1 | Propositions, connectives, truth tables, conditionals (converse, contrapositive, inverse) | 2 | Core | 2 |
| D-1.2 | Logical equivalence, laws of the algebra of propositions, tautology and satisfiability ("logical truth") | 2 | Core | 2.5 |
| D-1.3 | Predicates, quantifiers, nested quantifiers, negating quantified statements, translating English | 2 | Core | 2.5 |
| D-1.4 | Sets: notation, subsets, power set, Cartesian product, set operations and identities, element-wise proofs | 1 | Core | 2 |
| D-1.5 | Functions: injective, surjective, bijective, inverse, composition, floor and ceiling | 1 | Core | 2 |
| D-1.6 | Relations: properties (ref/sym/antisym/trans), representation, closures (reflexive, symmetric, transitive; Warshall) | 1 | Core | 2 |
| D-1.7 | Equivalence relations and partitions; partial orders, Hasse diagrams | 1 | Core (equiv.) / Standard (posets) | 1.5 |
| D-1.8 | Cardinality of infinite sets: countable sets, Cantor's diagonal argument | 1 | Standard | 0.5 |
| **Block 2 (15 pom)** |||||
| D-2.1 | Rules of inference; proof methods: direct, contrapositive, contradiction, cases, iff, counterexample | 2 | Core | 2.5 |
| D-2.2 | Ordinary induction, strong induction, well ordering | 2 | Core | 3 |
| D-2.3 | Recursive definitions and structural induction | 2 | Standard | 1.5 |
| D-2.4 | State machines, the invariant principle, partial correctness and termination | 2 | Standard | 1.5 |
| D-2.5 | Counting rules: sum, product, generalized product, bijection, division; counting sequences and subsets | 3 | Core | 2 |
| D-2.6 | Permutations, combinations, repetition (MISSISSIPPI-type), binomial theorem | 3 | Core | 2 |
| D-2.7 | Pigeonhole principle | 3 | Core | 1 |
| D-2.8 | Inclusion–exclusion and combinatorial proofs | 3 | Core (I–E) / Standard (comb. proofs) | 1.5 |
| **Block 3 (15 pom)** |||||
| D-3.1 | Recurrences: setting up, linear homogeneous and non-homogeneous with constant coefficients | 3 | Core | 2 |
| D-3.2 | Ordinary generating functions: closed forms, using them to count and to solve recurrences | 3 | Standard | 1 |
| D-3.3 | Asymptotic growth: $O$, $\Omega$, $\Theta$, $o$, $\sim$ | 3 | Core | 1 |
| D-3.4 | Graphs: terminology, degree and handshake, special graphs, bipartite, isomorphism, representations, connectivity | 4 | Core | 2 |
| D-3.5 | Euler circuits and paths, Hamiltonian cycles | 4 | Core | 1 |
| D-3.6 | Planarity, Euler's formula, Kuratowski; graph colouring | 4 | Standard | 1.5 |
| D-3.7 | Trees and rooted trees: terminology, $n-1$ edges, expression trees and traversals, DFS/BFS spanning trees; plus shortest path (Dijkstra) and MST (Prim), which are examined in 2023 | 4 | Core | 2 |
| D-3.8 | Divisibility, gcd and Euclid's algorithm, primes, fundamental theorem of arithmetic, prime number theorem (statement) | 5 | Core | 2 |
| D-3.9 | Congruences, linear congruences, inverses, CRT, Fermat's little theorem, RSA overview | 5 | Core | 2.5 |

Block totals: Block 1 = 15, Block 2 = 15, Block 3 = 15.

**If time runs short, cut in this order:** D-1.8 down to Cantor's diagonal argument only, then D-3.2, then D-2.4, then D-3.6 (planarity part), then combinatorial proofs in D-2.8. Never cut a Core unit.

## 2. Source map per unit

**Main choice for Block 1: Rosen is the Primary source.** It has more worked examples per idea than MCS, has even-numbered solutions for self-checking, and the 2026 semester final borrows Rosen's wording directly. For example, final Q3(b) ("A discrete mathematics class contains 1 Math major who is a freshman, 12 Math majors who are sophomores …") is Rosen 1.5 Ex 16, printed p. 70 = PDF 93. MCS is the second reading, for rigour.
Below, "Rosen p. 1–16 [PDF 24–39]" means printed pages, with the PDF pages in brackets. Exercise numbers are the section's end-of-section exercises. **Bold** exercises are the minimum set to do. Even-numbered exercises can be checked in RosenSol.

### Block 1: verified page ranges

| Unit | Primary (Rosen 8e) | Exercises (Rosen) | RosenSol | Second read (MCS) | MCS problems |
|------|--------------------|-------------------|----------|-------------------|--------------|
| D-1.1 Propositions, truth tables | §1.1, p. 1–16 [PDF 24–39]; exercises begin p. 13 [PDF 36] | **2, 4, 12, 14, 20, 26, 30, 32, 34**, 10, 16, 18, 24, 36 | §1.1 [PDF 4–8] | §3.1, p. 48–52 [PDF 56–60] | 3.1, 3.2 (practice), 3.3 (class) |
| D-1.2 Equivalence, laws, tautology, satisfiability | §1.3, p. 26–39 [PDF 49–62]; exercises begin p. 38 [PDF 61] | **6, 8, 10, 12, 14, 18, 22, 24, 26, 66**, 16, 20, 32, 62, 64 | §1.3 [PDF 13–18] | §3.3–3.5, p. 54–63 [PDF 62–71] (validity, the algebra of propositions, SAT) | 3.10, 3.11, 3.12, 3.14 (practice), 3.18, 3.19 |
| D-1.3 Predicates, quantifiers, nested quantifiers | §1.4, p. 40–59 [PDF 63–82]; exercises begin p. 56 [PDF 79]. §1.5, p. 60–72 [PDF 83–95]; exercises begin p. 68 [PDF 91] | 1.4: **2, 8, 10, 12, 14, 24, 32, 34, 42**, 44. 1.5: **2, 10, 14, 16, 24, 28, 30, 32**, 38 | §1.4 [PDF 19–23], §1.5 [PDF 24–28] | §3.6, p. 63–68 [PDF 71–76] | 3.26–3.33 (practice) |
| D-1.4 Sets, operations, identities | §2.1, p. 121–132 [PDF 144–155]; exercises begin p. 131 [PDF 154]. §2.2, p. 133–146 [PDF 156–169]; exercises begin p. 144 [PDF 167] | 2.1: **2, 8, 12, 22, 26, 30, 34**, 20. 2.2: **4, 12, 14, 16, 20, 22, 26**, 36, 38 | §2.1 [PDF 41–43], §2.2 [PDF 44–49] | §4.1, p. 103–108 [PDF 111–116]: element-wise proofs | 4.1, 4.2 (practice), 4.3–4.5 (class) |
| D-1.5 Functions | §2.3, p. 147–164 [PDF 170–187]; exercises begin p. 161 [PDF 184] | **2, 10, 12, 14, 20, 22, 32, 38**, 34, 44 | §2.3 [PDF 50–57] | §4.3–4.4, p. 109–115 [PDF 117–123] | 4.16–4.21 (practice) |
| D-1.6 Relations, representation, closures | §9.1, p. 599–610 [PDF 622–633]; exercises begin p. 608 [PDF 631]. §9.3, p. 621–627 [PDF 644–650]; exercises begin p. 626 [PDF 649]. §9.4, p. 628–637 [PDF 651–660]; exercises begin p. 637 [PDF 660] | 9.1: **2, 4, 6, 10, 16, 22, 26, 30**, 44. 9.3: **2, 4, 8, 18**. 9.4: **10, 26, 28** (Warshall) | §9.1 [PDF 233–238], §9.3 [PDF 241–243], §9.4 [PDF 244–246] | §10.11 "Summary of Relational Properties", p. 447–449 [PDF 455–457]. MCS does not treat closures as a topic, so Rosen §9.4 is the only local source for them. | n/a |
| D-1.7 Equivalence relations, partial orders | §9.5, p. 638–649 [PDF 661–672]; exercises begin p. 646 [PDF 669]. §9.6, p. 650–664 [PDF 673–687]; exercises begin p. 662 [PDF 685] | 9.5: **2, 12, 14, 26, 36, 42**, 44. 9.6: **2, 14, 20, 22, 32, 34** | §9.5 [PDF 247–251], §9.6 [PDF 252–259] | §10.6, p. 439–442 [PDF 447–450]; §10.10, p. 445–447 [PDF 453–455] | 10.27, 10.28, 10.55, 10.56 (practice) |
| D-1.8 Cardinality, Cantor | §2.5, p. 179–187 [PDF 202–210]; exercises begin p. 186 [PDF 209] | **2, 4, 6, 28**, 10, 20 | §2.5 [PDF 63–65] | §8.1, p. 296–305 [PDF 304–313] (deeper; diagonal argument) | 8.1–8.10 (practice; pick 3) |

Why MCS is not the Primary in Block 1: MCS Ch. 3–4 are terse and expect proof maturity, so a 0/5 start needs Rosen's examples first. Use MCS §3.3–3.4 and §4.1 for the "algebra of propositions" view and for element-wise set proofs, which are exam-relevant (Final 2026 Q1(a)).

### Blocks 2–3: section level
Page ranges below are worked out from each book's table of contents plus the verified offsets (+8 for MCS, +23 for Rosen). Section starts are reliable. **Exercise numbers: verify before the block starts.** Some locations were spot-checked by text search: Rosen MISSISSIPPI-type examples in §6.5 [PDF 468–478]; the prime number theorem in §4.3 [PDF 299–300]; the Chinese remainder theorem and Fermat's little theorem in §4.4 [PDF 314–321].

| Unit | Primary (and why) | Location | Second read | Exercises |
|------|-------------------|----------|-------------|-----------|
| D-2.1 Inference and proof methods | **Rosen** (its terms modus ponens and hypothetical syllogism appear in the exam) | §1.6 p. 73–83 [PDF 96–106]; §1.7 p. 84–95 [PDF 107–118]; §1.8 p. 96–114 [PDF 119–137] | MCS Ch. 1, p. 5–19 [PDF 13–27] | Rosen even exercises; verify before Block 2 |
| D-2.2 Induction, strong induction, WOP | **Rosen** for templates and many sum or divisibility drills; MCS for depth | Rosen §5.1 p. 331–353 [PDF 354–376]; §5.2 p. 354–364 [PDF 377–387] | MCS Ch. 5 p. 137–156 [PDF 145–164]; Ch. 2 (WOP) p. 29–33 [PDF 37–41] | verify before Block 2 |
| D-2.3 Recursive definitions, structural induction | **Rosen** (gentler examples) | §5.3 p. 365–380 [PDF 388–403] | MCS §7.1 p. 217–221 [PDF 225–229] | verify |
| D-2.4 Invariants, program correctness | **MCS** (the invariant principle is MCS's framing and Rosen lacks it) | MCS §6.1–6.3 p. 173–187 [PDF 181–195] | Rosen §5.5 p. 393–397 [PDF 416–420] | verify |
| D-2.5 Counting rules | **MCS** (the syllabus wording "bijection, division rule, generalized product" is MCS's Ch. 15) | MCS §15.1–15.5 p. 655–667 [PDF 663–675] | Rosen §6.1 p. 405–419 [PDF 428–442] | Rosen 6.1 evens for drill |
| D-2.6 Permutations and combinations, binomial theorem | **Rosen** (drill volume) | §6.3 p. 428–436 [PDF 451–459]; §6.4 p. 437–444 [PDF 460–467]; §6.5 p. 445–456 [PDF 468–479] | MCS §15.6–15.7 p. 667–676 [PDF 675–684] | verify |
| D-2.7 Pigeonhole | **Rosen** | §6.2 p. 420–427 [PDF 443–450] | MCS §15.8 p. 676–685 [PDF 684–693] | verify |
| D-2.8 Inclusion–exclusion, combinatorial proofs | **MCS** for both ideas in one place | MCS §15.9–15.10 p. 685–694 [PDF 693–702] | Rosen §8.5–8.6 p. 579–591 [PDF 602–614] | Rosen 8.5–8.6 evens |
| D-3.1 Linear recurrences | **Rosen** (characteristic-root method, step by step) | §8.1 p. 527–539 [PDF 550–562]; §8.2 p. 540–552 [PDF 563–575] | MCS §22.3 p. 1002–1009 [PDF 1010–1017] | verify before Block 3 |
| D-3.2 Generating functions | **Rosen** (its table of standard OGFs matches the exam's "closed form" questions) | §8.4 p. 563–578 [PDF 586–601] | MCS Ch. 16 p. 735–751 [PDF 743–759] | verify |
| D-3.3 Asymptotics | **Rosen** | §3.2 p. 216–230 [PDF 239–253] | MCS §14.7 p. 630–? [PDF 638–]; verify the end page | verify |
| D-3.4 Graph basics, connectivity | **Rosen** (broader, with many drawn examples) | §10.1–10.4 p. 673–727 [PDF 696–750] | MCS §12.1–12.8 p. 501–525 [PDF 509–533] | verify |
| D-3.5 Euler and Hamilton | **Rosen** | §10.5 p. 728–742 [PDF 751–765] | MCS §12.9 p. 523–525 [PDF 531–533] | verify |
| D-3.6 Planarity, colouring | **Rosen** | §10.7 p. 753–761 [PDF 776–784]; §10.8 p. 762–770 [PDF 785–793] | MCS Ch. 13 p. 575–599 [PDF 583–607]; MCS §12.6 p. 514–519 [PDF 522–527] | verify |
| D-3.7 Trees, traversals | **Rosen** (§11.1 terminology is exactly what Final 2026 Q5(c) asks) | §11.1 p. 781–792 [PDF 804–815]; §11.3 p. 808–820 [PDF 831–843]; §11.4 p. 821–834 [PDF 844–857] | MCS §12.11 p. 527–535 [PDF 535–543] | verify |
| D-3.8 Divisibility, gcd, primes | **Rosen** | §4.1 p. 251–259 [PDF 274–282]; §4.3 p. 271–289 [PDF 294–312] | MCS §9.1–9.4 p. 341–358 [PDF 349–366] | verify |
| D-3.9 Congruences, CRT, Fermat, RSA | **Rosen** | §4.4 p. 290–302 [PDF 313–325]; §4.6 p. 310–323 [PDF 333–346] | MCS §9.6–9.11 p. 362–381 [PDF 370–389] | verify |

**Reference only:** SDB (good problem-driven chapters on counting, induction and number theory/RSA; not mapped page by page). LPV (an elegant enrichment read for counting and graphs; not mapped). The two Bangla *Combinatorics-e Hatekhori* volumes are Reference only, as the student chose English-only resources.

## 3. External resources

All of these are free and in English. Checked on 2026-12-04 (titles fetched from the pages unless noted).

| Resource | URL | Tag | Strategy |
|----------|-----|-----|----------|
| **Kimberly Brehm: "Discrete Math I (Rosen)"** (YouTube playlist; Class Central lists it as "Discrete Math I (Entire Course)", about 80 videos) | https://www.youtube.com/playlist?list=PLl-gb0E4MII28GykmtuBXNUNoej-vY5Rz | **Primary (video)** for Blocks 1–3 | Videos are numbered by **Rosen section** (e.g. "Discrete Math - 1.1.1 Propositions, Negations, Conjunctions and Disjunctions" through "11.1.1 Introduction to Trees"), so watch the videos for each Rosen section before reading it. Short (about 10 min), worked-example style; a good fit for a 0/5 start. Playlist title verified; channel name taken from search listings |
| **Trefor Bazett: "Discrete Math (Full Course: Sets, Logic, Proofs, Probability, Graph Theory, etc)"** (YouTube; about 83 videos per Class Central) | https://www.youtube.com/playlist?list=PLHXZ9OQGMqxersk8fUxiUMSIx0DBqsKZS | Supplement | Use it when a Brehm video does not make an idea click. Strong on logic, sets, functions, proofs and induction (Blocks 1–2). Title verified; video list not fetched |
| **MIT OCW 6.042J Fall 2010**, video lectures (Tom Leighton and others) | https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-fall-2010/video_galleries/video-lectures/ | Supplement (Blocks 2–3) | 25 lectures of about 80 min each. Too long for every unit, so watch only the ones mapped below, ideally after the Rosen drill, for the "why". |
| **MIT OCW 6.1200J Spring 2024** (current MCS course: lecture videos, notes, warm-up problems, problem sets) | https://ocw.mit.edu/courses/6-1200j-mathematics-for-computer-science-spring-2024/ | Supplement / Reference | Use its **warm-up problems** and problem sets for D-2.4 (state machines) and D-2.5 (counting), where MCS is the Primary. Lecture list verified below |
| MIT OCW 6.042J Spring 2015 (readings keyed to MCS, problem sets) | https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/ | Reference | Extra MCS-keyed problems if 6.1200J is not enough. Not explored further |

### Lecture-to-unit map (MIT)
| Unit | 6.042J F10 lecture (verified titles) | 6.1200J S24 lecture (verified titles) |
|------|--------------------------------------|---------------------------------------|
| D-1.1–1.4 | L1 Introduction and Proofs | L1 Predicates, Sets, and Proofs |
| D-1.6–1.7 | L11 Relations, Partial Orders, and Scheduling | L14 Digraphs and DAGs; L15 Relations and Counting |
| D-2.1 | L1 | L2 Contradiction and Induction |
| D-2.2 | L2 Induction; L3 Strong Induction | L2; L3 Casework and Strong Induction |
| D-2.4 | none | L4 State Machines |
| D-2.5–2.8 | L16 Counting Rules I; L17 Counting Rules II | L15; L16 Counting Techniques; L17 More Counting Techniques |
| D-3.1 | L15 Linear Recurrences (L14 Divide and Conquer Recurrences is optional) | L7 Recurrences |
| D-3.3 | L13 Sums and Asymptotics | L5 Sums; L6 Asymptotics |
| D-3.4–3.6 | L6 Graph Theory and Coloring; L10 Graph Theory III | L11 Graphs and Coloring; L13 Connectivity and Trees |
| D-3.7 | L8 Graph Theory II: Minimum Spanning Trees | L13 |
| D-3.8–3.9 | L4 Number Theory I; L5 Number Theory II | L8 Divisibility; L9 Modular Arithmetic; L10 Cryptography |
| D-1.8, D-3.2 | none (MCS Ch. 8 and Ch. 16 have no F10 lecture) | none |

**Default per-unit routine (one pom = 25 min):** Brehm video(s) for the Rosen section → read the Rosen section (examples first) → bold exercises → check the evens in RosenSol. The MIT lecture is optional and comes **after** that routine, in an off-day slot.

## 4. Past-paper analysis

**Sample read (12 page images in total; all the papers are scans with no text layer):**
- `library/01_Past_Papers/MAT_133/MAT 133 - Semester Final.pdf`: **Final 2026** (2 pages, read in full). 60 marks, 3 h, 6 questions of 10 marks each. Q2, Q4 and Q6 have OR alternatives.
- `library/01_Past_Papers/MAT_133/MAT 133 - Previous Year Questions.pdf` (37 pages): **Final 2024** (PDF pp. 1–3, read in full), **Final 2023** (pp. 4–7, read in full), **2019** (p. 20, first page only; course code MAT-233 under an older 2nd-semester curriculum) and **2016** (p. 34, first page only). The 2024, 2023, 2019 and 2016 papers are 52.5–54 marks, 4 h, "answer any 3 from each of two sections", with parts of 1–4 marks. **Pages 8–19, 21–33 and 35–37 were not viewed**; they hold other years' papers. Sample them before Block 2 for more counting, induction and recurrence evidence.
- `_Mixed: 1st Semester Finals 2025`: the extractor recovers only one embedded image (page 1, CSE 111). **The MAT 133 2025 paper could not be read** with the current tool (gap). The `_Mixed` CT collection was not viewed (budget).

### Topic frequency (sub-questions seen; marks in brackets)

| Unit | 2026 | 2024 | 2023 | 2019 (p. 1) | 2016 (p. 1) | Verdict |
|------|------|------|------|-------------|-------------|---------|
| D-1.1 Propositions, conditionals, English↔logic | Q2a [2], Q2d [2] | 1b [2], 1c [3], 5a [1] | 1a [2] | 1a [3], 1b [1], 2a [1.5] | 1a, 1b, 1c | **Every year.** Converse/contrapositive/inverse appears in 2023, 2024, 2019 and 2016 (often the same "prime only if…" sentence) |
| D-1.2 Equivalence, tautology, satisfiability, consistency | Q2c [3], OR a–c [8] | 1a [2], 1d [2], 2a [2], 2b [2], 2d [2] | 1b [2] | 2b [2] | 1d, 2a, 2b | **Every year**, heavy |
| D-1.3 Quantifiers, translation | Q2-OR d [2], Q3b [4] | 2c [3], 3a [2] | 1d [3] (L(x,y) "loves") | 2d [4] | 2c | **Every year** |
| D-2.1 Rules of inference, proof methods | Q2b [3], Q3a [6] (direct, contrapositive, contradiction) | 3b [2], 3c [2], 3d [2] | 1c [2] | 1c [2] (same "Randy/Rahim works hard" item as 2024) | n/a | Every year |
| D-1.4 Sets | Q1a [2] (element-wise proof) | n/a | n/a | 2c [1.5] (bit strings) | n/a | Light but steady |
| D-1.5 Functions | Q1c [4] (injective/surjective table) | 5b [2] | 4a [1.5] | 1d [1], 1e [2] | n/a | Most years |
| D-1.6/1.7 Relations, closures, equivalence, posets | Q1b [4] (ref/sym/antisym/trans) | n/a | 5b [1], 5c [3] Warshall, 5d [2] equivalence, 6a [3] posets from matrices | n/a | n/a | High when present (9 marks in 2023) |
| D-1.8 Countability, Cantor | n/a | 5c [3], 5d [3] | n/a | n/a | n/a | 6 marks in 2024 |
| D-2.2 Induction | Q4c [5] (Fibonacci sum of squares) | 7a [4], 7b [2], 7c [3] (flawed "proof") | 3c [2] (divisibility by 57) | n/a | n/a | **Every recent year** |
| D-2.5–2.8 Counting, pigeonhole, combinatorial proof | Q4-OR a [4] (MISSISSIPPI), b [4] (cards) | n/a | 3d [3] pigeonhole, 4b [1.5], 4c [3] (repetition), 4d [3] combinatorial argument | n/a | n/a | Strong in 2023 and 2026 |
| D-3.1 Recurrences | Q4a [2] (iterate), Q4b [3] (compound interest) | n/a | 5a [3] (characteristic roots) | n/a | n/a | Regular |
| D-3.2 Generating functions | Q4-OR c [2] | n/a | n/a | n/a | n/a | Only in 2026 (OR option) |
| D-3.4–3.6 Graphs | Q5a [3] bipartite | 6a [2] adjacency matrix, 6b [2] handshake, 6c [3] Kuratowski, 6d [2] paths, 8a [3] Euler/Hamilton, 8b [2] isomorphism, 8c [1.5] colouring | 6b [3], 6c [3] isomorphism, 7a [3] paths of length 4, 7b [3] Euler circuit, 8a [1] chromatic number | n/a | n/a | **Every year, heavy** (about 15 marks in 2024) |
| D-3.7 Trees | Q5b [3] ($n-1$ edges proof), Q5c [4] rooted-tree terminology | n/a | 8b [2] prefix expression tree, 8c [3] DFS/BFS spanning tree, 8d [3] **Prim's MST**, 7c [3] **shortest path** | n/a | n/a | Every recent year |
| D-3.8/3.9 Number theory | Q6c [2] lcm from gcd, Q6d [2] linear congruence, OR: CRT [5], Fermat [5] | 4a–4e [9] (factorisation, gcd, Euclid, Fermat, pseudoprime) | 2a–2d [9] (Euclid, linear congruence, Fermat, hashing), 3a [2] shift cipher, 3b [2] check digits | n/a | n/a | **Every year, about 9–10 marks** |
| Off-syllabus items | Q6a Ramanujan's number [2]; Q6b support/confidence (association rules) [4], i.e. inclusion–exclusion-style set counting | n/a | n/a | n/a | n/a | Instructor-specific; see the gaps below |

### Patterns
- **Style:** nearly all questions are Rosen-style. Several are taken verbatim from Rosen exercises or examples (Final 2026 Q3b = Rosen 1.5 Ex 16; the "Randy/Rahim works hard" inference; the "prime only if" converse, contrapositive and inverse; the 2016 and 2019 "you have the flu" propositions). **Drilling Rosen's section exercises is the best exam preparation.**
- **Marks:** parts are small (1–5 marks). A typical question is 10 marks split as 2+3+3+2. Proofs are short: induction [4–5], element-wise set proofs [2], $n-1$ edges of a tree [3].
- **Difficulty:** mostly routine and procedural (truth tables, translations, Euclid, Fermat, Warshall, isomorphism, MST). The harder items are the combinatorial argument in 2023 4d, the MISSISSIPPI no-adjacent-S count in 2026, and the 57-divisibility induction.
- **Most exam-heavy units:** D-1.1–D-1.3 (logic, about 15–20% every year), D-3.8–3.9 (number theory, about 15–17%), D-3.4–3.7 (graphs and trees, about 15–25%), D-2.2 (induction), then counting and relations.
- **Syllabus vs exam gaps:** (1) **Shortest path (Dijkstra) and minimum spanning trees (Prim)** were examined in 2023 but are not in the Head Agent's Block 3 list. Add them to D-3.7 as Standard, using Rosen §10.6 p. 743–752 [PDF 766–775] and §11.4–11.5 p. 821–840 [PDF 844–863], about +0.5 pom. (2) **Applications of congruences** (hashing, check digits, shift cipher; 2023) belong in D-3.9 via Rosen §4.5 p. 303–309 [PDF 326–332] and §4.6. (3) **CRT** is examined (2026 OR) and is already in D-3.9. (4) Invariants, structural induction and asymptotics did **not** appear in the papers sampled. That supports their Standard tier.

## 5. Prerequisite gaps (0/5 start)

| Gap | Why it matters | Fix (time) | Source |
|-----|----------------|------------|--------|
| Reading and writing mathematical notation ($\in$, $\subseteq$, $\{x \mid P(x)\}$, $\sum$, $\prod$) | Every unit uses it | Day 1 warm-up, 0.5 pom (inside D-1.1) | MCS "Glossary of Symbols" p. 1027 [PDF 1035]; Rosen §2.1 |
| What a proof is ("show that" questions) | A 0/5 student tends to write examples instead of a general argument | D-2.1 covers this; until then, model proofs on worked examples | MCS Ch. 1 p. 5–19 [PDF 13–27] |
| School algebra: exponents, logs, factoring, summation manipulation | Induction, recurrences and asymptotics | Self-check while doing D-2.2 | Rosen Appendix 2 (exponential and log functions) and §2.4 sums p. 165–178 [PDF 188–201] |
| Integer division, quotient and remainder, `%` | Number theory, hashing, RSA | Tie to the C `%` operator | CSE 113 (C): integer division and the modulus operator. Rosen §4.1 |
| Binary numbers and bit strings | Bit operations in Rosen §1.1, bit-string sets, counting bit strings | Already covered in CSE 111 (number systems) | CSE 111 notes; Rosen §1.1 Example 16 (bitwise operations) |
| Matrices (0–1 matrices, Boolean product) | Relation matrices, Warshall, adjacency matrices, counting paths ($A^k$) | 0.5 pom inside D-1.6 | Rosen §2.6 p. 188–194 [PDF 211–217] |
| Basic C (arrays, loops, functions, 2-D arrays) | The projects in Section 6 | Comes from the CSE 113/114 track | CSE 113 materials |
| Boolean algebra and logic gates | Already examined in CSE 111 (Finals 2025 Q3); it reinforces D-1.1–1.2 | Cross-link, no extra time | Rosen Ch. 12 (Reference) |

## 6. Project options

Each option is about 8–10 pomodoros of student work, written in C with the local LLVM-MinGW `gcc`. Recommended timing: design in late Block 2 and build in Block 3 (after D-3.4 or D-3.8). Every option must check its output against **hand-worked past-exam problems**, so the project doubles as exam revision.

| | **A. Number-theory and RSA toy (recommended)** | **B. Graph toolkit** | **C. Logic and counting explorer** |
|---|---|---|---|
| Units | D-3.8, D-3.9 (also D-2.2 via correctness arguments) | D-1.6, D-3.4–3.7 | D-1.1–1.2, D-2.5–2.8, D-3.7 (expression trees) |
| Scope | `gcd` (Euclid, counting the divisions), extended Euclid → modular inverse; fast modular exponentiation; linear congruence $ax \equiv b \pmod m$ solver; CRT for 2–3 moduli; Fermat primality test with a demo of the pseudoprime 341; toy RSA (keygen, encrypt, decrypt) with $p, q < 2^{16}$ so every product fits in `uint64_t`; shift cipher; airline check digit | Read an adjacency matrix from a file; degrees and a handshake check; BFS/DFS connectivity and components; bipartite test (2-colouring); Euler circuit or path check plus Hierholzer's tour; count walks of length $k$ via $A^k$; Warshall transitive closure of a relation; *stretch:* Dijkstra and Prim | Truth-table generator and tautology/satisfiability checker for formulas in **postfix (RPN)** over up to 4 variables (avoids writing a parser); brute-force counters that verify closed forms: permutations of multiset words (MISSISSIPPI, no adjacent S's), $k$-subsets with no two adjacent ($\binom{n-k+1}{k}$), inclusion–exclusion counts |
| Exam problems to reproduce | 2026 Q6c, Q6d, OR (CRT mod 105, $2^{100} \bmod 13$); 2024 Q4c ($\gcd(91,287)$), Q4e; 2023 Q2a–d, Q3a–b | 2024 Q6a, 6b, 6d, 8a; 2023 Q5c (Warshall), Q7a (paths of length 4), Q7b (Euler), Q7c, Q8d (stretch); 2026 Q5a (bipartite) | 2026 Q2-OR a–c, Q4-OR a; 2023 Q1b truth table, Q4b (20 books, 6 chosen, no two adjacent); 2016 Q2b |
| Pomodoros | 8–9 | 9–10 | 8–10 |
| C practice | integer types and overflow, `%`, loops, functions, recursion vs iteration | 2-D arrays, file I/O, queue and stack implementation | bitmasks for assignments, stacks, recursion, combinatorial enumeration |

**Graded deliverables (all options):**
1. Source in `projects/` with a `Makefile`; builds with `gcc -std=c11 -Wall -Wextra` with no warnings (15%).
2. Correctness: a test file of at least 10 cases, including the listed exam problems, with the expected outputs worked **by hand first** (35%).
3. A short write-up (1–2 pages Markdown) stating the theorem behind each function, e.g. why Euclid terminates, why Euler's condition is necessary and sufficient, or why the brute-force count equals the formula. Include one proof in exam style (25%).
4. A demo transcript and a reflection: which exam question types the tool now makes easy, and where the hand method is still needed (15%).
5. Code quality: functions, comments and input validation (10%).

## Summary for the Head Agent

- **Done:** 25 units (D-1.1 … D-3.9) with tiers and pomodoro estimates. They sum to 15 + 15 + 15 = 45. Block 1 has **verified** Rosen 8e and MCS page ranges, exercise lists and even-solution page locations. Blocks 2–3 are mapped at section level with page ranges derived from the tables of contents (offsets verified). External videos are mapped to units, there is a past-paper frequency table for 2016–2026, and there are three C project options.
- **Key findings:** (1) Rosen should be Primary for most units. CU finals copy Rosen exercises almost verbatim (Final 2026 Q3b = Rosen 1.5 Ex 16), and Kimberly Brehm's playlist is numbered by Rosen section. (2) Logic, number theory and graphs/trees are examined every year. (3) The 2026 final changed format: 60 marks, 3 h, 6 compulsory questions with OR options (earlier papers were 54 marks, 4 h, 3 + 3 of 8).
- **Gaps:** shortest path and MST (examined in 2023) were missing from the Block 3 list, so I added them to D-3.7 and increased its estimate. Applications of congruences (hashing, check digits, ciphers) were added to D-3.9. The MAT 133 part of `_Mixed: 1st Semester Finals 2025` cannot be extracted with `tools/pdf_images.py` (it yields only page 1, CSE 111). About 30 PYQ pages and the CT collection were not viewed. Blocks 2–3 exercise numbers still need verifying. Brehm's channel name and Bazett's video list were not fetched (playlist titles were verified).
