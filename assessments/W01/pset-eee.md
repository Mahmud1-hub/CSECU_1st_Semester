# W01 Problem Set: EEE 121 Electrical Engineering

| | |
|---|---|
| Programme week | W01 (Days 1–7) |
| Released | Day 1, Sat 2026-12-05 |
| **Due** | **Day 9, Sun 2026-12-13, 23:59** |
| Units | E-1.1 quantities, SI units, prefixes · E-1.2 Ohm's law, power, energy, power rating · E-1.3 (first part) series circuits and KVL |
| Marks | 20 (EEE 121 problem-set component, 25% of the course). The simulator lab is separate: see `lab-eee.md` (EEE 122) |
| Expected time | about 60–75 minutes |

**When to work on it** (from `schedule/block-1.md`): Q1 and Q5 after Day 2 (E-1.1, E-1.2); Q3 after Day 5
(power rating); Q2 and Q4 after the Day 5 series/KVL slot. Finish by Day 9.

**Scope note.** The voltage-divider rule and the subscript/ground notation ($V_{ab}$, $V_b$) are taught in Week 2
(Day 9). Nothing here needs them: every voltage can be found with Ohm's law and KVL.

## Rules
- **Open book, open notes, calculator allowed.** Draw the circuit for every circuit question and mark the current
  direction and the $+/-$ polarity of every voltage you use.
- **Own work.** Do not copy a worked solution. Hints from Claude are allowed and never penalised, but must be declared.
- **Units and significant figures.** Every answer needs a unit. Give 3 significant figures unless a value is exact.
- **Late work:** up to 24 h late costs 20%; after that 0 (unless a declared breather moved the deadline).
- **Submit** typed answers as `assessments/W01/submissions/pset-eee.md`, or photos `pset-eee-p1.jpg`, …

Paste this at the top of your submission:
```
I worked on this myself, within the stated rules.
Hints used: none | Q3 (asked for a hint on …)
Time taken: …
```

**Basis tags.** `original` = the CU question unchanged; `adapted` = values or context changed, same method and level.
Mix in this set: CU style 12 marks (60%), top-university style 5 marks (25%), textbook 3 marks (15%).

---

## Q1. Basic quantities (4 marks) `[CU 2026 Final Q1(a) and Q1(d), adapted]`
(a) Define **electric charge**, **current** and **voltage**, and state the SI unit of each. Write the defining equation
that links each pair: current and charge, voltage and energy. **[2]**

(b) A $6.8\ \text{k}\Omega$ resistor dissipates $50\ \text{mW}$. Determine the current through it and the voltage
across it. **[2]**

## Q2. A series circuit (5 marks) `[CU EEE 121 CT-1 Q2 (Boylestad-style series figure), adapted]`
A $54\ \text{V}$ battery $E$ drives three resistors in series, $R_1 = 10\ \Omega$, $R_2 = 18\ \Omega$ and
$R_3 = 8\ \Omega$. The negative terminal of the battery is connected to ground.

```
        +   R1 = 10 Ω        R2 = 18 Ω
   ┌────────/\/\/────────────/\/\/────────┐
   │                                      │
  ─┴─  E = 54 V                           /
  ───                                     \  R3 = 8 Ω
   │ -                                    /
   │                                      │
   └──────────────────┬───────────────────┘
                     ─┴─  ground
```

(a) Find the total resistance $R_T$ and the source current $I_s$. **[1]**

(b) Find the voltage across each resistor, $V_1$, $V_2$ and $V_3$. **[1.5]**

(c) Verify Kirchhoff's voltage law around the closed loop. Write the KVL equation with signs, going clockwise. **[0.5]**

(d) Calculate the power delivered by the source. **[1]**

(e) Find the power delivered to $R_2$, and show that the power delivered by the source equals the total power
absorbed by the three resistors. **[1]**

## Q3. Power rating (3 marks) `[CU 2024 Final: resistor power rating and overheating check, adapted]`
(a) What is the **power rating** of a resistor, and why must the power it actually dissipates stay below it? **[1]**

(b) A $2.2\ \text{k}\Omega$, $\tfrac14\ \text{W}$ resistor is connected directly across a $30\ \text{V}$ supply.
Will it overheat? Show the calculation. If it will, which standard rating ($\tfrac18$, $\tfrac14$, $\tfrac12$, 1 or 2 W)
would you choose instead, and why? **[1]**

(c) What is the largest dc voltage that can be applied across the original $\tfrac14\ \text{W}$ resistor without
exceeding its rating? **[1]**

## Q4. KVL with an unknown element and a power balance (5 marks) `[Top-university calibration: MIT 6.002-style lumped-circuit power-balance problem; written for this programme, not copied from a specific problem]`
A series loop contains a $24\ \text{V}$ source, $R_1 = 200\ \Omega$, an unknown two-terminal element $X$, and
$R_2 = 400\ \Omega$, in that order. An ammeter in the loop reads $I = 30\ \text{mA}$, flowing out of the source's
$+$ terminal and through $R_1$, then $X$, then $R_2$.

(a) Use KVL to find the voltage $V_X$ across $X$, and state which terminal of $X$ is positive. **[1.5]**

(b) Using the passive sign convention, is $X$ absorbing or supplying power? How much? **[1]**

(c) Write the full power balance: the power supplied by the source and the power absorbed by $R_1$, $X$ and $R_2$.
Show that it balances. **[1]**

(d) If $X$ were simply a resistor, what would its resistance be? **[0.5]**

(e) How much energy does the source deliver in 2 hours? Give it in watt-hours and in joules. **[1]**

## Q5. Units, charge and energy (3 marks) `[Floyd 10e, Ch 2 Problems 4 and 9; Ch 4 Problems 8–10 and 12, adapted]`
(a) How many electrons make up a charge of $480\ \text{nC}$? (Take $e = 1.602\times10^{-19}\ \text{C}$.) **[0.5]**

(b) A resistor carrying $40\ \text{mA}$ converts $36\ \text{J}$ of electrical energy into heat in $60\ \text{s}$. What is the
voltage across it? **[1]**

(c) A $60\ \text{W}$ ceiling fan runs 8 hours a day for 30 days. How many kilowatt-hours does it use? At Tk 8.50 per kWh,
what does that cost? **[1]**

(d) Write in engineering notation with a metric prefix: $0.00047\ \text{A}$, $22\,000\,000\ \Omega$,
$0.0068\ \text{W}$, $15\,000\ \text{V}$. **[0.5]**

---

### Further reading
- Floyd 10e: Ch 2 §2-2 to §2-6 (PDF 43–69), Ch 3 §3-1 to §3-4 (PDF 94–104), Ch 4 (PDF 120–129), Ch 5 §5-1 to §5-6
  (PDF 143–161). Odd answers at PDF 1006–1011.
- Boylestad 14e for exam-style figures: Ch 4 §4.2–4.5 (PDF 129–140), Ch 5 §5.6 KVL (PDF 168).
- Where this is used later: KVL and power balance are the base of mesh/nodal analysis (Block 1, Week 3), of every
  electronics course, and of digital-logic power and fan-out calculations.
