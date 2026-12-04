# MAT 135 Calculus and Analytic Geometry: Source Map

Researcher output, 2026-12-04. Serves CLO1–CLO5 of the OBE syllabus (see `library/00_Official/`).
Budget: ~50 learning pomodoros (B1 17, B2 17, B3 16). Project pomodoros are listed separately (Section 6).

**Page convention.** "p." = printed page; "PDF" = PDF page index. Verified offsets:

| Book (path under `library/MAT_135_Calculus/`) | Offset | Answers for self-check |
|---|---|---|
| `Calculus/Thomas - Calculus, Early Transcendentals (13th ed).pdf` (1205 PDF pp.) | PDF = p. + 14 (checked at p. 6, 226, 586); appendices AP-n = PDF 1058+n; answers A-1 = PDF 1099 | Odd-numbered answers, PDF 1099–1171 |
| `Calculus/Strang, Herman - Calculus Volume 1 (OpenStax).pdf` | PDF = p. + 8 (checked at p. 12, 192, 392, 775) | Answer key p. 775 ff = PDF 783 ff (odd exercises) |
| `Calculus/Stewart, Kokoska - Calculus, Concepts and Contexts.pdf` (5th ed, 1410 PDF pp.) | PDF = p. + 28 (checked at p. 72, 672) | App. J, odd answers (p. A80 ff) |
| `Differential_Equations/Edwards, Penney, Calvis - ... (5th ed).pdf` | PDF = p. + 13 (checked at p. 17, 87, 377) | "Answers to Selected Problems" p. 715 ff |
| `Analytic_Geometry/Eisenhart - Coordinate Geometry.pdf` (OCR text layer; printed numbers not in OCR) | PDF ≈ p. + 18 (section starts: §14 PDF 89, §28 PDF 167, §40 PDF 226, §44 PDF 257) | Some answers in exercises only |

Not usable or limited: Swokowski (.djvu, skipped); `Differential Calculus (19th ed, scanned)` (an encrypted PDF of fax-compressed scans: `tools/pdf_images.py` cannot extract it, so read its Leibniz chapter in a PDF viewer; not checked); Chatterjee, McCrea, Goyal (scanned, no text layer; not page-checked);
`Calculus/Stewart, Clegg - Calculus Student Solutions Manual (9th ed)` belongs to Stewart *Calculus* 9e, **not** to the Concepts and Contexts 5e in the library, so its exercise numbers do not match; use it only as a bank of worked solutions. The two Edwards–Penney–Calvis files differ in bytes (copy A not compared further); use the "(5th ed)" file.

## 1. Study units (teaching order, by block)

Tiers: **C** = Core (exam-critical, needed later), **S** = Standard, **E** = Enrichment (survey). Pom = pomodoros. "2026" = 2026 OBE final.

### Block 1 (Days 1–21, Dec 5–25): differential calculus, real numbers, series (17 pom)

| ID | Unit | CLO | Tier | Pom | Why / exam evidence |
|---|---|---|---|---|---|
| M-1.0 | Prerequisite refresher: functions, inverse, domain/range; limit laws; derivative rules (product, quotient, chain, implicit, inverse trig, log differentiation) | 1 | C | 3 | 2025 Q1a–b, Q2a, Q3a; every MAT 131 paper |
| M-1.1 | Real numbers: bounds, sup/inf, completeness (LUB); ε-neighbourhoods, interior/isolated/accumulation points, open/closed sets; countable vs uncountable | 1 | C (sup/inf, neighbourhoods) / E (countability) | 2 | 2026 Q1a (3 m), Q1c (4 m) |
| M-1.2 | Limits and continuity formally: ε–δ, one-sided limits, continuity and differentiability of piecewise functions | 1 | C | 2 | 2026 Q2b (6 m), 2025 Q1c, CT-1 Q2, MAT 131 2019/2023/2024 |
| M-1.3 | Sequences and series: convergence, geometric/telescoping, nth-term, integral, comparison, limit comparison, ratio, root, alternating; absolute vs conditional; lim sup / lim inf | 2 | C (tests) / E (lim sup) | 2.5 | 2026 Q1b (3 m) |
| M-1.4 | Derivatives modelling change: velocity/acceleration, related rates, critical points, first/second derivative tests, concavity, inflection, curve sketching, optimisation | 1 | C | 2.5 | 2026 Q2-alt (4+6 m), CT-1 Q1, MAT 131 2023/2024 |
| M-1.5 | IVT, Rolle's theorem, Mean Value Theorem (statement, verification, finding $c$) | 1–2 | C | 1.5 | 2026 Q2a, 2025 Q2b, all 4 MAT 131/231 papers sampled |
| M-1.6 | Indeterminate forms and L'Hôpital's rule (incl. $0^0$, $1^\infty$, $\infty-\infty$) | 1 | S | 1 | MAT 131 2019/2023/2024; not in 2025/2026 |
| M-1.7 | Successive differentiation, $n$th derivatives, Leibniz's theorem ($y_n$ relations) | 1 | S | 1 | 2025 Q3b–c (6 m); all 4 MAT 131/231 papers sampled; **absent from 2026** |
| M-1.8 | Power series, radius/interval of convergence; Taylor/Maclaurin series; Taylor's theorem with remainder | 2 | C | 1.5 | 2025 Q2c, MAT 131 2023/2024; needed for numerics/ML |

### Block 2 (Days 22–42, Dec 28–Jan 17): integral calculus (17 pom)

| ID | Unit | CLO | Tier | Pom | Why / exam evidence |
|---|---|---|---|---|---|
| M-2.1 | Antiderivatives, indefinite integrals, substitution | 4 | C | 2 | every paper |
| M-2.2 | Riemann sums, definite integral as a limit of sums, FTC I and II | 4 | C | 2 | 2025 Q5b (4 m); MAT 131 2023, older "state and prove FTC" |
| M-2.3 | Techniques: by parts, trig integrals, trig substitution, partial fractions, completing the square | 4 | C | 3.5 | 2026 Q3a, 2025 Q5a, all MAT 131 |
| M-2.4 | Reduction formulas ($\int\tan^n x$, $\int\sin^n x$), Wallis' formula; beta–gamma (survey) | 4 | S (reduction/Wallis) / E (beta–gamma) | 1.5 | 2026 Q6-alt a, 2025 Q6, Q7a |
| M-2.5 | Area between curves | 4 | C | 1 | 2025 Q7b, MAT 131 2024 |
| M-2.6 | Arc length (Cartesian); parametric and polar curves: area and arc length (cycloid, cardioid) | 4 | C | 2.5 | 2026 Q3b–c, Q6 (10 m); 2025 Q7c |
| M-2.7 | Double integrals over rectangles (iterated, Fubini); polar double integrals | 4 | S | 1.5 | 2026 Q6-alt c, MAT 131 2023/2024 |
| M-2.8 | Triple integrals; cylindrical and spherical coordinates; volumes | 4 | S | 2 | 2026 Q6-alt b, MAT 131 2023/2024 |
| M-2.9 | Mixed review: past-paper Q3/Q5/Q6-type set | 4 | C | 1 | — |

### Block 3 (Days 43–63, Jan 20–Feb 9): ODEs and analytic geometry (16 pom)

| ID | Unit | CLO | Tier | Pom | Why / exam evidence |
|---|---|---|---|---|---|
| M-3.1 | ODE basics and modelling: order/degree, solutions, IVPs, slope fields; exponential growth/decay, Newton cooling, logistic | 5 | C | 2 | 2026 Q5b (6 m), MAT 131 2023/2024 |
| M-3.2 | First-order techniques: separable, linear (integrating factor), exact, homogeneous, Bernoulli, substitution $u=x+y$ | 5 | C | 3 | 2026 Q5a, 2025 Q8, all MAT 131 |
| M-3.3 | Existence and uniqueness; autonomous equations, phase line, equilibria and stability | 5 | S | 1.5 | syllabus; not yet examined |
| M-3.4 | Systems as models: predator–prey, SIR epidemic, phase plane (qualitative) | 5 | E | 1 | syllabus; not yet examined |
| M-3.5 | 2D: change of axes (translation, rotation), pair of straight lines, general second-degree equation, classifying and reducing conics (focus, directrix, latus rectum) | 3 | C | 3 | 2026 Q4 (both options, 10 m), 2025 Q4a–b |
| M-3.6 | 3D basics: coordinates, direction cosines/ratios, projection, collinear/coplanar points | 3 | C | 1.5 | 2026 Q4-alt b |
| M-3.7 | Planes and lines in 3D; shortest distance between skew lines | 3 | C | 2 | 2026 Q4-alt a, 2025 Q4c |
| M-3.8 | Sphere, cone, cylinder, surfaces of revolution, quadrics; homogeneous coordinates | 3 | E | 1 | syllabus; not yet examined |
| M-3.9 | Final mixed review (timed half paper) | all | C | 1 | — |

Excluded / survey only: second-order linear ODEs with constant coefficients (D-operator) and partial derivatives appear only in old MAT 131/231 papers, not in the 2025 or 2026 MAT 135 finals. Treat them as Enrichment if time allows.

## 2. Source map per unit

Default spine: **Thomas 13e** (best text layer, odd answers) for Blocks 1–2, **Edwards–Penney–Calvis 5e** for ODEs, **Eisenhart** for 2D/3D analytic geometry, **OpenStax Vol 1** as the gentle first read and second exercise bank. Exercise picks are within the section's exercise set; where the subheading split was machine-read from the PDF it is shown, otherwise "odd" means odd-numbered (answers at back).

### Block 1 (verified page ranges)

| Unit | Primary (first learning) | Pages (printed → PDF) | Exercises (self-check) | Second source / depth |
|---|---|---|---|---|
| M-1.0 | OpenStax Vol 1 §1.1, 1.4 (functions, inverses); §2.3 limit laws; §3.3, 3.6, 3.8 (rules, chain, implicit) | §1.1 p. 8 → PDF 16; §1.4 p. 78–95 → PDF 86–103; §2.3 p. 160–178 → PDF 168–186; §3.3 p. 247–265 → PDF 255–273; §3.6 p. 287–298 → PDF 295–306; §3.8 p. 309–318 → PDF 317–326 | OpenStax §1.4 Ex 183–228 (pick 6); §2.3 Ex ~98–130 (pick 6); §3.3 Ex 106–156 (pick 8); §3.6 Ex 230–259 (pick 8) | Thomas §1.1–1.6 (p. 1–53 → PDF 15–67), §3.3 (p. 136–145 → PDF 150–159), §3.6 (p. 163–170 → PDF 177–184), §3.8–3.9 (p. 177–192 → PDF 191–206) |
| M-1.1 | Thomas App. A.1 Real Numbers and the Real Line; App. A.6 Theory of the Real Numbers (completeness, LUB) | A.1 AP-1–AP-6 → PDF 1059–1064; A.6 AP-23–AP-25 → PDF 1081–1083 | Thomas §10.1 Ex 127–128 (least upper bound, uniqueness); A.6 exercises | **No local book covers neighbourhoods, interior/isolated/accumulation points, open/closed sets or countability at exam depth.** Use Trench §1.3 and Lebl §0.3 (external, Section 3) |
| M-1.2 | Thomas §2.3 Precise Definition of a Limit; §2.4 One-Sided Limits; §2.5 Continuity; §3.2 Derivative as a Function (one-sided derivatives, differentiability) | §2.3 p. 77–85 → PDF 91–99; §2.4 p. 86–92 → PDF 100–106; §2.5 p. 93–103 → PDF 107–117; §3.2 p. 128–135 → PDF 142–149 | Thomas §2.3 "Finding Deltas Algebraically" Ex 15–50 (odd); §2.5 odd; OpenStax §2.4 Ex 131–175, §2.5 Ex 176–~200, §3.2 Ex 54–105 | OpenStax §2.4 (p. 179–193 → PDF 187–201), §2.5 (p. 194–212 → PDF 202–220) |
| M-1.3 | Thomas §10.1–10.6 | §10.1 p. 572–583 → PDF 586–597 (bounded monotone sequences, LUB at ~PDF 593); §10.2 p. 584–592 → PDF 598–606; §10.3 p. 593–599 → PDF 607–613; §10.4 p. 600–603 → PDF 614–617; §10.5 p. 604–609 → PDF 618–623; §10.6 p. 610–615 → PDF 624–629 | §10.1 Ex 27–90 "Convergence and Divergence" (odd, pick 8); §10.2 Ex 13–18 geometric, 28–36 nth-term, 37–49 telescoping, 50–68 mixed; §10.3 Ex 12–42; §10.4 Ex 1–8 comparison, 9–16 limit comparison, 17–54 mixed; §10.5 Ex 1–8 ratio, 9–17 root, 18–55 mixed; §10.6 Ex 1–14, 15–48 abs/cond | Stewart C&C §8.1–8.4 (p. 678–725 → PDF 706–753). lim sup / lim inf: Lebl §2.3 (external) |
| M-1.4 | Thomas §3.4 Rate of Change; §3.10 Related Rates; §4.1 Extreme Values; §4.3 First Derivative Test; §4.4 Concavity and Curve Sketching; §4.6 Applied Optimization | §3.4 p. 146–155 → PDF 160–169; §3.10 p. 193–201 → PDF 207–215; §4.1 p. 223–230 → PDF 237–244; §4.3 p. 239–243 → PDF 253–257; §4.4 p. 244–254 → PDF 258–268; §4.6 p. 264–275 → PDF 278–289 | Thomas §4.1 "Local Extrema and Critical Points" Ex 69–78; §3.4, 3.10, 4.3, 4.4, 4.6 odd (pick 4 each); OpenStax §3.4 Ex 157–191, §4.3 Ex 90–147, §4.5 Ex 194–250, §4.7 Ex 311–355 | OpenStax §4.1 (related rates, p. 342 → PDF 350), §4.3, §4.5, §4.7 (p. 439–453 → PDF 447–461) |
| M-1.5 | Thomas §2.5 (IVT, inside the section) and §4.2 The Mean Value Theorem | §2.5 p. 93–103 → PDF 107–117; §4.2 p. 231–238 → PDF 245–252 | Thomas §4.2 odd; OpenStax §4.4 Ex 148–193 | OpenStax §4.4 (p. 379–389 → PDF 387–397) |
| M-1.6 | Thomas §4.5 Indeterminate Forms and L'Hôpital's Rule | p. 255–263 → PDF 269–277 | Thomas §4.5 odd (include "Indeterminate Powers" group); OpenStax §4.8 Ex 356–405 | OpenStax §4.8 (p. 454–471 → PDF 462–479); Stewart C&C §4.5 (p. 343–355 → PDF 371–383) |
| M-1.7 | Thomas §3.3 (higher-order derivatives, inside section) + Ch. 3 Additional and Advanced Exercises, **Ex 26 (Leibniz's rule)** | §3.3 p. 136–145 → PDF 150–159; Add. & Adv. Ex p. 219–222 → PDF 233–236 | Thomas Ch 3 Add. Ex 26; then the 2025 Q3b–c and MAT 131 $y_n$ items (Section 4) | Local book with full Leibniz chapter: `Calculus/Differential Calculus (19th ed, scanned)`, **not opened** (image format unreadable here); check it by hand. Thin coverage in Western texts: material-generator should write the notes |
| M-1.8 | Thomas §10.7 Power Series; §10.8 Taylor and Maclaurin Series; §10.9 Convergence of Taylor Series (Taylor's theorem, remainder) | §10.7 p. 616–625 → PDF 630–639; §10.8 p. 626–630 → PDF 640–644; §10.9 p. 631–637 → PDF 645–651; §10.10 p. 638–646 → PDF 652–660 (optional) | §10.7 "Intervals of Convergence" Ex 1–30; §10.8 and §10.9 odd (pick 5 each) | Stewart C&C §8.5–8.8 (p. 726–770 → PDF 754–798) |

Answer keys: Thomas odd answers PDF 1099–1171 (Ch 2–4 around PDF 1101–1127; Ch 10 around PDF 1140–1143). OpenStax answer key PDF 783 ff.

### Block 2 (section level; Thomas pages from TOC + offset; others "verify before Block 2")

| Unit | Primary | Location | Second source / exercises |
|---|---|---|---|
| M-2.1 | Thomas §4.8 Antiderivatives; §5.5 Indefinite Integrals and Substitution | §4.8 p. 281–290 → PDF 295–304; §5.5 p. 339–346 → PDF 353–360 | OpenStax §4.10, §5.5 |
| M-2.2 | Thomas §5.1–5.4 (finite sums, sigma, definite integral, FTC) | p. 299–338 → PDF 313–352 | OpenStax §5.1–5.3 (p. 508–565 → PDF 516–573); 2025 Q5b and MAT 131 2023 6b as targets |
| M-2.3 | Thomas §8.1–8.5 | p. 456–488 → PDF 470–502 | Stewart C&C §5.6–5.7 + App. G; CLP-2 Ch 1 (external); Paul's Calc II |
| M-2.4 | Thomas §8.2–8.3 exercises on reduction formulas (verify numbers) | p. 461–474 → PDF 475–488 | Wallis and beta–gamma: `Calculus/Gamma and Beta Functions (scanned notes)` (not opened). Verify before Block 2 |
| M-2.5 | Thomas §5.6 Area Between Curves | p. 347–356 → PDF 361–370 | OpenStax §6.1 (p. 624 → PDF 632) |
| M-2.6 | Thomas §6.3 Arc Length; §11.1–11.2 parametric; §11.3–11.5 polar areas and lengths | §6.3 p. 384–389 → PDF 398–403; §11.1–11.5 p. 653–682 → PDF 667–696 | OpenStax §6.4; Stewart C&C §6.4, App. H |
| M-2.7 | Thomas §15.1 Double and Iterated Integrals over Rectangles (+ §15.4 polar, pages: verify) | §15.1 p. 882 ff → PDF 896 ff | Stewart C&C §12.1–12.2 (p. 1004–1018 → PDF 1032–1046); MIT 18.02SC Part 3A |
| M-2.8 | Thomas §15.5 Triple Integrals; §15.7 Cylindrical and Spherical | §15.5 p. 906 ff → PDF 920 ff; §15.7 p. 922–933 → PDF 936–947 | Stewart C&C §12.7–12.8 (p. 1052–1071 → PDF 1080–1099) |

### Block 3 (section level)

| Unit | Primary | Location | Second source |
|---|---|---|---|
| M-3.1 | Edwards–Penney–Calvis (EPC) §1.1–1.4; §2.1 Population Models | §1.1 p. 1 → PDF 14; §1.4 p. 30–44 → PDF 43–57; Ch 2 p. 75–86 → PDF 88–99 | Thomas §9.1, §9.3 (p. 536–543, 550–555 → PDF 550–557, 564–569) |
| M-3.2 | EPC §1.5 Linear; §1.6 Substitution Methods and Exact Equations | p. 45–74 → PDF 58–87 | Thomas §9.2 (p. 544–549 → PDF 558–563); Paul's DE notes |
| M-3.3 | EPC §1.3 (existence and uniqueness theorem inside) and §2.2 Equilibrium Solutions and Stability | §1.3 p. 17–29 → PDF 30–42; §2.2 p. 86–92 → PDF 99–105; Appendix p. 701 → PDF 714 | Thomas §9.4 (p. 556–562 → PDF 570–576); MIT 18.03SC "Autonomous Equations" |
| M-3.4 | EPC §6.3 Ecological Models: Predators and Competitors | p. 395–407 → PDF 408–420 | Thomas §9.5 (p. 563–568 → PDF 577–582); `Differential_Equations/Mathematical Modeling with Differential Equations - Chapter 8 (handout).pdf` (not opened) |
| M-3.5 | Eisenhart §28 Transformations of Rectangular Coordinates; §32–35 conics; §40–42 General Equation of the Second Degree | §28 PDF 167 ff; §32 PDF 189; §33 PDF 192; §40 PDF 226; §41 PDF 233 (printed ≈ PDF − 18) | `Analytic_Geometry/Pair of Straight Lines (2D) - Solved Problems.pdf` (7 pp., text); Goyal (scanned, problem bank, not page-checked) |
| M-3.6 | Eisenhart §14–16 (space coordinates, direction cosines, lines) | §14 PDF 89; §16 PDF 100 | Thomas §12.1, §12.3 (projections) (p. 704–708, 718–725 → PDF 718–722, 732–739) |
| M-3.7 | Eisenhart §17–18, 23 (planes, distances, planes by conditions) | §17 PDF 106; §18 PDF 113 | Thomas §12.5 Lines and Planes (p. 732–739 → PDF 746–753); McCrea (scanned, not page-checked) |
| M-3.8 | Eisenhart §25 sphere; §44–45 surfaces of revolution, canonical quadrics | §25 PDF 145; §44 PDF 257; §45 PDF 261 | Thomas §12.6 (p. 740–745 → PDF 754–759); McCrea for cones (verify before Block 3) |

## 3. External resources

All free and in English. "Checked" = URL opened or returned by search on 2026-12-04. Tags: **P** = Primary, **S** = Supplement, **R** = Reference.

| Resource | URL | Units | Tag | Strategy |
|---|---|---|---|---|
| MIT OCW 18.01SC Single Variable Calculus (Fall 2010): lecture and recitation videos, notes, problem sets with solutions. Units: 1 Differentiation; 2 Applications (incl. Part C MVT); 3 Definite Integral; 4 Techniques (incl. Part C parametric/polar); 5 Exploring the Infinite (L'Hôpital, Taylor). Checked | https://ocw.mit.edu/courses/18-01sc-single-variable-calculus-fall-2010/ | M-1.0, 1.4–1.8, M-2.1–2.6 | P (video) | Watch one recitation video per unit before the book; do its problem set as a self-test |
| MIT OCW 18.02SC Multivariable Calculus (Fall 2010), Part 3A Double Integrals (sessions 47–55: definition, examples, order exchange, polar). Checked | https://ocw.mit.edu/courses/18-02sc-multivariable-calculus-fall-2010/pages/3.-double-integrals-and-line-integrals-in-the-plane/part-a-double-integrals | M-2.7 (and triple integrals in its Part 4, not checked) | S | Sessions 47–50 only; skip line integrals |
| MIT OCW 18.03SC Differential Equations (Fall 2011), Unit I First Order ODEs (Basic DEs/separable, Geometric Methods, Numerical Methods, Linear ODEs, Integrating Factors, Autonomous Equations). Checked | https://ocw.mit.edu/courses/18-03sc-differential-equations-fall-2011/ | M-3.1–3.3 | P (video) for ODEs | Unit I sessions only; Units II–IV are beyond MAT 135 |
| 3Blue1Brown, *Essence of Calculus* (11 short videos, derivative paradox through Taylor series). Topic page checked; playlist itself not opened | https://www.3blue1brown.com/topics/calculus | M-1.0, 1.4, 1.8, M-2.2 | S (intuition) | Watch ch. 1–4 on Day 1 of refresher, ch. 8–9 before M-2.2, ch. 11 before M-1.8 |
| Paul's Online Math Notes (Lamar): Calculus I, II, III and Differential Equations; Calculus pages have practice problems with full solutions. Checked | https://tutorial.math.lamar.edu/ | all calculus and ODE units | S (drill) | Best free drill bank with worked solutions; use Calc II for M-1.3, M-2.3, M-2.6, Calc III for M-2.7–2.8, DE for M-3.2 |
| CLP texts (UBC): CLP-1 Differential Calculus, CLP-2 Integral Calculus, CLP-3 Multivariable Calculus, CLP-4 Vector Calculus (official MAT 135 text). Checked (titles only) | https://personal.math.ubc.ca/~CLP/ | CLP-1: M-1.0–1.8; CLP-2: M-1.3, M-2.1–2.6, M-3.1 (separable DEs); CLP-3: M-2.7–2.8 | R / S | Free text + problem books; the library holds only CLP-4, which is not needed for MAT 135. Download CLP-2's problem book for series and integration (answers included per CLP, verify) |
| Crowell and Slesnick, *Calculus with Analytic Geometry* (official text); GFDL LaTeX edition. Checked | https://github.com/dansrogers/calculus | M-1.2, M-1.3, M-2.2 (rigour) | R | Use only for a more rigorous second read; dated notation |
| Trench, *Introduction to Real Analysis* (free, CC BY-NC-SA); §1.3 "The Real Line" (TOC checked; content of neighbourhoods/interior/isolated/limit points from memory, verify). Checked | https://digitalcommons.trinity.edu/mono/7/ | M-1.1 | P for M-1.1 | Read §1.1 (completeness, sup/inf) and §1.3 for interior/isolated/accumulation points, open/closed sets |
| Lebl, *Basic Analysis I* (free, CC). §0.3 Basic set theory (cardinality: countable/uncountable); §2.3 Limit superior, limit inferior, Bolzano–Weierstrass. Checked | https://www.jirka.org/ra/ (HTML: https://jirka.org/ra/html/sec_bw.html) | M-1.1, M-1.3 | S | §0.3 cardinality subsection only (E tier); §2.3 for lim sup / lim inf |
| OpenStax Calculus Vol 2 (series, parametric/polar, DEs) and Vol 3 (multiple integrals). Not checked this session (well-known OpenStax URLs) | https://openstax.org/details/books/calculus-volume-2 ; https://openstax.org/details/books/calculus-volume-3 | M-1.3, M-1.8, M-2.6, M-2.7–2.8, M-3.1 | S | Same style and answer keys as the local Vol 1; good if Thomas feels dense |
| R. J. T. Bell, *An Elementary Treatise on Coordinate Geometry of Three Dimensions* (1910, public domain scan). Archive link from Wikipedia, not opened | https://archive.org/details/elementarytreati033329mbp | M-3.6–3.8 | R | Classical treatment of direction cosines, skew-line distance, sphere, cone, quadrics, matching the exam's style; verify scan before Block 3 |
| Professor Leonard (YouTube, full-length Calculus 1–3 lectures). Not checked this session | search "Professor Leonard Calculus" on YouTube | backup for any unit | S | Use only when a topic does not click after the book; lectures are long (1–3 h) |

Gap: no strong free English source was found for **Leibniz's theorem / $y_n$ identities** or for **pair of straight lines / general second-degree equation in the South Asian exam style**; the local Eisenhart, Pair-of-Straight-Lines PDF, Goyal and the scanned Differential Calculus are the closest. Material-generator should write those notes from these.

## 4. Past-paper analysis

### Files read (11 page images viewed)
| File (under `library/01_Past_Papers/`) | What it actually is | Format |
|---|---|---|
| `MAT_135/MAT 135 - Semester Final 2026 (new OBE syllabus).pdf` | 2026 final, 60 marks, 3 h; 6 questions × 10 m, all compulsory, internal OR choice on Q2, Q4, Q6 | phone photos |
| `MAT_135/MAT 135 - Semester Final.pdf` | **Same 2026 paper** (clean scan, both pages). Not an older semester; the file name is misleading (clerk may rename if the student agrees) | scan |
| `MAT_135/MAT 135 - Semester Final 2025.pdf` | 2025 final, page 1 read (Section A, Q1–Q3; page 2 = Q4–Q8 also extracts since the 2026-12-04 tool fix); 54 marks, 4 h, answer 6 of 8 (3 per section), marks and CLO per part | scan |
| _Mixed: 1st Semester Finals 2025 (image 4 of 13) | page 2 of the same 2025 MAT-135 paper (Q4–Q8) | scan |
| `MAT_135/MAT 135 - CT 1.pdf` | "Tutorial-01", 30 min, 10 marks, CLO1 | scan |
| `MAT_135/MAT 131 (old curriculum ...) - Previous Year Questions.pdf` | 25 pp.; sampled pp. 1–4 and 13–16: MAT-131 2024 final, MAT 131 2023 final, an older MAT-131 paper, MAT-231 2019 (2nd sem.) | scan |
Not sampled: `_Mixed/1st Semester - CT Questions Collection (mixed courses).pdf` (60 pp.), remaining 17 pp. of the MAT 131 PYQ file.

### 2026 OBE final, question by question
| Q | Content (marks) | Units |
|---|---|---|
| 1 | (a) bounded?, sup and inf of $\{(-1)^n n/(n+1)\}$ with formal definitions (3); (b) convergence of $\sum n/(n^3+1)$ (3); (c) $A=(0,2)\cup\{4\}$: interior point, isolated vs accumulation point, open/closed via $\varepsilon$-neighbourhoods (4) | M-1.1, M-1.3 |
| 2 | (a) MVT applied to car distance $s=t^2+2t$ (4); (b) piecewise $f$: continuity conditions, geometric meaning of continuous-not-differentiable, show $f'(0)$ DNE (6). **OR** (a) drone $s(t)=t^3-6t^2+9t+2$: velocity, acceleration, when it stops, forward/backward intervals (4); (b) critical points of $x^5-5x^4+5x^3-10$: local max, local min, horizontal inflection (6) | M-1.2, M-1.4, M-1.5 |
| 3 | (a) $\int \frac{2x^2}{x^2+4}dx$, $\int_0^{\pi/2}\sin^3x\cos^2x\,dx$ (4); (b) parametric arc length (3); (c) polar area $r=2\sin\theta$ (3) | M-2.3, M-2.6 |
| 4 | (a) $\lambda$ so that a second-degree equation is a pair of lines (4); (b) story-framed parabola $9x^2-54x-72y+9=0$: standard form, focus, axis, tangent at vertex, latus rectum, directrix (6). **OR** (a) define shortest distance between skew lines (2); (b) direction cosines, prove $\sum\sin^2=2$ (3); (c) pair-of-lines angle identity (5) | M-3.5, M-3.6, M-3.7 |
| 5 | (a) exact ODE, potential function (4); (b) $dP/dt=kP$ census IVP (6) | M-3.1, M-3.2 |
| 6 | (a)(b) arc lengths $y=\log\frac{e^x-1}{e^x+1}$, $y=\ln\sec x$ (5+5). **OR** reduction formula $\int\tan^n x$ and $\int_0^{\pi/4}\tan^5x$ (4); triple integral in cylindrical coordinates (4); double integral over a rectangle (2) | M-2.4, M-2.6, M-2.7, M-2.8 |

### Topic frequency across papers seen
2026 = OBE final; 2025 = MAT 135 final; CT = Tutorial-01; M131 = MAT 131/231 papers (2019, 2023, 2024, one undated).

| Topic | 2026 | 2025 | CT | M131 (of 4) | Typical marks | Unit |
|---|---|---|---|---|---|---|
| Continuity/differentiability of piecewise $f$ at a point | yes | yes | yes | 3 | 3–6 | M-1.2 |
| Critical points, extrema, motion, optimisation, related rates | yes (alt) | – | yes | 2 | 4–6 | M-1.4 |
| Rolle / MVT / IVT | yes | yes | – | 4 | 3–4 | M-1.5 |
| Integration techniques (any two of three) | yes | yes | – | 4 | 4–6 | M-2.3 |
| Reduction formula / Wallis | yes (alt) | yes (9 m) | – | 2 | 3–5 | M-2.4 |
| Arc length; parametric/polar area (cycloid, cardioid) | yes (16 m incl. alt) | yes | – | 2 | 3–5 | M-2.6 |
| First-order ODE (exact, homogeneous, substitution, linear) | yes | yes | – | 4 | 3–6 | M-3.2 |
| Growth/decay or cooling model IVP | yes | – | – | 2 | 3–6 | M-3.1 |
| Pair of straight lines / conic reduction | yes (both options) | yes | – | 0 | 3–6 | M-3.5 |
| 3D lines and planes, direction cosines | yes (alt) | yes | – | 0 | 2–5 | M-3.6–3.7 |
| Leibniz / $n$th derivative ($y_n$ identity) | **no** | yes (6 m) | – | 4 | 3–5 | M-1.7 |
| Taylor series | no | yes | – | 2 | 2–3 | M-1.8 |
| Differentiation drill, function domain/range | no | yes | – | 3 | 2–4 | M-1.0 |
| sup/inf, neighbourhoods, open/closed | yes (7 m) | no | – | 0 | 3–4 | M-1.1 |
| Series convergence test | yes | no | – | 0 | 3 | M-1.3 |
| L'Hôpital | no | no | – | 3 | 2–3 | M-1.6 |
| Riemann-sum limit | no | yes | – | 1 | 3–4 | M-2.2 |
| Double/triple integrals | yes (alt) | no | – | 2 | 2–5 | M-2.7–2.8 |
| Beta–gamma | no | yes (3 m) | – | 0 | 3 | M-2.4 |
| 2nd-order linear ODEs (D-operator) | no | no | – | 4 | 3–9 | excluded |

### Patterns and contrast
- **2026 vs older papers.** 2026 drops the "answer 6 of 8" format for six compulsory questions with internal OR, and is 60 m in 3 h (older: 54 m in 4 h). It adds formal real-analysis items (sup/inf, $\varepsilon$-neighbourhoods, series test) and story framing (car, drone, surveyor, census). It drops Leibniz, Taylor, L'Hôpital, beta–gamma and second-order ODEs. The 2025 paper is the transitional one: it is CLO-tagged like 2026 but its content is close to MAT 131.
- **Most exam-heavy units (by marks available in 2026 + 2025):** M-2.6 arc length/parametric/polar; M-3.5 pair of lines and conics; M-1.2 piecewise continuity/differentiability; M-2.3–2.4 integration and reduction; M-3.2 first-order ODEs; M-1.4–1.5 derivative applications and MVT.
- **Question style.** Parts are 2–6 marks. Expect "state/define" (1–2 m), then a verification or computation. Proof items are short and definition-driven (sup/inf, interior point, direction-cosine identity). Difficulty is moderate and procedural; the hardest items are the conic property list (6 m) and the formal-definition proofs in Q1.
- **CT/tutorial style.** 30 min, two applied CLO1 questions: critical points with a sketch (4 m), piecewise continuity and differentiability (5 m).
- **Leibniz decision:** keep M-1.7 at **Standard, 1 pomodoro**. It was in every pre-2026 paper (2025 Q3b–c 6 m; all four MAT 131/231 papers sampled) but is absent from 2026, so its weight under the OBE setter is uncertain.

## 5. Prerequisite gaps and refresher plan

Likely gaps for a 0/5 student (HSC-level material the 2025/2026 papers take for granted):

| Gap | Where it bites | Check item (2 min each) |
|---|---|---|
| Function language: domain/range, one-one/onto, inverse, piecewise, absolute value | M-1.1, M-1.2, 2025 Q1 | domain and range of $\sqrt{\lvert x-2\rvert-2}$ |
| Inequalities and $\lvert x-a\rvert<\delta$ manipulation | M-1.1, M-1.2 ($\varepsilon$–$\delta$) | solve $\lvert 2x-3\rvert<0.1$ |
| Trig values/identities, inverse trig, exp/log laws | everything after M-1.0 | simplify $\sin^{-1}\frac{2x}{1+x^2}$ with $x=\tan\theta$ |
| Limit laws, standard limits ($\frac{\sin x}{x}$, $(1+\frac1n)^n$) | M-1.2, M-1.6 | $\lim_{x\to0}\frac{\sin 3x}{x}$ |
| Derivative rules: product, quotient, chain, implicit, log differentiation | M-1.4–1.8 | $\frac{d}{dx}(\sin x)^{\cos x}$ |
| Straight line and circle in 2D (slope, distance, angle between lines) | M-3.5–3.7 | angle between $y=2x+1$ and $x+y=3$ |
| Sigma notation and $\sum k$, $\sum k^2$ | M-1.3, M-2.2 | $\sum_{k=1}^n (3k+1)$ |
| Cross-course: vectors, dot/cross product (taught in neither CSE 111 nor MAT 133) | M-3.6–3.7, M-2.8 | Thomas §12.2–12.4 skim in Block 3 |

**Minimal refresher (3 pomodoros = M-1.0, Days 1–2):**
1. Pom 1: functions, domain/range, inverse, piecewise sketching. OpenStax §1.1 and §1.4 reading plus 6 exercises; 3Blue1Brown ch. 1–2.
2. Pom 2: limits and the derivative idea, standard limits, trig/log identities sheet. OpenStax §2.3 (6 exercises); 3Blue1Brown ch. 3–4.
3. Pom 3: derivative-rule drill (product, quotient, chain, implicit, inverse trig, log differentiation): 12 mixed items from OpenStax §3.3, §3.6, §3.8 plus 2025 Q2a and Q3a as the exit check.
If the exit check fails, borrow 1 pomodoro from M-1.6 (L'Hôpital, Standard) rather than cutting Core units.

## 6. Project options (C programs; ~8–10 pomodoros, outside the 50 learning pomodoros; built in Blocks 2–3)

Each doubles as CSE 113/114 practice (functions, arrays, loops, `double` precision, file output, `<math.h>`). Build with `gcc -std=c11 -Wall -Wextra -O2 x.c -lm`. Plots can be CSV output graphed in any spreadsheet.

| Option | Scope | Graded deliverables | Pom | Links to units |
|---|---|---|---|---|
| **A. ODE solver: Euler vs RK4 on growth models** (recommended) | Solve $P'=kP$ (2026 Q5b data), logistic $P'=rP(1-P/K)$ and SIR $S'=-\beta SI$, $I'=\beta SI-\gamma I$, $R'=\gamma I$. Compare Euler and RK4 with the exact solutions for the first two; error vs step size $h$ table; observe order 1 vs order 4 | (1) `ode.c` with a generic `step(f, t, y, h)` interface; (2) error table for $h=0.1,0.05,0.025,\dots$ with observed order; (3) CSV + graph of SIR curves and equilibria; (4) 1-page report linking to phase line/stability (M-3.3) | 9–10 | M-3.1–3.4, EPC §2.4–2.6 (Euler, improved Euler, RK) |
| **B. Numerical integration error study** | Left/right/midpoint Riemann sums, trapezoid, Simpson for $\int_0^2 (3x+1)dx$ (2025 Q5b), $\int_0^{\pi/2}\sin^3x\cos^2x\,dx$ (2026 Q3a), and an arc length (2026 Q6b, $\int_0^{\pi/4}\sec x\,dx$). Compare with exact values; error vs $n$ (log–log slope) | (1) `integrate.c` with function pointers; (2) error table and observed orders (1, 2, 4); (3) arc-length and polar-area routines checked against hand answers; (4) short report | 8–9 | M-2.2, M-2.6; Thomas §8.7 Numerical Integration (p. 494–503 → PDF 508–517) |
| **C. Taylor-series approximator with error bounds** | Evaluate $e^x$, $\sin x$, $\ln(1+x)$ by Maclaurin partial sums; stop when the Lagrange remainder bound $<\varepsilon$; compare with `<math.h>`; show divergence of $\ln(1+x)$ series for $\lvert x\rvert>1$ and range reduction | (1) `taylor.c`; (2) table of terms needed vs $\varepsilon$ and $x$; (3) remainder bound vs actual error plot; (4) report linking to radius of convergence (ratio test) | 8 | M-1.3, M-1.8; Thomas §10.9 |

Default suggestion: **A** in Block 3 (it covers the newest OBE content and the ODE gap), with **B** as the alternative if the student prefers to start in Block 2.

---

## Summary for the Head Agent
- Deliverable: `E:\1st_Semester\MAT_135\research\source-map.md`. 27 units (9 + 9 + 9) with tiers and pomodoros summing to 17/17/16.
- Block 1 has verified PDF page ranges (Thomas 13e PDF = p. + 14; OpenStax Vol 1 PDF = p. + 8) and exercise numbers. Blocks 2–3 are at section level, with Thomas/EPC/Eisenhart offsets verified.
- 2026 OBE paper weighting: real-analysis definitions (sup/inf, neighbourhoods), piecewise continuity/differentiability, MVT/extrema, integration with reduction formulas, arc length/parametric/polar, pair of lines/conics, 3D lines, exact ODE and growth IVP. Leibniz was in every earlier paper but not in 2026, so it is kept at Standard, 1 pomodoro.
- Gaps: no local source for neighbourhoods/open sets/countability (use Trench §1.3, Lebl §0.3/§2.3); Leibniz and pair-of-lines need generated notes; scanned books (Differential Calculus 19e, Chatterjee, McCrea, Goyal, Gamma–Beta notes) were not page-checked; the Stewart SSM does not match the Stewart text in the library.
- File issues: `MAT 135 - Semester Final.pdf` is a duplicate of the 2026 paper. `MAT 135 - Semester Final 2025.pdf` has both pages (page 2 only appeared to be missing because of an extractor bug, fixed 2026-12-04).
