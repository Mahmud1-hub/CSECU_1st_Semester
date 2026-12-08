# W01 Problem Set: MAT 133 Discrete Mathematics

| | |
|---|---|
| Programme week | W01 (Days 1–7) |
| Released | Day 1, Sat 2026-12-05 |
| **Due** | **Day 9, Sun 2026-12-13, 23:59** |
| Units | D-1.1 propositions, truth tables, conditionals · D-1.2 logical equivalence, laws, tautology, satisfiability · D-1.3 (first part) predicates and single quantifiers |
| Marks | 20 (MAT 133 problem-set component, 25% of the course) |
| Expected time | about 60–75 minutes |

**When to work on it** (from `schedule/block-1.md`): Q1–Q3 after Days 1 and 3 (D-1.1); Q4–Q6 after Day 4 (D-1.2);
Q7 after Day 6 (start of D-1.3). Finish by Day 9.

**Scope note.** Only single quantifiers ($\forall x$, $\exists x$ on their own) are needed. Nested quantifiers and
negating quantified statements come in Week 2.

## Rules
- **Open book, open notes.** Rosen 8e and MCS are allowed.
- **Own work.** Do not copy from RosenSol or any other worked solution for the adapted questions below. Hints from
  Claude are allowed and never penalised, but must be declared.
- **Show the work.** For an equivalence "using the laws", name the law at each step (e.g. *De Morgan*, *distributive*).
  A truth table is accepted only where the question allows it.
- **Late work:** up to 24 h late costs 20%; after that 0 (unless a declared breather moved the deadline).
- **Submit** typed answers (Markdown with LaTeX is fine) as `assessments/W01/submissions/pset-mat133.md`, or photos
  `pset-mat133-p1.jpg`, …

Paste this at the top of your submission:
```
I worked on this myself, within the stated rules.
Hints used: none | Q3 (asked for a hint on …)
Time taken: …
```

**Basis tags.** `original` = the CU question unchanged; `adapted` = wording or formulas changed, same method and level.
Mix in this set: CU style 12 marks (60%), top-university style 5 marks (25%), textbook 3 marks (15%).

---

## Q1. Propositions (2 marks) `[CU 2026 Final Q2(a) (= Rosen §1.1 Ex 2 style), adapted]`
Which of these sentences are propositions? Give the truth value of each one that is a proposition, and say briefly why
each of the others is not.

1. Please close the lab door.
2. Chittagong is the capital of Bangladesh.
3. $2 + 5 = 7$.
4. $x + 3 = 10$.
5. Every prime number is odd.
6. What is your roll number?

## Q2. Converse, contrapositive, inverse (3 marks) `[CU 2024 Final Q1(c) and CU 2023 Final Q1(a) (= Rosen §1.1 Ex 29), adapted]`
For each statement, first write it in the form "if $p$, then $q$" (name $p$ and $q$). Then state its **converse**,
**contrapositive** and **inverse** in English.

(i) *"A triangle is equilateral only if all three of its angles are $60^\circ$."*

(ii) *"The match is cancelled whenever it rains."*

Finally, say which of the three new statements is logically equivalent to the original, and which two are equivalent
to each other. **[1.5 + 1.5]**

## Q3. Truth table (2 marks) `[CU 2023 Final Q1(b), adapted]`
Construct the truth table of

$$(p \leftrightarrow \neg q) \oplus (q \rightarrow r).$$

Use one column for each sub-formula, list the rows in the standard order (TTT first, FFF last), and state for how many
rows the formula is true.

## Q4. Equivalence and satisfiability (5 marks) `[CU 2024 Final Q1(a), Q2(a), Q2(b) and CU 2026 Final Q2-OR(b), (c) (= Rosen §1.3 Ex 21, 26, 27 style), adapted]`
(a) Show that $(p \rightarrow r) \land (q \rightarrow r)$ and $(p \lor q) \rightarrow r$ are logically equivalent
**using the laws of logic, not a truth table**. Name the law used at each step. **[2]**

(b) Determine whether the compound proposition
$$(p \lor q) \land (\neg p \lor \neg q) \land (p \rightarrow q)$$
is satisfiable. If it is, give every satisfying truth assignment; if not, explain why. **[1.5]**

(c) A system has these three specifications:
- "Whenever the backup is running, users cannot log in."
- "If users cannot log in, then the server is in maintenance mode."
- "The backup is running and the server is not in maintenance mode."

Translate each into propositional logic (define your variables). Can all three be true at the same time, that is, is
their conjunction satisfiable? Justify. **[1.5]**

## Q5. Translating English into logic (2 marks) `[MIT 6.042J / MCS (2018) Problem 3.2, adapted]`
Let
- $P$: "You submit every problem set."
- $Q$: "You pass the final exam."
- $R$: "You get a B+ or better in the course."

Translate into propositional formulas using $P$, $Q$, $R$ and the connectives $\land$, $\lor$, $\neg$, $\rightarrow$:

(a) You get a B+ or better, but you do not submit every problem set.

(b) To get a B+ or better, it is necessary for you to pass the final exam.

(c) You pass the final exam and submit every problem set, yet you do not get a B+ or better.

(d) Passing the final exam is sufficient for getting a B+ or better, provided you submit every problem set.

## Q6. Valid, satisfiable or unsatisfiable? (3 marks) `[MIT 6.042J / MCS (2018) Problem 3.11, adapted]`
For each formula, say whether it is **valid** (V: true under every assignment), **satisfiable but not valid** (S), or
**not satisfiable** (N). For each S, give one assignment that makes it true **and** one that makes it false. For V and N,
give a one-line reason (a truth table is allowed but not required). ($\oplus$ is exclusive or.)

1. $M \rightarrow (P \lor Q)$
2. $(P \oplus Q) \rightarrow (P \lor Q)$
3. $(P \lor Q) \rightarrow (P \land Q)$
4. $(P \rightarrow Q) \land P \land \neg Q$
5. $(P \oplus Q) \rightarrow Q$
6. $\neg\big(P \rightarrow (Q \rightarrow P)\big)$

## Q7. Predicates and single quantifiers (3 marks) `[Rosen 8e §1.4 Ex 12 and Ex 25, adapted]`
(a) Let $Q(x)$ be the statement "$x + 2 > 3x$", where the domain is all integers. Find the truth values of
$Q(0)$, $Q(1)$, $Q(-2)$, $\exists x\, Q(x)$ and $\forall x\, Q(x)$. For the two quantified statements, give a witness
or a counterexample. **[1.5]**

(b) Let $S(x)$ be "$x$ is a student in your batch", $P(x)$ be "$x$ is punctual" and $B(x)$ be "$x$ rides a bicycle",
with the domain all people. Translate into logical expressions: **[1.5]**
1. No student in your batch is punctual.
2. Not every student in your batch is punctual.
3. Every student in your batch who rides a bicycle is punctual.

---

### Further reading
- Rosen 8e §1.1 (PDF 24–39), §1.3 (PDF 49–62), §1.4 (PDF 63–82). Even-numbered answers in RosenSol.
- MCS §3.1–3.5 (PDF 56–71) for the "valid / satisfiable" view used in Q5–Q6.
- Where this is used later: conditions in C `if` statements (Week 2), De Morgan in program logic, Boolean algebra and
  logic gates in CSE 111, SAT solvers and program verification in algorithms and theory courses.
