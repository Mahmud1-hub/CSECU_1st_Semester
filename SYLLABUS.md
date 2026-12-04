# CSE CU — 1st Semester, Rebuilt
**Living syllabus · v1.0.1 · issued 2026-12-04 · next revision: after Block 1 (2026-12-26)**

This is a re-engineered version of the University of Chittagong B.Sc. (Engg.) CSE
1st semester (OBE curriculum, 2024–26 sessions). The **content** stays faithful to the
official syllabus. The **delivery, pacing, assessment and grading** are redesigned on the
model of MIT and Harvard courses, for one student studying alongside their 4th semester.

> Revision rule: this document is updated after every completed 21-day block.
> Each revision bumps the version, records what changed in the [Revision log](#9-revision-log),
> and re-plans the remaining blocks from actual progress and grades.

---

## 1. Programme at a glance

| | |
|---|---|
| Courses | CSE 111, CSE 113, CSE 114, CSE 116, EEE 121, EEE 122, MAT 133, MAT 135 (20 credits) |
| Duration | 63 study days in 3 blocks of 21, plus rest days and a final-exam week (≈ 10.5 weeks) |
| Start / end | Sat 2026-12-05 → Tue 2027-02-16 |
| Daily load | **Class days (Sun–Thu): 2.5 h = 5 pomodoros** · **Off days (Fri, Sat): 3.5 h = 7 pomodoros** |
| Pomodoro | 25 min focused work + 5 min break (no phone, no tabs unrelated to the task) |
| Per block | 15 class days × 5 + 6 off days × 7 = **117 pomodoros (≈ 49 h of focus)** |
| Whole programme | **351 pomodoros** + final-exam week |
| Environment | Windows. C: LLVM-MinGW `gcc`, `lldb`, `mingw32-make`. Shell: Git Bash. Circuits: simulators |
| Resources | English only. See [`RESOURCES.md`](RESOURCES.md) |

### 1.1 Calendar

| Phase | Study days | Dates | Notes |
|---|---|---|---|
| **Block 1** | Day 1–21 | Sat 2026-12-05 → Fri 2026-12-25 | Foundations. Diagnostic pre-test on Day 3. **CT 1 + Lab Test 1** on Days 20–21 |
| Rest | — | Sat 12-26 → Sun 12-27 | Full rest. No study. Syllabus v1.1 issued |
| **Block 2** | Day 22–42 | Mon 2026-12-28 → Sun 2027-01-17 | Core build. Projects start. **Midterm + Lab Test 2** on Days 41–42 |
| Rest | — | Mon 01-18 → Tue 01-19 | Full rest. Syllabus v1.2 issued |
| **Block 3** | Day 43–63 | Wed 2027-01-20 → Tue 2027-02-09 | Completion and integration. **CT 2** on Days 62–63 |
| Rest / prep | — | Wed 02-10 → Thu 02-11 | Light revision only (optional), project polish |
| **Finals week** | F1–F5 | Fri 2027-02-12 → Tue 2027-02-16 | 5 theory finals, 3 lab finals. **Projects due Tue 02-16, 23:59** |
| Results | — | Wed 2027-02-17 | Final grades, project bonuses, recognitions. Syllabus v2.0 (archive) |

**Programme weeks** are 7 consecutive study days: W1 = Days 1–7, W2 = 8–14, W3 = 15–21,
W4 = 22–28, W5 = 29–35, W6 = 36–42, W7 = 43–49, W8 = 50–56, W9 = 57–63.
The **last day of each week is Review & Quiz Day** (Days 7, 14, 28, 35, 49, 56). In W3, W6 and W9
it is replaced by CT 1, the Midterm and CT 2.

### 1.2 Breathers
You may call a breather whenever you need one. Tell Claude in advance when you can.
A breather day counts as **absent** (see §5); the 75% rule leaves room for 15 of them.
Claude re-plans the schedule around it, and any deadline that falls on that day moves by +1 day without penalty.

---

## 2. How time is allocated

Weights reflect **credit hours × how weak the foundation is × how much later semesters depend on it**.
Self-ratings at intake (0–5): CSE 111 = 3, C (113/114) = 2, CSE 116 = 3, EEE = 1, MAT 133 = 0, MAT 135 = 0.

| Subject pair | Learning + problem sets | Share | Why |
|---|---|---|---|
| CSE 113 + 114 (C) | 65 pomodoros | 25% | Everything later (DS, algorithms, OS, systems) runs on it. Rated 2 |
| MAT 135 Calculus | 50 | 20% | Largest syllabus. Rated 0. Feeds probability, signals, ML, graphics |
| MAT 133 Discrete | 45 | 18% | Rated 0. The language of algorithms and theory |
| EEE 121 + 122 | 45 | 18% | Rated 1. Feeds digital logic and electronics |
| CSE 111 Intro CS | 25 | 10% | Rated 3, so it needs consolidation more than first learning |
| CSE 116 Tools | 25 | 10% | Rated 3. Also practised daily (Git, terminal, Vim) |
| **Total learning** | **255** | | |
| Assessments | ≈ 42 | | Diagnostic, 6 weekly quizzes, CT 1, Midterm, Lab Tests, CT 2 |
| Projects | ≈ 54 | | Mostly Blocks 2–3. Four of the six projects are written in C, so they double as C practice |
| **Grand total** | **351** | | |

**Topic tiers.** Every study unit is tagged:
- **Core**: must master. It is exam-critical and needed in later semesters. Target ≥ 80% on related questions.
- **Standard**: solid working knowledge. You can solve typical exam problems.
- **Enrichment**: survey only. Read or watch once and know what it is; it is not heavily examined here.

Tiers are how 20 credits fit into 146 hours honestly: depth goes where it pays off.

---

## 3. Course content

> Detailed unit lists (IDs, tiers, pomodoro estimates, exact chapters and pages) for every course are in
> §3.1–3.6. They are generated from the source maps in each course's `research/` folder.

<!-- COURSE-CONTENT -->

---

## 4. Evaluation system

### 4.1 Why it looks like this
At the university, a single final exam decides 72% of the grade. MIT and Harvard courses
spread the weight over steady work instead. For example:
- MIT 6.042J (Mathematics for CS, Spring 2015): problem sets 15%, midterms 10% each, final **25%**.
- MIT 18.01 (Calculus, Fall 2006): problem sets 250, exams 400, final 250 of 900 points (final **≈ 28%**).
- Harvard Math 21a: homework 20–25%, two midterms 20% each, final **30–35%**.
  One offering let the final score replace a lower midterm.
- Harvard Math 1a (2021): homework 30%, two midterms 15% each, projects 10%, final **30%**.
- Harvard CS50 (2025): problem sets **60%**, final project 15%, checks for understanding 10%, attendance 10%, quizzes 5%.

This programme follows the same pattern: **no single assessment is worth more than 30%**, and
weekly work is worth the most.

### 4.2 Theory courses: CSE 111, CSE 113, EEE 121, MAT 133, MAT 135

| Component | Weight | Details |
|---|---|---|
| Problem sets | **25%** | 9 weekly psets (W1–W9). Open book, own work. Lowest one dropped |
| Weekly quizzes | **10%** | 6 quizzes (W1, W2, W4, W5, W7, W8), 12–15 min each, closed book. Lowest one dropped |
| CT 1 | **10%** | End of Block 1 (Days 20–21). 35 min. Block 1 content |
| Midterm | **15%** | End of Block 2 (Days 41–42). 50 min. Blocks 1–2 |
| CT 2 | **10%** | End of Block 3 (Days 62–63). 35 min. Block 3 content |
| Final exam | **30%** | Finals week. 2 h. Cumulative, weighted toward Blocks 2–3 |

**Final-replacement rule** (as in Harvard Math 21a): if your Final percentage is higher than
your lowest of CT 1 / Midterm / CT 2, it replaces that one score. A bad day early on
can be fixed by learning the material by the end.

### 4.3 Lab courses: CSE 114, CSE 116, EEE 122

| Component | Weight | Details |
|---|---|---|
| Weekly lab tasks | **45%** | 9 tasks (one per week). Graded on correctness, design and style (CS50 axes), plus a short self-viva write-up: "explain how it works and why". Lowest one dropped |
| Weekly quizzes | **10%** | The subject pair's weekly quiz (the C quiz counts for CSE 113 and 114; the EEE quiz counts for 121 and 122; CSE 116 has its own Tools quiz) |
| Lab Test 1 | **10%** | End of Block 1. 30 min timed practical |
| Lab Test 2 | **10%** | End of Block 2. 30 min timed practical |
| Lab final | **25%** | Finals week. Timed practical (1–1.5 h) + 10-min oral viva with Claude |

### 4.4 Grading scale (Harvard letter grades and 4.0 grade points; common US cutoffs)

| % | ≥ 93 | 90–92.99 | 87–89.99 | 83–86.99 | 80–82.99 | 77–79.99 | 73–76.99 | 70–72.99 | 67–69.99 | 63–66.99 | 60–62.99 | < 60 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Grade | A | A− | B+ | B | B− | C+ | C | C− | D+ | D | D− | E (fail) |
| Points | 4.00 | 3.67 | 3.33 | 3.00 | 2.67 | 2.33 | 2.00 | 1.67 | 1.33 | 1.00 | 0.67 | 0 |

- **Programme GPA** = credit-weighted mean of grade points, using the official credits
  (CSE 111 3, CSE 113 3, CSE 114 2, CSE 116 2, EEE 121 3, EEE 122 1, MAT 133 3, MAT 135 3).
- **Pass** = D− or better. **Mastery target** = B+ or better in every course.
- Grades are computed in [`GRADEBOOK.md`](GRADEBOOK.md) after every graded item, so you always know where you stand.

### 4.5 Where questions come from (question-design policy)
Every quiz, CT, midterm, lab test and final is built from **real, standard questions**.
There are no invented trick questions and nothing harder or stranger than a real exam would ask.

1. **Basis: CU past papers.** Semester finals, previous-year questions, CTs, quizzes and lab
   tests in `library/01_Past_Papers/`. They set the style, marks per part and difficulty. The 2025–2026
   OBE papers count most because they match the current syllabus.
2. **Calibration: MIT, Harvard and other top universities.** For example MIT OCW 6.042J/6.1200J,
   18.01/18.02/18.03, 6.002, Harvard CS50 and Math 1a/21a, plus Stanford, Berkeley, CMU and UBC (CLP) problem sets and
   exams. These are used where they test the same syllabus outcome at a comparable level.
3. **Standard textbook exercises** from the course's Primary books (King, Rosen/MCS, Floyd/Boylestad,
   Thomas/Stewart, Kernighan & Pike, etc.).

Rules:
- Each paper aims for about **60% CU-style, 25% top-university-style and 15% textbook** questions.
  Every question is tagged with its basis, e.g. `[CU 2025 Q2(c), adapted]`, `[MIT 6.042 F10 PS3]`,
  `[Rosen 8e §5.1 #12]`.
- Questions are adapted (numbers or functions changed) so the paper can't be answered from memory, but
  they keep the original's method and level.
- Weekly quizzes test only content that has been taught. CTs, the midterm and finals follow the
  CU format: sections, "answer any N", marks in the margin. They are scaled to the shorter time.
- A question that turns out to be ambiguous or out of syllabus is voided and the paper is rescaled.

### 4.6 How assessments run
- **Problem sets** are released at the start of each programme week in `assessments/Wnn/` and are due on
  the week's last day at 23:59. Solutions are released only after you submit.
- **Quizzes, CTs, the Midterm and Finals** are released **on demand**: on the scheduled day, say
  "release Week N quiz" (or CT 1, etc.). Claude writes the paper then, so there is nothing to peek at.
  Work timed and closed book, then submit typed answers or photos of handwritten work.
  Claude grades with written feedback and writes your weak spots into `PROGRESS.md`.
- **Lab tasks** are submitted as code in `<COURSE>/code/` or as a simulator report in `EEE_122/`,
  together with the self-viva write-up.
- **Late work**: up to 24 h late costs 20%. After that it gets 0, unless a declared breather moved the deadline.
- **Honour code**: every submission starts with *"I worked on this myself, within the stated rules."*
  On psets, using books and notes is allowed; copying a worked solution is not. Asking Claude for a hint is allowed but
  is noted in the submission ("hint used on Q3"). Hints are never penalised; hiding them breaks the code.

---

## 5. Attendance (tracked, not graded, but enforced)

Attendance is logged daily in [`ATTENDANCE.md`](ATTENDANCE.md) and committed to Git the same day.

| Status | Rule | Counts as |
|---|---|---|
| **Present** | ≥ 80% of the day's pomodoros done (≥ 4 of 5 on class days, ≥ 6 of 7 on off days), logged by 23:59 | 1 |
| **Partial** | 40–79% done (2–3 of 5, or 3–5 of 7) | 0.5 |
| **Absent** | < 40% done, not logged the same day, or a breather | 0 |
| Assessment days | Present if the scheduled assessment was taken | 1 |

- **Block rule:** fewer than **16 of 21** (≈ 75%) in a block → **Block Retake**. Before the next
  block starts, you redo the missed days' content and the block's CT/test (taking the rest days and,
  if needed, pushing the calendar back). The original score is replaced by the retake score, capped at 80%.
- **Programme rule:** below **75% overall (48 of 63 days)** → every course is marked
  **E (Attendance)** and the programme must be retaken from the first block that broke the rule.
- Rest days and finals week are not counted in the denominator.

---

## 6. Projects (one per subject pair), graded as a bonus

| # | Subject pair | Project (final choice made at the start of Block 2) |
|---|---|---|
| P1 | CSE 111 | <!-- P1 --> |
| P2 | CSE 113 + 114 | <!-- P2 --> |
| P3 | CSE 116 | <!-- P3 --> |
| P4 | EEE 121 + 122 | <!-- P4 --> |
| P5 | MAT 133 | <!-- P5 --> |
| P6 | MAT 135 | <!-- P6 --> |

Full specifications, milestones and rubrics are in [`projects/README.md`](projects/README.md).
All projects are due **Tue 2027-02-16, 23:59**, the last day of finals.

### 6.1 Bonus rule
Each project is scored 0–100 against its rubric (correctness, design, documentation, demo/viva).
The bonus is added to **every course in that pair**:

$$\text{bonus} = \max\left(0,\ \frac{P - 50}{10}\right)\ \text{percentage points} \quad (\text{max } +5)$$

| Project score P | ≤ 50 | 60 | 70 | 78 | 85 | 90 | 100 |
|---|---|---|---|---|---|---|---|
| Bonus | 0 | +1 | +2 | +2.8 | +3.5 | +4 | **+5** |

Example: a course grade of 78% (C+) with a project score of 85 becomes 81.5% (B−).
The course total is capped at 100%.

### 6.2 Recognition (awarded regardless of the cap)
| Recognition | Requirement |
|---|---|
| **Project Merit** | P ≥ 80 |
| **Project Distinction** | P ≥ 90 |
| **Highest Distinction** | Course grade ≥ 97% before the bonus **and** P ≥ 90. This is the award for a perfect main grade, where the bonus can't raise the number |
| **Programme Honours** | Programme GPA ≥ 3.67 and attendance ≥ 90% |

Recognitions appear on the transcript in `GRADEBOOK.md`.

---

## 7. How a day works

- **Each day in `schedule/block-N.md` lists every pomodoro:** the subject, unit ID, exact task, exact source
  (book, chapter, PDF pages, or video URL with timestamps) and the output to produce (a file path).
- **Class day (5 pomodoros):** two subjects in depth (2 pomodoros each) + one C or lab pomodoro. The last
  5 minutes go to logging attendance and committing.
- **Off day (7 pomodoros):** a deep problem-set session, an EEE or Tools lab, project or C time, and
  one **retrieval review** (redo yesterday's mistakes from memory and update the error log).
- **Learning method** (evidence-based):
  - **Retrieval practice:** attempt before reading the solution.
  - **Spaced review:** each topic resurfaces after 1, 3, 7 and 21 days.
  - **Interleaving:** subjects alternate daily.
  - An **error log** per course in `<COURSE>/sessions/error-log.md`.
- **End-of-day ritual (5 min):** log the day in `ATTENDANCE.md`, then
  `git add -A && git commit -m "Day NN: <summary>" && git push`.

---

## 8. Folder map

```
E:\1st_Semester\
  README.md            start here
  SYLLABUS.md          this document (living, versioned)
  RESOURCES.md         every resource, tagged Primary / Supplement / Reference, by block and week
  PROGRESS.md          topic status, weak spots, next actions
  ATTENDANCE.md        daily log (the 75% rule)
  GRADEBOOK.md         every score, running grades, transcript
  schedule/            block-1.md, block-2.md, block-3.md, finals.md
  assessments/         W01..W09 psets, quizzes, CTs, midterm, finals, with submissions and grading
  projects/            README (specs + rubrics) and one folder per project
  CSE_111 … MAT_135/   per course: README, research/, notes/, practice/, code/, sessions/
  tools/               helper scripts
  library/             books and past papers (LOCAL ONLY, never pushed to GitHub)
```

---

## 9. Revision log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-12-01 | First issue, after the intake interview |
| v1.0.1 | 2026-12-04 | Whole calendar moved +2 days (Day 1 = Sat 2026-12-05), because the Block 1 schedule was not ready by the original start date. Structure, weights and rules are unchanged. CSE 116 quiz source clarified |
