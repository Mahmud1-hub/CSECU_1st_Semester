---
layout: sheet
ticks: yes
top: First Semester B.Sc. Engineering, Rebuild Programme
title: EEE 122 (Electrical Engineering Lab)
left: Lab Sheet 1 (L-1.1)
right: Marks: 20
left2: Due: Sunday, 3 January 2027
right2: Ohm's Law
instructions: Complete Parts A to D in the simulators and write one report. Record every reading with its unit, to three significant figures. Marks: correctness 9, design 4, style 2, viva answers 5.
---

**Aim.** Measure voltage, current and resistance correctly with simulated meters, and verify Ohm's law $V = IR$ for two resistors by showing that $I$ is proportional to $V$ with slope $1/R$. Check the power $P = VI$ against a rating of $\tfrac14\ \text{W}$.

**Simulators.** Tinkercad Circuits (tinkercad.com/circuits, free account), then Falstad (falstad.com/circuit).

## Part A. Meter technique in Tinkercad, R = 1 kΩ

A1. Place a breadboard, a DC power supply, one resistor of $1\ \text{k}\Omega$ and two multimeters.

A2. Set the first multimeter to current and connect it in series between the supply's $+$ terminal and the resistor. Set the second to voltage and connect it in parallel across the resistor.

A3. Step the supply from $0$ to $10\ \text{V}$ in $1\ \text{V}$ steps. Record the 11 readings of $V$ and $I$ in Table 1.

A4. Stop the simulation, disconnect the resistor from the supply, and measure $R$ directly with a multimeter set to resistance.

A5. Take a screenshot at $5\ \text{V}$ with both readings visible.

**Table 1.** Nominal $R = 1\ \text{k}\Omega$; measured $R = \ldots$

| Supply (V) | $V$ measured (V) | $I$ measured (mA) | $I = V/R$ (mA) | Error (%) | $P = VI$ (mW) |
|---|---|---|---|---|---|
| 0 | | | | | |
| 1 | | | | | |
| … | | | | | |
| 10 | | | | | |

## Part B. Repeat in Falstad, R = 2.2 kΩ

B1. From a blank circuit, build a loop of a dc voltage source and one resistor of $2.2\ \text{k}\Omega$. Hover over the resistor to read its current, voltage and power.

B2. Take the same 11 readings into Table 2, laid out like Table 1.

B3. Change the resistor to $1\ \text{k}\Omega$ and check two rows of Table 1. Do the two simulators agree?

B4. Take a screenshot at $5\ \text{V}$ with the reading visible.

## Part C. Power rating

Assume both resistors are rated $\tfrac14\ \text{W}$.

C1. From $P = V^2/R$, calculate the largest voltage each resistor can take, and the current at that voltage.

C2. In Falstad, set the source to your calculated voltage for the $1\ \text{k}\Omega$ resistor. Does the power read about $0.25\ \text{W}$?

C3. Record both resistors in Table 3.

**Table 3**

| Resistor | $V_\text{max}$ (V) | $I$ at $V_\text{max}$ (mA) | $P$ in Falstad (W) | Error (%) |
|---|---|---|---|---|
| $1\ \text{k}\Omega$ | | | | |
| $2.2\ \text{k}\Omega$ | | | | |

## Part D. A meter in the wrong place

D1. In Tinkercad, with the supply at $5\ \text{V}$, move the current meter so that it is in parallel with the resistor. Record what the simulator shows, then put the meter back. Never do this with a real meter. Explain what happened, using the fact that an ideal ammeter has almost no resistance.

## The graph

Plot $I$ (mA) against $V$ (V) for both resistors on one graph, with a best-fit line through the origin for each. Use a spreadsheet, or graph paper and a photograph. Find each slope from two points far apart, compute $R = 1/\text{slope}$, and give its error from the nominal value.

## The report

Write these eight sections in your Word file.

1. **Aim**, in one or two sentences.
2. **Theory.** Ohm's law; the three forms of $P$; why the graph is a straight line through the origin with slope $1/R$; why an ammeter goes in series and a voltmeter in parallel.
3. **Circuit.** The two screenshots, and a list of components with their settings.
4. **Data.** Tables 1, 2 and 3.
5. **Calculation.** One fully worked row for each resistor: calculated $I$, percentage error and $P$.
6. **Graph**, with both slopes and the resistances they give.
7. **Discussion.** Was Ohm's law verified, and within what error? Why are simulator errors so small? Which errors would a real bench add? What happened in Part D, and why?
8. **Viva questions.** Answers V1 to V8.

## Viva questions

V1. Why must an ammeter be in series and a voltmeter in parallel? What resistance would an ideal one of each have?

V2. Why must the power be off, or the resistor disconnected, when you measure resistance?

V3. Your graph is a straight line through the origin. What does that say about the resistor? What would the graph look like for a component that does not obey Ohm's law? Name one.

V4. The $2.2\ \text{k}\Omega$ line is less steep than the $1\ \text{k}\Omega$ line. Explain why, in terms of the slope.

V5. At $10\ \text{V}$, which resistor dissipates more power, and by what factor?

V6. If a real $1\ \text{k}\Omega$ resistor has a tolerance of 5%, what range of currents would you expect at $10\ \text{V}$?

V7. Write KVL for the loop in Part A at $V = 6\ \text{V}$, treating the ammeter as ideal. What does it say about the voltage across an ideal ammeter?

V8. Where will you meet the $I$–$V$ characteristic again? Think of diodes, transistors and logic gates.

---

## Submission
One Word file, `lab-eee.docx`, with the eight sections, the two screenshots and the graph pasted in. Begin it with three lines: *I worked on this myself, within the stated rules. Hints used: … Time taken: …* Drop it in the `inbox` folder and type `/inbox`.

## Reading
Floyd 10e: 2-7 (circuit measurements), 3-1 to 3-4, and 4-3 (power ratings). Boylestad 14e: 4.2 to 4.5.
