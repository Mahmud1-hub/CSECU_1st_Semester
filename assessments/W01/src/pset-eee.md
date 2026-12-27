---
layout: paper
top: First Semester B.Sc. Engineering, Rebuild Programme
title: EEE 121 (Electrical Engineering)
left: Problem Set 1
right: Marks: 20
left2: Due: Sunday, 3 January 2027
right2: Time: about 75 minutes
instructions: Answer all five questions. Open book; a calculator is allowed. Draw every circuit and mark current directions and polarities. Give units, and three significant figures unless a value is exact. Figures in the right-hand margin indicate full marks.
---

## Q1. Basic quantities (4 marks) `[CU 2026 Final Q1(a) and Q1(d), adapted]`
(a) Define **electric charge**, **current** and **voltage**, and state the SI unit of each. Write the defining equation
that links each pair: current and charge, voltage and energy. **[2]**

(b) A $6.8\ \text{k}\Omega$ resistor dissipates $50\ \text{mW}$. Determine the current through it and the voltage
across it. **[2]**

## Q2. A series circuit (5 marks) `[CU EEE 121 CT-1 Q2 (Boylestad-style series figure), adapted]`
A $54\ \text{V}$ battery $E$ drives three resistors in series, $R_1 = 10\ \Omega$, $R_2 = 18\ \Omega$ and
$R_3 = 8\ \Omega$. The negative terminal of the battery is connected to ground.

![Series circuit for Question 2](fig-series.svg)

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

## Submission
Write your answers in one Word file named `pset-eee.docx`. Photographs of handwritten working may be pasted into it. Begin it with three lines: *I worked on this myself, within the stated rules. Hints used: … Time taken: …* Drop everything in the `inbox` folder and type `/inbox`.

## Reading
Floyd 10e: 2-2 to 2-6, 3-1 to 3-4, chapter 4, and 5-1 to 5-6. Boylestad 14e: 4.2 to 4.5 and 5.6 for exam-style figures.

## Where this leads
Kirchhoff's voltage law and power balance are the base of mesh and nodal analysis in Week 3, and of every electronics course.
