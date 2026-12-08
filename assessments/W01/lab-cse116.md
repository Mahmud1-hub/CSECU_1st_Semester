# W01 Lab Tasks: CSE 116 System and Software Tools Lab

| | |
|---|---|
| Programme week | W01 (Days 1–7) |
| Released | Day 1, Sat 2026-12-05 |
| **Finish** | **Day 8, Sat 2026-12-12** (original Day 6 CSE 116 slot), per `schedule/block-1.md` |
| **Due** | **Day 9, Sun 2026-12-13, 23:59** |
| Units | T-1.5 filesystem navigation · T-1.8 basic Git daily workflow |
| Marks | 20 (CSE 116 weekly lab-task component, 45% of the course; lowest of 9 weeks dropped) |
| Evidence file | `CSE_116/code/W01/transcript.md` (+ `CSE_116/code/W01/viva.md`) and a cover note in `assessments/W01/submissions/lab-cse116.md` |

**Schedule match.** Parts A and B are done on Day 1 (P1 and P2). Part C (remotes) and Part D (Missing Semester
exercises) are done on Day 6 (P4), when you also tidy the transcript and write `viva.md`.

**Environment.** Git Bash on Windows. Things that differ from the Linux lecture videos:
- there is **no `man`**: use `<command> --help`, `help cd` (for shell built-ins) or man7.org;
- there is **no `make`** (only `mingw32-make`), **no `zip`** and **no `tree`**;
- **`chmod` has no visible effect** on Windows files (permissions come in a later block, on WSL);
- `C:\` is mounted at `/c`, and `~` is your Windows user folder (`/c/Users/<you>`).

## How it is graded (SYLLABUS §4.3, CS50 axes)

| Axis | Marks | What earns them |
|---|---|---|
| Correctness | 9 | Every checklist item done, with the command **and its real output** in the transcript; the final state is right (the right files exist, the throwaway repo history is right, the programme repo is clean and pushed) |
| Design | 4 | Sensible commands: relative paths where natural, `mkdir -p` instead of three `mkdir`s, `rm -i` for deletions, small commits with clear messages |
| Style | 2 | Transcript is easy to read: one heading per part, commands in fenced code blocks, a one-line note under each block saying what it showed |
| Self-viva | 5 | `viva.md`: clear answers in your own words to V1–V10 below |

## How to record evidence
- In Git Bash, select text with the mouse (it is copied automatically) and paste it into `transcript.md` inside a
  fenced code block (three backticks, then `bash`). Paste the prompt line, the command and the output together.
- **Privacy (the repo is public):** before committing, replace your Windows user name in paths with `<you>`
  (e.g. `/c/Users/<you>/cse116-play`). Never paste an e-mail address, password or token.

---

## Part A (T-1.5): moving around the filesystem
Work in `~/cse116-play` (create it first). Tick each item in the transcript as `- [x]`.

- [x] A1. `cd ~`, `pwd`, then `mkdir -p cse116-play/a/b/c` and `cd cse116-play`. Show `pwd` again.
- [x] A2. `ls`, `ls -l` and `ls -la`. Under the output, say what `.` and `..` are and why only `-a` shows them.
- [x] A3. **Relative paths:** from `cse116-play`, go to `a/b/c` in one command; then back to `cse116-play` with `..`
      (one command); show `pwd` after each.
- [x] A4. **Absolute paths:** go to `a/b` using an absolute path that starts with `/c/Users/...` (or `~/...`); show `pwd`.
- [x] A5. `cd -` twice. Show what it prints each time and explain what it does.
- [x] A6. Create a file with `echo "first note" > a/b/note.txt` and show it with `cat a/b/note.txt`.
      (`>` is formally taught in Week 3; here it is only a quick way to make a file.)
- [x] A7. `cp -r a a-copy`, then `ls -R a-copy`. Explain why `cp` without `-r` fails on a directory (show the error).
- [x] A8. `mv` used twice: once to **rename** (`a-copy/b/note.txt` → `a-copy/b/readme.txt`) and once to **move**
      (`a-copy` → `backup`). Show `ls -R backup`.
- [x] A9. `rmdir backup/b/c` (works: empty), then `rmdir backup` (fails: show the error and explain).
- [x] A10. `rm -ri backup`: answer the prompts and show that `backup` is gone.
- [x] A11. Windows drives: `ls /c` (first few lines are enough), then `cd "$USERPROFILE"; pwd` and `cd ~; pwd`.
      Are they the same folder? Explain the difference between `C:\Users\<you>` and `/c/Users/<you>`.
- [x] A12. Final state: `ls -R ~/cse116-play` showing `a/b/c` and `a/b/note.txt` still there.

## Part B (T-1.8): Git in a throwaway repository
Do this **outside** the programme repo (in `~/cse116-play/git-demo`), so nothing here can end up on GitHub.

- [ ] B1. `mkdir git-demo && cd git-demo && git init`. Set the identity **for this repo only**, copied from the
      programme repo (so your real e-mail is never used):
    ```bash
    git config user.name  "$(git -C /e/1st_Semester config user.name)"
    git config user.email "$(git -C /e/1st_Semester config user.email)"
    ```
    In the transcript, show `git config user.name` only (not the e-mail).
- [ ] B2. Create `notes.txt` with one line. Run `git status` **before** and **after** `git add notes.txt`.
- [ ] B3. `git commit -m "Add notes file"`, then `git log --oneline`.
- [ ] B4. Add a second line to `notes.txt`. Show `git diff` (unstaged change). Then `git add notes.txt` and show
      `git diff` (now empty) and `git diff --staged` (the change). Commit with a clear message.
- [ ] B5. Add a junk line, show it with `git diff`, then throw it away with `git restore notes.txt`. Show
      `cat notes.txt` and `git status` to prove it is gone.
- [ ] B6. Make **at least two more** small commits (any edits). Show the final `git log --oneline` (at least 4 commits).
- [ ] B7. A `.gitignore` test: create `secret.pdf` and `.gitignore` containing `*.pdf`; show `git status` before and
      after creating `.gitignore`; commit `.gitignore` only. Show `git check-ignore -v secret.pdf`.
- [ ] B8. You may see `warning: ... LF will be replaced by CRLF`. Note in one line what it means (Windows and Unix
      end lines differently) and that it is harmless here.

## Part C (T-1.8 + ProGit 2.5): the programme repo, daily
In `E:\1st_Semester` (`cd /e/1st_Semester`):

- [ ] C1. `git remote -v` and one sentence on what `origin` is.
- [ ] C2. `git pull` at the start of a study day, and `git status` (should say "nothing to commit, working tree clean"
      or list only today's files).
- [ ] C3. The end-of-day ritual on at least **two different days** of Week 1: `git add -A`,
      `git commit -m "Day NN: …"`, `git push`. Paste the output of `git log --oneline -5` once at the end of the week.
- [ ] C4. **Never commit `library/`.** Prove it is protected: `git check-ignore -v library/` and
      `git ls-files library | wc -l` (must print `0`). One sentence: why must the books stay local?
- [ ] C5. Show `git status` once **before** `git add -A` on a day when you created files, and say what you checked
      before adding everything (no `.exe`, no PDFs, no private notes).

## Part D (Day 6): Missing Semester "Course overview + the shell" exercises, Git Bash version
Source: https://missing.csail.mit.edu/2020/course-shell/ (exercises at the end of the page).

- [ ] D1. `echo $SHELL`. Which shell is it?
- [ ] D2. `mkdir -p /tmp/missing` and `cd` into it. (`/tmp` exists in Git Bash.)
- [ ] D3. The lecture says "look up `touch` with `man`". Use `touch --help | head -5` instead, and say what `touch`
      does to a file that does not exist and to one that does.
- [ ] D4. Create `semester` with these two lines, using `echo` with `>` for the first and `>>` for the second:
      `#!/bin/sh` and `echo "hello from semester"`. Show `cat semester`.
- [ ] D5. Run it as `./semester` and as `sh semester`. Show `ls -l semester` before and after `chmod -x semester`,
      and run `./semester` again. Explain why this differs from the Linux behaviour shown in the lecture
      (Git Bash marks a file starting with `#!` as executable and ignores `chmod`).
- [ ] D6. Optional: do the lecture's `curl --head --silent` / `last-modified.txt` exercise if you have time; a network
      or proxy error message counts as evidence if you explain it.

---

## Self-viva (`CSE_116/code/W01/viva.md`)
Answer each in 2–4 sentences, in your own words.
- V1. What is the difference between an absolute and a relative path? Give one of each from your transcript.
- V2. What do `~`, `.`, `..` and `-` mean to `cd`?
- V3. Why is `rm -ri` safer than `rm -r`, and why is there no "Recycle Bin" for `rm`?
- V4. Why did `rmdir backup` fail while `rm -ri backup` worked?
- V5. Describe Git's three areas (working tree, staging area, repository) and which command moves a change between
      each pair.
- V6. What does `git diff` show, and what does `git diff --staged` show? When is each one empty?
- V7. What did `git restore notes.txt` do to your junk line, and why can that change not be recovered by Git?
- V8. What is the difference between `git commit` and `git push`? What does `git pull` do before you start work?
- V9. Why do we keep `library/` out of the public repo, and which line of `.gitignore` does it? What would you do if a
      PDF had been committed by mistake? (Describe the idea; do not try it on the real repo.)
- V10. Name one way Git Bash on Windows differs from a Linux terminal that you met this week, and how you worked
      around it.

## What to submit
1. `CSE_116/code/W01/transcript.md` with Parts A–D and every item ticked.
2. `CSE_116/code/W01/viva.md` with V1–V10.
3. `assessments/W01/submissions/lab-cse116.md` with this header and anything not finished:
```
I worked on this myself, within the stated rules.
Hints used: none | Part B (asked for a hint on …)
Time taken: …
```
4. Commit and push (that push is itself part of C3).

**Late work:** up to 24 h late costs 20%; after that 0 (unless a declared breather moved the deadline).

### Further reading
K&P §1.2–1.3 (PDF 23–38); Barrett Ch 4 "Cruising the Filesystem" (PDF 65–81); Pro Git Ch 1.1–1.7, 2.1–2.3, 2.5
(git-scm.com/book). Later use: every CSE lab from here on runs in a terminal, and Git is how your projects (Blocks 2–3)
and later team projects are built and reviewed.
