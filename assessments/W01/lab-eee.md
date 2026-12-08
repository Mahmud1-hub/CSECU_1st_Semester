# W01 Lab Task: EEE 122 L-1.1, Voltage, Current, Resistance and Ohm's Law

| | |
|---|---|
| Programme week | W01 (Days 1–7) |
| Lab slot | **Day 8, Sat 2026-12-12** (original Day 6 P3) (one pomodoro: about 10 min build, 10 min measure, 5 min start the write-up), per `schedule/block-1.md` |
| **Due** | **Day 9, Sun 2026-12-13, 23:59** (finish the report in the Day 9 submission slots) |
| Units | L-1.1 (pairs with E-1.1 and E-1.2; KVL is used in one viva question) |
| Simulators | **Tinkercad Circuits** (tinkercad.com/circuits, free account) for meter technique, then **Falstad CircuitJS** (falstad.com/circuit) |
| Marks | 20 (EEE 122 weekly lab-task component, 45% of the course; lowest of 9 weeks dropped) |
| Report | `EEE_122/labs/L-1.1-report.md`, made from `EEE_122/lab-report-template.md`; screenshots as `EEE_122/labs/L-1.1-*.png` |

## Aim
Measure voltage, current and resistance correctly with simulated meters, and verify Ohm's law $V = IR$ for two
resistors by showing that $I$ is proportional to $V$ with slope $1/R$. Check the power $P = VI$ against a
$\tfrac14\ \text{W}$ rating.

## How it is graded (SYLLABUS §4.3, CS50 axes)

| Axis | Marks | What earns them |
|---|---|---|
| Correctness | 9 | Circuits built as specified; every reading recorded with units; calculated values and % errors right; slope and resistance from the graph right; power-rating results right |
| Design | 4 | Measurement technique: ammeter in series, voltmeter in parallel, ohmmeter only with power off; tables laid out so the comparison is obvious; graph with labelled axes, units and a best-fit line |
| Style | 2 | Report follows the template's seven sections; screenshots captioned; consistent significant figures (3) |
| Self-viva | 5 | Section 8 of the report: clear answers to V1–V8 in your own words |

---

## Part A (Tinkercad): meter technique with $R = 1\ \text{k}\Omega$
1. New circuit. Place a **breadboard**, a **DC power supply**, one **resistor** set to $1\ \text{k}\Omega$, and **two
   multimeters**.
2. Set multimeter 1 to **current** (A) and connect it **in series** between the supply's $+$ terminal and the resistor.
   Set multimeter 2 to **voltage** (V) and connect it **in parallel** across the resistor.
3. Set the supply to $0\ \text{V}$ and start the simulation. Step the supply from $0$ to $10\ \text{V}$ in $1\ \text{V}$
   steps (11 readings). Record $V$ (from multimeter 2) and $I$ (from multimeter 1) in Table 1.
4. **Stop the simulation**, disconnect the resistor from the supply, set a multimeter to **resistance** ($\Omega$) and
   measure $R$ directly. Record it.
5. Screenshot the working circuit at $V = 5\ \text{V}$ with both meter readings visible: `L-1.1-tinkercad.png`.

**Table 1** ($R_\text{nominal} = 1\ \text{k}\Omega$; $R_\text{ohmmeter} = \ldots$)

| # | Supply setting (V) | $V$ measured (V) | $I$ measured (mA) | $I$ calculated $= V/R$ (mA) | % error | $P = VI$ (mW) |
|---|---|---|---|---|---|---|
| 1 | 0 | | | | — | |
| 2 | 1 | | | | | |
| … | … | | | | | |
| 11 | 10 | | | | | |

## Part B (Falstad): repeat with $R = 2.2\ \text{k}\Omega$
1. Start from a blank circuit. Build a loop of a **dc voltage source** and one **resistor** of $2.2\ \text{k}\Omega$
   (set values by editing each component). Add an ammeter and a voltmeter if you like, or hover over the resistor:
   the information box shows its current, voltage and power.
2. Take the same 11 readings, $0$ to $10\ \text{V}$ in $1\ \text{V}$ steps, into Table 2 (same columns as Table 1,
   with $R_\text{nominal} = 2.2\ \text{k}\Omega$).
3. Change the resistor back to $1\ \text{k}\Omega$ and check **two** rows of Table 1 (e.g. $3\ \text{V}$ and
   $8\ \text{V}$). Do Tinkercad and Falstad agree?
4. Screenshot at $V = 5\ \text{V}$ with the readout visible: `L-1.1-falstad.png`.

## Part C: power rating check
Assume both resistors are rated $\tfrac14\ \text{W}$.
1. **By calculation:** find the largest voltage each resistor can take without exceeding $0.25\ \text{W}$
   ($P = V^2/R$). Also give the current at that voltage.
2. **In Falstad:** set the source to your calculated voltage for the $1\ \text{k}\Omega$ resistor and read the power
   from the information box. Does it show about $0.25\ \text{W}$?
3. Record both in Table 3.

**Table 3**

| Resistor | $V_\text{max}$ calculated (V) | $I$ at $V_\text{max}$ (mA) | $P$ read in Falstad at $V_\text{max}$ (W) | % error |
|---|---|---|---|---|
| $1\ \text{k}\Omega$ | | | | |
| $2.2\ \text{k}\Omega$ | | | | |

## Part D (Tinkercad, observation only): a meter in the wrong place
With the supply at $5\ \text{V}$, move the **current** meter so it sits **in parallel** with the resistor (across it)
instead of in series. Record what the simulator shows (meter reading, any warning, supply current limit), then put it
back. Do **not** do this with a real meter. In two or three sentences, explain what happened using the fact that an
ideal ammeter has (almost) zero resistance.

---

## Graph (report section 6)
Plot $I$ (mA, vertical axis) against $V$ (V, horizontal axis) for **both** resistors on one graph, with a best-fit
straight line through the origin for each. Use any spreadsheet (export the chart as `L-1.1-graph.png`) or draw it by
hand on graph paper and photograph it.
- Find each slope in mA/V (use two points far apart on the line, not two neighbouring readings).
- Compute $R = 1/\text{slope}$ and its % error from the nominal value.

## The report: `EEE_122/labs/L-1.1-report.md`
Copy `EEE_122/lab-report-template.md` and fill every section:
1. **Aim**: one or two sentences.
2. **Theory**: Ohm's law $V = IR$; $P = VI = I^2R = V^2/R$; why the $I$–$V$ graph of a resistor is a straight line
   through the origin with slope $1/R$; why an ammeter goes in series and a voltmeter in parallel.
3. **Circuit diagram**: the two screenshots, plus a component table (supply, resistors, meters and their settings).
4. **Data table**: Tables 1, 2 and 3.
5. **Calculation vs measurement**: one fully worked row for each resistor ($I_\text{calc}$, % error, $P$), then
   $\%\,\text{error} = \dfrac{|\text{measured} - \text{calculated}|}{|\text{calculated}|} \times 100$.
6. **Graph**: as above, with both slopes and the resistances from the slopes.
7. **Discussion and conclusion**: was Ohm's law verified, and within what % error? Why are simulator errors so small
   (ideal meters, display rounding)? Which error sources would appear on a real bench (meter loading, resistor
   tolerance, e.g. ±5%, contact resistance, heating)? What happened in Part D, and why?
8. **Self-viva** (add this section after 7): answer V1–V8.

### Self-viva questions
- V1. Why must an ammeter be connected in series and a voltmeter in parallel? What would an ideal ammeter and an ideal
  voltmeter each "look like" to the circuit (their resistance)?
- V2. Why must the power be off (or the resistor disconnected) when you measure resistance with an ohmmeter?
- V3. Your graph is a straight line through the origin. What does that tell you about the resistor, and what would the
  graph look like for a component that does **not** obey Ohm's law (name one)?
- V4. The $2.2\ \text{k}\Omega$ line is less steep than the $1\ \text{k}\Omega$ line. Explain why, in terms of the slope.
- V5. At $10\ \text{V}$, which resistor dissipates more power, and by what factor? Explain using $P = V^2/R$.
- V6. If a real $1\ \text{k}\Omega$ resistor has ±5% tolerance, what range of currents would you expect at
  $10\ \text{V}$?
- V7. In Part A the supply, the ammeter and the resistor form one series loop. Write KVL for this loop at
  $V = 6\ \text{V}$, treating the ammeter as ideal. What does that say about the voltage across an ideal ammeter?
- V8. In one or two sentences: where will you meet the $I$–$V$ characteristic again (hint: diodes and transistors in
  Electronics, and logic-gate input/output levels in Digital Logic)?

## What to submit
1. `EEE_122/labs/L-1.1-report.md` with sections 1–8 and the images `L-1.1-tinkercad.png`, `L-1.1-falstad.png`,
   `L-1.1-graph.png` in `EEE_122/labs/` (PNG or JPG; **not** PDF, which `.gitignore` blocks).
2. `assessments/W01/submissions/lab-eee.md`: the header below and a one-line pointer to the report.
```
I worked on this myself, within the stated rules.
Hints used: none | Part C (asked for a hint on …)
Time taken: …
```

**Late work:** up to 24 h late costs 20%; after that 0 (unless a declared breather moved the deadline).

### Further reading
Floyd 10e Ch 2 §2-7 "Basic circuit measurements" (PDF 70–75), Ch 3 §3-1 to §3-4 (PDF 94–104), Ch 4 §4-3 power
ratings (PDF 124–127); Boylestad 14e Ch 4 §4.2–4.5 (PDF 129–140).
