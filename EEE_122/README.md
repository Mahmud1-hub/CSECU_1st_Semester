# EEE 122 Electrical Engineering Lab

Lab, 1 credit. Run on simulators (Falstad CircuitJS, LTspice, Tinkercad). Paired with [`../EEE_121/`](../EEE_121/README.md); lab time is inside the EEE budget of about 45 × 25 min.
Source map and lab plan: [`../EEE_121/research/source-map.md`](../EEE_121/research/source-map.md) §6. Report template: [`lab-report-template.md`](lab-report-template.md).

**Status: Block 1 starts Sat 2026-12-05.**

## Lab outcomes (OBE outline, week plan)
1. Measure V, I, R and verify Ohm's law.
2. Analyse series and parallel circuits; validate divider rules.
3. Apply Kirchhoff's laws; mesh and nodal analysis with measured data.
4. Verify Thevenin, Norton and superposition.
5. RC and RL transient response.
6. Sinusoidal signals: RMS and average values.
7. Frequency response of R, L, C.
8. Resonance in RLC circuits; quality factor and power factor.

## Simulators
FAL = Falstad (intuition, quick checks); LTS = LTspice (numbers, sweeps, transients); TC = Tinkercad (meter technique, L-1.1 only).
Each lab is about one 25-min sitting: 10 min build, 10 min measure, 5 min start the write-up.

## Lab plan
Status: ⬜ not started · 🟨 in progress · ✅ done.

| Lab | Title | Simulator | Circuit to build | Measure | Report focus | Block | Status |
|---|---|---|---|---|---|---|---|
| L-1.1 | V, I, R and Ohm's law | TC, then FAL | One resistor (e.g. $1\,\text{k}\Omega$) on 0–10 V in 1 V steps; repeat with $2.2\,\text{k}\Omega$ | $V$, $I$ per step; $R$ by ohmmeter (power off) | $I$ vs $V$ plot; slope $=1/R$; $P=VI$ vs rating | B1 W1 | ⬜ |
| L-1.2 | Series, parallel and divider rules | FAL | 3 resistors in series on 12 V; 3 in parallel; a compound network (e.g. CT-1 fig. b) | Each $V$, $I$; $R_T$ | KVL, KCL, VDR, CDR checks; % error | B1 W2 | ⬜ |
| L-1.3 | KVL/KCL with mesh and nodal | LTS (.op) + FAL | 2-source, 3-mesh network from exam papers (2021 Fig. 1 or 2026 final Q4c) | All branch currents, node voltages | Hand mesh vs hand nodal vs simulation | B1 W3 | ⬜ |
| L-2.1 | Thevenin, Norton, superposition | LTS (.op, .step on $R_L$) + FAL | Midterm 2026 Q5 shaded network with $R_L$ | $V_{oc}$, $I_{sc}$, $R_{Th}$; one source at a time; $P_L$ vs $R_L$ | Same $I_L$ for 3 values of $R_L$; max power at $R_L=R_{Th}$ | B2 | ⬜ |
| L-2.2 | RC and RL transients | LTS (.tran, PULSE) | RC: $10\,\text{k}\Omega$, $10\,\mu\text{F}$, 20 V; RL: e.g. $1\,\text{k}\Omega$, 100 mH | $v_C$, $i_C$, $v_L$, $i_L$; time to 63.2% and 99% | Measured $\tau$ vs $RC$, $L/R$; theory overlay | B2 | ⬜ |
| L-3.1 | Sinusoids, RMS and average | FAL (scope) + LTS (`.meas`) | 10 V peak, 50 Hz into $R$; plus a dc-offset version ($1.5\sin\omega t + 6$ V) | Peak, p-p, period, frequency, RMS, average | Compare with $V_m/\sqrt2$, $2V_m/\pi$; phase shift | B3 | ⬜ |
| L-3.2 | Frequency response of R, L, C; impedance | LTS (.ac 10 Hz–100 kHz) | Each element with a $1\,\Omega$ sense resistor; then series RL and RC | $\lvert Z\rvert$ and phase vs $f$ | $X_L=2\pi fL$, $X_C=1/(2\pi fC)$ vs measured; $\pm 90^\circ$ | B3 | ⬜ |
| L-3.3 | Resonance, Q, power factor | LTS (.ac) + FAL | Series RLC ($R=20\,\Omega$, $L=10$ mH, $C=1\,\mu$F); lagging RL load | $f_0$, BW, $Q$; $V_L$, $V_C$ at resonance; $P$, $Q$, $S$, pf | $f_0=1/(2\pi\sqrt{LC})$, $Q=X_L/R$, $BW=f_0/Q$; power triangle | B3 | ⬜ |

## Folder layout
```
notes/      lab theory notes
labs/       lab reports L-x.y-report.md (from lab-report-template.md), screenshots
practice/   extra exercises
sessions/   tutor session logs; error-log.md
```

## Files
| File | Description |
|---|---|
| `lab-report-template.md` | Template every lab report follows |
| `sessions/error-log.md` | Mistakes made and the rule to remember |
