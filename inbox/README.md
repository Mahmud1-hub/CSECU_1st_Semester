# Inbox: dump your work here

Finish a sitting or the day, drop whatever you made into this folder, then type **`/inbox`** in Claude Code.
Claude sorts it into the right course folder, formats it, gets tutor feedback, updates attendance and the
day plan, commits and pushes. You then get a short checklist, `inbox/REVIEW.md`, that names the files to open and what to check in each.

## What you can drop
Anything, in any rough shape. No naming rules, no folders to choose.

| You did… | Drop… |
|---|---|
| C programs | the `.c` files (or paste the code into a `.txt`) |
| Shell / Git work | the terminal output pasted into a `.txt`, plus your explanations under each command |
| Maths on paper | phone photos (`.jpg`/`.png`; not HEIC), or type it roughly: `x^2`, `sqrt(x)`, `->` are fine |
| Notes, answers, pset questions | a `.txt` or `.md`, as messy as you like |
| A mistake you noticed | one line: what you got wrong and what is right |
| A question / doubt | a line starting with `?` |
| The day | your report: the "Your case for today" list at the bottom of the day file, e.g. `C + MAT 135 today; sittings 45+40+30 min; core done, stretch half` |

Everything can go into **one file** if that is easier. Claude splits it.

## Helpful, never required
- A first line saying what it is: `MAT135 limits`, `pset mat135 Q1-Q2`, `CSE116 Part B`.
- For pset answers: whether you used any hint, and the time taken (it goes into the honour-code header).

## What Claude keeps to
- **Your words are kept exactly.** Formatting only: headings, code blocks, tables, `x^2` → $x^2$.
  Spelling, wrong answers and gaps stay as you wrote them; the tutor comments on them in a separate feedback file.
- **Privacy:** your PC user name and PC name become `<you>` and `<host>`; e-mails and phone numbers are removed.
  Photo metadata (GPS location, phone model) is stripped before anything reaches the public repo.
- **Nothing is deleted.** After filing, your originals move to `inbox/_filed/<date>/` on this PC.
- This folder is **local only** (git-ignored). Only the sorted, cleaned copies are pushed.
- Anything Claude cannot place stays here and is asked about in `REVIEW.md`.

## After `/inbox`
1. Open `inbox/REVIEW.md` (or its PDF) and tick through the files it lists.
2. Reply **"ok"**, or say what is wrong (in chat, or drop a correction note here and type `/inbox` again).
