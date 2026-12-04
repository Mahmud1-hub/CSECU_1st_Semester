# W01 Problem Set: MAT 135 Calculus and Analytic Geometry

| | |
|---|---|
| Programme week | W01 (Days 1–7) |
| Released | Day 1, Sat 2026-12-05 |
| **Due** | **Day 7, Fri 2026-12-11, 23:59** |
| Units | M-1.0 refresher (functions, inverses, domain/range, limit laws, derivative rules incl. chain, implicit and logarithmic differentiation) · M-1.2 limits and continuity ($\varepsilon$–$\delta$ basics, one-sided limits, continuity and differentiability of piecewise functions) · M-1.4 (first part) rates of change, velocity, acceleration |
| Marks | 20 (MAT 135 problem-set component, 25% of the course) |
| Expected time | about 60–75 minutes |

**When to work on it** (from `schedule/block-1.md`): Q1–Q2 after Days 1–2 (M-1.0); Q3–Q5 after Day 5 (M-1.2);
Q6–Q7 after Day 6 (M-1.4). Finish on Day 7.

**Scope note.** No question needs the Mean Value Theorem, extrema tests, L'Hôpital or series (Week 2 onwards).

## Rules
- **Open book, open notes.** A calculator is allowed for arithmetic checks only; every derivative and limit must be
  worked by hand.
- **Own work.** Do not copy from the answer keys of Thomas or OpenStax for the adapted items below. Hints from Claude are
  allowed and never penalised, but must be declared.
- **Show the work.** For limits and derivatives at a point, write the limit you are computing, not just its value.
- **Late work:** up to 24 h late costs 20%; after that 0 (unless a declared breather moved the deadline).
- **Submit** typed answers (Markdown with LaTeX) as `assessments/W01/submissions/pset-mat135.md`, or photos
  `pset-mat135-p1.jpg`, …

Paste this at the top of your submission:
```
I worked on this myself, within the stated rules.
Hints used: none | Q3 (asked for a hint on …)
Time taken: …
```

**Basis tags.** `original` = the CU question unchanged; `adapted` = function or numbers changed, same method and level.
Mix in this set: CU style 12 marks (60%), top-university style 5 marks (25%), textbook 3 marks (15%).

---

## Q1. Functions, inverses, domain and range (3 marks) `[CU 2025 Final Q1(a), Q1(b), adapted]`
(a) Let $f : [1, \infty) \to [0, \infty)$ be defined by $f(x) = \sqrt{x^2 - 1}$. Prove that $f$ is one-one and onto,
and find $f^{-1}(x)$. **[1.5]**

(b) Find the domain and range of **[1.5]**

$$\text{(i)}\ \ g(x) = \sqrt{\,|x + 1| - 3\,} \qquad\qquad \text{(ii)}\ \ h(x) = \frac{1}{\sqrt{4 - x}}$$

## Q2. Differentiation drill (3 marks) `[Thomas 13e §3.7 Ex 2 and Ex 46; §3.8 Ex 41–54 (logarithmic differentiation); same type as CU 2025 Final Q2(a)]`
(a) The curve $x^3 + y^3 = 6xy$ passes through $(3, 3)$. Find $\dfrac{dy}{dx}$ by implicit differentiation and the
slope of the tangent at $(3, 3)$. **[1]**

(b) Differentiate $y = (x^2 + 1)\tan^{-1}x + e^{\sqrt{1 + x^2}}$. **[1]**

(c) Use logarithmic differentiation to find $\dfrac{dy}{dx}$ for $y = (\sin x)^{x}$, $\ 0 < x < \pi$. **[1]**

## Q3. An $\varepsilon$–$\delta$ proof (2 marks) `[CU 2025 Final Q1(c), adapted]`
State the $\varepsilon$–$\delta$ definition of $\lim_{x \to a} f(x) = L$. Then use it to prove that

$$\lim_{x \to 1}\,(x^2 + 3x - 1) = 3.$$

*(Hint for the method, not the answer: factor $f(x) - L$, and first restrict $\delta \le 1$ to bound the other factor.)*

## Q4. Continuous but not differentiable (4 marks) `[CU 2026 Final Q2(b) and CU MAT 135 Tutorial-01 (CT 1) Q2, adapted]`
Consider

$$g(x) = \begin{cases} x^2 - 4x + 3, & x \ge 1 \\ 1 - x, & x < 1 \end{cases}$$

(i) State the three conditions for a function to be continuous at a point $x = a$. **[1]**

(ii) Interpret geometrically what it means when a function is continuous at a point but not differentiable there. **[1]**

(iii) Using one-sided limits, show that $g$ is continuous at $x = 1$ but that $g'(1)$ does not exist. Compute both
one-sided derivatives **from the definition** $\lim_{h \to 0^{\pm}} \dfrac{g(1 + h) - g(1)}{h}$. **[2]**

## Q5. Choosing a constant (2 marks) `[MIT OCW: Strang, *Calculus* §2.7 Problems 1–20 (Problem 16 type), adapted]`
Strang's §2.7 problems ask for the numbers $c$ that make a piecewise function (A) continuous and (B) differentiable. Do
this for

$$f(x) = \begin{cases} x^2, & x \le c \\ 6x - 8, & x > c \end{cases}$$

Find every $c$ for which $f$ is continuous everywhere, and every $c$ for which $f$ is differentiable everywhere. Explain
the answer to (B) with a sketch: what must be true of the line $y = 6x - 8$ and the parabola $y = x^2$ at the joining
point?

## Q6. A drone on a straight track (3 marks) `[CU 2026 Final Q2-OR(a), adapted]`
A drone moves along a straight track. Its position is $s(t) = t^3 - 9t^2 + 24t + 1$ metres at time $t$ seconds,
for $0 \le t \le 6$.

(a) Find the velocity $v(t)$ and acceleration $a(t)$. **[0.5]**

(b) Find the exact times when the drone stops, and the acceleration at each of those times. **[1]**

(c) Using the sign of $v(t)$, give the time intervals when the drone moves forward and backward. **[0.5]**

(d) Find the **total distance travelled** from $t = 0$ to $t = 6$ (not the displacement). **[1]**

## Q7. Average and instantaneous velocity (3 marks) `[MIT OCW: Strang, *Calculus* §2.2 Ex 17–18, adapted to SI units]`
A ball is thrown upward from the edge of a 20 m roof. Its height above the ground is
$h(t) = 20 + 15t - 5t^2$ metres, $t$ in seconds.

(a) Find the average velocity $\dfrac{\Delta h}{\Delta t}$ from $t = 0$ to $t = 1$, and from $t = 1$ to $t = 2$. **[0.5]**

(b) Find the instantaneous velocity at $t = 1$. Compare it with the average velocity over $[0, 2]$, and show why the
two must agree when $h(t)$ is a quadratic (average velocity over $[a, b]$ versus velocity at the midpoint). **[0.5]**

(c) When does the ball reach its highest point, and how high is it? **[0.5]**

(d) When does the ball hit the ground, and with what velocity? **[1]**

(e) What are the units of $h'(t)$ and $h''(t)$? What are the units of the coefficient 5 in $-5t^2$, and what physical
quantity does $-10$ represent? **[0.5]**

---

### Further reading
- OpenStax Calculus Vol 1: §1.4 (PDF 86–103) for Q1; §3.8 (PDF 317–326) for Q2; §2.4–2.5 (PDF 187–220) for Q3–Q5.
- Thomas 13e: §2.3 precise limits (PDF 91–99), §2.4 one-sided limits (PDF 100–106), §2.5 continuity (PDF 107–117),
  §3.2 one-sided derivatives (PDF 142–149), §3.4 rates of change (PDF 160–169). Odd answers PDF 1099 ff.
- Where this is used later: $\varepsilon$–$\delta$ thinking returns in real analysis and numerical methods (error
  bounds); piecewise functions and one-sided derivatives in signals (switching circuits, EEE 121 transients); velocity
  and acceleration in physics simulation, robotics and graphics.
