---
layout: paper
top: First Semester B.Sc. Engineering, Rebuild Programme
title: MAT 135 (Calculus and Analytic Geometry)
left: Problem Set 1
right: Marks: 20
left2: Due: Sunday, 3 January 2027
right2: Time: about 75 minutes
instructions: Answer all seven questions. Open book; a calculator may be used only to check arithmetic. Work every limit and derivative by hand and show the steps. Figures in the right-hand margin indicate full marks.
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

## Submission
Write your answers in one Word file named `pset-mat135.docx`. Photographs of handwritten working may be pasted into it. Begin it with three lines: *I worked on this myself, within the stated rules. Hints used: … Time taken: …* Drop everything in the `inbox` folder and type `/inbox`.

## Reading
Strang and Herman, *Calculus* vol. 1: 1.4 for Q1; 3.8 for Q2; 2.4 and 2.5 for Q3 to Q5. Thomas 13e: 2.3 to 2.5, 3.2 and 3.4 for Q3 to Q7.

## Where this leads
Epsilon and delta return as error bounds in numerical methods; one-sided derivatives return in EEE 121 switching circuits; velocity and acceleration return in simulation, robotics and graphics.
