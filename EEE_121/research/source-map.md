# EEE 121 + EEE 122 — Source Map, Past-Paper Analysis and Lab Plan

Researcher output, 2026-12-04 (complete draft). Covers EEE 121 Electrical Engineering (theory) and EEE 122 Electrical
Engineering Lab (run on simulators in this programme). Budget: about 45 pomodoros (25 min) over three
21-day blocks (about 15 each). Library paths are relative to `library/` (local only, not in the repo).

**Key finding.** Many circuit figures in the CTs, midterm and finals are taken from **Boylestad & Olivari,
*Introductory Circuit Analysis* 14e**. Verified matches: the 2026 final's parallel ac network
($E = 200\,\text{V}\angle 0^\circ$, $R_1 = 10\,\Omega$, $X_C = 9\,\Omega$) is a Boylestad Ch 17 example (PDF 734–735),
and the series-resonance question ("power at the half-power frequencies") matches Boylestad §21.9 (PDF ~881).
So **Floyd is for first learning and Boylestad is for exam practice.**

Calendar: Block 1 = Days 1–21 (Sat 2026-12-05 to Fri 2026-12-25); Block 2 = Days 22–42 (Mon 2026-12-28 to
Sun 2027-01-17); Block 3 = Days 43–63 (Wed 2027-01-20 to Tue 2027-02-09). Finals: 2027-02-12 to 02-16.

## 1. Study units by block

Tiers: **Core** = must master (exam-critical and needed later for digital logic, electronics and embedded work);
**Standard** = know and practise; **Enrichment** = optional. "P" = pomodoros. Simulators: **FAL** = Falstad
CircuitJS, **LTS** = LTspice, **TC** = Tinkercad Circuits.

### Block 1 — DC fundamentals and analysis methods (15 P)
| ID | Title | CLO | Tier | P | Paired lab |
|----|-------|-----|------|---|-----------|
| E-1.1 | Quantities, SI units and prefixes; charge, voltage, current, resistance; sources; passive elements (R, L, C overview) | 1 | Standard | 1 | L-1.1 |
| E-1.2 | Ohm's law; power and energy; resistor power rating | 1, 2 | Core | 1.5 | L-1.1 (TC + FAL) |
| E-1.3 | Series circuits, KVL, voltage-divider rule (VDR), ground/subscript notation ($V_{ab}$, $V_b$) | 2 | Core | 2 | L-1.2 (FAL) |
| E-1.4 | Parallel circuits, KCL, current-divider rule (CDR) | 2 | Core | 1.5 | L-1.2 (FAL) |
| E-1.5 | Series-parallel (compound) circuits; loaded dividers; bridge networks | 2 | Core | 1.5 | L-1.2 (FAL) |
| E-1.6 | Practical sources, source conversion; branch-current method | 2 | Core | 1.5 | L-1.3 |
| E-1.7 | Mesh (incl. supermesh) and nodal (incl. supernode) analysis; determinants/Cramer | 2, 3 | Core | 3 | L-1.3 (LTS .op + FAL) |
| Labs | L-1.1, L-1.2, L-1.3 | — | — | 3 | — |

### Block 2 — Network theorems and transients (15 P)
| ID | Title | CLO | Tier | P | Paired lab |
|----|-------|-----|------|---|-----------|
| E-2.1 | Superposition (and why it fails for power) | 2 | Core | 1.5 | L-2.1 (FAL) |
| E-2.2 | Thevenin and Norton equivalents | 2 | Core | 2.5 | L-2.1 (LTS/FAL) |
| E-2.3 | Maximum power transfer; reciprocity | 2 | Standard | 1 | L-2.1 (LTS .step) |
| E-2.4 | Capacitors: capacitance, series/parallel, energy; inductors: inductance, series/parallel, energy | 1 | Standard | 1.5 | — |
| E-2.5 | RC charging and discharging; time constant $\tau = RC$; $v_C$, $i_C$ sketches | 3 | Core | 2 | L-2.2 (LTS .tran) |
| E-2.6 | RL storage and decay; $\tau = L/R$ | 3 | Standard | 1.5 | L-2.2 (LTS .tran) |
| Labs + review | L-2.1, L-2.2 (2 P); past-paper set on Blocks 1–2 (2 P); timed midterm-style test (1 P) | — | — | 5 | — |

### Block 3 — AC steady state (15 P)
| ID | Title | CLO | Tier | P | Paired lab |
|----|-------|-----|------|---|-----------|
| E-3.1 | AC generation; sinusoid parameters (peak, p-p, period, frequency, $\omega$); phase lead/lag | 3 | Core | 1.5 | L-3.1 (FAL) |
| E-3.2 | Average and RMS (effective) values; proof of $V_{rms} = V_m/\sqrt{2}$ | 3 | Core | 1 | L-3.1 (FAL) |
| E-3.3 | Complex numbers (rectangular/polar, conversions, arithmetic) and phasors | 5 | Core | 2 | — |
| E-3.4 | R, L, C response to sinusoids; reactance; frequency response of R, L, C | 3 | Core | 1.5 | L-3.2 (LTS .ac) |
| E-3.5 | Impedance and admittance; series, parallel and series-parallel ac circuits; phasor diagrams | 3, 5 | Core | 2 | L-3.2 |
| E-3.6 | Average (real), reactive and apparent power; power triangle; power factor (leading/lagging) | 4 | Core | 1.5 | L-3.3 |
| E-3.7 | Series and parallel resonance; quality factor $Q$; bandwidth and selectivity | 4 | Standard | 1.5 | L-3.3 (LTS .ac) |
| Labs + review | L-3.1, L-3.2, L-3.3 (3 P); final past-paper set (1 P) | — | — | 4 | — |

Enrichment (outside the 45 P): $\Delta$–Y conversion (asked once in 2024 as $R_{ab}$ of a bridge), ac network
theorems, Millman's theorem, three-phase systems.

## 2. Source map per unit

**Page conventions (verified by extracting the PDF pages):**
- Floyd & Buchla 10e (Global Ed.) = `EEE_121_122_Circuits/Floyd, Buchla - Principles of Electric Circuits (10th ed).pdf`.
  **PDF page = printed page + 1** throughout (checked at printed 17, 142, 252, 366, 454, 581, 922, 1005).
  Answers to odd-numbered problems: printed 1005–1018 = **PDF 1006–1019** (Ch 2 and 3 on PDF 1006–1007, Ch 4–5 on 1008,
  Ch 6 on 1009, Ch 7 on 1010, Ch 8–9 on 1011). Section Checkup answers are at the end of each chapter.
- Boylestad & Olivari 14e = `EEE_121_122_Circuits/Boylestad, Olivari - Introductory Circuit Analysis (14th ed).pdf`.
  **PDF page = printed page + 2** throughout (checked at printed 21, 55, 153, 207, 261, 305, 319, 367, 415, 475, 545,
  595, 831, 865). Appendix F "Answers to Selected Odd-Numbered Problems": printed 1121 = **PDF 1123–1131**.
- Nilsson & Riedel 12e = `EEE_121_122_Circuits/Nilsson, Riedel - Electric Circuits (12th ed).pdf`. **PDF = printed + 26.**
  **Warning:** the Instructor's Solutions Manual in the library is dated 2015 (an earlier edition, probably 10e).
  Its P 1.1 does not match 12e's P 1.1, so **its problem numbers do not line up with the 12e text**. Use it only
  by matching the problem statement, never by number.
- Handout: `EEE_121_122_Circuits/Chapter 12 - Fundamentals of Alternating Current (handout).pdf` (about 56 PDF pages,
  text layer present; source book not identified). §12.2 sinusoids PDF 2–9, §12.3 phasors/complex forms PDF 10–24
  (Examples 12-5 to 12-17), §12.4 phasor addition PDF 25–28, resistive/inductive loads PDF 28–37.

Problem ranges below were read from the section headings in the problem sets. Ranges are accurate to about ±1
problem at section boundaries because of the two-column layout. Use odd numbers when you want to check answers.

### Block 1 (verified pages)
| Unit | Primary (first learning) | Exam-style practice | Exercises (answers available) |
|------|--------------------------|---------------------|-------------------------------|
| E-1.1 | Floyd Ch 1 §1-3 engineering notation, printed 23–27 = PDF 24–28 (skim); Ch 2 §2-2 to 2-6 (charge, voltage, current, resistance, circuit), printed 42–68 = **PDF 43–69**; §2-7 measurements PDF 70–75 | Boylestad Ch 2 (voltage and current) PDF 57–~88; §2.5 sources printed 64 = PDF 66 | Floyd Ch 2 probs PDF 86–90 (odd answers PDF 1006) |
| E-1.2 | Floyd Ch 3 §3-1 to 3-4, printed 93–103 = **PDF 94–104**; Ch 4 §4-1 to 4-4, printed 119–128 = **PDF 120–129** | Boylestad Ch 4 §4.2–4.5 (Ohm, plotting, power, energy), printed 127–138 = PDF 129–140 | Floyd Ch 3 PDF 112–116: §3-1 1–16, §3-2 17–27, §3-3 28–33, §3-4 34–39. Floyd Ch 4 PDF 138–139: §4-1 1–16, §4-2 17–25, §4-3 26–29. Boylestad Ch 4 probs from PDF 152 |
| E-1.3 | Floyd Ch 5 §5-1 to 5-4 printed 142–153 = PDF 143–154; **§5-6 KVL** printed 157–160 = **PDF 158–161**; **§5-7 voltage dividers** printed 161–167 = **PDF 162–168**; §5-8 power PDF 169–170 | Boylestad Ch 5: §5.6 KVL printed 166 = PDF 168; §5.7 VDR printed 170–173 = PDF 172–175; §5.9–5.10 notation and ground printed ~176–181 = PDF ~178–183 (the source of the 72 V series figure used in the 2026 final) | Floyd Ch 5 PDF 185–192: §5-1/5-2 1–14, §5-3/5-4 15–28, §5-6 32–40, §5-7 41–47, §5-8 48–55. Boylestad Ch 5 PDF 197–208: §5.2 1–9, §5.3 10–15, §5.6 24–27, §5.7 28–35, §5.9 notation 36–44 |
| E-1.4 | Floyd Ch 6 §6-1 to 6-5 printed 198–215 = PDF 199–216; **§6-3 KCL** printed 203–206 = **PDF 204–207**; **§6-7 current dividers** printed 218–221 = **PDF 219–222** | Boylestad Ch 6: §6.5 KCL printed 225–228 = PDF 227–230; §6.6 CDR printed 229–234 = PDF 231–236 | Floyd Ch 6 PDF 241–248: §6-1/6-2 1–8, §6-3 9–15, §6-4 16–24, §6-5 25–31, §6-7 34–39. Boylestad Ch 6 PDF 252–262: §6.2 1–11, §6.3 12–21, §6.5 28–32, §6.6 33–39 |
| E-1.5 | Floyd Ch 7 §7-1 to 7-3 printed 252–269 = **PDF 253–270**; §7-6 Wheatstone bridge PDF 280–284 | Boylestad Ch 7 §7.2–7.5 printed 262–~276 = PDF 264–~278; §7.7 voltage-divider supply printed 279 = PDF 281 (loaded-divider design, as in the 2026 final Q2 OR(a)) | Floyd Ch 7 PDF 295–303: §7-1 1–8, §7-2 9–24, §7-3 25–34, §7-6 48–52. Boylestad Ch 7 PDF 297–306: §§7.2–7.5 1–26, §7.7 27–29 |
| E-1.6 | Floyd Ch 8 §8-1 to 8-3 (sources, source conversion) printed 307–314 = **PDF 308–315**; Ch 9 §9-2 branch current printed 377–380 = **PDF 378–381** | Boylestad Ch 8 §8.2 current sources/conversions printed 306–311 = PDF 308–313; **§8.3 branch-current** printed 312–318 = PDF 314–320 | Floyd Ch 8 PDF 355 §8-3 1–6; Floyd Ch 9 §9-2 11–15 (PDF 401). Boylestad Ch 8 PDF 359–368: §8.2 1–14, §8.3 15–19 |
| E-1.7 | Floyd Ch 9 §9-1 simultaneous equations/determinants printed 366–376 = **PDF 367–377**; §9-3 loop current printed 381–387 = **PDF 382–388**; §9-4 node voltage printed 388–~395 = **PDF 389–~396** | Boylestad Ch 8 §8.4–8.5 mesh (general and format; supermesh) printed 319–~331 = PDF 321–~333; §8.6–8.8 nodal (general, format, supernode) printed ~331–345 = PDF ~333–347 | Floyd Ch 9 PDF 400–404: §9-1 1–10, §9-3 16–27, §9-4 28–33 (answers PDF 1011). Boylestad Ch 8: §8.4 20–31, §8.5 32–40, §8.6 41–52, §8.7 53–58, §8.8 59–64 (answers PDF 1125) |

Reference (depth) for Block 1: Nilsson 12e Ch 2 (circuit elements, Kirchhoff's laws §2.4 printed 39 = PDF 65),
Ch 3 (simple resistive circuits, dividers, printed 58–~90 = PDF 84–~116), Ch 4 §4.1–4.7 node-voltage and
mesh-current methods (printed 94–~114 = PDF 120–~140). Use it for derivations and harder problems.

### Block 2 (chapter/section level; pages: verify before Block 2 unless shown)
| Unit | Primary | Exam-style practice | Exercises |
|------|---------|---------------------|-----------|
| E-2.1 | Floyd Ch 8 §8-4 superposition, printed 315 = PDF 316 | Boylestad Ch 9 §9.2, printed 367 = PDF 369 | Floyd Ch 8 §8-4 probs 7–17; Boylestad Ch 9 §9.2 problems |
| E-2.2 | Floyd §8-5 Thevenin printed 323 = PDF 324; §8-6 Norton printed 335 = PDF 336 | Boylestad §9.3 Thevenin printed 375 = PDF 377; §9.4 Norton printed 387 = PDF 389 | Floyd §8-5 18–24, §8-6 25–31 (PDF 357–359) |
| E-2.3 | Floyd §8-7 max power printed 339 = PDF 340 | Boylestad §9.5 printed 391 = PDF 393; **§9.8 reciprocity** printed 405 = PDF 407 (Floyd has no reciprocity section) | Floyd §8-7 32–35 |
| E-2.4 | Floyd Ch 12 §12-1, 12-3, 12-4 (capacitor; series and parallel), printed 519–536 = PDF 520–537; Ch 14 §14-1, 14-3 (inductor; series and parallel), printed 662–670 = PDF 663–671 | Boylestad Ch 10 §10.3–10.4, §10.11 caps in series/parallel printed 457 = PDF 459; Ch 11 §11.3, §11.11 inductors in series/parallel printed 503 = PDF 505, §11.13 energy printed 506 = PDF 508 | Chapter problems for those sections |
| E-2.5 | Floyd §12-5 capacitors in dc circuits (RC charge/discharge, exponential curves), printed 537–548 = PDF 538–549 | **Boylestad Ch 10 §10.5–10.10** charging/discharging, initial conditions, $\tau = R_{Th}C$, printed 434–456 = PDF 436–458 (§10.5 verified at PDF 436, §10.6 discharging at PDF 444) (the RC switch figure in the 2026 final Q5 is in this style) | Boylestad Ch 10 transient problems |
| E-2.6 | Floyd §14-4 inductors in dc circuits (RL), printed 671–682 = PDF 672–683 | Boylestad Ch 11 §11.5 storage printed 488 = PDF 490; §11.7 release printed 493 = PDF 495; §11.8 $\tau = L/R_{Th}$ | Boylestad Ch 11 problems |

Reference: Nilsson Ch 6 (inductance and capacitance, printed 182 = PDF 208) and Ch 7 (first-order RL/RC, printed
220 = PDF 246; the general solution in §7.4 is the cleanest form for Project B).

### Block 3 (chapter/section level; pages: verify before Block 3 unless shown)
| Unit | Primary | Exam-style practice | Exercises |
|------|---------|---------------------|-----------|
| E-3.1 | Floyd Ch 11 §11-1, 11-3, 11-4, 11-7 (sine wave, angles, formula, alternator), printed 454–~468 and 480 = PDF 455–~469, 481 | Boylestad Ch 13 §13.2–13.6, printed 546–~565 = PDF 548–~567; handout §12.2 PDF 2–9 | Boylestad Ch 13 problems; handout Examples 12-1 to 12-4 |
| E-3.2 | Floyd §11-2 sinusoidal values (rms, average) printed 459 = PDF 460 | Boylestad §13.7 average printed 566 = PDF 568; §13.8 rms printed 572 = PDF 574 | Boylestad §13.7–13.8 problems |
| E-3.3 | **Floyd §13-1 complex number system**, printed 581–591 = PDF 582–592; §11-5 phasors printed 469 = PDF 470 | Boylestad Ch 14 §14.5–14.11 complex numbers, polar/rectangular, math operations, calculator methods, phasors, printed 617–~635 = PDF 619–~637; handout §12.3 PDF 10–24 | Handout Examples 12-5 to 12-17 (worked) |
| E-3.4 | Floyd §12-6 capacitors in ac, §14-5 inductors in ac (reactance) | **Boylestad Ch 14 §14.2–14.3** (response of R, L, C; frequency response), printed 596–~610 = PDF 598–~612 | Boylestad Ch 14 problems (e.g. "given $v$ across C, find $i$" as in the 2026 final) |
| E-3.5 | Floyd Ch 13 §13-2 to 13-6 (series and parallel RC), Ch 15 (RL), Ch 17 §17-1, 17-2, 17-4, 17-5 (RLC impedance and analysis), printed 798–~822 = PDF 799–~823 | Boylestad Ch 15 series ac printed 641 = PDF 643; Ch 16 parallel ac printed 685 = PDF 687; **Ch 17 series-parallel ac** printed 725 = PDF 727 (exam figure source) | Boylestad Ch 15–17 problems |
| E-3.6 | Floyd §15-7 power in RL circuits and power factor, printed 731–~734 = PDF 732–~735 | **Boylestad §14.4 average power and power factor** printed 611 = PDF 613 (exam figure source: loads with $v$, $i$ given); Ch 20 power (ac) printed 831 = PDF 833 (§20.7 power triangle, §20.9 pf correction) | Boylestad §14.4 and Ch 20 problems |
| E-3.7 | Floyd Ch 17 §17-3 series resonance printed 805 = PDF 806; §17-6 parallel resonance printed 818 = PDF 819; §17-8 bandwidth printed 831 = PDF 832 | **Boylestad Ch 21** resonance, chapter start printed 865 = PDF 867; §21.5 selectivity printed 873; §21.9 series examples printed 879 = PDF 881 | Boylestad Ch 21 problems |

Reference: Nilsson Ch 9 sinusoidal steady state (printed 318 = PDF 344), Ch 10 power (printed 374 = PDF 400).

## 3. External resources
Each entry was checked on 2026-12-04 (fetched or confirmed in search results) unless noted. All are free and in English.
Tags: **P** = Primary (use alongside the unit), **S** = Supplement (when stuck), **R** = Reference (look-ups, depth).

| Resource | URL | Units | Tag | Strategy |
|----------|-----|-------|-----|----------|
| Falstad Circuit Simulator (CircuitJS), runs in the browser; built-in "Circuits" example menu, Directions page, examples index | https://www.falstad.com/circuit/ | all labs; E-1.3 to E-3.7 | P (lab) | Build every textbook example here first: the animated current dots make KCL/KVL and charging visible. |
| LTspice (Analog Devices), free, Windows/macOS | https://www.analog.com/ltspice | L-1.3, L-2.x, L-3.2, L-3.3, projects | P (lab) | Use for exact numbers (.op), transients (.tran), frequency sweeps (.ac) and parameter sweeps (.step). Floyd 10e examples include LTspice exercises. |
| "Get up and running with LTspice" (Analog Dialogue article) | https://www.analog.com/en/analog-dialogue/articles/get-up-and-running-with-ltspice.html | before L-1.3 | S | Read once (about 1 P of the L-1.3 time) before the first LTspice lab. Found in search results; not fetched. |
| Tinkercad Circuits (free Autodesk account; multimeter, function generator, oscilloscope) | https://www.tinkercad.com/circuits | L-1.1 | S (lab) | Use for the first lab only: breadboard plus multimeter wiring builds measuring habits (ammeter in series, voltmeter in parallel). Note: its function-generator "Amplitude" is peak-to-peak (per a university lab guide). |
| EveryCircuit (free tier limits your own circuits to 5 components; full version is a one-time purchase) | https://everycircuit.com/ | optional | R | Phone-only revision toy. Not recommended for graded labs because of the 5-component limit. |
| MIT OCW 6.002 *Circuits and Electronics*, Spring 2007 (Agarwal; video lectures, notes, assignments, exams) | https://ocw.mit.edu/courses/6-002-circuits-and-electronics-spring-2007/ | E-1.3 to E-1.7, E-2.1, E-2.2, E-2.5, E-2.6 | R | Watch the early lectures on the node method, superposition/Thevenin and first-order RC/RL after the textbook pass. Its depth goes past EEE 121, so use it for depth only. |
| Khan Academy, Electrical Engineering > Circuit analysis (videos by Willy McAllister) | https://www.khanacademy.org/science/electrical-engineering/ee-circuit-analysis-topic | E-1.2 to E-1.7, E-2.5, E-3.3 to E-3.5 | P (video) | Short videos per method (node voltage in steps, mesh, superposition, Thevenin, RC natural response, ac analysis). The topic path appeared in search results, but the page did not load for the checker, so open it to confirm. |
| Spinning Numbers (same author's videos and articles, continued after Khan Academy) | https://spinningnumbers.org/ | same as Khan | S | Use the written articles when a video is too slow. Confirmed from search results. |
| ALL ABOUT ELECTRONICS (YouTube channel) | https://www.youtube.com/@ALLABOUTELECTRONICS | E-1.x to E-3.x | S | Exam-style worked numericals. The channel exists, but **playlist titles could not be verified**. Search inside the channel for "mesh analysis", "Thevenin" or "resonance". |
| J. Fiore, *DC Electrical Circuit Analysis: A Practical Approach* (open textbook, LibreTexts) | https://eng.libretexts.org/Bookshelves/Electrical_Engineering/Electronics/DC_Electrical_Circuit_Analysis_-_A_Practical_Approach_%28Fiore%29 | Block 1–2 | S | Free extra exercises at Floyd's level, for when you have used up the odd-numbered problems. |
| J. Fiore, *AC Electrical Circuit Analysis: A Practical Approach* (LibreTexts, CC BY-NC-SA) | https://eng.libretexts.org/Bookshelves/Electrical_Engineering/Electronics/AC_Electrical_Circuit_Analysis:_A_Practical_Approach_(Fiore) | Block 3 | S | Phasors, RLC, ac power and resonance, with extra problems. |

Not verified, so not listed: specific YouTube playlist URLs and the Khan Academy unit-by-unit lesson list.

## 4. Past-paper analysis
Files are in `library/01_Past_Papers/EEE_121/`. All are scanned images with no text layer. Sampled: 14 page images.
CT 1 (1 page), CT 2 (1 page), Midterm (2 pages), Semester Final (all 4 pages), and the Previous Year Questions file
(53 pages; PDF pages 1, 2, 15 and 41 viewed). `_Mixed/` was **not** sampled (image budget).

### 4.1 Papers seen
| Paper | Format | Questions (marks) |
|-------|--------|-------------------|
| CT-1 (`EEE 121 - CT 1.pdf`) | 15 marks, 25 min | $R_T$ of three series/parallel/compound networks (7); series circuit: $I$, each $V$, source power, power in $20\,\Omega$ (8) |
| CT-2 (`EEE 121 - CT 2 (AC Fundamentals).pdf`) | 10 marks, 20 min | Read a sinusoid plot: peak, instantaneous values, p-p, period, cycles, frequency (5); phase relationship of 5 $v$/$i$ pairs, including sin/cos and negative-sign forms (5) |
| Midterm 2026 (`EEE 121 - Midterm.pdf`) | 15 marks, 35 min | Current source parallel to voltage source: $V_s$, $I_1$, $I_2$ (2); $I_L$ plus source conversion (2); branch-current (3); superposition (4); Thevenin of a shaded network (4) |
| Final 2026 (`EEE 121 - Semester Final.pdf`) | 60 marks, 3 h; answer all 6, with alternatives in Q2, Q4, Q6 | Q1 (3+2+3+2): define charge, current, voltage + units; R, L, C as passive elements with $v$–$i$ relations; series $V_b$, $V_{ab}$, $V_c$; $I$ from $P$ and $R$. Q2: branch-current, KCL, source conversion; OR loaded-divider design, $V_{ab}$/$V_c$ with a $-19$ V supply, $I$ in a mixed-source network. Q3: superposition (×2) + "why not for power". Q4: why Thevenin/Norton; Thevenin of shaded; 3-mesh equations; OR parallel RLC admittance and diagram, $Z_T$ of a series-parallel ac network, $i_C$ from $v = 30\sin 400t$ on $1\,\mu$F. Q5: RC $\tau$ and $v_C$, $i_C$ sketches; angle where $10\sin 377t = 4$; average power. Q6: power factor (lead/lag) of loads; average power from $v$, $i$; $v_L$ by complex algebra; OR sinusoid to phasor and back (50 Hz), phase relationships |
| Final 2024 (PYQ PDF p.1–2) | 54 marks, 4 h; 6 questions, any 3 from each of 2 sections | Ideal vs practical voltage/current sources (3); fuse vs circuit breaker (2); zero-ohm resistor (2); Ohm's-law reasoning (2); resistor power rating (2) and overheating check (1.5); rms of $1.5\sin\omega t + 6$ V (2.5); voltmeter loading (3); supernode/supermesh (2); $R_{ab}$ of a bridge (4); 2-mesh (3); KCL statement (2) and ammeter KCL (3); load vs bleeder current (2); source conversion (2) |
| Final 2021 (PYQ PDF p.15) | 54 marks, 4 h, 3 from each section | VDR and CDR with examples (2); current source and ideal V vs I source (2); mesh equations solved by determinants (3) ... (rest not viewed) |
| PYQ PDF p.41 (year not visible on that page) | — | Prove $V_{rms} = V_m/\sqrt2$; series-parallel ac network $Z_T$, $I$, branch values, phasor diagram (**same Boylestad figure as the 2026 final**); series resonance: $I$, $V_R$, $V_L$, $V_C$, $Q_s$, BW, power at half-power frequencies |

### 4.2 Patterns
| Topic (unit) | Seen in | Typical marks | Style |
|--------------|---------|---------------|-------|
| Mesh/nodal incl. supermesh/supernode, determinants (E-1.7) | 2021, 2024, 2026 F | 2–4 | Numerical; "write the mesh equations" and "solve using determinants" |
| Sources, source conversion, branch-current (E-1.6) | 2021, 2024, Mid 2026, F 2026 | 2–4 | Numerical plus "compare ideal vs practical" theory |
| Series/parallel, dividers, KCL/KVL, $V_{ab}$ notation (E-1.3 to E-1.5) | CT-1, 2021, 2024, F 2026 | 2–8 | Numerical, Boylestad figures |
| Superposition (E-2.1) | Mid 2026, F 2026 (twice + theory) | 2–4 | Numerical plus "why not for power" |
| Thevenin/Norton (E-2.2) | Mid 2026, F 2026 | 3–4 | "Thevenin of the shaded network" |
| Sinusoid reading, phase relations (E-3.1) | CT-2, F 2026 (same pairs as CT-2) | 2–5 | Short numerical |
| Phasor conversion, complex algebra (E-3.3) | F 2026 | 2–4 | Numerical |
| Impedance/admittance, ac networks, phasor diagram (E-3.5) | F 2026, PYQ p.41 | 3–4 | Numerical plus diagram |
| AC power, power factor (E-3.6) | F 2026 (3 parts) | 3–4 | Numerical, lead/lag |
| RMS/average incl. proof (E-3.2) | 2024, PYQ p.41 | 2.5–3 | Derivation or numerical |
| RC transients (E-2.5) | F 2026 | 4 | $\tau$ plus sketches |
| Resonance, Q, BW (E-3.7) | PYQ p.41 | ~4 | Multi-part numerical |
| Definitions and practical items (fuse, power rating, meter loading, zero-ohm) (E-1.1, E-1.2) | 2024, F 2026 Q1 | 1–3 | Theory |

**Conclusions.** About 70% of marks are numerical, 20–25% short theory or definitions, and under 10% derivation
(RMS proof, "why superposition fails for power"). Difficulty is moderate: textbook-example level, often the
Boylestad figure itself. The most exam-heavy units are **E-1.7, E-1.6, E-2.1/E-2.2, E-3.1/E-3.3, E-3.5 and E-3.6**.
Strategy: master Floyd for concepts, then drill the Boylestad examples and odd-numbered problems of the matching sections.
Questions repeat across papers (the CT-2 phase pairs reappear in the 2026 final, and the ac network figure recurs),
so a full pass through the PYQ file in Block 3 is worthwhile.

## 5. Prerequisite gaps and quick fixes
| Gap | Needed for | Quick fix (time) |
|-----|-----------|------------------|
| Engineering notation, prefixes, unit conversion | all | Floyd §1-3 to 1-4, PDF 24–30 (0.5 P, inside E-1.1) |
| Solving 2×2 and 3×3 linear systems; determinants/Cramer's rule | E-1.6, E-1.7, Project A | Floyd §9-1, PDF 367–377 (includes the determinant method); Boylestad Appendix "Determinants" (printed 1109). Links to MAT 133 matrices if covered there. Calculator (fx-991-class) equation mode as a check |
| Trigonometry: radians/degrees, sin/cos shifts, $\cos\theta = \sin(\theta + 90^\circ)$ | E-3.1, CT-2-style phase questions | Boylestad §13.4–13.6; handout §12.2.8–12.2.9 PDF 8–9 (0.5 P) |
| Complex numbers (rectangular/polar, $e^{j\theta}$) | E-3.3 to E-3.7 | Floyd §13-1 PDF 582–592; handout §12.3 PDF 10–24. HSC algebra refresh (1 P, inside E-3.3) |
| Exponentials and natural logs ($e^{-t/\tau}$, solving for $t$) | E-2.5, E-2.6 | Floyd §12-5 universal exponential curves; MAT 135 (calculus) background (0.5 P) |
| Derivative/integral of sinusoids ($i = C\,dv/dt$, $v = L\,di/dt$, average/RMS integrals) | E-2.4, E-3.2, E-3.4 | MAT 135 differentiation and integration; Boylestad §13.7–13.8 |
| C programming (arrays, loops, functions, `math.h`) | Projects | CSE 113/114 material in this programme |

## 6. Lab plan (EEE 122)
**Simulator choice in short.** Falstad for intuition and quick checks; LTspice for anything numerical, swept or
time-domain (it is also what Floyd 10e uses); Tinkercad only for meter technique in L-1.1; EveryCircuit not used
(5-component limit). Each lab is about 1 P: 10 min build, 10 min measure, 5 min write-up start. The report is
finished in a second short sitting if needed.

**Every lab report contains:** (1) Aim; (2) theory with the key formula; (3) circuit diagram (simulator
screenshot plus component values); (4) data table; (5) calculation vs measurement, with
$\%\,\text{error} = \dfrac{|\text{measured} - \text{calculated}|}{|\text{calculated}|}\times 100$; (6) graph where relevant;
(7) discussion of error sources (meter loading, rounding, tolerance) and conclusion. Template: `EEE_122/lab-report-template.md`.

| Lab | Simulator | Circuit to build | Measure | Report focus |
|-----|-----------|------------------|---------|--------------|
| L-1.1 V, I, R and Ohm's law | TC (meters on a breadboard), then FAL | One resistor (e.g. $1\,\text{k}\Omega$) on a variable dc source of 0–10 V in 1 V steps; repeat with $2.2\,\text{k}\Omega$ | $V$, $I$ at each step; $R$ with the ohmmeter (power off) | Plot $I$ vs $V$; slope $= 1/R$; power $P = VI$ vs rating |
| L-1.2 Series, parallel and divider rules | FAL | (a) 3 resistors in series on 12 V; (b) 3 in parallel; (c) a compound network (e.g. CT-1 figure b) | Each $V$ and $I$; $R_T$ | Check KVL sum, KCL sum, VDR and CDR predictions; % error |
| L-1.3 KVL/KCL with mesh and nodal | LTS (.op) + FAL | A 2-source, 3-mesh network from the exam papers (e.g. 2021 Fig. 1 or the 2026 final Q4c) | All branch currents and node voltages | Hand mesh plus hand nodal solutions vs simulation (three-way agreement) |
| L-2.1 Thevenin, Norton, superposition | LTS (.op, .step on $R_L$) + FAL | Midterm 2026 Q5 shaded network with $R_L$ | $V_{oc}$, $I_{sc}$; $R_{Th}$ by killing sources; superposition by one source at a time; $P_L$ vs $R_L$ sweep | Equivalence check (same $I_L$ for 3 values of $R_L$); max-power peak at $R_L = R_{Th}$ |
| L-2.2 RC and RL transients | LTS (.tran; PULSE source) | RC: $10\,\text{k}\Omega$, $10\,\mu\text{F}$, 20 V (2026 final Q5); RL: e.g. $1\,\text{k}\Omega$, 100 mH | $v_C(t)$, $i_C(t)$; $v_L$, $i_L$; time to 63.2% and 99% | Measure $\tau$ from the curve vs $RC$ and $L/R$; overlay of theory |
| L-3.1 Sinusoids, RMS and average | FAL (scope view) + LTS (`.meas` RMS/AVG) | Sine source 10 V peak, 50 Hz, into $R$; plus a dc offset version (2024 $1.5\sin\omega t + 6$ V case) | Peak, p-p, period, frequency; RMS and average (full-wave and half-cycle) | Compare with $V_m/\sqrt2$ and $2V_m/\pi$; phase shift between two sources |
| L-3.2 Frequency response of R, L, C; impedance | LTS (.ac sweep 10 Hz–100 kHz) | Each element alone in series with a $1\,\Omega$ sense resistor; then a series RL and RC | $|Z|$ and phase vs $f$ | Plot $X_L = 2\pi fL$, $X_C = 1/(2\pi fC)$ vs measured; phase $\pm 90^\circ$ |
| L-3.3 Resonance, Q, power factor | LTS (.ac) + FAL | Series RLC (e.g. $R = 20\,\Omega$, $L = 10$ mH, $C = 1\,\mu$F); a lagging RL load for pf | $f_0$, BW (−3 dB), $Q$; $V_L$, $V_C$ at resonance; $P$, $Q$, $S$, pf | $f_0 = 1/(2\pi\sqrt{LC})$, $Q = X_L/R$, $BW = f_0/Q$ vs measured; power triangle |

## 7. Project options (8–10 P each, built across Blocks 2–3; outside the 45 P study budget)
Each project has a C component, so it doubles as CSE 113/114 practice. Graded deliverables: (a) design note (1 page),
(b) C source that compiles with `gcc -Wall -Wextra` and has no warnings, (c) test table: C output vs hand calculation
vs LTspice, at least 3 circuits, (d) README with build/run steps, (e) 5-minute demo or recorded walkthrough.

| Option | Scope | C component | Validation | Stretch |
|--------|-------|-------------|------------|---------|
| **A. Mesh/Nodal solver** (recommended: strongest exam link) | Read a netlist-like text file (resistors, independent V and I sources) and build the nodal matrix $G\mathbf{v} = \mathbf{i}$ (or mesh $R\mathbf{i} = \mathbf{v}$) | Gaussian elimination with partial pivoting; 2D arrays; file I/O; functions | Exam circuits (2021 Fig. 1, 2026 Q4c) vs hand solution and LTspice `.op` | Voltage sources via MNA; print Thevenin equivalent between two nodes |
| **B. RC/RL transient calculator** | Given $R$, $C$ or $L$, $V_0$, $V_\infty$: print $v(t)$, $i(t)$ tables and times to reach a target; CSV output for plotting | `math.h` (`exp`, `log`); loops; CSV writing | Compare with LTspice `.tran` exported data (max error) | Euler-method numerical solver vs exact formula (introduces numerical methods) |
| **C. RLC resonance / frequency-response explorer** | Series or parallel RLC: sweep $f$, compute $Z$, $\lvert I\rvert$, phase, pf; find $f_0$, BW, $Q$ | `complex.h` (C99 `double complex`) or a hand-written complex struct | Compare with LTspice `.ac` and the resonance exam question (PYQ p.41) | Power triangle and pf-correction capacitor calculator |
