---
layout: paper
top: First Semester B.Sc. Engineering, Rebuild Programme
title: CSE 111 (Introduction to Computer Science)
left: Problem Set 1
right: Marks: 20
left2: Due: Sunday, 3 January 2027
right2: Time: about 75 minutes
instructions: Answer all seven questions. Open book. Show every step of a conversion: as in the semester final, the method earns the marks. Figures in the right-hand margin indicate full marks.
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
Kernighan's section 2.3 (PDF pages 48–54) is the source for this question's ideas.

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

## Submission
Write your answers in one Word file named `pset-cse111.docx`. Photographs of handwritten working may be pasted into it. Begin it with three lines: *I worked on this myself, within the stated rules. Hints used: … Time taken: …* Drop everything in the `inbox` folder and type `/inbox`.

## Reading
Forouzan 5e: 1.4, 2.2 and 8.3. Franchitti: 1.1 and 2.1. Kernighan: 2.3 and 3.4.

## Where this leads
Number bases return in C (bitwise operators), in MAT 133 (bit strings), and in computer architecture and networking.
