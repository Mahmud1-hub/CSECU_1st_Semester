---
name: week
description: The Saturday check-in. Report how every course is going, ask the student which courses and tests to take this week, then make that week's list, papers and first day sheet and hand them out the same day. Use every Saturday (the SessionStart hook says when it is due), when the student names their courses for the week ("this week I'll take these five"), asks how everything is going, or wants to change the week's courses.
---

# Weekly check-in (Head Agent procedure)

Student's instruction, 2026-12-27: *they* decide how much they take in each week; Claude informs, suggests, and then does the detailed work.
Weeks run **Saturday to Friday** (Week 1 is the short one, Mon 2026-12-28 to Fri 2027-01-01).

## 1. Close the week that ended
- Process anything left in `inbox/` (inbox skill). Then grade what was submitted for the week: `assessments/Wnn/src/grading.md` (PDF for the student),
  `GRADEBOOK.md`, weak spots in `PROGRESS.md`. This is the only time weekly work is marked; quizzes and tests are marked when taken.
- Late rule: SYLLABUS §4.6. Ungraded items that were not finished stay open and go on the next list of that course.

## 2. Report (short, plain, honest)
Run `python -I tools/progress.py`. Tell them, in one small table and two or three sentences:
- how much of each course is complete, and which is furthest ahead;
- which has not been taken for the longest time;
- which should be taken now to be in good shape for the finals (Sun 2027-03-14, fixed), and why;
- what last week's marks say, in a line.
Give one recommendation: the courses, how many hours that is, and any class test, midterm, lab test or quiz that is open to take.
Say what a lighter choice costs later, once, as a number ("then it is 5.8 sets a week from here"). Inform; never scold or push.

## 3. Ask
*"Which courses do you want to take this week, and do you want any of these tests?"* Minimum two courses. They may override every suggestion.
A general answer is enough ("the five you said", "only maths"): work out the rest yourself. No second round of questions.
If they do not answer, make nothing and ask again next time; do not choose for them.

## 4. Make the week, the same day
For every chosen course take its **next set** (topics: `schedule/src/calendar.md`; content: `schedule/src/block-1.md`, source maps; ready rows: `schedule/src/set-lists.md`),
or two sets if they want to catch up. Unfinished rows of an earlier set come first.
- `schedule/src/week-NN.md`: copy the newest one. Front matter `duedate:` (the Friday) and `sets: C 2, EEE 1` (the progress table reads it);
  one section per chosen course only, headings starting with the course name, `| ⬜ |` rows; the *Lectures* section; a suggested order with two courses a day.
- Papers for the chosen courses only, in `assessments/Wnn/src/`. A paper that is already written waits in `assessments/bank/src/`: `git mv` it, set its due date, remove `pdf: no`.
- Chosen tests: write the paper only when they say they are ready to sit it (nothing to peek at).
- Saturday's day sheet and Word file (CLAUDE.md "Daily running"), if Saturday is a study day.
- Build, **look at the PDFs**, commit, push. Then hand over in three or four lines: the list, the papers, the hours, and which two courses to start with.

## Changing their mind
They may add, drop or swap a course at any time. Dropping one before anything of it is handed in has no penalty: move its rows to `schedule/src/set-lists.md`
and its papers to `assessments/bank/src/`, and rebuild. Keep the ticks already earned.

## Real human sources first (student's instruction, 2026-12-27)
Study is based on books, PDFs, recorded courses and YouTube teachers. Every topic row names a book section with pages **and**, where a good one exists, a lecture
by a named person with a checked link (YouTube: `https://www.youtube.com/oembed?url=<video url>&format=json` returns its title and channel) and, when known, the minutes to watch.
Claude's sheets only point to these and ask the questions; they do not teach in their place. Prefer teachers already in `RESOURCES.md`; add new ones there.
