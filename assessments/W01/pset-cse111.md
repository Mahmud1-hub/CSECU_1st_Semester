# W01 Problem Set: CSE 111 Introduction to Computer Science

| | |
|---|---|
| Programme week | W01 (Days 1–7) |
| Released | Day 1, Sat 2026-12-05 |
| **Due** | **Day 7, Fri 2026-12-11, 23:59** |
| Units | I-1.1 central ideas · I-1.2 device classes and generations · I-1.3 computational thinking, flowchart, pseudocode · I-1.4 number systems and conversions |
| Marks | 20 (counts toward the CSE 111 problem-set component, 25% of the course) |
| Expected time | about 60–75 minutes |

**When to work on it** (from `schedule/block-1.md`): Q1–Q2 after the Day 1 CSE 111 slot (I-1.1, I-1.2);
Q3–Q7 after the Day 4 slots (I-1.3, I-1.4). Finish on Day 7.

## Rules
- **Open book, open notes.** You may use your notes, the books in `library/` and a calculator for checking.
- **Own work.** Do not copy a worked solution (solutions manual, website, AI-generated answer) for these questions.
- **Hints:** asking Claude for a hint is allowed and never penalised, but it must be written in the header.
- **Show your working.** As in CU finals, method earns marks. A bare answer to a conversion gets at most half marks.
- **Late work:** up to 24 h late costs 20%; after that the score is 0 (unless a declared breather moved the deadline).
- **Submit** typed answers as `assessments/W01/submissions/pset-cse111.md`, or photos named `pset-cse111-p1.jpg`, `pset-cse111-p2.jpg`, …

Paste this at the top of your submission:
```
I worked on this myself, within the stated rules.
Hints used: none | Q3 (asked for a hint on …)
Time taken: …
```

**Basis tags.** Every question says where it comes from. `[CU 2025 Final Q2(c)(i), original]` means the University of
Chittagong question is used unchanged; `adapted` means the numbers or the scenario were changed but the method and level
were kept. Mix in this set: CU style 12 marks (60%), top-university style 5 marks (25%), textbook 3 marks (15%).

---

## Q1. Data, code and information (2 marks) `[CU 2026 Final Q1(a) and CU 2025 Final Q1(a), adapted]`
The university shuttle-tracking system works like this. A GPS unit on each bus sends its latitude, longitude and a
timestamp to a server every 10 seconds. A program on the server compares these readings with the route map and the
timetable. Students see a message in an app: *"Bus 3 reaches the Shuttle Train station in about 6 minutes."*

(a) In this scenario, identify one example each of **data**, **code** and **information**, and explain the difference
between data and information in one or two sentences. **[1.5]**

(b) Identify **one example of abstraction** in the system, and say what detail it hides from whom. **[0.5]**

## Q2. Generations of computers (2 marks) `[CU 2026 Final Q1(d) and CU 2025 Final Q1(d), adapted]`
(a) Copy and complete the table for the five generations of computers. Keep each cell to a few words. **[1.5]**

| Generation (approx. years) | Main hardware technology | Typical software / programming paradigm |
|---|---|---|
| 1st | | |
| 2nd | | |
| 3rd | | |
| 4th | | |
| 5th | | |

(b) In one or two sentences, define **technological singularity**, and give one reason why some people doubt it will
happen. **[0.5]**

## Q3. Computational thinking (3 marks) `[CU 2026 Final Q6-OR(c) and Q6-OR(d), adapted]`
(a) A university hall wants to automate its monthly dining (mess) bill. Each boarder's bill is
*(number of meals taken × meal rate) + a fixed monthly service charge*, and guest meals are charged at a higher rate.
Apply the four ideas of computational thinking (**decomposition, pattern recognition, abstraction, algorithm design**)
to show how you would turn this into a computational solution. One or two lines per idea. **[1]**

(b) Draw a **flowchart** and write the matching **pseudocode** for an algorithm that reads a positive integer $N$ and
prints whether $N$ is a **perfect number** (a number equal to the sum of its proper divisors; for example
$6 = 1 + 2 + 3$). Trace your algorithm for $N = 28$ and $N = 12$ in a small table. **[2]**

## Q4. Invalid numerals (2 marks) `[CU 2025 Final Q2(a), adapted]`
Explain why each of the following representations is wrong:

$$1012_2, \qquad 638_8, \qquad 5C7_{12}, \qquad 3407_6$$

## Q5. Number conversions (3 marks) `[CU 2025 Final Q2(c); CU 2026 Final Q4(b)]`
Show every step (repeated division or multiplication, grouping of bits, or expansion in powers of the base).

(i) $(971.78125)_{10} = (\ ?\ )_2$ **[1]** `[CU 2025 Final Q2(c)(i), original; also asked in 2019]`

(ii) $(11011101.110101)_2 = (\ ?\ )_8 = (\ ?\ )_{10} = (\ ?\ )_{16}$ **[1]** `[CU 2026 Final Q4(b)(i), adapted]`

(iii) $(243)_7 = (\ ?\ )_4 = (\ ?\ )_2$ **[1]** `[CU 2026 Final Q4(b)(ii), adapted]`

## Q6. Bits, counting and estimating (5 marks) `[Princeton COS 109 text: Kernighan, *Understanding the Digital World* §2.3, adapted]`
Kernighan's §2.3 (library: `CSE_111_Intro_CS/Kernighan …`, PDF pages 48–54) is the source for this question's ideas.

(a) Kernighan asks how high you can count on your fingers if each finger is one binary digit. Suppose you keep both
thumbs folded and use only the other **8 fingers**. What is the range of values you can show? Which fingers are raised
for the value 100 (number the fingers 7 … 0 from left to right, finger 0 being the least significant bit)? **[1]**

(b) A department wants a fixed-length binary label for every student in an intake of 230. What is the minimum number
of bits? How many bits would it need if the intake grew to 300? Justify with powers of two. **[1]**

(c) A web colour is written as three bytes in hexadecimal, red–green–blue. Give the decimal amounts of red, green and
blue in `#3C9A5F`. Then write the hex code for the colour with red = 200, green = 16, blue = 255. **[1]**

(d) Using $2^{10} \approx 10^3$, estimate $2^{34}$ without a calculator, then state the exact value and the percentage
error of your estimate. **[1]**

(e) Kernighan compares decimal-to-binary conversion with converting seconds into days, hours, minutes and seconds.
Convert 200 000 seconds this way, showing each division and remainder. Which bases are "mixed" in this conversion? **[1]**

## Q7. Digits and ranges (3 marks) `[Forouzan 5e, Practice Set P2-7, P2-14 and P2-19, adapted]`
(a) Convert $(57.34)_8$ to hexadecimal **without** going through decimal (go via binary). Check your answer by
converting both numbers to decimal. **[1]**

(b) What is the minimum number of bits needed to store every integer from 0 up to 4999? **[1]**

(c) Without converting any particular number, find the minimum number of binary digits needed so that **every**
six-digit decimal integer can be written in binary. Show the reasoning (powers of two, or a logarithm). **[1]**

---

### Further reading
- Fz ch. 2 §2.2 (PDF 38–54): positional systems and every conversion used above; problems PDF 58–62.
- Fr §1.1 (PDF 20–29) for Q1; Fz §1.4 (PDF 29–31) and K §3.4 (PDF 65–67) for Q2; Fr §2.1 (PDF 50–62) and
  Fz §8.3 (PDF 236–240) for Q3.
- Where this is used later: number bases return in C (`%o`, `%x`, bitwise operators in Block 3), in MAT 133 (bit
  strings) and in every computer architecture and networking course (addresses, masks, colour and file formats).
